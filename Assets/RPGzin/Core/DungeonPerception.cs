using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    internal sealed class ActorObservation
    {
        internal int ObserverId { get; }
        internal int Revision { get; }
        internal (int X, int Y) Origin { get; }
        internal IReadOnlyList<(int X, int Y, Terrain Terrain)> Cells { get; }
        internal IReadOnlyList<(int Id, int X, int Y, bool Ally, long Threat, bool Forced)> Actors { get; }

        internal ActorObservation(int observerId, int revision, (int X, int Y) origin,
            (int X, int Y, Terrain Terrain)[] cells,
            (int Id, int X, int Y, bool Ally, long Threat, bool Forced)[] actors)
        {
            ObserverId = observerId;
            Revision = revision;
            Origin = origin;
            Cells = Array.AsReadOnly(cells);
            Actors = Array.AsReadOnly(actors);
        }
    }

    public sealed partial class DungeonGame
    {
        // The scheduler supplies the eligible automatic enemies in initiative order.
        // Opening effects and the executor still decide whether the selected actor can act.
        DungeonActor NextAutomaticEnemy(List<DungeonActor> eligible)
        {
            foreach (var enemy in eligible)
            {
                if (IsPrevented(enemy.id) || automaticAbilities.ContainsKey(enemy.id) || BasicRange(enemy) == 0)
                    continue;

                var focus = ThreatFocus(enemy);
                if (focus != null ? CanReachBasicTarget(enemy, focus) :
                    actors.Any(target => CanReachBasicTarget(enemy, target)))
                    return enemy;
            }

            return eligible[0];
        }

        void RunEnemyTurn(ulong sender, DungeonActor actor, DungeonCommand command)
        {
            if (automaticAbilities.TryGetValue(actor.id, out var selected))
            {
                var ability = command.Snapshot();
                ability.action = "ability";
                ability.choice = selected.ability;
                ability.target = selected.target;
                if (!StartAbility(sender, true, actor, ability, out _))
                    Record("alternativa", "ação recusada");
            }
            else
            {
                while (phase == "combate" && turnId == actor.id && actor.hp > 0 && !IsPrevented(actor.id))
                {
                    RefreshEnemyFocus();
                    var observation = ObserveMonster(actor.id);
                    var focus = ThreatFocus(actor);
                    (int Id, int X, int Y)? seen = enemyLastSeen.TryGetValue(actor.id, out var lastSeen) ? lastSeen : null;
                    int movement = Rooted(actor.id) ? 0 : actor.movement / MovementCost(actor);
                    var decision = ObservedEnemyPolicy.Decide(observation, focus?.id, seen, movement, BasicRange(actor));
                    if (decision.AttackTarget.HasValue)
                    {
                        if (!TryAttack(sender, true, actor, Find(decision.AttackTarget.Value)))
                            Record("alternativa", "ação recusada");
                        break;
                    }

                    // Cross an ally only as part of a route to the next free cell.
                    // Each successful route consumes movement. A rejection ends the decision.
                    if (decision.Path.Count == 0) break;
                    var route = new List<(int X, int Y)>();
                    foreach (var step in decision.Path)
                    {
                        route.Add(step);
                        if (!observation.Actors.Any(unit => (unit.X, unit.Y) == step)) break;
                    }
                    if (!Walk(actor, route, combat: true))
                    {
                        Record("alternativa", "movimento recusado");
                        break;
                    }
                }
            }

            if (phase == "combate" && turnId == actor.id)
                NextTurn(actor.hp <= 0 ? "morte" : IsPrevented(actor.id) ? "controle" : "máquina");
        }

        internal ActorObservation ObserveMonster(int actorId)
        {
            lock (commandLock)
            {
                var observer = Find(actorId);
                if (observer == null || !observer.monster || observer.hp <= 0 || !map.Inside(observer.x, observer.y))
                    return null;

                var cells = new List<(int X, int Y, Terrain Terrain)>();
                for (int y = 0; y < map.Height; y++)
                    for (int x = 0; x < map.Width; x++)
                        if (CanSeeCell(observer, x, y))
                            cells.Add((x, y, map.Get(x, y)));

                var visibleActors = actors.Where(actor => actor != observer && actor.hp > 0 && CanSee(observer, actor))
                    .OrderBy(actor => actor.id)
                    .Select(actor =>
                    {
                        var (score, forced) = actor.monster ? (0L, false) : ThreatFor(observer.id, actor.id);
                        return (actor.id, actor.x, actor.y, actor.monster, score, forced);
                    }).ToArray();
                return new ActorObservation(observer.id, revision, (observer.x, observer.y), cells.ToArray(), visibleActors);
            }
        }
    }

    internal sealed class ObservedAttackPlan
    {
        internal int TargetId { get; }
        internal IReadOnlyList<(int X, int Y)> Path { get; }

        internal ObservedAttackPlan(MonsterPlan plan, int width)
        {
            TargetId = plan.targetId;
            Path = Array.AsReadOnly(plan.path.Select(cell => (cell % width, cell / width)).ToArray());
        }
    }

    internal static class ObservedEnemyPolicy
    {
        internal static (int? AttackTarget, IReadOnlyList<(int X, int Y)> Path) Decide(
            ActorObservation observation, int? focusId, (int Id, int X, int Y)? lastSeen, int movement, int range)
        {
            if (focusId.HasValue)
            {
                var aggro = PlanAggro(observation, focusId, lastSeen, movement, range);
                return (aggro.AttackTarget, aggro.Path);
            }

            if (!observation.Actors.Any(unit => !unit.Ally))
                return (null, Array.Empty<(int, int)>());

            var plan = PlanMelee(observation, movement, range: range);
            if (plan != null && plan.Path.Count == 0) return (plan.TargetId, plan.Path);
            if (movement == 0) return (null, Array.Empty<(int, int)>());

            // Use the existing search bound when a visible opponent is beyond this turn's movement.
            plan ??= PlanMelee(observation, MonsterPlanning.MaxPathSteps, range: range);
            if (plan == null) return (null, Array.Empty<(int, int)>());
            int length = Math.Min(plan.Path.Count, movement);
            while (length > 0 && observation.Actors.Any(unit => (unit.X, unit.Y) == plan.Path[length - 1]))
                length--;
            return (null, plan.Path.Take(length).ToArray());
        }

        internal static (int? AttackTarget, IReadOnlyList<(int X, int Y)> Path, (int Id, int X, int Y)? LastSeen)
            PlanAggro(ActorObservation observation, int? focusId, (int Id, int X, int Y)? lastSeen, int movement, int range = 1)
        {
            if (focusId.GetValueOrDefault() <= 0)
                return (null, Array.Empty<(int, int)>(), null);

            var origin = observation.Origin;
            var visible = observation.Actors.FirstOrDefault(actor => actor.Id == focusId && !actor.Ally);
            if (visible.Id == focusId)
            {
                var seen = (visible.Id, visible.X, visible.Y);
                int? attack = Distance(origin, (visible.X, visible.Y)) <= range ? focusId : null;
                if (attack.HasValue) return (attack, Array.Empty<(int, int)>(), seen);

                var plan = PlanMelee(observation, movement, focusId, range);
                return (null, plan?.Path ?? ApproachLastSeen(observation, (visible.X, visible.Y), movement), seen);
            }

            if (!lastSeen.HasValue || lastSeen.Value.Id != focusId)
                return (null, Array.Empty<(int, int)>(), null);

            var destination = (lastSeen.Value.X, lastSeen.Value.Y);
            if (origin == destination)
                return (null, Array.Empty<(int, int)>(), lastSeen);

            return (null, ApproachLastSeen(observation, destination, movement), lastSeen);
        }

        static IReadOnlyList<(int X, int Y)> ApproachLastSeen(ActorObservation observation,
            (int X, int Y) destination, int movement)
        {
            var origin = observation.Origin;
            var actor = new DungeonActor { id = observation.ObserverId, x = origin.X, y = origin.Y, monster = true };
            var state = new DungeonState
            {
                width = observation.Cells.Max(cell => cell.X) + 1,
                height = observation.Cells.Max(cell => cell.Y) + 1,
                tiles = observation.Cells.Select(cell => new DungeonTile
                    { x = cell.X, y = cell.Y, kind = cell.Terrain.ToString() }).ToList(),
                actors = observation.Actors.Select(unit => new DungeonActor
                    { id = unit.Id, x = unit.X, y = unit.Y, monster = unit.Ally, hp = 1 }).ToList()
            };

            var reachable = PathPreview.Reachable(state, actor, movement);
            if (reachable.Count == 0) return Array.Empty<(int, int)>();

            // The first legal step around a corner can leave the distance unchanged.
            var route = PathPreview.Path(state, actor, state.tiles.Count, destination.X, destination.Y);
            if (route != null)
            {
                int length = Math.Min(route.Count, movement);
                while (length > 0 && !reachable.ContainsKey(route[length - 1])) length--;
                return route.Take(length).Select(cell => (cell % state.width, cell / state.width)).ToArray();
            }

            var nearer = reachable.Keys
                .Select(cell => (X: cell % state.width, Y: cell / state.width))
                .Where(cell => Distance(cell, destination) < Distance(origin, destination))
                .OrderBy(cell => Distance(cell, destination)).ThenBy(cell => cell.Y).ThenBy(cell => cell.X)
                .ToArray();
            if (nearer.Length == 0) return Array.Empty<(int, int)>();

            var next = nearer[0];
            var path = PathPreview.Path(state, actor, movement, next.X, next.Y);
            return path == null ? Array.Empty<(int, int)>()
                : path.Select(cell => (cell % state.width, cell / state.width)).ToArray();
        }

        static int Distance((int X, int Y) from, (int X, int Y) to) =>
            Math.Max(Math.Abs(from.X - to.X), Math.Abs(from.Y - to.Y));

        internal static ObservedAttackPlan PlanMelee(ActorObservation observation, int movement, int? focusId = null, int range = 1)
        {
            var origin = observation.Origin;
            var map = new DungeonMap(observation.Cells.Max(cell => cell.X) + 1,
                observation.Cells.Max(cell => cell.Y) + 1);

            // Each decision starts from this observation alone. Unknown cells are opaque and impassable.
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    map.Set(x, y, Terrain.Empty);
            foreach (var (x, y, terrain) in observation.Cells)
                map.Set(x, y, terrain);

            var observer = new TacticalUnit { id = observation.ObserverId, x = origin.X, y = origin.Y, monster = true };
            // The geometry probe keeps private combat fields neutral. Threat is tested at the observation boundary.
            var visibleUnits = observation.Actors.Select(actor => new TacticalUnit
            {
                id = actor.Id, x = actor.X, y = actor.Y, monster = actor.Ally, reaction = false,
                targetable = !focusId.HasValue || actor.Id == focusId.Value
            }).ToList();
            var plan = MonsterPlanning.FindAttackPlan(map, visibleUnits, observer, movement, range);
            return plan == null ? null : new ObservedAttackPlan(plan, map.Width);
        }
    }
}
