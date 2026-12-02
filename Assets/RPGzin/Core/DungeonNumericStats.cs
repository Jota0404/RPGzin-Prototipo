using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public sealed partial class DungeonGame
    {
        readonly E1NumericProfile numericProfile;
        readonly Dictionary<int, E1NumericProfile> combatNumericProfiles = new Dictionary<int, E1NumericProfile>();
        readonly Dictionary<int, (E1Class actorClass, E1AttributeInput input, E1DerivedStats stats)> numericActors =
            new Dictionary<int, (E1Class, E1AttributeInput, E1DerivedStats)>();

        public bool TryGetCombatNumericProfile(int encounter, out E1NumericProfile profile)
        {
            lock (commandLock) return combatNumericProfiles.TryGetValue(encounter, out profile);
        }

        public bool TryGetE1Attributes(int actor, out E1AttributeInput input, out E1DerivedStats stats)
        {
            lock (commandLock)
            {
                if (Find(actor) == null || !numericActors.TryGetValue(actor, out var sheet))
                {
                    input = default;
                    stats = default;
                    return false;
                }
                input = sheet.input;
                stats = sheet.stats;
                return true;
            }
        }

        // Authority only. The first assignment is explicit and precedes the adventure.
        public void SetE1Attributes(int actor, E1Class actorClass, E1AttributeInput input, bool npcUsesMana = false)
        {
            if (!ApplyRuleInput(game => game.ApplyE1Attributes(actor, actorClass, input, npcUsesMana)))
                throw new InvalidOperationException("Alteração de atributos indisponível.");
        }

        bool ApplyE1Attributes(int id, E1Class actorClass, E1AttributeInput input, bool npcUsesMana)
        {
            var actor = Find(id);
            if (actor == null) throw new ArgumentException("Participante inexistente.", nameof(id));
            if (actor.monster != (actorClass == E1Class.Npc) ||
                (actor.kind == "guerreiro" && actorClass != E1Class.Warrior))
                throw new ArgumentException("Classe numérica incompatível com o participante.", nameof(actorClass));
            bool configured = numericActors.TryGetValue(id, out var previous);
            if (!configured && phase != "preparação")
                throw new InvalidOperationException("Configure a ficha antes de iniciar a aventura.");

            var stats = numericProfile.Derive(actorClass, input, npcUsesMana);
            if (configured && (actorClass != previous.actorClass || stats.UsesMana != previous.stats.UsesMana))
                throw new InvalidOperationException("A classe e o tipo de recurso da ficha são fixos.");

            loadouts.TryGetValue(id, out var loadout);
            CombatResource mana = default;
            if (loadout != null && stats.UsesMana != (loadout.Resource.Kind == ResourceKind.Mana))
                throw new ArgumentException("Recurso incompatível com a ficha numérica.", nameof(actorClass));
            if (stats.UsesMana)
            {
                int current = loadout == null ? 0 : Math.Min(loadout.Resource.Current, stats.MaxMana);
                mana = new CombatResource(ResourceKind.Mana, current, stats.MaxMana);
                if (loadout == null)
                    loadout = new AbilityLoadout { Abilities = new Dictionary<string, AbilityDefinition>(StringComparer.Ordinal) };
            }

            if (phase != "preparação")
            {
                int previousHealth = actor.hp;
                numericActors[id] = (actorClass, input, stats);
                actor.hp = Math.Min(actor.hp, stats.MaxHealth);
                try { ValidateNumericEncounter(); }
                finally
                {
                    actor.hp = previousHealth;
                    numericActors[id] = previous;
                }
            }

            numericActors[id] = (actorClass, input, stats);
            actor.maxHp = stats.MaxHealth;
            actor.hp = Math.Min(actor.hp, stats.MaxHealth);
            foreach (var edit in edits)
            {
                // Map undo restores map data without reverting the authority's numeric assignment.
                var saved = edit.monsters.Find(monster => monster.id == id);
                if (saved == null) continue;
                saved.maxHp = actor.maxHp;
                saved.hp = actor.hp;
            }
            if (stats.UsesMana)
            {
                loadout.Resource = mana;
                loadouts[id] = loadout;
            }
            revision++;
            return true;
        }

        (int vigor, int regen) TurnStats(int id)
        {
            if (numericActors.TryGetValue(id, out var sheet))
                return (sheet.stats.PreparationBonus, sheet.stats.ManaRegen);
            clockStats.TryGetValue(id, out var stats);
            return stats;
        }
    }
}
