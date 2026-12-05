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
        internal static LabMeleePlan PlanMelee(ActorObservation observation, int movement)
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
                id = actor.Id, x = actor.X, y = actor.Y, monster = actor.Ally, reaction = false
            }).ToList();
            var plan = MonsterPlanning.FindMeleePlan(map, visibleUnits, observer, movement);
            return plan == null ? null : new LabMeleePlan(plan, map.Width);
        }
    }
}
