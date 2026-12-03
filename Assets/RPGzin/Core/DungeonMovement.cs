using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    internal static class GridMovement
    {
        internal static bool CanStep(int x, int y, int nx, int ny, Func<int, int, bool> traversable)
        {
            if (!traversable(nx, ny)) return false;
            int dx = Math.Abs(nx - x), dy = Math.Abs(ny - y);
            if (Math.Max(dx, dy) != 1) return false;
            return dx == 0 || dy == 0 || traversable(nx, y) && traversable(x, ny);
        }
    }

    public sealed partial class DungeonGame
    {
        bool Rooted(int actor) => controls.Exists(control => control.Target == actor && control.Definition.Roots);

        int MovementCost(DungeonActor actor)
        {
            int cost = !HasNumericSheet(actor) && actor.prone ? 2 : 1;
            foreach (var control in controls)
                if (control.Target == actor.id) cost = Math.Max(cost, control.Definition.MovementCost);
            return cost;
        }

        bool Traversable(DungeonActor actor, int x, int y) =>
            Open(x, y) && !actors.Exists(other => other.hp > 0 && other.monster != actor.monster &&
                other.x == x && other.y == y);

        bool FreeDestination(DungeonActor actor, int x, int y) =>
            !actors.Exists(other => other != actor && other.hp > 0 && other.x == x && other.y == y);

        bool ReadRoute(DungeonCommand command, out List<(int x, int y)> route)
        {
            route = new List<(int x, int y)>();
            if (command.action == "move")
            {
                route.Add((command.x, command.y));
                return true;
            }

            if (string.IsNullOrEmpty(command.choice) || command.choice.Length > map.Width * map.Height * 6)
                return false;
            foreach (string part in command.choice.Split(';'))
            {
                var coordinates = part.Split(',');
                if (coordinates.Length != 2 || !int.TryParse(coordinates[0], out int x) ||
                    !int.TryParse(coordinates[1], out int y)) return false;
                route.Add((x, y));
            }
            return route[route.Count - 1] == (command.x, command.y);
        }

        bool Walk(DungeonActor actor, List<(int x, int y)> route, bool combat, ulong sender = 0, bool master = true)
        {
            int cost = MovementCost(actor);
            if (route.Count == 0 || Rooted(actor.id) || (combat && route.Count > actor.movement / cost)) return false;
            var destination = route[route.Count - 1];
            if (!FreeDestination(actor, destination.x, destination.y)) return false;

            if (!master) UpdateVision();
            var known = master ? null : map.ViewFor(sender, false);
            bool Passable(int x, int y) => Traversable(actor, x, y) &&
                (known == null || known.cells.Exists(cell => cell.x == x && cell.y == y));

            int x = actor.x, y = actor.y;
            foreach (var step in route)
            {
                if (!GridMovement.CanStep(x, y, step.x, step.y, Passable)) return false;
                (x, y) = step;
            }

            // The board keeps the last free position while the moving token is
            // traversing an ally. Reactions still use the edge actually crossed.
            (x, y) = (actor.x, actor.y);
            foreach (var step in route)
            {
                if (combat)
                {
                    actor.movement -= cost;
                    RecordActorEffect(actor.id, "movimento", $"{x},{y} → {step.x},{step.y} ({cost})");
                    Opportunity(actor, x, y, step.x, step.y);
                    if (actor.hp <= 0 || Rooted(actor.id) || IsPrevented(actor.id)) break;
                }
                (x, y) = step;
                if (FreeDestination(actor, x, y)) MoveActor(actor, x, y);
                else ResolvePreparation(actor);
            }
            Log(actor.name + " moveu.");
            return true;
        }

        void WalkMachine(DungeonActor actor, List<int> path)
        {
            if (Rooted(actor.id)) return;
            int count = Math.Min(path.Count, actor.movement / MovementCost(actor));
            while (count > 0 && !FreeDestination(actor, path[count - 1] % map.Width, path[count - 1] / map.Width))
                count--;
            if (count == 0) return;
            var route = new List<(int x, int y)>(count);
            for (int i = 0; i < count; i++) route.Add((path[i] % map.Width, path[i] / map.Width));
            Walk(actor, route, combat: true);
        }
    }
}
