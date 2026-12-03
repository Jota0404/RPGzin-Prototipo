using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public sealed partial class DungeonGame
    {
        sealed class RecoveryCheckpoint
        {
            public readonly int Encounter;
            public readonly Terrain[,] Terrain;
            public readonly Dictionary<int, (int x, int y, int hp, int encounter)> Actors;
            public readonly Dictionary<int, E1Absorption[]> Absorptions;

            public RecoveryCheckpoint(DungeonGame game)
            {
                Encounter = game.encounters;
                Actors = game.actors.ToDictionary(a => a.id, a => (a.x, a.y, a.hp, a.encounter));
                Absorptions = game.absorptions.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
                Terrain = new Terrain[game.map.Width, game.map.Height];
                for (int y = 0; y < game.map.Height; y++)
                    for (int x = 0; x < game.map.Width; x++)
                        Terrain[x, y] = game.map.Get(x, y);
            }
        }

        bool experimentalRecovery;
        RecoveryCheckpoint recoveryCheckpoint;
        readonly List<int> rewardedEncounters = new List<int>();
        public IReadOnlyList<int> RewardedEncounters
        {
            get { lock (commandLock) return rewardedEncounters.ToArray(); }
        }

        public void ConfigureExperimentalRecovery()
        {
            if (!ApplyRuleInput(game => game.EnableExperimentalRecovery()))
                throw new InvalidOperationException("Configure a retomada durante a preparação.");
        }

        bool EnableExperimentalRecovery()
        {
            if (phase != "preparação") return false;
            experimentalRecovery = true;
            return true;
        }

        void SaveRecoveryCheckpoint()
        {
            if (experimentalRecovery) recoveryCheckpoint = new RecoveryCheckpoint(this);
        }

        void RewardAndSaveCheckpoint()
        {
            if (!experimentalRecovery) return;
            if (!rewardedEncounters.Contains(encounters)) rewardedEncounters.Add(encounters);
            SaveRecoveryCheckpoint();
        }

        bool RecoverFromWipe()
        {
            if (phase != "derrota" || recoveryCheckpoint == null) return false;

            encounters = recoveryCheckpoint.Encounter;
            round = 0;
            foreach (int abandoned in combatNumericProfiles.Keys.Where(id => id > encounters).ToArray())
                combatNumericProfiles.Remove(abandoned);
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    map.Set(x, y, recoveryCheckpoint.Terrain[x, y]);
            foreach (var actor in actors)
            {
                var saved = recoveryCheckpoint.Actors[actor.id];
                actor.x = saved.x;
                actor.y = saved.y;
                actor.encounter = saved.encounter;
                actor.hp = actor.monster ? saved.hp : actor.maxHp;
                actor.initiative = actor.movement = actor.attacks = actor.markTarget = 0;
                actor.action = actor.bonus = actor.shieldReady = actor.shieldActive = actor.disengaged = false;
                actor.prone = actor.attackCommitted = false;
                actor.reaction = true;
                if (loadouts.TryGetValue(actor.id, out var loadout))
                {
                    var resource = loadout.Resource;
                    loadout.Resource = new CombatResource(resource.Kind, resource.Kind == ResourceKind.Mana ? resource.Maximum : 0,
                        resource.Maximum);
                }
            }

            absorptions.Clear();
            foreach (var saved in recoveryCheckpoint.Absorptions)
                absorptions[saved.Key] = saved.Value.ToList();
            cooldowns.Clear();
            damageEvents.Clear();
            animationViewers.Clear();
            effect = "";
            animation++;
            phase = "exploração";
            LogVisible("Grupo retornou ao último checkpoint.");
            return true;
        }
    }
}
