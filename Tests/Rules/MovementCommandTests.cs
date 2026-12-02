using System;
using System.Linq;
using RPGzin.Core;

static class MovementCommandTests
{
    sealed class Table
    {
        public readonly DungeonGame Game;
        int sequence;

        public Table(int[] rolls, E1NumericProfile profile = null)
        {
            Game = new DungeonGame(new SequenceDice(rolls), numericProfile: profile,
                timing: new SchedulerTiming(() => 0, recordReplay: true));
        }

        public DungeonState State => Game.View(0, true);
        public DungeonActor Actor(int id) => State.actors.Single(a => a.id == id);
        public int Hero(ulong owner, int x, int y, string kind = "guerreiro")
        {
            Send("hero", x: x, y: y, choice: kind, sender: owner);
            return State.actors.Single(a => a.owner == owner && !a.monster).id;
        }

        public int Enemy(int x, int y, int group = 1)
        {
            Send("monster", x: x, y: y, choice: "goblin", value: group);
            return State.actors.Single(a => a.monster && a.x == x && a.y == y).id;
        }

        public bool Try(string action, int actor = 0, int x = 0, int y = 0, string choice = null,
            ulong sender = 0, bool master = true, int target = 0, int value = 0)
            => Game.Apply(sender, master, new DungeonCommand { action = action, actor = actor, target = target,
                x = x, y = y, choice = choice, value = value, species = "humano",
                sequence = ++sequence, revision = Game.Revision, commandId = "n4-" + sequence }, out _);

        public void Send(string action, int actor = 0, int x = 0, int y = 0, string choice = null,
            ulong sender = 0, bool master = true, int target = 0, int value = 0)
        {
            if (!Try(action, actor, x, y, choice, sender, master, target, value))
                throw new InvalidOperationException(action + " " + choice);
        }

        public void Start()
        {
            Send("begin");
            Send("combat");
            if (State.turnId != 0) return;
            int first = State.eligible[0];
            ulong owner = Actor(first).owner;
            Send("nominate", first, sender: owner, master: false);
            Send("accept", first, sender: owner, master: false);
        }

        public void Numeric(int id, E1Class kind, bool usesMana = false)
            => Game.SetE1Attributes(id, kind, new E1AttributeInput(0, 0, 0, 0, 0), usesMana);
    }

    static void Split(Action<bool, string> check)
    {
        var f = new Table(new[] { 20, 10, 1 });
        int hero = f.Hero(7, 1, 2), ally = f.Hero(8, 2, 2), enemy = f.Enemy(4, 2);
        f.Numeric(hero, E1Class.Warrior);
        f.Numeric(ally, E1Class.Warrior);
        f.Numeric(enemy, E1Class.Npc);
        f.Send("tile", x: 1, y: 1, choice: "Wall");
        f.Start();
        check(f.Actor(hero).movement == 6 && !f.Try("move", hero, 2, 1, sender: 7, master: false) &&
            !f.Try("move", hero, 2, 2, sender: 7, master: false) && f.Actor(hero).movement == 6,
            "N4 orçamento inicial, quina de terreno e aliado como destino");
        var view = f.Game.View(7, false);
        var visible = view.actors.Single(a => a.id == hero);
        check(PathPreview.Encode(PathPreview.Path(view, visible, 6, 3, 2)) == "2,2;3,2" &&
            !PathPreview.Reachable(view, visible, 6).ContainsKey(2 + 2 * view.width),
            "N4 prévia atravessa aliado sem oferecer sua casa como destino");
        f.Send("path", hero, 3, 2, "2,2;3,2", 7, false);
        check(f.Actor(hero).x == 3 && f.Actor(ally).x == 2 && f.Actor(hero).movement == 4 &&
            !f.Try("move", hero, 4, 3, sender: 7, master: false) &&
            !f.Try("path", hero, 5, 2, "4,2;5,2", 7, false),
            "N4 travessia cobra duas arestas e inimigo bloqueia rota e ortogonal da diagonal");
        f.Send("disengage", hero);
        f.Send("surge", hero);
        check(f.Actor(hero).movement == 4, "N4 ação extra preserva saldo de movimento");
        f.Send("path", hero, 5, 5, "3,3;3,4;4,4;5,5", 7, false);
        check(f.Actor(hero).x == 5 && f.Actor(hero).y == 5 && f.Actor(hero).movement == 0 &&
            !f.Try("move", hero, 5, 6, sender: 7, master: false),
            "N4 rota 2+4 esgota o saldo e diagonal custa um ponto");
    }

    static void LongRoute(Action<bool, string> check)
    {
        var f = new Table(new[] { 20, 1 }, new E1NumericProfile("n4-rota-longa", movementPoints: 7));
        int hero = f.Hero(7, 1, 2);
        int enemy = f.Enemy(10, 2);
        f.Numeric(hero, E1Class.Warrior);
        f.Numeric(enemy, E1Class.Npc);
        f.Start();
        f.Send("path", hero, 8, 2, "2,2;3,2;4,2;5,2;6,2;7,2;8,2");
        check(f.Actor(hero).x == 8 && f.Actor(hero).movement == 0,
            "N4 orçamento configurável admite um comando com sete passos válidos");
    }

    static void Interrupted(Action<bool, string> check)
    {
        var f = new Table(new[] { 20, 10, 1, 20, 1, 1 });
        int hero = f.Hero(7, 1, 2), ally = f.Hero(8, 2, 2), enemy = f.Enemy(2, 1);
        f.Start();
        f.Send("hp", hero, value: -43);
        f.Send("path", hero, 2, 4, "2,2;2,3;2,4");
        var walked = f.Game.TurnTransitions.Where(t => t.Kind == "movimento" && t.Actor == hero).ToArray();
        check(f.Actor(hero).hp == 0 && f.Actor(hero).x == 1 && f.Actor(hero).y == 2 &&
            f.Actor(ally).x == 2 && f.Actor(ally).y == 2 && !f.Actor(enemy).reaction &&
            f.State.damageEvents.Count == 1 && walked.Select(t => t.Reason).SequenceEqual(
                new[] { "1,2 → 2,2 (1)", "2,2 → 2,3 (1)" }),
            "N4 morte durante travessia volta à última casa livre, cobra as duas arestas e aplica uma reação legada");
        var replay = f.Game.Replay();
        check(replay.View(0, true).actors.Select(a => (a.id, a.x, a.y, a.hp)).SequenceEqual(
            f.State.actors.Select(a => (a.id, a.x, a.y, a.hp))) && replay.TurnTransitions
                .Where(t => t.Kind == "movimento").Select(t => t.Reason).SequenceEqual(walked.Select(t => t.Reason)),
            "N4 replay reproduz interrupção, posição final, PV e arestas cobradas");
    }

    static void Controls(Action<bool, string> check)
    {
        var f = new Table(new[] { 20, 1 });
        int hero = f.Hero(7, 1, 2, "mago"), enemy = f.Enemy(2, 2);
        f.Numeric(hero, E1Class.Mage);
        f.Numeric(enemy, E1Class.Npc, usesMana: true);
        AbilityDefinition Skill(string id, bool prepared = false, bool allies = false)
            => new AbilityDefinition(id, ResourceKind.Mana, 1, 4, allies ? AbilityAction.Bonus : AbilityAction.Main,
                prepared, allies);
        f.Game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Mana, 10, 10),
            Skill("prep-fixture", prepared: true), Skill("passo-fixture", allies: true));
        f.Game.ConfigureAbilityEffects(hero, "passo-fixture", new ForcedStep(0, 1));
        f.Game.ConfigureAbilities(enemy, new CombatResource(ResourceKind.Mana, 10, 10),
            Skill("raiz-fixture"), Skill("lento-fixture"));
        f.Game.ConfigureAbilityEffects(enemy, "raiz-fixture",
            new TurnControl(1, false, false, roots: true));
        f.Game.ConfigureAbilityEffects(enemy, "lento-fixture",
            new TurnControl(1, false, false, movementCostMultiplier: new E1Amount(3, 2)));
        f.Start();
        f.Send("ability", hero, target: enemy, choice: "prep-fixture");
        f.Send("ability", hero, target: hero, choice: "passo-fixture");
        check(f.Actor(hero).y == 3 && f.Actor(hero).movement == 6 &&
            f.Game.AbilityEvents.Count(e => e.Ability.Id == "prep-fixture" && e.Stage == AbilityStage.Cancelled) == 1,
            "N4 deslocamento forçado cancela preparação sem consumir saldo");
        f.Send("turn", hero);
        f.Send("ability", enemy, target: hero, choice: "raiz-fixture");
        f.Send("turn", enemy);
        check(f.Actor(hero).rooted && !f.Try("move", hero, 1, 4) && f.Actor(hero).movement == 6,
            "N4 raiz impede deslocamento voluntário sem gastar");
        f.Send("turn", hero);
        f.Send("ability", enemy, target: hero, choice: "lento-fixture");
        f.Send("turn", enemy);
        check(!f.Actor(hero).rooted && f.Actor(hero).movementStepCost == 2 &&
            !f.Try("path", hero, 1, 7, "1,4;1,5;1,6;1,7") && f.Actor(hero).movement == 6,
            "N4 multiplicador 1,5 arredonda cada aresta para dois");
        f.Send("path", hero, 1, 6, "1,4;1,5;1,6");
        check(f.Actor(hero).movement == 0 && f.Actor(hero).y == 6, "N4 custo alterado permite três passos");
    }

    static void Machine(Action<bool, string> check)
    {
        var f = new Table(new[] { 1, 20, 1, 1000, 3 },
            new E1NumericProfile("n4-fixture", movementPoints: 3));
        int hero = f.Hero(7, 5, 2), machine = f.Enemy(1, 2), ally = f.Enemy(2, 2, group: 2);
        f.Numeric(hero, E1Class.Warrior);
        f.Numeric(machine, E1Class.Npc);
        f.Numeric(ally, E1Class.Npc);
        for (int x = 1; x <= 5; x++)
        {
            f.Send("tile", x: x, y: 1, choice: "Wall");
            f.Send("tile", x: x, y: 3, choice: "Wall");
        }
        f.Game.ConfigureNumericCombat(machine, E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false,
            new E1Amount(2), new E1Amount(1)));
        f.Start();
        check(f.Actor(machine).movement == 3, "N4 máquina recebe orçamento configurado");
        f.Send("runauto", machine);
        check(f.Actor(machine).x == 4 && f.Actor(ally).x == 2 && f.Actor(hero).hp == 16 &&
            f.Game.NumericResults.Single().SourceId == machine &&
            f.Game.TurnTransitions.Count(t => t.Actor == machine && t.Kind == "movimento") == 3,
            "N4 máquina usa rota compartilhada através de aliado e resolve o básico numérico");
    }

    public static void Run(Action<bool, string> check)
    {
        Split(check);
        LongRoute(check);
        Interrupted(check);
        Controls(check);
        Machine(check);
    }
}
