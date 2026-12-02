using System;
using System.Linq;
using RPGzin.Core;

static class OpeningTests
{
    sealed class Fixture
    {
        // Enemy outranks both heroes. Remaining values make basic attacks miss.
        public readonly DungeonGame Game;
        public readonly int Hero, Enemy, Ally;
        int sequence;

        public Fixture(bool twoHeroes = false, int current = 10)
        {
            Game = new DungeonGame(twoHeroes ? new SequenceDice(3, 5, 19, 1) : new SequenceDice(3, 19, 1));
            Require(Send("hero", sender: 7, choice: "guerreiro"), "herói da fixture");
            if (twoHeroes) Require(Send("hero", sender: 8, choice: "mago"), "aliado da fixture");
            Require(Send("monster", choice: "goblin", x: 1, y: 2), "inimigo da fixture");
            var actors = State.actors;
            Hero = actors.Single(a => a.owner == 7).id;
            Ally = twoHeroes ? actors.Single(a => a.owner == 8).id : 0;
            Enemy = actors.Single(a => a.monster).id;
            Game.ConfigureAbilities(Hero, new CombatResource(ResourceKind.Mana, current, 10),
                Spell("principal", AbilityAction.Main), Spell("bônus", AbilityAction.Bonus),
                Spell("preparada", AbilityAction.Main, prepared: true),
                Spell("golpe", AbilityAction.Main, replacesBasic: true),
                Spell("aliada", AbilityAction.Main, targetsAllies: true));
            Require(Send("begin"), "exploração da fixture");
        }

        static AbilityDefinition Spell(string id, AbilityAction action, bool prepared = false,
            bool replacesBasic = false, bool targetsAllies = false) =>
            new AbilityDefinition(id, ResourceKind.Mana, 2, 3, action, prepared, targetsAllies, replacesBasic);

        public DungeonState State => Game.View(0, true);
        public DungeonActor Actor => State.actors.Single(a => a.id == Hero);
        public int Mana => Game.TryGetResource(Hero, out var resource) ? resource.Current : -1;
        public bool Send(string action, int actor = 0, int target = 0, ulong sender = 0,
            string choice = "", int x = 0, int y = 0, string id = null)
        {
            var command = new DungeonCommand { action = action, actor = actor, target = target,
                choice = choice, species = "humano", x = x, y = y, sequence = ++sequence,
                revision = Game.Revision, commandId = id ?? "abertura-" + sequence };
            return Game.Apply(sender, sender == 0, command, out _);
        }

        public bool Cast(string id, string commandId = null) =>
            Send("ability", Hero, Enemy, 7, id, id: commandId);
        public bool Attack() => Send("attack", Hero, Enemy, 7);
        public void Pass(int actor) => Require(Send("turn", actor), "passagem do ator " + actor);
    }

    static void Require(bool valid, string message)
    {
        if (!valid) throw new Exception(message);
    }

    public static void Run() => Run(Require);

    public static void Run(Action<bool, string> check)
    {
        var race = new Fixture();
        int revision = race.Game.Revision;
        var detect = new DungeonCommand {sequence = 100, revision = revision, action = "detect", actor = race.Enemy, target = race.Hero};
        var cast = new DungeonCommand {sequence = 100, revision = revision, commandId = "inaugural", action = "ability",
            actor = race.Hero, target = race.Enemy, choice = "bônus"};
        bool detected = false, started = false;
        System.Threading.Tasks.Parallel.Invoke(() => detected = race.Game.Apply(0, true, detect, out _),
            () => started = race.Game.Apply(7, false, cast, out _));
        check(detected != started && race.State.encounters == 1 && race.State.revision == revision + 1 &&
            race.State.turnId == (started ? race.Hero : race.Enemy) && race.Mana == (started ? 8 : 10),
            "detecção e habilidade concorrentes produzem uma abertura com custo do vencedor");

        var poor = new Fixture(current: 1);
        var before = poor.Game.Revision;
        check(!poor.Cast("principal") && poor.State.phase == "exploração" && poor.State.encounters == 0 &&
            poor.Game.Revision == before && poor.Mana == 1 && poor.Game.AbilityEvents.Count == 0,
            "início inválido não abre combate nem cobra");
        var bonus = new Fixture(twoHeroes: true);
        check(!bonus.Send("ability", bonus.Hero, bonus.Ally, 7, "aliada") && bonus.State.phase == "exploração",
            "habilidade aliada não dispara abertura hostil");
        check(bonus.Cast("bônus", "inaugural") && bonus.State.turnId == bonus.Hero && bonus.State.round == 1 &&
            bonus.Actor.action && !bonus.Actor.bonus && bonus.Mana == 8 && !bonus.Attack(),
            "inaugural bônus preserva principal sem conceder básico");
        before = bonus.Game.Revision;
        check(!bonus.Cast("bônus", "inaugural") && !bonus.Send("combat") &&
            bonus.Game.Revision == before && bonus.Mana == 8 && bonus.Game.AbilityEvents.Count == 2,
            "reentrega e detecção posterior não abrem novo combate");
        check(bonus.Cast("principal") && !bonus.Actor.action && bonus.Mana == 6,
            "orçamento principal restante pode ser usado na excepcional");
        bonus.Pass(bonus.Hero);
        check(bonus.State.turnId == bonus.Enemy && bonus.State.round == 1, "aliado não acompanha o iniciador");
        bonus.Pass(bonus.Enemy);
        check(bonus.State.turnId == bonus.Ally && bonus.State.round == 1, "aliado ocupa sua posição natural");
        bonus.Pass(bonus.Ally);
        check(bonus.State.turnId == bonus.Enemy && bonus.State.round == 2, "a vaga inaugural não se repete");

        var prep = new Fixture();
        check(prep.Cast("preparada") && !prep.Actor.action && prep.Actor.bonus && prep.Mana == 8 &&
            prep.Game.AbilityEvents.Count == 1 && !prep.Attack(), "abertura preparada cobra principal e recurso");
        check(prep.Cast("bônus") && prep.Game.AbilityEvents[2].Stage == AbilityStage.Completed,
            "bônus instantânea pode gastar o restante durante preparação");
        prep.Pass(prep.Hero);
        prep.Pass(prep.Enemy);
        check(prep.State.round == 2 && prep.State.turnId == prep.Enemy && prep.Game.AbilityEvents.Count == 3,
            "preparação espera o próximo turno regular próprio");
        prep.Pass(prep.Enemy);
        check(prep.State.turnId == prep.Hero && prep.Actor.action && prep.Game.AbilityEvents.Count == 4 &&
            prep.Game.AbilityEvents[3].Ability.Id == "preparada" && prep.Game.AbilityEvents[3].Stage == AbilityStage.Completed && prep.Cast("principal") &&
            prep.Attack() && !prep.Attack(), "conclusão preserva a principal e um único básico regular");

        var replacement = new Fixture();
        Require(replacement.Send("combat"), "abertura por detecção");
        replacement.Pass(replacement.Enemy);
        check(replacement.Cast("golpe") && !replacement.Attack() && replacement.Send("surge", replacement.Hero) &&
            !replacement.Attack(), "habilidade que incorpora o golpe consome a oportunidade única mesmo com surto");
        replacement.Pass(replacement.Hero);
        replacement.Pass(replacement.Enemy);
        check(replacement.Attack() && !replacement.Cast("golpe") && replacement.Cast("preparada") &&
            !replacement.Attack(), "um básico já usado impede habilidade substitutiva");
    }
}
