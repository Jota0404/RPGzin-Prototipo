using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public sealed class TurnTransition
    {
        public readonly long Activation;
        public readonly int Encounter, Round, Actor;
        public readonly string Kind, Reason;
        internal TurnTransition(long activation, int encounter, int round, int actor, string kind, string reason)
        {
            Activation = activation;
            Encounter = encounter;
            Round = round;
            Actor = actor;
            Kind = kind;
            Reason = reason;
        }
    }

    public sealed partial class DungeonGame
    {
        readonly List<TurnTransition> transitions = new List<TurnTransition>();
        readonly Dictionary<int, int> initiativeTieBreak = new Dictionary<int, int>();
        readonly List<DungeonActor> initiative = new List<DungeonActor>();
        readonly List<List<DungeonActor>> blocks = new List<List<DungeonActor>>();
        readonly HashSet<int> used = new HashSet<int>();
        const int ExceptionalMovementPoints = 6;
        int block, nominated;
        public IReadOnlyList<TurnTransition> TurnTransitions => transitions.AsReadOnly();
        public long Activation { get; private set; }
        public bool Exceptional { get; private set; }
        public bool BasicAvailable { get; private set; }

        int NextEncounterNumber()
        {
            int next = encounters + 1;
            while (next <= 3 && !actors.Exists(a => a.monster && a.hp > 0 && a.encounter == next)) next++;
            return next;
        }

        bool ValidDetection(DungeonActor detector, DungeonActor target) =>
            target != null && !target.monster && target.hp > 0 && CanSee(detector, target);

        internal DungeonCommand FindAutomaticDetection()
        {
            lock (commandLock)
            {
                if (phase != "exploração") return null;

                int encounter = NextEncounterNumber();
                var targets = actors.Where(actor => !actor.monster && actor.hp > 0).OrderBy(actor => actor.id);
                foreach (var detector in actors.Where(actor => actor.monster && actor.automatic &&
                    actor.hp > 0 && actor.encounter == encounter).OrderBy(actor => actor.id))
                {
                    var target = targets.FirstOrDefault(actor => ValidDetection(detector, actor));
                    if (target != null)
                        return new DungeonCommand { action = "detect", actor = detector.id, target = target.id };
                }

                return null;
            }
        }

        void BeginEncounter(DungeonActor opener = null)
        {
            int next = NextEncounterNumber();
            if (next > 3)
            {
                CompleteAdventure();
                return;
            }
            encounters = next;
            diagnostics?.StartEncounter();
            ResetMartial();
            round = 1;
            phase = "combate";
            initiative.Clear();
            initiativeTieBreak.Clear();
            if (actors.Exists(a => numericActors.ContainsKey(a.id)))
                combatNumericProfiles.Add(next, numericProfile);
            BuildRound();
            if (opener != null) OpenActivation(opener, true);
            else Advance();
        }

        void CompleteAdventure()
        {
            block = 0;
            phase = "concluída";
            Log("Aventura concluída.");
        }

        // Insert a newcomer at a uniformly drawn position among exact ties.
        // Existing participants retain their relative order, including across rounds.
        void InsertInitiative(DungeonActor unit)
        {
            bool useNumeric = numericActors.TryGetValue(unit.id, out var sheet);
            int tieBreak = useNumeric ? sheet.input.Agility : unit.dex;
            var roll = CombatMath.D20(dice, useNumeric ? sheet.stats.InitiativeBonus : unit.dex,
                !useNumeric && unit.surprised ? -1 : 0);
            initiativeTieBreak[unit.id] = tieBreak;
            unit.initiative = roll.total;
            LogVisible(unit.name + " iniciativa " + roll, unit);
            int first = initiative.FindIndex(other => other.initiative < unit.initiative ||
                (other.initiative == unit.initiative && initiativeTieBreak[other.id] <= tieBreak));
            if (first < 0) first = initiative.Count;
            int end = first;
            while (end < initiative.Count && initiative[end].initiative == unit.initiative && initiativeTieBreak[initiative[end].id] == tieBreak) end++;
            if (end > first)
            {
                var tie = CombatMath.Roll(dice, 1, end - first + 1);
                first += tie.total - 1;
                LogVisible(unit.name + " desempate " + tie, unit);
            }
            initiative.Insert(first, unit);
        }

        void BuildRound()
        {
            foreach (var unit in actors)
                if (unit.hp > 0 && (!unit.monster || unit.encounter == encounters) && !initiative.Contains(unit))
                    InsertInitiative(unit);
            used.Clear();
            blocks.Clear();
            foreach (var unit in initiative)
            {
                if (blocks.Count == 0 || blocks[blocks.Count - 1][0].monster != unit.monster)
                    blocks.Add(new List<DungeonActor>());
                blocks[blocks.Count - 1].Add(unit);
            }
            block = 0;
        }

        List<DungeonActor> Eligible() => block >= blocks.Count ? new List<DungeonActor>() :
            blocks[block].FindAll(a => a.hp > 0 && !used.Contains(a.id) && initiative.Contains(a));

        void Record(string kind, string reason) =>
            transitions.Add(new TurnTransition(Activation, encounters, round, turnId, kind, reason));

        void OpenActivation(DungeonActor actor, bool exceptional)
        {
            used.Add(actor.id);
            nominated = 0;
            turnId = actor.id;
            Activation++;
            Exceptional = exceptional;
            BasicAvailable = !exceptional;
            actor.movement = exceptional ? ExceptionalMovementPoints : numericProfile.MovementPoints;
            actor.attackCommitted = actor.shieldActive = actor.disengaged = false;
            actor.action = actor.bonus = actor.reaction = true;
            actor.attacks = BasicAvailable ? 1 : 0;
            Record("abertura", exceptional ? "habilidade" : "regular");
            LogVisible($"Rodada {round}: turno de {actor.name}.", actor);
            if (!exceptional) RegularEffects(actor);
            if (phase == "combate" && actor.hp > 0 && !IsPrevented(actor.id))
                SetDeadline(false, actor.monster && actor.automatic);
        }

        void CloseActivation(string reason)
        {
            if (turnId == 0) return;
            if (!Exceptional)
            {
                CloseDurations(turnId);
                CloseTaunt(turnId);
                RefreshEnemyFocus();
                if (revenge.TryGetValue(turnId, out long triggered) && triggered < Activation)
                    revenge.Remove(turnId);
            }
            var actor = Find(turnId);
            actor.movement = actor.attacks = 0;
            actor.action = actor.bonus = false;
            Record("encerramento", reason);
            turnId = 0;
            Exceptional = BasicAvailable = false;
            ClearDeadline();
        }

        void FinishEncounter(string result, string reason)
        {
            CloseActivation(reason);
            ClearDeadline(true);
            foreach (var actor in actors) ResolvePreparation(actor);
            ClearEncounterEffects();
            ResetMartial();
            enemyLastSeen.Clear();
            threat.Clear();
            taunts.Clear();
            initiative.Clear();
            blocks.Clear();
            block = 0;
            used.Clear();
            nominated = 0;
            phase = result;
            if (reason == "vitória") RewardAndSaveCheckpoint();
            Log(result == "derrota" ? "O grupo caiu." : "Combate terminou.");
        }

        bool EndIfFinished()
        {
            if (phase != "combate") return true;
            if (!actors.Exists(a => !a.monster && a.hp > 0)) FinishEncounter("derrota", "derrota");
            else if (!actors.Exists(a => a.monster && a.encounter == encounters && a.hp > 0))
                FinishEncounter(encounters == 3 ? "concluída" : "exploração", "vitória");
            return phase != "combate";
        }

        void ReconcileCombat()
        {
            if (EndIfFinished()) return;
            initiative.RemoveAll(a => a.hp <= 0);
            if (turnId != 0)
            {
                var actor = Find(turnId);
                if (actor.hp <= 0 || IsPrevented(turnId)) NextTurn(actor.hp <= 0 ? "morte" : "controle");
            }
            else
            {
                var eligible = Eligible();
                if (!eligible.Exists(a => a.id == nominated)) nominated = 0;
                if (eligible.Count <= 1 || eligible.All(a => a.monster && a.automatic)) Advance();
            }
        }

        void NextTurn(string reason)
        {
            if (EndIfFinished()) return;
            CloseActivation(reason);
            Advance();
        }

        void Advance()
        {
            while (!EndIfFinished())
            {
                initiative.RemoveAll(a => a.hp <= 0);
                var eligible = Eligible();
                if (eligible.Count == 0)
                {
                    if (++block >= blocks.Count) { round++; BuildRound(); }
                    continue;
                }
                if (eligible.Count > 1 && !eligible.All(a => a.monster && a.automatic))
                {
                    SetDeadline(true);
                    return;
                }
                var next = eligible.Count > 1 ? NextAutomaticEnemy(eligible) : eligible[0];
                OpenActivation(next, false);
                if (phase != "combate" || (next.hp > 0 && !IsPrevented(turnId))) return;
                CloseActivation(next.hp <= 0 ? "morte" : "controle");
            }
        }

        bool ChooseActor(ulong sender, bool master, string command, DungeonActor actor)
        {
            if (phase != "combate" || turnId != 0 || actor == null || !Eligible().Contains(actor)) return false;
            if (command == "nominate")
            {
                if (actor.monster || !actors.Exists(a => !a.monster && a.hp > 0 && a.owner == sender)) return false;
                nominated = actor.id;
                return true;
            }
            if (actor.monster ? command != "choose" || !master :
                command != "accept" || nominated != actor.id || sender != actor.owner) return false;
            OpenActivation(actor, false);
            return true;
        }

        void ExpirePhase()
        {
            diagnostics?.Add("Info", "deadline.expired", turnId);
            if (turnId != 0) NextTurn("prazo");
            else
            {
                var eligible = Eligible();
                if (eligible.Count > 0) OpenActivation(eligible[0], false);
                ReconcileCombat();
            }
        }
    }
}
