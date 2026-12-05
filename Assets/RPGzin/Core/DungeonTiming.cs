using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace RPGzin.Core
{
    // All times are authority-local monotonic milliseconds. Machine watchdogs are content parameters.
    public sealed class SchedulerTiming
    {
        internal readonly Func<long> Now;
        internal readonly long Choice, Decision, Disconnect;
        internal readonly long? Machine;
        internal readonly bool RecordReplay;

        public SchedulerTiming(Func<long> nowMilliseconds = null, long choiceMilliseconds = 10000,
            long decisionMilliseconds = 60000, long? machineMilliseconds = null,
            long disconnectMilliseconds = 60000, bool recordReplay = false)
        {
            if (choiceMilliseconds <= 0 || decisionMilliseconds <= 0 || machineMilliseconds <= 0 || disconnectMilliseconds < 0)
                throw new ArgumentOutOfRangeException(nameof(choiceMilliseconds));
            var stopwatch = Stopwatch.StartNew();
            Now = nowMilliseconds ?? (() => stopwatch.ElapsedMilliseconds);
            Choice = choiceMilliseconds;
            Decision = decisionMilliseconds;
            Machine = machineMilliseconds;
            Disconnect = disconnectMilliseconds;
            RecordReplay = recordReplay;
        }
    }

    public sealed partial class DungeonGame
    {
        enum InputKind { Command, Poll, Disconnect, Resume, PauseResolution, ResumeResolution, Rule }

        sealed class Input
        {
            public InputKind Kind;
            public DungeonCommand Command;
            public ulong Sender;
            public bool Master;
            public long Token;
            public Func<DungeonGame, bool> Rule;
        }

        sealed class AuthorityDice : IDice
        {
            readonly DungeonGame game;
            readonly IDice source;
            public AuthorityDice(DungeonGame game, IDice source) { this.game = game; this.source = source; }

            public int Roll(int sides)
            {
                int value = source.Roll(sides);
                game.randomDraws = checked(game.randomDraws + 1);
                return value;
            }
        }

        long randomDraws;
        public long RandomDraws { get { lock (commandLock) return randomDraws; } }

        sealed class JournalDice : IDice
        {
            readonly IDice source;
            readonly List<(int sides, int value)> tape;
            public JournalDice(IDice source, List<(int, int)> tape) { this.source = source; this.tape = tape; }
            public int Roll(int sides)
            {
                int value = source.Roll(sides);
                tape.Add((sides, value));
                return value;
            }
        }

        sealed class ReplayDice : IDice
        {
            readonly List<(int sides, int value)> tape;
            public int Position { get; private set; }
            public ReplayDice(List<(int, int)> tape) { this.tape = tape; }
            public int Roll(int sides)
            {
                if (Position == tape.Count || tape[Position].sides != sides)
                    throw new InvalidOperationException("Rolagem divergente no replay.");
                return tape[Position++].value;
            }
        }

        readonly SchedulerTiming timing;
        readonly object inbox = new object();
        long issued, serving, phaseStart;
        bool openingDeadline;
        long token;
        long? due;
        long? pendingBudget;
        ulong? disconnected;
        long disconnectedAt;
        bool choosing;
        long? resolutionPausedAt;
        readonly Dictionary<ulong, long> tolerance = new Dictionary<ulong, long>();
        readonly List<(int sides, int value)> rolls = new List<(int, int)>();
        readonly List<(Input input, long at, long start, long end, bool accepted, int revision, int rolls, int impacts)> journal =
            new List<(Input, long, long, long, bool, int, int, int)>();

        public long DeadlineToken { get { lock (commandLock) return token; } }
        public long RemainingDecisionMilliseconds
        {
            get { lock (commandLock) return due.HasValue ? Math.Max(0, due.Value - timing.Now()) : 0; }
        }

        void SetDeadline(bool choice, bool machine = false)
        {
            token++;
            due = null;
            choosing = choice;
            resolutionPausedAt = null;
            openingDeadline = true;
            pendingBudget = machine ? timing.Machine : choice ? timing.Choice : timing.Decision;
        }

        void ClearDeadline(bool encounterEnded = false)
        {
            token++;
            due = pendingBudget = null;
            openingDeadline = false;
            if (encounterEnded) tolerance.Clear();
            disconnected = null;
            resolutionPausedAt = null;
        }

        void ChangeDecisionController(bool machine, long at)
        {
            token++;
            long? budget = machine ? timing.Machine : timing.Decision;
            due = phaseStart + budget;
            if (due.HasValue && at >= due.Value) ExpirePhase();
        }

        void SuspendFor(long elapsed)
        {
            due += elapsed;
            phaseStart += elapsed;
        }

        public bool PollDeadline(long expectedToken) =>
            Receive(new Input { Kind = InputKind.Poll, Token = expectedToken }, out _);

        // Trusted host notifications. Network identity verification and overlapping pauses belong to E3.
        public bool SetDisconnected(ulong owner, bool offline) =>
            Receive(new Input { Kind = offline ? InputKind.Disconnect : InputKind.Resume, Sender = owner }, out _);

        public bool SetResolutionPaused(long expectedToken, bool paused) =>
            Receive(new Input { Kind = paused ? InputKind.PauseResolution : InputKind.ResumeResolution, Token = expectedToken }, out _);

        internal bool ApplyRuleInput(Func<DungeonGame, bool> rule) =>
            Receive(new Input { Kind = InputKind.Rule, Rule = rule }, out _);

        bool Receive(Input input, out string error)
        {
            long ticket, at;
            lock (inbox)
            {
                at = timing.Now();
                ticket = issued++;
            }
            lock (commandLock)
            {
                while (ticket != serving) Monitor.Wait(commandLock);
                try
                {
                    long start = timing.Now();
                    int before = revision;
                    bool accepted = Dispatch(input, at, out error);
                    long end = timing.Now();
                    FinishTiming(input, accepted, start, end);
                    RecordResolvedState(end);
                    if (input.Kind == InputKind.Command)
                        diagnostics?.Add(accepted ? "Info" : "Warning", accepted ? "command.accepted" : "command.rejected",
                            Find(input.Command?.actor ?? 0)?.id ?? 0);
                    if (timing.RecordReplay && (input.Kind != InputKind.Poll || revision != before))
                        journal.Add((input, at, start, end, accepted, revision, rolls.Count, numericResults.Count));
                    return accepted;
                }
                finally
                {
                    serving++;
                    Monitor.PulseAll(commandLock);
                }
            }
        }

        void FinishTiming(Input input, bool accepted, long start, long end)
        {
            // A newly offered decision gets the entire budget after mandatory resolution finishes.
            if (openingDeadline)
            {
                phaseStart = end;
                openingDeadline = false;
                due = end + pendingBudget;
                pendingBudget = null;
            }
            else if (accepted && !choosing && (input.Kind == InputKind.Command || input.Kind == InputKind.Rule) && turnId != 0)
            {
                SuspendFor(end - start);
            }
        }

        void EndPause(long at)
        {
            ulong owner = disconnected.Value;
            long elapsed = Math.Min(at - disconnectedAt, tolerance[owner]);
            tolerance[owner] -= elapsed;
            SuspendFor(elapsed);
            disconnected = null;
        }

        bool Dispatch(Input input, long at, out string error)
        {
            error = "";
            bool checksToken = input.Kind == InputKind.Poll || input.Kind == InputKind.PauseResolution || input.Kind == InputKind.ResumeResolution;
            if (checksToken && input.Token != token) return false;
            if (resolutionPausedAt.HasValue)
            {
                if (input.Kind != InputKind.ResumeResolution) return Reject(out error, "Resolução em andamento.");
                SuspendFor(at - resolutionPausedAt.Value);
                resolutionPausedAt = null;
                revision++;
                return true;
            }
            bool resumed = false;
            if (disconnected.HasValue)
            {
                if (at - disconnectedAt >= tolerance[disconnected.Value])
                {
                    EndPause(at);
                    resumed = true;
                    revision++;
                }
                else if (input.Kind == InputKind.Resume && disconnected == input.Sender)
                {
                    EndPause(at);
                    revision++;
                    return true;
                }
                else return Reject(out error, "Prazo suspenso.");
            }

            if (due.HasValue && at >= due.Value)
            {
                ExpirePhase();
                revision++;
                if (input.Kind == InputKind.Poll) return true;
                return Reject(out error, "Prazo encerrado.");
            }
            switch (input.Kind)
            {
                case InputKind.Poll: return resumed;
                case InputKind.Command: return ApplyCommand(input.Sender, input.Master, input.Command, at, out error);
                case InputKind.Rule: return input.Rule(this);
                case InputKind.PauseResolution:
                    if (phase != "combate" || choosing || !due.HasValue) return false;
                    resolutionPausedAt = at;
                    revision++;
                    return true;
                case InputKind.Disconnect:
                    if (phase != "combate" || !actors.Exists(a => !a.monster && a.owner == input.Sender)) return false;
                    if (!tolerance.TryGetValue(input.Sender, out long balance)) balance = timing.Disconnect;
                    if (balance == 0) return false;
                    tolerance[input.Sender] = balance;
                    disconnectedAt = at;
                    disconnected = input.Sender;
                    revision++;
                    return true;
                default: return false;
            }
        }

        // Replays an opted-in, in-memory authority journal from a fresh game. Rule inputs carry
        // immutable content definitions. Time and dice come exclusively from the original receipts.
        public DungeonGame Replay()
        {
            lock (commandLock)
            {
                if (!timing.RecordReplay) throw new InvalidOperationException("Gravação desabilitada.");
                var source = new ReplayDice(rolls);
                var virtualTime = new SchedulerTiming(() => 0, timing.Choice, timing.Decision, timing.Machine, timing.Disconnect);
                var game = new DungeonGame(source, editorSession, virtualTime, numericProfile, heroLimit);
                foreach (var entry in journal)
                {
                    bool accepted = game.Dispatch(entry.input, entry.at, out _);
                    game.FinishTiming(entry.input, accepted, entry.start, entry.end);
                    if (game.revision != entry.revision || accepted != entry.accepted || source.Position != entry.rolls ||
                        game.numericResults.Count != entry.impacts)
                        throw new InvalidOperationException("Entrada divergente no replay.");
                }
                return game;
            }
        }
    }
}
