using System;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;

static class PerceptionTests
{
    sealed class Table
    {
        internal readonly DungeonGame Game;
        int sequence;

        internal Table(IDice dice) => Game = new DungeonGame(dice, timing: new SchedulerTiming(() => 0, recordReplay: true));

        internal void Send(string action, string choice = null, int x = 0, int y = 0, int actor = 0,
            int value = 0, ulong owner = 0, int target = 0, bool master = true, bool expected = true)
        {
            bool applied = Game.Apply(owner, master, new DungeonCommand { sequence = ++sequence, revision = Game.Revision,
                action = action, choice = choice, x = x, y = y, actor = actor, target = target, value = value,
                species = "humano", commandId = $"ia-05-{sequence}" }, out string error);
            if (applied != expected)
                throw new InvalidOperationException($"{action} ({actor}): resultado {applied}, esperado {expected}. {error}");
        }
    }

    internal static void Run(Action<bool, string> check)
    {
        GeometryAndMemory(check);
        ThreatAndPrivateIntent(check);
        PursuitAndReacquisition(check);
        DetourWithOneStep(check);
        VisibleOutsideMeleeRange(check);
        WaitAtLastSeen(check);
        AutomaticPursuit(check);
        AutomaticWait(check);
        NaturalThreatAndRecovery(check);
        ClosedDoorAndControl(check);
    }

    static bool SamePerception(ActorObservation before, ActorObservation after) =>
        before.ObserverId == after.ObserverId && before.Origin == after.Origin &&
        before.Cells.SequenceEqual(after.Cells) && before.Actors.SequenceEqual(after.Actors);

    static bool SamePlan(ObservedAttackPlan before, ObservedAttackPlan after) =>
        before != null && after != null && before.TargetId == after.TargetId && before.Path.SequenceEqual(after.Path);

    static void GeometryAndMemory(Action<bool, string> check)
    {
        var table = new Table(new FixedDice());
        var game = table.Game;

        table.Send("monster", "goblin", 2, 2);
        table.Send("hero", "mago", 6, 2);
        table.Send("monster", "lobo", 3, 2);
        table.Send("hero", "ranger", 6, 6, owner: 2);
        for (int y = 1; y < DungeonGame.Height - 1; y++)
            table.Send("tile", nameof(Terrain.Wall), 4, y);
        table.Send("tile", nameof(Terrain.ClosedDoor), 4, 2);
        game.StartResolvedJournal(new string('0', 64));

        string hash = game.ResolvedStateHash();
        long rolls = game.RandomDraws;
        var before = game.ObserveMonster(1);
        check(before.ObserverId == 1 && before.Revision == game.Revision &&
            before.Actors.Select(actor => actor.Id).SequenceEqual(new[] { 3 }) &&
            before.Cells.Contains((4, 2, Terrain.ClosedDoor)) &&
            before.Cells.All(cell => cell.X <= 4),
            "IA-05 observação contém só o aliado e o terreno percebidos através da regra de visão");
        check(hash == game.ResolvedStateHash() && rolls == game.RandomDraws,
            "IA-05 observar preserva o estado autoritativo e o sorteio");
        check(E4PerceptionLab.PlanMelee(before, 6) == null,
            "IA-05 decisão de bancada não escolhe inimigo oculto");

        table.Send("hp", actor: 2, value: -1);
        table.Send("tile", nameof(Terrain.Wall), 6, 3);
        var hiddenChange = game.ObserveMonster(1);
        check(hiddenChange.Revision != before.Revision && SamePerception(before, hiddenChange),
            "IA-05 alterar PV e terreno ocultos preserva os dados percebidos");

        table.Send("door", actor: 3, x: 4, y: 2);
        var opened = game.ObserveMonster(1);
        check(opened.Cells.Contains((4, 2, Terrain.OpenDoor)) &&
            opened.Actors.Select(actor => actor.Id).SequenceEqual(new[] { 2, 3 }) &&
            !opened.Actors.First().Ally && before.Actors.Select(actor => actor.Id).SequenceEqual(new[] { 3 }),
            "IA-05 abrir linha de visão revela o alvo e preserva a observação anterior");
        var plan = E4PerceptionLab.PlanMelee(opened, 6);
        check(plan?.TargetId == 2 && plan.Path.SequenceEqual(new[] { (3, 2), (4, 2), (5, 2) }),
            "IA-05 caminho ao alvo revelado atravessa a porta e usa apenas piso observado");

        table.Send("hp", actor: 4, value: -7);
        table.Send("move", actor: 4, x: 6, y: 7);
        table.Send("tile", nameof(Terrain.Wall), 7, 6);
        var changed = game.ObserveMonster(1);
        check(changed.Revision != opened.Revision && SamePerception(opened, changed) &&
            SamePlan(plan, E4PerceptionLab.PlanMelee(changed, 6)),
            "IA-05 mudar posição e PV de oponente oculto e terreno oculto preserva percepção, alvo e caminho");

        table.Send("tile", nameof(Terrain.ClosedDoor), 4, 2);
        var closed = game.ObserveMonster(1);
        check(SamePerception(before, closed) && E4PerceptionLab.PlanMelee(closed, 6) == null &&
            SamePlan(plan, E4PerceptionLab.PlanMelee(opened, 6)),
            "IA-05 fechar a porta elimina alvo e trajeto da decisão atual e preserva o instantâneo anterior");

        table.Send("hp", actor: 1, value: -100);
        check(game.ObserveMonster(1) == null && game.ObserveMonster(2) == null && game.ObserveMonster(999) == null,
            "IA-05 ator morto, jogador e ID ausente não geram observação de monstro");
    }

    static void ThreatAndPrivateIntent(Action<bool, string> check)
    {
        const int mage = 1, tank = 2, observer = 3;
        var table = new Table(new SequenceDice(20, 19, 1, 501, 3));
        var game = table.Game;
        table.Send("hero", "mago", 1, 3, owner: 7);
        table.Send("hero", "guerreiro", 4, 2, owner: 8);
        table.Send("monster", "lobo", 3, 3);
        table.Send("tile", nameof(Terrain.Wall), 4, 3);
        game.ConfigureExperimentalThreat();
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(mage, E1Class.Shaman, attributes);
        game.SetE1Attributes(tank, E1Class.Warrior, attributes);
        game.SetE1Attributes(observer, E1Class.Npc, attributes);
        game.ConfigureNumericCombat(mage,
            E1CombatComponent.WeaponBasic(E1ImpactKind.RangedWeapon, false, new E1Amount(4), new E1Amount(1)),
            range: 4);
        game.ConfigureAbilities(tank, new CombatResource(ResourceKind.Rage, 0, 100),
            new AbilityDefinition("provocar", ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false));
        game.ConfigureAbilityEffects(tank, "provocar", new TurnTaunt(1));
        table.Send("begin");
        table.Send("combat");

        var beforeNomination = game.ObserveMonster(observer);
        table.Send("nominate", actor: mage, owner: 7, master: false);
        var nominated = game.ObserveMonster(observer);
        check(nominated.Revision != beforeNomination.Revision && SamePerception(beforeNomination, nominated) &&
            SamePlan(E4PerceptionLab.PlanMelee(beforeNomination, 6), E4PerceptionLab.PlanMelee(nominated, 6)),
            "IA-05 indicação de turno ainda sem aceite preserva percepção, alvo e caminho");

        table.Send("accept", actor: mage, owner: 7, master: false);
        table.Send("attack", actor: mage, target: observer, owner: 7, master: false);
        table.Send("turn", actor: mage, owner: 7, master: false);
        table.Send("ability", "provocar", actor: tank, target: observer, owner: 8, master: false);
        long damage = game.NumericResults.Single().HealthLost;
        var visible = game.ObserveMonster(observer);
        check(damage > 0 && visible.Actors.SequenceEqual(new[]
            {
                (mage, 1, 3, false, damage, false),
                (tank, 4, 2, false, damage, true)
            }), "IA-05 ameaça de dano e provocação do observador acompanham apenas os respectivos alvos visíveis");

        table.Send("move", actor: tank, x: 5, y: 2, owner: 8, master: false);
        table.Send("move", actor: tank, x: 5, y: 3, owner: 8, master: false);
        var hidden = game.ObserveMonster(observer);
        var plan = E4PerceptionLab.PlanMelee(hidden, 6);
        check(game.ThreatFor(observer, tank) == (damage, true) &&
            hidden.Actors.SequenceEqual(new[] { (mage, 1, 3, false, damage, false) }) &&
            plan?.TargetId == mage && plan.Path.SequenceEqual(new[] { (2, 2) }),
            "IA-05 a parede oculta o provocador ativo e a bancada mantém um caminho para o alvo visível");
        var memory = E4PerceptionLab.PlanAggro(visible, tank, null, 6).LastSeen;
        var pursuit = E4PerceptionLab.PlanAggro(hidden, tank, memory, 6);
        check(pursuit.AttackTarget == null && pursuit.LastSeen == (tank, 4, 2) &&
            pursuit.Path.SequenceEqual(new[] { (3, 2), (4, 2) }),
            "IA-05 monstro provocado mantém a última casa do tanque e não desvia para o mago visível");

        table.Send("turn", actor: tank, owner: 8, master: false);
        table.Send("turn", actor: observer);
        var expired = game.ObserveMonster(observer);
        check(game.ThreatFor(observer, tank) == (damage, false) && expired.Revision != hidden.Revision &&
            SamePerception(hidden, expired) && SamePlan(plan, E4PerceptionLab.PlanMelee(expired, 6)),
            "IA-05 expiração da provocação oculta preserva percepção, alvo e caminho");
        var refocused = E4PerceptionLab.PlanAggro(expired, mage, pursuit.LastSeen, 6);
        check(refocused.AttackTarget == null && refocused.LastSeen == (mage, 1, 3) &&
            refocused.Path.SequenceEqual(plan.Path),
            "IA-05 quando o foco muda, a decisão usa o alvo vigente e descarta a última casa do foco anterior");
    }

    static (Table Table, int Tank, int Observer) CreatePursuit(bool blockReacquisition = false, int attackRange = 2)
    {
        const int tank = 1, observer = 2;
        var table = new Table(new SequenceDice(20, 1, 501, 9000, 3));
        var game = table.Game;
        table.Send("hero", "guerreiro", 4, 2, owner: 8);
        table.Send("monster", "lobo", 3, 3);
        table.Send("tile", nameof(Terrain.Wall), 4, 3);
        if (blockReacquisition) table.Send("tile", nameof(Terrain.Wall), 5, 3);
        game.ConfigureExperimentalThreat();
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(tank, E1Class.Warrior, attributes);
        game.SetE1Attributes(observer, E1Class.Npc, attributes);
        game.ConfigureNumericCombat(observer,
            E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false, new E1Amount(4), new E1Amount(1)),
            range: attackRange);
        game.ConfigureAbilities(tank, new CombatResource(ResourceKind.Rage, 0, 100),
            new AbilityDefinition("provocar", ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false));
        game.ConfigureAbilityEffects(tank, "provocar", new TurnTaunt(blockReacquisition ? 2 : 1));
        game.StartResolvedJournal(new string('0', 64));
        table.Send("begin");
        table.Send("combat");
        table.Send("ability", "provocar", actor: tank, target: observer, owner: 8, master: false);
        return (table, tank, observer);
    }

    static void PursuitAndReacquisition(Action<bool, string> check)
    {
        const int attackRange = 2;
        var (table, tank, observer) = CreatePursuit(attackRange: attackRange);
        var game = table.Game;
        var first = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, null, 1);
        check(first.AttackTarget == tank && first.LastSeen == (tank, 4, 2),
            "IA-05 monstro lembra a casa do provocador quando o observa");

        table.Send("move", actor: tank, x: 5, y: 2, owner: 8, master: false);
        var hidden = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, first.LastSeen, 2);
        table.Send("move", actor: tank, x: 5, y: 3, owner: 8, master: false);
        var changed = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, hidden.LastSeen, 2);
        check(hidden.AttackTarget == null && changed.AttackTarget == null && changed.LastSeen == first.LastSeen &&
            hidden.Path.SequenceEqual(changed.Path) && changed.Path.SequenceEqual(new[] { (3, 2), (4, 2) }),
            "IA-05 deslocamento oculto não atualiza a última casa nem muda o caminho de perseguição");

        table.Send("turn", actor: tank, owner: 8, master: false);
        string hash = game.ResolvedStateHash();
        int revision = game.Revision;
        var observerPosition = game.ObserveMonster(observer).Origin;
        var tankPosition = game.View(0, true).actors.Single(actor => actor.id == tank);
        bool canReach = Math.Max(Math.Abs(observerPosition.X - tankPosition.x),
            Math.Abs(observerPosition.Y - tankPosition.y)) <= attackRange;
        table.Send("attack", actor: observer, target: tank, expected: false);
        check(canReach && game.BasicAvailable && game.View(0, true).turnId == observer &&
            game.ResolvedStateHash() == hash && game.Revision == revision && game.ThreatFor(observer, tank).Forced,
            "IA-05 o executor rejeita ataque sem visão e preserva estado e provocação ativa");

        foreach (var (x, y) in changed.Path)
            table.Send("move", actor: observer, x: x, y: y);
        var visible = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, changed.LastSeen, 1);
        check(visible.AttackTarget == tank && visible.LastSeen == (tank, 5, 3),
            "IA-05 o monstro só atualiza a casa e retoma o ataque quando recupera a visão");
        table.Send("attack", actor: observer, target: visible.AttackTarget.Value);
        var result = game.NumericResults.Single();
        check(result.TargetId == tank && result.HealthLost > 0,
            $"IA-05 o executor aplica o ataque após recuperar a visão e o alcance ({result.Outcome}, {result.HealthLost} PV)");
    }

    static void DetourWithOneStep(Action<bool, string> check)
    {
        const int tank = 1, observer = 2;
        var table = new Table(new FixedDice());
        table.Send("hero", "guerreiro", 3, 3, owner: 8);
        table.Send("monster", "lobo", 2, 2);
        table.Send("tile", nameof(Terrain.Wall), 3, 2);
        var seen = E4PerceptionLab.PlanAggro(table.Game.ObserveMonster(observer), tank, null, 1);
        table.Send("move", actor: tank, x: 4, y: 3, owner: 8, master: false);

        var observation = table.Game.ObserveMonster(observer);
        var detour = E4PerceptionLab.PlanAggro(observation, tank, seen.LastSeen, 1);
        check(observation.Actors.All(actor => actor.Id != tank) &&
            detour.LastSeen == (tank, 3, 3) && detour.AttackTarget == null &&
            detour.Path.SequenceEqual(new[] { (2, 3) }),
            "IA-05 com um passo disponível, a perseguição contorna a quina sem tentar cruzar a diagonal bloqueada");
    }

    static void VisibleOutsideMeleeRange(Action<bool, string> check)
    {
        var (table, tank, observer) = CreatePursuit(attackRange: 1);
        var game = table.Game;
        var first = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, null, 1);
        table.Send("move", actor: tank, x: 3, y: 1, owner: 8, master: false);
        table.Send("turn", actor: tank, owner: 8, master: false);
        var observation = game.ObserveMonster(observer);
        var plan = E4PerceptionLab.PlanAggro(observation, tank, first.LastSeen, 1);
        string hash = game.ResolvedStateHash();
        table.Send("attack", actor: observer, target: tank, expected: false);
        check(observation.Actors.Any(actor => actor.Id == tank && actor.Forced) && game.BasicAvailable &&
            plan.LastSeen == (tank, 3, 1) && plan.AttackTarget == null && plan.Path.Count == 1 &&
            game.ResolvedStateHash() == hash,
            "IA-05 com foco válido e visão, o alvo fora de alcance atualiza a memória, mas o ataque é rejeitado");
    }

    static void WaitAtLastSeen(Action<bool, string> check)
    {
        var (table, tank, observer) = CreatePursuit(blockReacquisition: true);
        var game = table.Game;
        var first = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, null, 2);
        table.Send("move", actor: tank, x: 5, y: 2, owner: 8, master: false);
        table.Send("move", actor: tank, x: 6, y: 2, owner: 8, master: false);
        table.Send("move", actor: tank, x: 6, y: 3, owner: 8, master: false);
        table.Send("turn", actor: tank, owner: 8, master: false);

        var pursuit = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, first.LastSeen, 2);
        foreach (var (x, y) in pursuit.Path)
            table.Send("move", actor: observer, x: x, y: y);
        var arrived = game.ObserveMonster(observer);
        var waiting = E4PerceptionLab.PlanAggro(arrived, tank, pursuit.LastSeen, 2);
        check(arrived.Origin == (4, 2) && arrived.Actors.All(actor => actor.Id != tank) &&
            waiting.AttackTarget == null && waiting.Path.Count == 0 && waiting.LastSeen == (tank, 4, 2),
            "IA-05 na última casa, sem visão, o monstro mantém a memória e espera sem mover ou atacar");

        table.Send("turn", actor: observer);
        check(game.ThreatFor(observer, tank).Forced && game.View(0, true).turnId == tank &&
            game.ObserveMonster(observer).Origin == arrived.Origin && game.NumericResults.Count == 0,
            "IA-05 esperar conserva posição, combate e provocação ainda vigente");

        table.Send("turn", actor: tank, owner: 8, master: false);
        var secondWait = E4PerceptionLab.PlanAggro(game.ObserveMonster(observer), tank, waiting.LastSeen, 2);
        check(game.ThreatFor(observer, tank).Forced && secondWait.LastSeen == waiting.LastSeen &&
            secondWait.AttackTarget == null && secondWait.Path.Count == 0,
            "IA-05 no próximo turno, com foco ainda válido, o monstro continua esperando na última casa");
        table.Send("turn", actor: observer);
        var afterExpiration = game.ObserveMonster(observer);
        var noFocus = E4PerceptionLab.PlanAggro(afterExpiration, null, secondWait.LastSeen, 2);
        check(game.ThreatFor(observer, tank) == (0L, false) && afterExpiration.Origin == arrived.Origin &&
            game.View(0, true).turnId == tank && game.NumericResults.Count == 0 &&
            game.TurnTransitions.Count(e => e.Actor == observer && e.Kind == "provocação" && e.Reason == "expiração") == 1 &&
            noFocus.LastSeen == null && noFocus.AttackTarget == null && noFocus.Path.Count == 0,
            "IA-05 a espera não suspende a expiração normal e a lembrança não substitui um foco encerrado");
    }

    static void AutomaticPursuit(Action<bool, string> check)
    {
        var (table, tank, enemy) = CreatePursuit();
        var game = table.Game;
        table.Send("move", actor: tank, x: 5, y: 2, owner: 8, master: false);
        table.Send("move", actor: tank, x: 5, y: 3, owner: 8, master: false);
        table.Send("turn", actor: tank, owner: 8, master: false);

        var checkpoint = game.CaptureResolvedCheckpoint();
        var prefixCount = game.ResolvedEvents().Count;
        var restored = DungeonGame.RestoreResolved(checkpoint, Array.Empty<byte[]>(), new string('0', 64),
            now: () => 0, dice: new SequenceDice(501, 9000, 3));
        CheckOutsideTurn(table, tank, enemy, check);
        int sequence = 1000;
        var command = new DungeonCommand { action = "runauto", actor = enemy, revision = game.Revision, sequence = sequence };
        bool liveAccepted = game.Apply(0, true, command, out _);
        bool restoredAccepted = restored.Apply(0, true, command, out _);
        check(liveAccepted && restoredAccepted && game.ResolvedStateHash() == restored.ResolvedStateHash() &&
            game.NumericResults.Single().TargetId == tank && restored.NumericResults.Single().TargetId == tank &&
            game.NumericResults.Single().HealthLost > 0 && game.ObserveMonster(enemy).Origin == (4, 2) &&
            game.View(0, true).turnId == tank && !game.ThreatFor(enemy, tank).Forced,
            "IA-02/05 máquina retoma visão e alcance durante a perseguição, ataca o provocador e fecha o turno");
        var reduced = DungeonGame.RestoreResolved(checkpoint, game.ResolvedEvents().Skip(prefixCount),
            new string('0', 64), now: () => 0, expectedStateHash: game.ResolvedStateHash());
        var replay = game.Replay();
        check(replay.ObserveMonster(enemy).Origin == (4, 2) && replay.NumericResults.Single().TargetId == tank &&
            reduced.ObserveMonster(enemy).Origin == (4, 2) && reduced.ResolvedStateHash() == game.ResolvedStateHash() &&
            reduced.NumericResults.Count == 0,
            "IA-05 memória em checkpoint, redução ARQ-08 e replay ARQ-06 preservam perseguição e resultado");
    }

    static void CheckOutsideTurn(Table table, int tank, int enemy, Action<bool, string> check)
    {
        var game = table.Game;
        string hash = game.ResolvedStateHash();
        table.Send("runauto", actor: tank, expected: false);
        table.Send("runauto", actor: enemy, owner: 8, master: false, expected: false);
        check(game.ResolvedStateHash() == hash && game.View(0, true).turnId == enemy,
            "IA-04 despacho fora do turno ou sem autoridade é rejeitado sem mutação");
    }

    static void AutomaticWait(Action<bool, string> check)
    {
        static (Table Table, int Tank, int Enemy) HiddenAt(int x)
        {
            var (table, tank, enemy) = CreatePursuit(blockReacquisition: true);
            table.Send("move", actor: tank, x: 5, y: 2, owner: 8, master: false);
            table.Send("move", actor: tank, x: 6, y: 2, owner: 8, master: false);
            table.Send("move", actor: tank, x: 6, y: 3, owner: 8, master: false);
            table.Send("move", actor: tank, x: x, y: 4, owner: 8, master: false);
            table.Send("turn", actor: tank, owner: 8, master: false);
            return (table, tank, enemy);
        }

        var (first, tank, enemy) = HiddenAt(6);
        var (second, _, _) = HiddenAt(7);
        var game = first.Game;
        check(SamePerception(game.ObserveMonster(enemy), second.Game.ObserveMonster(enemy)),
            "IA-05 variantes de posição oculta produzem a mesma percepção de entrada");
        first.Send("runauto", actor: enemy);
        second.Send("runauto", actor: enemy);
        check(game.ObserveMonster(enemy).Origin == (4, 2) && second.Game.ObserveMonster(enemy).Origin == (4, 2) &&
            game.ThreatFor(enemy, tank).Forced && game.NumericResults.Count == 0 && second.Game.NumericResults.Count == 0,
            "IA-05 posição oculta não muda a perseguição, que termina na última casa vista sem ataque");

        int movements = game.TurnTransitions.Count(e => e.Actor == enemy && e.Kind == "movimento");
        for (int turn = 0; turn < 2; turn++)
        {
            first.Send("turn", actor: tank, owner: 8, master: false);
            first.Send("runauto", actor: enemy);
        }
        check(!game.ThreatFor(enemy, tank).Forced && game.View(0, true).turnId == tank &&
            game.NumericResults.Count == 0 && game.ObserveMonster(enemy).Origin == (4, 2) &&
            game.TurnTransitions.Count(e => e.Actor == enemy && e.Kind == "movimento") == movements,
            "IA-02/05 máquina passa na última casa, a provocação expira e sem foco nem alvo visível passa novamente");
    }

    static void NaturalThreatAndRecovery(Action<bool, string> check)
    {
        const int tank = 1, enemy = 2;
        var table = new Table(new SequenceDice(20, 1, 501, 3, 20, 1));
        var game = table.Game;
        table.Send("hero", "guerreiro", 4, 2, owner: 8);
        table.Send("monster", "lobo", 3, 3);
        table.Send("tile", nameof(Terrain.Wall), 4, 3);
        table.Send("tile", nameof(Terrain.Wall), 5, 3);
        game.ConfigureExperimentalThreat();
        game.ConfigureExperimentalRecovery();
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(tank, E1Class.Warrior, attributes);
        game.SetE1Attributes(enemy, E1Class.Npc, attributes);
        game.ConfigureNumericCombat(tank, E1CombatComponent.WeaponBasic(E1ImpactKind.RangedWeapon, false,
            new E1Amount(4), new E1Amount(1)), range: 3);
        game.ConfigureNumericCombat(enemy, E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false,
            new E1Amount(4), new E1Amount(1)));
        string content = new string('0', 64);
        game.StartResolvedJournal(content);
        byte[] initial = game.CaptureResolvedCheckpoint();
        table.Send("begin");
        table.Send("combat");

        void Hide()
        {
            table.Send("move", actor: tank, x: 5, y: 2, owner: 8, master: false);
            table.Send("move", actor: tank, x: 6, y: 2, owner: 8, master: false);
            table.Send("move", actor: tank, x: 6, y: 3, owner: 8, master: false);
            table.Send("turn", actor: tank, owner: 8, master: false);
        }

        table.Send("attack", actor: tank, target: enemy, owner: 8, master: false);
        Hide();
        var reduced = DungeonGame.RestoreResolved(initial, game.ResolvedEvents(), content, now: () => 0,
            dice: new SequenceDice(), expectedStateHash: game.ResolvedStateHash());
        bool continued = reduced.Apply(0, true, new DungeonCommand
        {
            action = "runauto", actor = enemy, sequence = 1000, revision = reduced.Revision
        }, out _);
        table.Send("runauto", actor: enemy);
        var threat = game.ThreatFor(enemy, tank);
        check(threat.Score > 0 && !threat.Forced && game.ObserveMonster(enemy).Origin == (4, 2) &&
            continued && reduced.ObserveMonster(enemy).Origin == (4, 2) && reduced.NumericResults.Count == 0 &&
            game.NumericResults.All(result => result.SourceId != enemy),
            "IA-02/05 ameaça de dano mantém foco oculto e espera na última casa ao vivo e após redução dos eventos");

        table.Send("hp", actor: tank, value: -100);
        check(game.View(0, true).phase == "derrota" && game.ThreatFor(enemy, tank) == (0L, false),
            "IA-05 derrota encerra o foco e a tabela de ameaça");
        table.Send("recover");
        table.Send("combat");
        Hide();
        table.Send("runauto", actor: enemy);
        var replay = game.Replay();
        check(game.ObserveMonster(enemy).Origin == (3, 3) && replay.ObserveMonster(enemy).Origin == (3, 3) &&
            game.ThreatFor(enemy, tank) == (0L, false) && game.NumericResults.All(result => result.SourceId != enemy),
            "IA-05 recuperação e replay do encontro reiniciado partem sem a lembrança do combate anterior");
    }

    static void ClosedDoorAndControl(Action<bool, string> check)
    {
        const int hero = 1, enemy = 2;
        var table = new Table(new SequenceDice(20, 1, 501, 9000, 3));
        var game = table.Game;
        table.Send("hero", "guerreiro", 4, 2, owner: 8);
        table.Send("monster", "lobo", 2, 2);
        for (int y = 1; y < DungeonGame.Height - 1; y++)
            table.Send("tile", nameof(Terrain.Wall), 3, y);
        table.Send("tile", nameof(Terrain.ClosedDoor), 3, 2);
        game.ConfigureExperimentalThreat();
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(hero, E1Class.Warrior, attributes);
        game.SetE1Attributes(enemy, E1Class.Npc, attributes);
        game.ConfigureNumericCombat(enemy, E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false,
            new E1Amount(4), new E1Amount(1)));
        game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Rage, 0, 100),
            new AbilityDefinition("raiz", ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false),
            new AbilityDefinition("impedir", ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false));
        game.ConfigureAbilityEffects(hero, "raiz", new TurnControl(1, false, false, roots: true));
        game.ConfigureAbilityEffects(hero, "impedir", new TurnControl(1, true, false));
        table.Send("begin");
        table.Send("combat");
        table.Send("turn", actor: hero, owner: 8, master: false);
        table.Send("runauto", actor: enemy);
        check(game.ObserveMonster(enemy).Origin == (2, 2) && game.View(0, true).turnId == hero &&
            game.NumericResults.Count == 0 && !game.TurnTransitions.Any(e => e.Kind == "movimento"),
            "IA-03 porta fechada e parede isolam a rota, e a máquina passa sem cruzar nem atacar");

        table.Send("door", actor: hero, x: 3, y: 2, owner: 8, master: false);
        table.Send("ability", "raiz", actor: hero, target: enemy, owner: 8, master: false);
        table.Send("turn", actor: hero, owner: 8, master: false);
        table.Send("runauto", actor: enemy);
        check(game.ObserveMonster(enemy).Origin == (2, 2) && game.View(0, true).turnId == hero &&
            game.NumericResults.Count == 0, "IA-03/04 raiz impede a aproximação, mesmo com porta aberta e alvo visível");

        table.Send("ability", "impedir", actor: hero, target: enemy, owner: 8, master: false);
        table.Send("turn", actor: hero, owner: 8, master: false);
        table.Send("runauto", actor: enemy, expected: false);
        check(game.NumericResults.Count == 0 &&
            game.TurnTransitions.Any(e => e.Actor == enemy && e.Kind == "encerramento" && e.Reason == "controle"),
            "IA-04 agendador encerra a ativação impedida e recusa despacho fora do turno");

        table.Send("turn", actor: hero, owner: 8, master: false);
        table.Send("runauto", actor: enemy);
        check(game.ObserveMonster(enemy).Origin == (3, 2) && game.NumericResults.Single().TargetId == hero,
            "IA-03 máquina cruza a porta aberta legalmente após o controle e ataca em alcance");
    }
}
