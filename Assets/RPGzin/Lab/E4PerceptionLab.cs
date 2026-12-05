using System;
using System.Collections.Generic;
using System.Linq;
using RPGzin.Core;

namespace RPGzin.Lab
{
    internal sealed class LabMeleePlan
    {
        internal int TargetId { get; }
        internal IReadOnlyList<(int X, int Y)> Path { get; }

        internal LabMeleePlan(MonsterPlan plan, int width)
        {
            TargetId = plan.targetId;
            Path = Array.AsReadOnly(plan.path.Select(cell => (cell % width, cell / width)).ToArray());
        }
    }

    internal static class E4PerceptionLab
    {
        internal static (int? AttackTarget, IReadOnlyList<(int X, int Y)> Path, (int Id, int X, int Y)? LastSeen)
            PlanAggro(ActorObservation observation, int? focusId, (int Id, int X, int Y)? lastSeen, int movement)
        {
            if (focusId.GetValueOrDefault() <= 0)
                return (null, Array.Empty<(int, int)>(), null);

            var origin = observation.Origin;
            var visible = observation.Actors.FirstOrDefault(actor => actor.Id == focusId && !actor.Ally);
            if (visible.Id == focusId)
            {
                var seen = (visible.Id, visible.X, visible.Y);
                int? attack = Distance(origin, (visible.X, visible.Y)) == 1 ? focusId : null;
                var plan = attack.HasValue ? null : PlanMelee(observation, movement, focusId);
                return (attack, plan?.Path ?? Array.Empty<(int, int)>(), seen);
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

        internal static LabMeleePlan PlanMelee(ActorObservation observation, int movement, int? focusId = null)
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
            var plan = MonsterPlanning.FindMeleePlan(map, visibleUnits, observer, movement);
            return plan == null ? null : new LabMeleePlan(plan, map.Width);
        }
    }
}
