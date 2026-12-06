using System;
using RPGzin.Core;

namespace RPGzin.Legacy
{
    public interface IEncounterDemoSession
    {
        EncounterState State { get; }
        bool ControlsHero { get; }
        bool Master { get; }
        bool BlocksBoard { get; }
        float LayoutScale { get; }

        event Action<EncounterState> Changed;
        void Send(string action, int x = 0, int y = 0, int index = 0, int delta = 0);
    }
}
