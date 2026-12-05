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
}
