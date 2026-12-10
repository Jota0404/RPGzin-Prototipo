namespace RPGzin.Core
{
    internal enum AdventureDirective { Advance, Start, Retreat, Recover }

    public sealed partial class DungeonGame
    {
        // The host admits player requests and supplies the boundary of its slice.
        // The director proposes commands and leaves each transition to the executor.
        internal DungeonCommand PlanAdventure(AdventureDirective directive, int? stopAfterEncounter = null)
        {
            lock (commandLock)
            {
                DungeonCommand command;
                switch (directive)
                {
                    case AdventureDirective.Start when phase == "preparação":
                        command = new DungeonCommand { action = "begin" };
                        break;
                    case AdventureDirective.Retreat when phase == "combate" && recoveryCheckpoint != null:
                        command = new DungeonCommand { action = "flee" };
                        break;
                    case AdventureDirective.Recover when phase == "derrota" && recoveryCheckpoint != null:
                        command = new DungeonCommand { action = "recover" };
                        break;
                    case AdventureDirective.Advance:
                        command = PlanAdventureAdvance(stopAfterEncounter);
                        break;
                    default:
                        return null;
                }

                if (command != null) command.revision = revision;
                return command;
            }
        }

        DungeonCommand PlanAdventureAdvance(int? stopAfterEncounter)
        {
            if (phase == "exploração")
            {
                if (stopAfterEncounter.HasValue && NextEncounterNumber() > stopAfterEncounter.Value) return null;
                return CanCompleteAdventure() ? new DungeonCommand { action = "complete" } : FindAutomaticDetection();
            }
            if (phase != "combate") return null;

            var active = Find(turnId);
            return active != null && active.monster && active.automatic && active.hp > 0
                ? new DungeonCommand { action = "runauto", actor = active.id }
                : null;
        }

        bool CanCompleteAdventure() => phase == "exploração" && NextEncounterNumber() > 3;
    }
}
