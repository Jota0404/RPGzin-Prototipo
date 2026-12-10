using System.Collections.Generic;
using RPGzin.Core;

namespace RPGzin.Lab
{
    internal static class E4PerceptionLab
    {
        internal static (int? AttackTarget, IReadOnlyList<(int X, int Y)> Path, (int Id, int X, int Y)? LastSeen)
            PlanAggro(ActorObservation observation, int? focusId, (int Id, int X, int Y)? lastSeen, int movement) =>
            ObservedEnemyPolicy.PlanAggro(observation, focusId, lastSeen, movement);

        internal static ObservedAttackPlan PlanMelee(ActorObservation observation, int movement, int? focusId = null) =>
            ObservedEnemyPolicy.PlanMelee(observation, movement, focusId);
    }
}
