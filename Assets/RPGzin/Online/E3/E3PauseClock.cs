using System;
using System.Collections.Generic;

namespace RPGzin.Online
{
    internal sealed class E3PauseClock
    {
        internal const long PlayerPauseMilliseconds = 60000;
        readonly Func<long> now;
        readonly HashSet<ulong> absent = new HashSet<ulong>();
        readonly Dictionary<ulong, long> balance = new Dictionary<ulong, long>();
        long last, logical;
        bool combat;

        internal E3PauseClock(Func<long> now)
        {
            this.now = now;
            last = now();
        }

        internal bool MasterMissing { get; private set; }
        internal bool PlayerPause
        {
            get
            {
                if (!combat || MasterMissing) return false;
                foreach (ulong player in absent)
                    if (Remaining(player) > 0) return true;
                return false;
            }
        }

        internal long Advance()
        {
            long current = now();
            long elapsed = Math.Max(0, current - last);
            last = current;
            if (MasterMissing) return logical;

            long paused = 0;
            if (combat)
                foreach (ulong player in absent)
                {
                    long remaining = Remaining(player);
                    long used = Math.Min(remaining, elapsed);
                    balance[player] = remaining - used;
                    paused = Math.Max(paused, used);
                }

            logical += elapsed - paused;
            return logical;
        }

        internal void SetMasterMissing(bool value)
        {
            Advance();
            MasterMissing = value;
        }

        internal void SetPlayerMissing(ulong player, bool value)
        {
            Advance();
            if (value) absent.Add(player);
            else absent.Remove(player);
        }

        internal void SetCombat(bool value)
        {
            Advance();
            if (combat != value) balance.Clear();
            combat = value;
        }

        internal long Remaining(ulong player) => balance.TryGetValue(player, out long remaining)
            ? remaining : PlayerPauseMilliseconds;
    }
}
