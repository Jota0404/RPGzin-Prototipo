using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using RPGzin.Core;

namespace RPGzin.Lab
{
    internal sealed class E2LocalAdventure
    {
        internal const string RewardDefinition = "e2-fixture-victory-xp";
        readonly LocalProfileStore store;
        readonly E1LabSession session;
        LocalAdventureCheckpoint progress;

        internal LocalAdventureCheckpoint Progress => progress;
        internal DungeonGame Game => session.Game;
        internal int UnitFor(ulong owner) => session.UnitFor(owner);

        E2LocalAdventure(LocalProfileStore store, E1LabSession session, LocalAdventureCheckpoint progress)
        {
            this.store = store;
            this.session = session;
            this.progress = progress;
        }

        internal static string HashContent(byte[] data)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
        }

        internal static E2LocalAdventure Begin(LocalProfileStore store, ConfirmedCharacter character,
            E1AbilityPackage package, string contentHash, Func<long> now)
        {
            var previous = store.ReadAdventure();
            if (previous != null) Resume(store, previous, contentHash, now);

            var session = new E1LabSession(now, character, package);
            session.Game.StartResolvedJournal(contentHash);
            var checkpoint = new LocalAdventureCheckpoint(Guid.NewGuid(), character.ProfileId, character.CharacterId,
                character.Name, character.Bar.ToArray(), session.Game.CaptureResolvedCheckpoint(discardEvents: true),
                session.CommandSequence, session.DiceState);
            store.SaveAdventure(checkpoint, previous?.Revision ?? Guid.Empty, character.ProfileRevision);
            return new E2LocalAdventure(store, session, checkpoint);
        }

        internal static E2LocalAdventure Resume(LocalProfileStore store, LocalAdventureCheckpoint checkpoint,
            string contentHash, Func<long> now)
        {
            var session = new E1LabSession(now, contentHash, checkpoint);
            int hero = session.UnitFor(2);
            if (!session.Game.TryGetPlayableProfile(hero, out _) ||
                checkpoint.Bar.Any(id => !session.Game.TryGetInstalledAbility(hero, id, out _)))
                throw new InvalidDataException("adventure.loadout");

            var adventure = new E2LocalAdventure(store, session, checkpoint);
            adventure.SettleVictories();
            return adventure;
        }

        internal bool Send(ulong sender, DungeonCommand command, out bool newReward)
        {
            bool accepted = session.Send(sender, command, out _);
            Persist();
            newReward = SettleVictories();
            return accepted;
        }

        internal bool PollDeadline()
        {
            if (!session.PollDeadline()) return false;
            Persist();
            SettleVictories();
            return true;
        }

        void Persist()
        {
            var next = new LocalAdventureCheckpoint(progress.AdventureId, progress.ProfileId, progress.CharacterId,
                progress.CharacterName, progress.Bar, Game.CaptureResolvedCheckpoint(discardEvents: true),
                session.CommandSequence, session.DiceState);
            progress = store.SaveAdventure(next, progress.Revision);
        }

        internal static EncounterReward VictoryReward(Guid adventure, int encounter, Guid profile, Guid character) =>
            new EncounterReward(adventure, encounter, profile, character, RewardDefinition, experience: 1);

        internal bool SettleVictories()
        {
            bool any = false;
            foreach (int encounter in Game.RewardedEncounters)
            {
                any |= store.GrantReward(VictoryReward(progress.AdventureId, encounter,
                    progress.ProfileId, progress.CharacterId));
            }
            return any;
        }
    }
}
