using System;
using System.Linq;
using RPGzin.Core;

static class AbilityTests
{
    // Blueprint 12 arithmetic fixtures. No class stats or production ability costs.
    sealed class Fixture
    {
        public readonly DungeonGame Game = new DungeonGame(new SequenceDice(20, 1));
        public readonly int Actor, Target;
        int sequence;

        public Fixture(int current = 10)
        {
            Send("hero", choice: "mago", sender: 7, master: false);
            Send("monster", choice: "goblin", x: 3, y: 1);
            var actors = Game.View(0, true).actors;
            Actor = actors.Single(a => !a.monster).id;
            Target = actors.Single(a => a.monster).id;
            Game.ConfigureAbilities(Actor, new CombatResource(ResourceKind.Mana, current, 10),
                new AbilityDefinition("prepared", ResourceKind.Mana, 3, 2, AbilityAction.Main, true, false),
                new AbilityDefinition("instant", ResourceKind.Mana, 3, 2, AbilityAction.Bonus, false, false));
            Send("begin");
            Send("combat");
        }

        public DungeonActor Hero => Game.View(0, true).actors.Single(a => a.id == Actor);
        public int Mana => Game.TryGetResource(Actor, out var balance) ? balance.Current : -1;
        public DungeonCommand Start(string ability = "prepared") => new DungeonCommand {
            commandId = "fixture-" + (sequence + 1), action = "ability", choice = ability, actor = Actor, target = Target,
            sequence = ++sequence, revision = Game.Revision
        };

        public bool Apply(DungeonCommand command, ulong sender = 7) => Game.Apply(sender, false, command, out _);

        public void Send(string action, string choice = "", int x = 0, int y = 0, int actor = 0,
            int value = 0, ulong sender = 0, bool master = true)
        {
            var command = new DungeonCommand { action = action, choice = choice, x = x, y = y,
                actor = actor, value = value, species = "humano", sequence = ++sequence, revision = Game.Revision };
            if (!Game.Apply(sender, master, command, out var error)) throw new Exception(action + ": " + error);
        }
    }

    public static void Run(Action<bool, string> check)
    {
        foreach (var pair in new[] { (-1, 10), (11, 10), (0, -1) })
        {
            bool rejected = false;
            try { new CombatResource(ResourceKind.Mana, pair.Item1, pair.Item2); }
            catch (ArgumentOutOfRangeException) { rejected = true; }
            check(rejected, "invariantes de recurso " + pair);
        }

        var poor = new Fixture(2);
        int revision = poor.Game.Revision;
        check(!poor.Apply(poor.Start()) && poor.Mana == 2 && poor.Hero.action && poor.Hero.bonus &&
            poor.Game.Revision == revision && poor.Game.AbilityEvents.Count == 0, "saldo insuficiente preserva estado");

        var f = new Fixture();
        var invalid = f.Start();
        invalid.target = f.Actor;
        revision = f.Game.Revision;
        check(!f.Apply(invalid) && !f.Apply(f.Start(), 8) && !f.Apply(f.Start("desconhecida")),
            "rejeita alvo aliado, remetente sem permissão e habilidade ausente");
        var stale = f.Start();
        stale.revision--;
        check(!f.Apply(stale) && f.Mana == 10 && f.Hero.action && f.Hero.bonus &&
            f.Game.AbilityEvents.Count == 0 && f.Game.Revision == revision, "rejeições preservam revisão, ações e mana");

        var start = f.Start();
        check(f.Apply(start) && f.Game.TryGetResource(f.Actor, out var balance) && balance.Current == 7 &&
            balance.Maximum == 10 && balance.Kind == ResourceKind.Mana && !f.Hero.action && f.Hero.bonus &&
            f.Game.AbilityEvents.Single().Stage == AbilityStage.Started, "início preparado debita 3 e apenas a ação principal");
        revision = f.Game.Revision;
        check(!f.Apply(start) && f.Game.AbilityEvents.Count == 1 && f.Mana == 7 && f.Game.Revision == revision,
            "reenvio de início não cobra nem emite eventos");
        f.Send("move", x: 1, y: 2, actor: f.Actor);
        var cancelled = f.Game.AbilityEvents.Last();
        check(cancelled.Stage == AbilityStage.Cancelled && cancelled.Sequence == start.sequence &&
            cancelled.Sender == 7 && cancelled.Actor == f.Actor && cancelled.Target == f.Target &&
            f.Mana == 7 && !f.Hero.action, "movimento cancela sem reembolso");
        f.Send("turn", actor: f.Actor);
        check(!f.Apply(f.Start()) && f.Mana == 7, "ator fora de turno não inicia habilidade");
        f.Send("turn", actor: f.Target);
        check(f.Game.AbilityEvents.Count == 2, "preparação cancelada não conclui");

        var instant = f.Start("instant");
        check(f.Apply(instant) && f.Mana == 4 && f.Hero.action && !f.Hero.bonus &&
            f.Game.AbilityEvents[2].Stage == AbilityStage.Started && f.Game.AbilityEvents[3].Stage == AbilityStage.Completed,
            "instantânea consome bônus e conclui no mesmo comando");
        check(!f.Apply(instant) && !f.Apply(f.Start("instant")) && f.Mana == 4 &&
            f.Game.AbilityEvents.Count == 4, "reenvio e bônus indisponível não repetem a conclusão");

        f.Send("turn", actor: f.Actor);
        f.Send("turn", actor: f.Target);
        var redelivered = f.Start("instant");
        redelivered.commandId = instant.commandId;
        check(!f.Apply(redelivered) && f.Hero.bonus && f.Mana == 4 && f.Game.AbilityEvents.Count == 4,
            "mesmo commandId com nova sequência e revisão não reaplica efeito");

        var concurrent = new Fixture();
        var duplicate = concurrent.Start("instant");
        int accepted = 0;
        System.Threading.Tasks.Parallel.For(0, 8, _ => {
            if (concurrent.Apply(duplicate)) System.Threading.Interlocked.Increment(ref accepted);
        });
        check(accepted == 1 && concurrent.Mana == 7 && concurrent.Game.AbilityEvents.Count == 2,
            "reenvios concorrentes produzem um início e uma conclusão");

        foreach (bool invalidate in new[] { false, true })
        {
            var prepared = new Fixture();
            var command = prepared.Start();
            check(prepared.Apply(command), "preparação válida");
            prepared.Send("turn", actor: prepared.Actor);
            if (invalidate) prepared.Send("move", x: 4, y: 1, actor: prepared.Target);
            prepared.Send("turn", actor: prepared.Target);
            var terminal = prepared.Game.AbilityEvents.Last();
            check(terminal.Stage == (invalidate ? AbilityStage.Cancelled : AbilityStage.Completed) &&
                terminal.Sequence == command.sequence && terminal.Ability.Id == command.choice &&
                terminal.Revision == prepared.Game.Revision && prepared.Mana == 7 && prepared.Hero.action &&
                prepared.Game.AbilityEvents.Count == 2, "conclusão revalida alcance e preserva a nova ação: " + invalidate);
        }
    }
}
