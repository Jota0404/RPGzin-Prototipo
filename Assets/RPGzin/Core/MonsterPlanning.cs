using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public sealed class TacticalUnit
    {
        public int id, x, y, hp;
        public bool monster, alive = true, reaction = true, active = true, targetable = true;
    }
    public sealed class MonsterPlan
    {
        public int targetId, opportunityRisk;
        public List<int> path = new List<int>(); // x + y * map width; excludes the starting cell.
    }
    public static class MonsterPlanning
    {
        internal const int MaxPathSteps = 128;
        static bool Adjacent(int x, int y, int xx, int yy) => Math.Max(Math.Abs(x-xx),Math.Abs(y-yy))==1;
        static bool Better(int risk, int steps, int oldRisk, int oldSteps) => risk<oldRisk || (risk==oldRisk && steps<oldSteps);
        public static MonsterPlan FindMeleePlan(DungeonMap map, IList<TacticalUnit> units, TacticalUnit actor, int movement) =>
            FindAttackPlan(map, units, actor, movement, 1);

        internal static MonsterPlan FindAttackPlan(DungeonMap map, IList<TacticalUnit> units, TacticalUnit actor,
            int movement, int range)
        {
            if (map==null || units==null || actor==null) throw new ArgumentNullException();
            if (!actor.alive || !actor.monster || movement<0 || !map.Inside(actor.x,actor.y)) return null;
            int size=map.Width*map.Height, start=actor.x+actor.y*map.Width;
            movement=Math.Min(movement, Math.Min(size, MaxPathSteps));
            var risk=new int[movement+1,size]; var previous=new int[movement+1,size];
            for(int k=0;k<=movement;k++) for(int i=0;i<size;i++) { risk[k,i]=int.MaxValue; previous[k,i]=-1; }
            risk[0,start]=0;
            var occupied = new HashSet<int>();
            var hostile = new HashSet<int>();
            foreach (var unit in units)
            {
                if (!unit.alive || unit == actor || !map.Inside(unit.x, unit.y)) continue;
                int cell = unit.x + unit.y * map.Width;
                occupied.Add(cell);
                if (unit.monster != actor.monster) hostile.Add(cell);
            }
            bool Traversable(int x, int y) => !Blocked(map, x, y) && !hostile.Contains(x + y * map.Width);
            var candidates = new List<(TacticalUnit Unit, int Allies)>();
            foreach (var unit in units)
            {
                if (!unit.alive || unit.monster || !unit.targetable) continue;
                int adjacentAllies = 0;
                foreach (var ally in units)
                    if (ally.alive && ally.active && ally.monster && ally != actor && Adjacent(ally.x, ally.y, unit.x, unit.y))
                        adjacentAllies++;
                candidates.Add((unit, adjacentAllies));
            }
            if (candidates.Count == 0) return null;

            TacticalUnit target = null;
            int end = -1, endStep = -1, allies = -1, bestRisk = int.MaxValue;
            for (int step = 0; step <= movement; step++)
            {
                foreach (var (candidate, adjacentAllies) in candidates)
                    for (int cell = 0; cell < size; cell++)
                    {
                        int cellRisk = risk[step, cell], x = cell % map.Width, y = cell / map.Width;
                        if (cellRisk == int.MaxValue || cellRisk > bestRisk || occupied.Contains(cell) ||
                            Math.Max(Math.Abs(x - candidate.x), Math.Abs(y - candidate.y)) > range ||
                            !map.HasLineOfSight(x, y, candidate.x, candidate.y))
                            continue;

                        bool better = target == null || Better(cellRisk, step, bestRisk, endStep);
                        if (!better && cellRisk == bestRisk && step == endStep)
                            better = candidate.hp < target.hp || (candidate.hp == target.hp &&
                                (adjacentAllies > allies || adjacentAllies == allies && candidate.id < target.id));
                        if (!better) continue;
                        (target, end, endStep, allies, bestRisk) = (candidate, cell, step, adjacentAllies, cellRisk);
                    }

                // All destinations at this distance have been compared. A longer
                // route cannot beat zero risk or tie this step count.
                if (bestRisk == 0 || step == movement) break;

                bool expanded = false;
                for (int current = 0; current < size; current++)
                {
                    if (risk[step, current] == int.MaxValue) continue;
                    int x = current % map.Width, y = current / map.Width;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx == 0 && dy == 0) continue;
                            int nx = x + dx, ny = y + dy;
                            if (!GridMovement.CanStep(x, y, nx, ny, Traversable)) continue;
                            int nextRisk = risk[step, current];
                            foreach (var enemy in units)
                                if (enemy.alive && !enemy.monster && enemy.reaction &&
                                    Adjacent(x, y, enemy.x, enemy.y) && !Adjacent(nx, ny, enemy.x, enemy.y))
                                    nextRisk++;
                            int next = nx + ny * map.Width;
                            if (nextRisk >= risk[step + 1, next]) continue;
                            risk[step + 1, next] = nextRisk;
                            previous[step + 1, next] = current;
                            expanded = true;
                        }
                }
                if (!expanded) break;
            }
            if(target==null) return null;
            var result=new MonsterPlan {targetId=target.id, opportunityRisk=risk[endStep,end]};
            for(int i=end,k=endStep;k>0;k--) { result.path.Add(i); i=previous[k,i]; }
            result.path.Reverse(); return result;
        }
        static bool Blocked(DungeonMap map,int x,int y)
        {
            if(!map.Inside(x,y)) return true;
            var t=map.Get(x,y); return t!=Terrain.Floor && t!=Terrain.OpenDoor;
        }
    }
}
