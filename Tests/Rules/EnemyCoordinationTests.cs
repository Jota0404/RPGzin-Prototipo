using System;
using System.Linq;
using RPGzin.Core;

static class EnemyCoordinationTests
{
    const int Hero = 1, Far = 2, Near = 3, Later = 4;
    const ulong Owner = 7;

    sealed class Table
    {
        internal readonly DungeonGame Game;
        internal DungeonState State => Game.View(0, true);
        int sequence;

        internal Table(IDice dice) =>
            Game = new DungeonGame(dice, timing: new SchedulerTiming(() => 0, recordReplay: true));

        internal bool Apply(DungeonCommand command, ulong sender = 0, bool? master = null)
        {
            command.sequence = ++sequence;
            command.commandId = $"e4c-{sequence}";
            command.revision = Game.Revision;
            return Game.Apply(sender, master ?? sender == 0, command, out _);
        }

        internal void Send(string action, int actor = 0, int target = 0, int x = 0, int y = 0, string choice = null,
            int value = 0, ulong sender = 0, bool? master = null)
        {
            if (!Apply(new DungeonCommand { action = action, actor = actor, target = target, x = x, y = y,
                choice = choice, value = value, species = "humano" }, sender, master))
                throw new InvalidOperationException($"Coordenação: {action} recusado para {actor}.");
        }

        internal DungeonActor Actor(int id) => State.actors.Single(actor => actor.id == id);
    }

    static Table EnemyBlock(bool nearAutomatic = true, bool bothInRange = false, bool corridor = false)
    {
        var table = new Table(new SequenceDice(20, 19, 18, 501, 3, 501, 3, 17));
        table.Send("hero", x: 4, y: 2, choice: "guerreiro", sender: Owner, master: true);
        table.Send("monster", x: bothInRange ? 3 : 1, y: 2, choice: "goblin");
        table.Send("monster", x: corridor ? 3 : 5, y: 2, choice: "goblin");
        table.Send("monster", x: 7, y: 4, choice: "goblin", value: 2);
        if (corridor)
            for (int x = 1; x < DungeonGame.Width - 1; ++x)
            {
                table.Send("tile", x: x, y: 1, choice: nameof(Terrain.Wall));
                table.Send("tile", x: x, y: 3, choice: nameof(Terrain.Wall));
            }
        if (!nearAutomatic) table.Send("auto", Near);

        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        table.Game.SetE1Attributes(Hero, E1Class.Warrior, attributes);
        foreach (int enemy in new[] { Far, Near, Later })
        {
            table.Game.SetE1Attributes(enemy, E1Class.Npc, attributes);
            table.Game.ConfigureNumericCombat(enemy, E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false,
                new E1Amount(2), new E1Amount(1)));
        }
        table.Game.ConfigureExperimentalThreat();
        table.Send("begin");
        return table;
    }

    internal static void Run(Action<bool, string> check)
    {
        AutomaticBlock(check);
        ContestedDestination(check);
        DeclaredReinforcement(check);
        FallbackAndManualChoice(check);
        HiddenTaunter(check);
        Detection(check);
    }

    static void AutomaticBlock(Action<bool, string> check)
    {
        var table = EnemyBlock();
        var game = table.Game;
        var proof = new ResolvedJournalTests.Proof(game);
        table.Send("combat");
        var checkpoint = proof.Checkpoint();
        table.Send("turn", Hero, sender: Owner);
        check(table.State.turnId == Near && table.Actor(Near).initiative < table.Actor(Far).initiative,
            "E4-C inimigo com alvo visível em alcance tem prioridade dentro do bloco automático");

        int revision = game.Revision;
        check(!table.Apply(new DungeonCommand { action = "runauto", actor = Far }) &&
            !table.Apply(new DungeonCommand { action = "runauto", actor = Later }) && game.Revision == revision,
            "E4-C coordenador não libera ações fora do turno nem ativa outro encontro");
        table.Send("runauto", Near);
        table.Send("runauto", Far);

        int[] openings = game.TurnTransitions.Where(turn => turn.Kind == "abertura" && turn.Round == 1)
            .Select(turn => turn.Actor).ToArray();
        var enemies = table.State.actors.Where(actor => actor.monster).ToArray();
        check(openings.SequenceEqual(new[] { Hero, Near, Far }) && table.State.turnId == Hero &&
            game.NumericResults.Select(result => result.SourceId).SequenceEqual(new[] { Near, Far }) &&
            enemies.Select(actor => (actor.x, actor.y)).Distinct().Count() == enemies.Length,
            "E4-C inimigos executam uma vez cada e a segunda rota respeita as casas ocupadas");
        check(game.Replay().TurnTransitions.Where(turn => turn.Kind == "abertura" && turn.Round == 1)
            .Select(turn => turn.Actor).SequenceEqual(openings), "E4-C replay reproduz a escolha e a ordem das ativações");
        proof.Verify(checkpoint, fork => fork.View(0, true).turnId == Hero &&
            fork.View(0, true).actors.Single(actor => actor.id == Hero).hp == table.Actor(Hero).hp &&
            fork.View(0, true).actors.Single(actor => actor.id == Far).x == table.Actor(Far).x,
            check, "coordenação preserva ordem e estado resultante no diário resolvido");
    }

    static void ContestedDestination(Action<bool, string> check)
    {
        var table = EnemyBlock(corridor: true);
        table.Send("combat");
        table.Send("turn", Hero, sender: Owner);
        table.Send("runauto", Near);
        table.Send("runauto", Far);

        var near = table.Actor(Near);
        var far = table.Actor(Far);
        check((near.x, near.y) == (3, 2) && (far.x, far.y) == (1, 2) &&
            table.Game.NumericResults.Single().SourceId == Near && table.State.turnId == Hero,
            "E4-C corredor com uma só casa de ataque mantém cada destino exclusivo e o segundo inimigo passa");
    }

    static void DeclaredReinforcement(Action<bool, string> check)
    {
        var table = EnemyBlock();
        var game = table.Game;
        table.Send("combat");
        table.Send("turn", Hero, sender: Owner);
        table.Send("joincombat", Later);
        bool waited = table.Actor(Later).initiative == 0 && table.State.turnId == Near &&
            !table.Apply(new DungeonCommand { action = "runauto", actor = Later });
        table.Send("runauto", Near);
        table.Send("runauto", Far);
        check(waited && table.State.round == 2 && table.Actor(Later).initiative == 17 &&
            game.TurnTransitions.All(turn => turn.Round != 1 || turn.Actor != Later),
            "E4-C reforço autorizado entra na iniciativa somente na rodada seguinte");
    }

    static void FallbackAndManualChoice(Action<bool, string> check)
    {
        var tied = EnemyBlock(bothInRange: true);
        tied.Send("combat");
        tied.Send("turn", Hero, sender: Owner);
        check(tied.State.turnId == Far,
            "E4-C candidatos equivalentes conservam a ordem de iniciativa");

        var manual = EnemyBlock(nearAutomatic: false);
        manual.Send("combat");
        manual.Send("turn", Hero, sender: Owner);
        check(manual.State.turnId == 0 && manual.State.eligible.SequenceEqual(new[] { Far, Near }) &&
            !manual.Apply(new DungeonCommand { action = "choose", actor = Near }, Owner),
            "E4-C bloco misto preserva janela de escolha e autoridade do mestre");
        manual.Send("choose", Near);
        check(manual.State.turnId == Near, "E4-C mestre escolhe o inimigo elegível no bloco misto");

        var waiting = EnemyBlock();
        waiting.Send("combat");
        waiting.Send("move", Hero, x: 4, y: 1, sender: Owner);
        waiting.Send("move", Hero, x: 3, y: 1, sender: Owner);
        waiting.Send("turn", Hero, sender: Owner);
        check(waiting.State.turnId == Far,
            "E4-C sem candidato em alcance a máquina abre o primeiro turno da fila");
    }

    static void HiddenTaunter(Action<bool, string> check)
    {
        const int OtherHero = 2, ReadyEnemy = 3, ForcedEnemy = 4;
        const ulong OtherOwner = 8;

        static Table Prepare(int hiddenY)
        {
            var table = new Table(new SequenceDice(20, 19, 1, 2));
            table.Send("hero", x: 4, y: 2, choice: "guerreiro", sender: Owner, master: true);
            table.Send("hero", x: 2, y: 3, choice: "guerreiro", sender: OtherOwner, master: true);
            table.Send("monster", x: 1, y: 3, choice: "goblin");
            table.Send("monster", x: 3, y: 3, choice: "goblin");
            table.Send("tile", x: 4, y: 3, choice: nameof(Terrain.Wall));
            var game = table.Game;
            var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
            foreach (int hero in new[] { Hero, OtherHero })
                game.SetE1Attributes(hero, E1Class.Warrior, attributes);
            foreach (int enemy in new[] { ReadyEnemy, ForcedEnemy })
            {
                game.SetE1Attributes(enemy, E1Class.Npc, attributes);
                game.ConfigureNumericCombat(enemy, E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false,
                    new E1Amount(2), new E1Amount(1)));
            }
            game.ConfigureExperimentalThreat();
            game.ConfigureAbilities(Hero, new CombatResource(ResourceKind.Rage, 0, 100),
                new AbilityDefinition("provocar", ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false));
            game.ConfigureAbilityEffects(Hero, "provocar", new TurnTaunt(1));
            table.Send("begin");
            table.Send("combat");
            table.Send("nominate", Hero, sender: Owner);
            table.Send("accept", Hero, sender: Owner);
            table.Send("ability", Hero, ForcedEnemy, choice: "provocar", sender: Owner);
            table.Send("move", Hero, x: 5, y: 2, sender: Owner);
            table.Send("move", Hero, x: 5, y: 3, sender: Owner);
            if (hiddenY == 4) table.Send("move", Hero, x: 5, y: 4, sender: Owner);
            table.Send("turn", Hero, sender: Owner);
            table.Send("turn", OtherHero, sender: OtherOwner);
            return table;
        }

        var left = Prepare(3);
        var right = Prepare(4);
        var observed = left.Game.ObserveMonster(ForcedEnemy);
        check(observed.Actors.All(actor => actor.Id != Hero) && observed.Actors.Any(actor => actor.Id == OtherHero) &&
            observed.Actors.SequenceEqual(right.Game.ObserveMonster(ForcedEnemy).Actors) &&
            left.Game.ThreatFor(ForcedEnemy, Hero).Forced && right.Game.ThreatFor(ForcedEnemy, Hero).Forced &&
            left.Actor(ForcedEnemy).initiative > left.Actor(ReadyEnemy).initiative &&
            left.State.turnId == ReadyEnemy && right.State.turnId == ReadyEnemy,
            "E4-C provocação impede priorizar ataque ao alvo substituto e a posição oculta não altera a ordem");
    }

    static void Detection(Action<bool, string> check)
    {
        var table = new Table(new SequenceDice(20, 1));
        table.Send("hero", x: 4, y: 2, choice: "guerreiro", sender: Owner, master: true);
        table.Send("monster", x: 2, y: 2, choice: "goblin");
        table.Send("monster", x: 5, y: 2, choice: "goblin", value: 2);
        for (int y = 1; y < DungeonGame.Height - 1; ++y)
            table.Send("tile", x: 3, y: y, choice: nameof(Terrain.Wall));
        table.Send("tile", x: 3, y: 2, choice: nameof(Terrain.ClosedDoor));
        table.Send("begin");

        var game = table.Game;
        int revision = game.Revision;
        check(game.FindAutomaticDetection() == null && game.Revision == revision &&
            table.State.phase == "exploração" && table.State.encounters == 0,
            "E4-C porta fechada e contato de outro encontro não disparam combate");

        table.Send("door", Hero, x: 3, y: 2, sender: Owner);
        var detection = game.FindAutomaticDetection();
        check(detection?.actor == Far && detection.target == Hero && table.Apply(detection) &&
            table.State.phase == "combate" && table.State.encounters == 1 &&
            table.Actor(Near).initiative == 0 && game.FindAutomaticDetection() == null,
            "E4-C visão recuperada dispara o encontro previsto pelo executor comum uma única vez");
    }
}
