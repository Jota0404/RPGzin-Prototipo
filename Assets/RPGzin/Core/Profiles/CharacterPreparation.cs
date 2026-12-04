using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public sealed class ConfirmedCharacter
    {
        public Guid ProfileId { get; }
        public Guid ProfileRevision { get; }
        public Guid CharacterId { get; }
        public Guid LoadoutId { get; }
        public string Name { get; }
        public E1PlayableProfile Sheet { get; }
        public IReadOnlyList<string> Bar { get; }

        internal ConfirmedCharacter(PlayerProfile profile, CharacterProfile character, SavedLoadout loadout,
            E1PlayableProfile sheet)
        {
            ProfileId = profile.Id;
            ProfileRevision = profile.Revision;
            CharacterId = character.Id;
            LoadoutId = loadout.Id;
            Name = character.Name;
            Sheet = sheet;
            Bar = Array.AsReadOnly(loadout.Bar.ToArray());
        }
    }

    public sealed class CharacterPreparation
    {
        readonly LocalProfileStore store;
        readonly PreparationCatalog catalog;
        readonly object gate = new object();
        Guid revision;
        Guid characterId;
        SavedLoadout draft;
        ConfirmedCharacter confirmed;

        public CharacterPreparation(LocalProfileStore store, PreparationCatalog catalog)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public bool IsReady
        {
            get { lock (gate) return confirmed != null; }
        }

        public SavedLoadout Draft
        {
            get { lock (gate) return draft == null ? null : Copy(draft); }
        }

        public void Select(Guid character, E1Role? role = null, Guid? loadoutId = null, bool newLoadout = false)
        {
            lock (gate)
            {
                var profile = store.Open();
                var hero = profile.Characters.Single(entry => entry.Id == character);
                var preferred = hero.Loadouts.Find(entry => entry.Id == hero.ActiveLoadoutId);
                E1Role chosen = role ?? SavedRole(preferred);
                Guid? desired = loadoutId ?? (SavedRole(preferred) == chosen ? preferred?.Id : null);
                var saved = newLoadout ? null : hero.Loadouts.FirstOrDefault(entry => entry.RoleId == chosen.ToString() &&
                    (!desired.HasValue || entry.Id == desired.Value));
                if (loadoutId.HasValue && saved == null) throw new InvalidOperationException(nameof(loadoutId));
                draft = saved == null ? new SavedLoadout { Id = Guid.NewGuid(), RoleId = chosen.ToString(),
                    SpecializationId = PreparationCatalog.Specialization(chosen) ?? chosen.ToString() } : Copy(saved);
                confirmed = null;
                characterId = hero.Id;
                revision = profile.Revision;
            }
        }

        static E1Role SavedRole(SavedLoadout loadout) =>
            loadout?.RoleId == nameof(E1Role.Tank) ? E1Role.Tank : E1Role.Damage;

        public void Clear()
        {
            lock (gate)
            {
                confirmed = null;
                draft = null;
                characterId = Guid.Empty;
            }
        }

        public void Edit(Action<SavedLoadout> edit)
        {
            lock (gate)
            {
                confirmed = null;
                var changed = Copy(draft);
                edit(changed);
                draft = Copy(changed);
            }
        }

        public void Save()
        {
            lock (gate)
            {
                confirmed = null;
                revision = store.Update(revision, profile =>
                {
                    var hero = Character(profile);
                    var loadouts = hero.Loadouts;
                    int index = loadouts.FindIndex(entry => entry.Id == draft.Id);
                    if (index < 0) loadouts.Add(draft);
                    else loadouts[index] = draft;
                    hero.ActiveLoadoutId = draft.Id;
                    profile.ActiveCharacterId = hero.Id;
                }).Revision;
            }
        }

        public IReadOnlyList<(PreparationIssue Issue, string ContentId)> Issues()
        {
            lock (gate) return store.WithRevision(revision, profile => catalog.Validate(Character(profile), draft, out _));
        }

        public bool Confirm()
        {
            lock (gate)
            {
                confirmed = null;
                confirmed = store.WithRevision(revision, profile =>
                {
                    var character = Character(profile);
                    return catalog.Validate(character, draft, out var sheet).Count == 0 ?
                        new ConfirmedCharacter(profile, character, draft, sheet) : null;
                });
                return confirmed != null;
            }
        }

        public T Start<T>(Func<ConfirmedCharacter, T> begin)
        {
            lock (gate)
            {
                var prepared = confirmed ?? throw new InvalidOperationException("preparation.notReady");
                confirmed = null;
                return store.WithRevision(revision, _ => begin(prepared));
            }
        }

        CharacterProfile Character(PlayerProfile profile) => profile.Characters.Single(character => character.Id == characterId);

        static SavedLoadout Copy(SavedLoadout source)
        {
            if (source == null) throw new InvalidOperationException("preparation.noSelection");
            var copy = new SavedLoadout { Id = source.Id, RoleId = source.RoleId, SpecializationId = source.SpecializationId };
            copy.Equipment.AddRange(source.Equipment);
            copy.Abilities.AddRange(source.Abilities);
            copy.Talents.AddRange(source.Talents);
            copy.Bar.AddRange(source.Bar);
            return copy;
        }
    }
}
