using System;
using System.Linq;
using RPGzin.Core;

static class AbilityTests
{
    // Blueprint 12 arithmetic fixtures. No class stats or production ability costs.
    sealed class Fixture
    {
        public readonly DungeonGame Game;
        public readonly int Actor, Target;
        int sequence;

        public Fixture(int current = 10, int targetX = 3, bool wall = false, bool secondEncounter = false,
            IDice dice = null, string heroClass = "mago", bool withAlly = false)
        {
            Game = new DungeonGame(dice ?? new SequenceDice(20, 1));
            Send("hero", choice: heroClass, sender: 7, master: false);
            Send("monster", choice: "goblin", x: targetX, y: 1);
            if (wall) Send("tile", choice: "Wall", x: 2, y: 1);
            var actors = Game.View(0, true).actors;
            Actor = actors.Single(a => !a.monster).id;
            Target = actors.Single(a => a.monster).id;
            if (withAlly) Send("hero", choice: "guerreiro", sender: 8, master: false);
            if (secondEncounter) Send("monster", choice: "goblin", x: 4, y: 2, value: 2);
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
            int value = 0, ulong sender = 0, bool master = true, int target = 0)
        {
            var command = new DungeonCommand { action = action, choice = choice, x = x, y = y,
                actor = actor, target = target, value = value, species = "humano", sequence = ++sequence, revision = Game.Revision };
            if (!Game.Apply(sender, master, command, out var error)) throw new Exception(action + ": " + error);
        }
    }

    static void CheckRejectedTarget(Fixture f, bool visible, Action<bool, string> check, string scenario)
    {
        var hero = f.Hero;
        var target = f.Game.View(0, true).actors.Single(a => a.id == f.Target);
        int distance = Math.Max(Math.Abs(hero.x - target.x), Math.Abs(hero.y - target.y));
        check((visible ? distance == 3 : distance == 2) &&
            f.Game.View(7, false).actors.Any(a => a.id == f.Target) == visible, scenario + ": posição e visão");

        int revision = f.Game.Revision;
        check(!f.Apply(f.Start()) && f.Mana == 10 && f.Hero.action && f.Hero.bonus &&
            f.Hero.attacks == hero.attacks && f.Hero.movement == hero.movement &&
            f.Game.Revision == revision && f.Game.AbilityEvents.Count == 0, scenario + ": rejeição sem mutação");
    }

    static bool OnlyStartedThenCancelled(Fixture f, string commandId)
    {
        var events = f.Game.AbilityEvents;
        return f.Mana == 7 && events.Count == 2 &&
            events[0].Stage == AbilityStage.Started && events[1].Stage == AbilityStage.Cancelled &&
            events.All(e => e.CommandId == commandId);
    }

    static void CheckCasterDeath(Action<bool, string> check)
    {
        var f = new Fixture(targetX: 2, dice: new SequenceDice(20, 1, 19, 4, 20));
        f.Send("hp", actor: f.Actor, value: 1 - f.Hero.hp);
        var start = f.Start();
        check(f.Apply(start), "morte: inicia preparação");
        f.Send("turn", actor: f.Actor);
        f.Send("attack", actor: f.Target, target: f.Actor);
        check(f.Hero.hp == 0 && f.Game.View(0, true).phase == "derrota" &&
            OnlyStartedThenCancelled(f, start.commandId), "dano letal encerra o combate e cancela uma vez");
        check(!f.Apply(f.Start()) && OnlyStartedThenCancelled(f, start.commandId),
            "a derrota impede reabrir a preparação cancelada");

        var party = new Fixture(targetX: 2, dice: new SequenceDice(20, 10, 1, 19, 4, 20, 20), withAlly: true);
        party.Send("hp", actor: party.Actor, value: 1 - party.Hero.hp);
        var prep = party.Start();
        check(party.Apply(prep), "preparação iniciada com aliado sobrevivente");
        party.Send("turn", actor: party.Actor);
        party.Send("attack", actor: party.Target, target: party.Actor);
        check(party.Game.View(0, true).phase == "combate" && OnlyStartedThenCancelled(party, prep.commandId),
            "morte individual cancela a preparação com o encontro ainda em curso");
        party.Send("hp", actor: party.Actor, value: 1);
        party.Send("turn", actor: party.Target);
        party.Send("turn", actor: party.Game.View(0, true).turnId);
        check(party.Game.View(0, true).turnId == party.Actor && OnlyStartedThenCancelled(party, prep.commandId),
            "preparação cancelada não reaparece no retorno do autor");

    }

    static void CheckCombatEnd(Action<bool, string> check)
    {
        var f = new Fixture(secondEncounter: true, dice: new SequenceDice(20, 1, 20, 1));
        var start = f.Start();
        check(f.Apply(start), "fim do combate: inicia preparação");
        f.Send("endcombat");
        check(f.Game.View(0, true).phase == "exploração" && f.Hero.hp > 0 &&
            OnlyStartedThenCancelled(f, start.commandId), "encerrar combate cancela uma vez com o autor vivo");
        f.Send("combat");
        var state = f.Game.View(0, true);
        check(state.phase == "combate" && state.encounters == 2 && state.turnId == f.Actor &&
            OnlyStartedThenCancelled(f, start.commandId), "preparação encerrada não conclui no encontro seguinte");
    }

    static void CheckExtraActionAndRegularTurn(Action<bool, string> check)
    {
        // The warrior exposes Action Surge. The prepared ability is synthetic.
        var f = new Fixture(heroClass: "guerreiro");
        var start = f.Start();
        check(f.Apply(start) && !f.Hero.action, "turnos: preparação gasta a ação original");

        f.Send("surge", actor: f.Actor, sender: 7, master: false);
        check(f.Hero.action, "surto concede uma ação extra");
        f.Send("disengage", actor: f.Actor, sender: 7, master: false);
        check(!f.Hero.action && f.Game.View(0, true).turnId == f.Actor &&
            f.Game.AbilityEvents.Count == 1, "ação extra é usada sem concluir a preparação");

        f.Send("turn", actor: f.Actor);
        check(f.Game.View(0, true).turnId == f.Target && f.Game.AbilityEvents.Count == 1,
            "entrada no turno do oponente não conclui a preparação");
        f.Send("turn", actor: f.Target);
        var events = f.Game.AbilityEvents;
        check(f.Game.View(0, true).turnId == f.Actor && events.Count == 2 &&
            events[0].Stage == AbilityStage.Started && events[1].Stage == AbilityStage.Completed &&
            events.All(e => e.CommandId == start.commandId) && events[1].Revision == f.Game.Revision,
            "preparação conclui uma vez no início do próximo turno regular do autor");

        check(f.Hero.action, "conclusão preserva a nova ação principal");
        f.Send("disengage", actor: f.Actor, sender: 7, master: false);
        check(!f.Hero.action, "autor consegue gastar a nova ação principal");
        f.Send("turn", actor: f.Actor);
        f.Send("turn", actor: f.Target);
        check(f.Game.View(0, true).turnId == f.Actor && events.Count == 2,
            "turno regular posterior não repete a conclusão");
    }

    static void CheckRegularTurnPassedByMaster(Action<bool, string> check)
    {
        var f = new Fixture();
        var start = f.Start();
        check(f.Apply(start), "turno passado pelo mestre: inicia preparação");
        f.Send("turn", actor: f.Actor, sender: 7, master: false);
        f.Send("turn", actor: f.Target);
        int turnStartRevision = f.Game.Revision;
        check(f.Game.View(0, true).turnId == f.Actor, "inicia o turno regular do autor");

        // The master passes the turn before the caster submits any action.
        f.Send("turn", actor: f.Actor);
        var events = f.Game.AbilityEvents;
        check(f.Game.View(0, true).turnId == f.Target && events.Count == 2 &&
            events[1].Stage == AbilityStage.Completed && events[1].CommandId == start.commandId &&
            events[1].Revision == turnStartRevision,
            "turno passado sem ação do autor conclui a preparação na abertura");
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

        CheckRejectedTarget(new Fixture(targetX: 4), true, check, "alvo visível fora do alcance");
        CheckRejectedTarget(new Fixture(wall: true), false, check, "alvo ao alcance atrás da parede");
        CheckCasterDeath(check);
        CheckCombatEnd(check);
        CheckExtraActionAndRegularTurn(check);
        CheckRegularTurnPassedByMaster(check);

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
