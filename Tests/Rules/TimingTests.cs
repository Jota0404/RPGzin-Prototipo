using System;
using System.Linq;
using RPGzin.Core;

static class TimingTests
{
    sealed class ClockDice : IDice
    {
        readonly SequenceDice source = new SequenceDice(20, 1, 19, 4);
        public Action DuringRoll;
        public int Count;
        public int Roll(int sides)
        {
            Count++;
            DuringRoll?.Invoke();
            return source.Roll(sides);
        }
    }

    sealed class Fixture
    {
        public long Now;
        int sequence;
        public readonly ClockDice Dice = new ClockDice();
        public readonly DungeonGame Game;
        public int Hero, Enemy;

        public Fixture()
        {
            Game = new DungeonGame(Dice, timing: new SchedulerTiming(() => Now,
                choiceMilliseconds: 10, decisionMilliseconds: 60, machineMilliseconds: 5,
                disconnectMilliseconds: 20, recordReplay: true));
            Send("hero", choice: "mago", sender: 7);
            Send("monster", choice: "goblin", x: 2, y: 1);
            var actors = State.actors;
            Hero = actors.Single(a => !a.monster).id;
            Enemy = actors.Single(a => a.monster).id;
            Game.ConfigureAbilities(Hero, new CombatResource(ResourceKind.Mana, 8, 10),
                new AbilityDefinition("teste", ResourceKind.Mana, 3, 2, AbilityAction.Bonus, false, false));
            Send("begin");
            Send("combat");
        }

        public DungeonState State => Game.View(0, true);

        public DungeonCommand Command(string action, int actor = 0, int target = 0, string choice = "", int x = 0, int y = 0) =>
            new DungeonCommand { action = action, actor = actor, target = target, choice = choice, x = x, y = y,
                species = "humano", revision = Game.Revision, sequence = ++sequence, commandId = "t" + sequence };

        public void Send(string action, int actor = 0, string choice = "", ulong sender = 0, int x = 0, int y = 0, int target = 0)
        {
            if (!Game.Apply(sender, sender == 0, Command(action, actor: actor, choice: choice, x: x, y: y, target: target), out var error))
                throw new Exception(action + " " + error);
        }
    }

    static string[] Timeline(DungeonGame game) => game.TurnTransitions
        .Select(e => $"{e.Encounter}/{e.Round}/{e.Activation}/{e.Actor}/{e.Kind}/{e.Reason}").ToArray();

    public static void Run(Action<bool, string> check)
    {
        foreach (long arrival in new long[] { 59, 60, 61 })
        {
            var f = new Fixture();
            f.Now = arrival;
            long token = f.Game.DeadlineToken;
            var command = f.Command("ability", f.Hero, f.Enemy, "teste");
            bool accepted = f.Game.Apply(7, false, command, out _);
            bool before = arrival < 60;
            check(accepted == before && f.Game.TryGetResource(f.Hero, out var mana) && mana.Current == (before ? 5 : 8)
                && f.State.turnId == (before ? f.Hero : f.Enemy), "limite estrito da autoridade em " + arrival);
            f.Now = Math.Max(60, arrival);
            bool expired = f.Game.PollDeadline(token);
            check(expired == before && !f.Game.PollDeadline(token) && f.State.turnId == f.Enemy &&
                f.Game.TurnTransitions.Count(e => e.Actor == f.Hero && e.Kind == "encerramento" && e.Reason == "prazo") == 1,
                "callback atrasado/duplicado encerra uma única vez em " + arrival);
            check(!f.Game.Apply(7, false, command, out _) && f.Game.AbilityEvents.Count == (before ? 2 : 0),
                "reenvio antigo após vencimento em " + arrival);
        }

        var manual = new Fixture();
        manual.Send("turn", manual.Hero);
        manual.Now = 3;
        manual.Send("auto", manual.Enemy);
        long manualToken = manual.Game.DeadlineToken;
        manual.Now = 59;
        check(!manual.Game.PollDeadline(manualToken), "inimigo manual recebe o orçamento humano");
        manual.Now = 60;
        check(manual.Game.PollDeadline(manualToken) && manual.State.turnId == manual.Hero,
            "troca de controlador preserva tempo já usado na ativação");
        manual.Send("turn", manual.Hero);
        manual.Now += 6;
        manual.Send("auto", manual.Enemy);
        check(manual.State.turnId == manual.Hero, "assumir por máquina reavalia limite técnico já esgotado");

        var invalid = new Fixture();
        invalid.Now = 59;
        int revision = invalid.Game.Revision;
        check(!invalid.Game.Apply(7, false, invalid.Command("ability", invalid.Hero, invalid.Hero, "teste"), out _) &&
            invalid.Game.Revision == revision && invalid.Game.AbilityEvents.Count == 0,
            "recepção anterior não valida alvo incorreto");

        var slow = new Fixture();
        long heroToken = slow.Game.DeadlineToken;
        slow.Now = 59;
        slow.Dice.DuringRoll = () => slow.Now += 10;
        check(slow.Game.Apply(7, false, slow.Command("attack", slow.Hero, slow.Enemy), out _) &&
            slow.Now > 60 && slow.State.actors.Single(a => a.id == slow.Enemy).hp < 18 &&
            slow.State.turnId == slow.Hero, "resolução admitida atravessa limite com dano aplicado");
        check(!slow.Game.PollDeadline(heroToken), "tempo obrigatório não consome o milissegundo restante");
        slow.Now++;
        check(slow.Game.PollDeadline(heroToken) && slow.State.turnId == slow.Enemy, "saldo esgotado preserva a ação anterior");
        long machineToken = slow.Game.DeadlineToken;
        slow.Now += 4;
        check(!slow.Game.PollDeadline(machineToken), "orçamento técnico da máquina antes do limite");
        slow.Now++;
        check(slow.Game.PollDeadline(machineToken) && slow.State.turnId == slow.Hero, "máquina usa seu limite técnico de fixture");
        slow.Send("ability", slow.Hero, choice: "teste", sender: 7, x: 0, y: 0, target: slow.Enemy);

        int rollCount = slow.Dice.Count;
        var replay = slow.Game.Replay();
        var played = replay.View(0, true);
        check(rollCount == slow.Dice.Count && played.revision == slow.State.revision &&
            played.actors.Select(a => (a.id, a.hp, a.action, a.bonus, a.initiative))
                .SequenceEqual(slow.State.actors.Select(a => (a.id, a.hp, a.action, a.bonus, a.initiative))) &&
            played.history.SequenceEqual(slow.State.history) && Timeline(replay).SequenceEqual(Timeline(slow.Game)) &&
            replay.AbilityEvents.Last().Stage == AbilityStage.Completed &&
            replay.TryGetResource(slow.Hero, out var balance) && balance.Current == 5,
            "replay usa recepções, configurações e dados gravados e reproduz estado e ordem");

        var paused = new Fixture();
        long active = paused.Game.DeadlineToken;
        paused.Now = 50;
        check(paused.Game.SetResolutionPaused(active, true), "suspende animação obrigatória");
        paused.Now = 150;
        check(!paused.Game.PollDeadline(active) && !paused.Game.SetResolutionPaused(active - 1, false) &&
            paused.Game.SetResolutionPaused(active, false) && paused.State.turnId == paused.Hero,
            "pausa conserva ator e saldo e ignora callback antigo");
        paused.Now = 154;
        check(paused.Game.SetDisconnected(7, true), "primeira desconexão consome tolerância");
        paused.Now = 164;
        check(paused.Game.SetDisconnected(7, false) && !paused.Game.PollDeadline(active), "retorno conserva seis milissegundos");
        paused.Now = 165;
        check(paused.Game.SetDisconnected(7, true), "nova desconexão usa o saldo restante");
        paused.Now = 179;
        paused.Game.PollDeadline(active);
        check(paused.State.turnId == paused.Hero && !paused.Game.SetDisconnected(7, true),
            "tolerância esgotada não renova e mantém um milissegundo");
        paused.Now++;
        check(paused.Game.PollDeadline(active) && paused.State.turnId == paused.Enemy,
            "prazo corre automaticamente após esgotar tolerância");
        check(!paused.Game.SetDisconnected(7, true), "trocar de ator mantém consumida a tolerância do encontro");
    }
}
