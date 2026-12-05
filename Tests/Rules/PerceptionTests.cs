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

        internal Table(IDice dice) => Game = new DungeonGame(dice, timing: new SchedulerTiming(() => 0));

        internal void Send(string action, string choice = null, int x = 0, int y = 0, int actor = 0,
            int value = 0, ulong owner = 0, int target = 0, bool master = true)
        {
            if (!Game.Apply(owner, master, new DungeonCommand { sequence = ++sequence, revision = Game.Revision,
                action = action, choice = choice, x = x, y = y, actor = actor, target = target, value = value,
                species = "humano", commandId = $"ia-05-{sequence}" }, out string error))
                throw new InvalidOperationException($"{action} ({actor}): {error}");
        }
    }

    internal static void Run(Action<bool, string> check)
    {
        GeometryAndMemory(check);
        ThreatAndPrivateIntent(check);
    }

    static bool SamePerception(ActorObservation before, ActorObservation after) =>
        before.ObserverId == after.ObserverId && before.Origin == after.Origin &&
        before.Cells.SequenceEqual(after.Cells) && before.Actors.SequenceEqual(after.Actors);

    static bool SamePlan(LabMeleePlan before, LabMeleePlan after) =>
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

        table.Send("turn", actor: tank, owner: 8, master: false);
        table.Send("turn", actor: observer);
        var expired = game.ObserveMonster(observer);
        check(game.ThreatFor(observer, tank) == (damage, false) && expired.Revision != hidden.Revision &&
            SamePerception(hidden, expired) && SamePlan(plan, E4PerceptionLab.PlanMelee(expired, 6)),
            "IA-05 expiração da provocação oculta preserva percepção, alvo e caminho");
    }
}
