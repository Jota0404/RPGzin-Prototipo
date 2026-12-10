using System;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;
using static RPGzin.Lab.E4BossLab;

static class BossEncounterTests
{
    sealed class BossDice : IDice
    {
        int d20;
        public int Roll(int sides) => sides switch
        {
            20 => ++d20 == 2 ? 1 : 20,
            10000 => 501,
            _ => (sides + 1) / 2
        };
    }

    static E4BossLab Create() =>
        new E4BossLab(new BossDice(), new SchedulerTiming(() => 0, recordReplay: true));

    static void Send(E4BossLab lab, ulong sender, string action, int actor = 0, string choice = null,
        int target = 0, int x = 0, int y = 0)
    {
        if (!lab.Send(sender, new DungeonCommand { action = action, actor = actor, choice = choice,
            target = target, x = x, y = y }, out string error))
            throw new InvalidOperationException($"{action} {choice}: {error}");
    }

    static void HeroAbility(E4BossLab lab, string ability) => Send(lab, Player, "ability", Hero, ability, Boss);
    static void EndHeroTurn(E4BossLab lab) => Send(lab, Player, "turn", Hero);

    static int Health(DungeonGame game, int actor) =>
        game.View(0, true).actors.Single(unit => unit.id == actor).hp;

    static int Mana(DungeonGame game) =>
        game.TryGetResource(Boss, out CombatResource resource) ? resource.Current : -1;

    static bool Announced(E4BossLab lab, string ability)
    {
        var board = lab.Board;
        return board.casting.Count == 1 && board.casting[0].actor == Boss &&
            board.casting[0].ability == ability && board.casting[0].readyRound == board.round &&
            board.turnId == Hero;
    }

    static void StartSignal(E4BossLab lab, bool wounded = false)
    {
        Send(lab, 0, "combat");
        if (wounded) HeroAbility(lab, Pressure);
        EndHeroTurn(lab);
        if (!lab.RunBossTurn()) throw new InvalidOperationException("O chefe não encerrou a ativação.");
    }

    static AbilityEvent[] BossEvents(DungeonGame game) =>
        game.AbilityEvents.Where(entry => entry.Actor == Boss).ToArray();

    internal static void Run(Action<bool, string> check)
    {
        InterruptSignal(check);
        WithdrawFromSignal(check);
        ChangePhaseDuringPreparation(check);
        EncounterEndings(check);
    }

    static void InterruptSignal(Action<bool, string> check)
    {
        var lab = Create();
        var game = lab.Game;
        int health = Health(game, Hero), mana = Mana(game);
        Send(lab, 0, "combat");
        check(PlanBossTurn(game) == null && !lab.RunBossTurn() && lab.Board.turnId == Hero,
            "IA-06 política de chefe respeita a ativação do jogador");
        EndHeroTurn(lab);
        int revision = game.Revision;
        var decision = PlanBossTurn(game);
        check(decision?.choice == Opening && decision.target == Hero &&
            revision == game.Revision && game.AbilityEvents.Count == 0,
            "IA-06 fase inicial propõe uma intenção sem gastar ou aplicar efeitos");

        check(lab.RunBossTurn() && Announced(lab, Opening) && Health(game, Hero) == health &&
            BossEvents(game).Single().Stage == AbilityStage.Started && Mana(game) == mana - 2,
            "IA-06 impacto anuncia habilidade e rodada antes de causar dano");

        HeroAbility(lab, Interrupt);
        var cast = BossEvents(game);
        check(cast.Length == 2 && cast[1].Stage == AbilityStage.Cancelled &&
            cast[0].CommandId == cast[1].CommandId && lab.Board.casting.Count == 0 &&
            Health(game, Hero) == health && Mana(game) == mana - 2,
            "IA-06 resposta legal interrompe o sinal uma vez, sem dano nem reembolso");

        EndHeroTurn(lab);
        check(lab.Board.turnId == Hero && Health(game, Hero) == health &&
            BossEvents(game).Length == 2 &&
            game.TurnTransitions.Any(turn => turn.Actor == Boss && turn.Kind == "encerramento" && turn.Reason == "controle"),
            "IA-06 o agendador encerra a ativação impedida sem reexecutar o sinal");
    }

    static void WithdrawFromSignal(Action<bool, string> check)
    {
        var lab = Create();
        var game = lab.Game;
        int health = Health(game, Hero);
        StartSignal(lab, wounded: true);
        check(Health(game, Boss) == 10 && Announced(lab, Wounded) &&
            BossEvents(game).Single().Stage == AbilityStage.Started && Health(game, Hero) == health,
            "IA-06 ruptura anuncia a segunda fase no limiar da bancada e oferece resposta ao jogador");

        Send(lab, Player, "move", Hero, x: 2, y: 3);
        Send(lab, Player, "move", Hero, x: 2, y: 4);
        check(lab.Board.casting.Count == 0 && lab.Board.actors.All(actor => actor.id != Boss) &&
            game.View(0, true).casting.Single().ability == Wounded,
            "IA-05/06 sinal do chefe oculto sai da visão do jogador e permanece no estado da autoridade");
        EndHeroTurn(lab);
        check(BossEvents(game).Last().Stage == AbilityStage.Cancelled && Health(game, Hero) == health &&
            PlanBossTurn(game) == null && lab.RunBossTurn() && lab.Board.turnId == Hero,
            "IA-06 sair da linha de visão invalida a preparação e o chefe passa sem alvo permitido");
    }

    static void ChangePhaseDuringPreparation(Action<bool, string> check)
    {
        var lab = Create();
        var game = lab.Game;
        var proof = new ResolvedJournalTests.Proof(game);
        StartSignal(lab);
        var midpoint = proof.Checkpoint();

        HeroAbility(lab, Pressure);
        check(Health(game, Boss) == 10 && Announced(lab, Opening),
            "IA-06 cruzar o limiar com Vigor bem-sucedido preserva a habilidade já anunciada");
        var branch = DungeonGame.RestoreResolved(game.CaptureResolvedCheckpoint(), Array.Empty<byte[]>(),
            ResolvedJournalTests.Content, now: () => 0, dice: new BossDice());
        EndHeroTurn(lab);
        var events = BossEvents(game);
        check(events.Length == 2 && events[1].Ability.Id == Opening && events[1].Stage == AbilityStage.Completed &&
            events[1].CommandId == events[0].CommandId &&
            game.NumericResults.Single(result => result.SourceId == Boss).TargetId == Hero,
            "IA-06 a abertura regular resolve a fase anunciada uma vez antes da próxima escolha");
        check(branch.Apply(Player, false, new DungeonCommand
            { action = "turn", actor = Hero, sequence = 1000, revision = branch.Revision }, out _) &&
            BossEvents(branch).Single().Ability.Id == Opening &&
            BossEvents(branch).Single().Stage == AbilityStage.Completed &&
            Health(branch, Hero) == Health(game, Hero) && PlanBossTurn(branch)?.choice == Wounded,
            "IA-06 retomar o checkpoint no meio do sinal conclui a habilidade original e conserva a próxima fase");
        check(lab.RunBossTurn() && Announced(lab, Wounded) && BossEvents(game).Count(e => e.Stage == AbilityStage.Completed) == 1,
            "IA-06 a próxima decisão usa a fase ferida e abre uma nova janela de reação");

        var replay = game.Replay();
        check(BossEvents(replay).Select(entry => (entry.Ability.Id, entry.Stage, entry.Target))
            .SequenceEqual(BossEvents(game).Select(entry => (entry.Ability.Id, entry.Stage, entry.Target))) &&
            Health(replay, Hero) == Health(game, Hero),
            "IA-06 replay reproduz a sequência anunciada, concluída e anunciada novamente");
        proof.Verify(midpoint, fork => fork.View(Player, false).casting.Single().ability == Wounded &&
            Health(fork, Hero) == Health(game, Hero) && fork.RandomDraws == game.RandomDraws,
            check, "chefe mantém a preparação, o impacto e o novo sinal no estado autoritativo");
    }

    static void EncounterEndings(Action<bool, string> check)
    {
        var victory = Create();
        StartSignal(victory);
        HeroAbility(victory, Finish);
        check(victory.Board.phase == "exploração" && !victory.RunBossTurn() &&
            victory.Game.RewardedEncounters.SequenceEqual(new[] { 1 }) && victory.Board.casting.Count == 0 &&
            BossEvents(victory.Game).Last().Stage == AbilityStage.Cancelled &&
            victory.Game.NumericResults.All(result => result.SourceId != Boss),
            "IA-06 derrotar o chefe cancela a preparação e encerra o combate sem impacto tardio");

        var defeat = Create();
        StartSignal(defeat, wounded: true);
        EndHeroTurn(defeat);
        check(defeat.Board.phase == "derrota" && defeat.Board.casting.Count == 0 &&
            BossEvents(defeat.Game).Last().Stage == AbilityStage.Completed && !defeat.RunBossTurn() &&
            defeat.Game.RewardedEncounters.Count == 0,
            "IA-06 ignorar o sinal letal permite resolução regular e derrota sem recompensa");
        Send(defeat, 0, "recover");
        check(defeat.Board.phase == "exploração" && defeat.Board.casting.Count == 0 &&
            Health(defeat.Game, Hero) == 20 && Health(defeat.Game, Boss) == 20 &&
            defeat.Game.RewardedEncounters.Count == 0,
            "IA-06 recuperação reaproveita o checkpoint de encontro e limpa o sinal anterior");
    }
}
