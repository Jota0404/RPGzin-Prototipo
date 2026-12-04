using System;
using System.Linq;
using RPGzin.Core;

static class RecoveryTests
{
    public static void Run(Action<bool, string> check)
    {
        Wipe(check);
        RetreatAndRevival(check);
    }

    static void Wipe(Action<bool, string> check)
    {
        const int hero = 1, completed = 2, unfinished = 3;
        const string skill = "recuperação-fixture";
        var dice = new SequenceDice(20, 1, 20, 1, 1, 3, 20, 1);
        var game = new DungeonGame(dice, timing: new SchedulerTiming(() => 0, recordReplay: true));
        int sequence = 0;
        DungeonCommand Command(string action, int actor = 0, int target = 0, string choice = null, int value = 0,
            int x = 0, int y = 0) => new DungeonCommand { action = action, actor = actor, target = target, choice = choice,
                value = value, x = x, y = y, species = "elfo", commandId = $"retomada-{++sequence}", sequence = sequence,
                revision = game.Revision };

        void Send(DungeonCommand command, ulong sender = 0)
        {
            if (!game.Apply(sender, sender == 0, command, out string error))
                throw new InvalidOperationException($"{command.action}: {error}");
        }

        DungeonActor Actor(int id) => game.View(0, true).actors.Single(a => a.id == id);
        bool DoorIs(string kind) => game.View(0, true).tiles.Any(t => t.x == 2 && t.y == 3 && t.kind == kind);
        int Mana() => game.TryGetResource(hero, out var resource) ? resource.Current : -1;

        Send(Command("hero", choice: "mago"), 7);
        Send(Command("monster", choice: "lobo", x: 2, y: 1, value: 1));
        Send(Command("monster", choice: "lobo", x: 4, y: 1, value: 2));
        Send(Command("tile", choice: "ClosedDoor", x: 2, y: 3));
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(hero, E1Class.Mage, attributes);
        game.SetE1Attributes(completed, E1Class.Npc, attributes);
        game.SetE1Attributes(unfinished, E1Class.Npc, attributes);
        game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Mana, 10, 10),
            new AbilityDefinition(skill, ResourceKind.Mana, 4, 4, AbilityAction.Main, false, false));
        game.ConfigureAbilityEffects(hero, skill, new NumericImpact(new E1CombatComponent(
            E1ImpactKind.Physical, false, new E1Magnitude(new E1Amount(6)))));
        game.ConfigureAbilityClock(hero, skill, 2);
        game.ConfigureExperimentalRecovery();

        var resolved = new ResolvedJournalTests.Proof(game);
        Send(Command("begin"));
        Send(Command("move", hero, x: 1, y: 2), 7);
        Send(Command("move", hero, x: 2, y: 2), 7);
        Send(Command("combat"));
        Send(Command("hp", completed, value: -100));
        check(game.RewardedEncounters.SequenceEqual(new[] { 1 }) && Actor(completed).hp == 0 && DoorIs("ClosedDoor"),
            "REG-08 primeira vitória cria checkpoint e uma recompensa");

        Send(Command("door", hero, x: 2, y: 3), 7);
        Send(Command("move", hero, x: 3, y: 2), 7);
        Send(Command("combat"));
        Send(Command("ability", hero, unfinished, skill), 7);
        Send(Command("hp", hero, value: -100));
        check(game.View(0, true).phase == "derrota" && Actor(hero).hp == 0 && Actor(unfinished).hp == 14 &&
            Mana() == 6 && game.CooldownRemaining(hero, skill) == 2 && DoorIs("OpenDoor"),
            "REG-08 derrota mantém evidência do encontro inacabado até a retomada");
        check(!game.Apply(7, false, Command("recover"), out _) && Actor(hero).hp == 0,
            "REG-08 jogador não executa recuperação autoritativa");

        int defeatedRevision = game.Revision;
        check(!game.Apply(0, true, Command("hp", hero, value: 1), out _) &&
            Actor(hero).hp == 0 && game.Revision == defeatedRevision && game.View(0, true).phase == "derrota",
            "REG-08 ajuste de PV não ressuscita um personagem na retomada experimental");

        var midpoint = resolved.Checkpoint();
        var recover = Command("recover");
        Send(recover);
        var board = game.View(0, true);
        check(board.phase == "exploração" && board.encounters == 1 && board.turnId == 0 && Actor(completed).hp == 0 &&
            Actor(unfinished).hp == 20 && Actor(hero).hp == 20 && (Actor(hero).x, Actor(hero).y) == (2, 2) &&
            DoorIs("ClosedDoor") && Mana() == 10 && game.CooldownRemaining(hero, skill) == 0,
            "REG-08 retorna a posição e mapa do checkpoint, mantém vitória e reinicia combate e recursos perdidos");

        recover.sequence += 100;
        recover.revision = game.Revision;
        check(!game.Apply(0, true, recover, out _) && !game.Apply(0, true, Command("recover"), out _) &&
            game.RewardedEncounters.SequenceEqual(new[] { 1 }),
            "REG-08 retomada repetida conserva estado e recompensa");

        Send(Command("combat"));
        check(game.View(0, true).encounters == 2 && game.TryGetCombatNumericProfile(2, out _),
            "REG-08 pode iniciar novamente o segundo combate numérico");
        Send(Command("hp", unfinished, value: -100));
        resolved.Verify(midpoint, fork => fork.RewardedEncounters.SequenceEqual(new[] { 1, 2 }) &&
            fork.View(0, true).actors.Count(a => a.monster && a.hp == 0) == 2 &&
            fork.View(0, true).actors.Single(a => a.id == hero).hp == 20 &&
            fork.TryGetResource(hero, out var balance) && balance.Current == 10 &&
            fork.View(0, true).tiles.Any(t => t.x == 2 && t.y == 3 && t.kind == "ClosedDoor"),
            check, "derrota, checkpoint interno, mapa, mana e recompensas únicas");
        var replay = game.Replay();
        check(game.RewardedEncounters.SequenceEqual(new[] { 1, 2 }) &&
            replay.RewardedEncounters.SequenceEqual(game.RewardedEncounters) &&
            replay.View(0, true).actors.Select(a => (a.id, a.x, a.y, a.hp))
                .SequenceEqual(game.View(0, true).actors.Select(a => (a.id, a.x, a.y, a.hp))),
            "REG-08 segunda vitória e reaplicação registram cada recompensa uma vez");
    }

    static void RetreatAndRevival(Action<bool, string> check)
    {
        const int caster = 1, ally = 2, completed = 3, unfinished = 4;
        const string strike = "fuga-impacto", totem = "fuga-totem", root = "fuga-raiz";
        var game = new DungeonGame(new SequenceDice(20, 18, 1, 20, 18, 1, 1, 3, 20, 18, 1),
            timing: new SchedulerTiming(() => 0, recordReplay: true));
        int sequence = 0;
        DungeonCommand Command(string action, int actor = 0, int target = 0, string choice = null, int value = 0,
            int x = 0, int y = 0) => new DungeonCommand { action = action, actor = actor, target = target,
                x = x, y = y, choice = choice, value = value, species = "elfo", revision = game.Revision,
                sequence = ++sequence, commandId = $"fuga-{sequence}" };

        bool Apply(DungeonCommand command, ulong sender = 0) => game.Apply(sender, sender == 0, command, out _);

        void Send(DungeonCommand command, ulong sender = 0)
        {
            if (!game.Apply(sender, sender == 0, command, out string error))
                throw new InvalidOperationException($"{command.action}: {error}");
        }

        DungeonActor Actor(DungeonGame source, int actor) => source.View(0, true).actors.Single(unit => unit.id == actor);
        int Mana(DungeonGame source) => source.TryGetResource(caster, out var resource) ? resource.Current : -1;

        Send(Command("hero", choice: "mago"), 1);
        Send(Command("hero", choice: "guerreiro"), 2);
        Send(Command("monster", choice: "lobo", x: 3, y: 2, value: 1));
        Send(Command("monster", choice: "lobo", x: 4, y: 1, value: 2));
        Send(Command("spawn", x: 1, y: 2));
        var attributes = new E1AttributeInput(0, 0, 1, 0, 0);
        game.SetE1Attributes(caster, E1Class.Shaman, attributes);
        game.SetE1Attributes(ally, E1Class.Warrior, attributes);
        game.SetE1Attributes(completed, E1Class.Npc, attributes);
        game.SetE1Attributes(unfinished, E1Class.Npc, attributes);
        game.ConfigureAbilities(caster, new CombatResource(ResourceKind.Mana, 10, 10),
            new AbilityDefinition(strike, ResourceKind.Mana, 2, 4, AbilityAction.Main, false, false),
            new AbilityDefinition(totem, ResourceKind.Mana, 1, 0, AbilityAction.Bonus, false, true),
            new AbilityDefinition(root, ResourceKind.Mana, 0, 4, AbilityAction.Main, false, false));
        game.ConfigureAbilityClock(caster, strike, 2);
        game.ConfigureAbilityEffects(caster, strike, new NumericImpact(new E1CombatComponent(E1ImpactKind.Physical,
            false, new E1Magnitude(new E1Amount(4)))));
        game.ConfigureAbilityEffects(caster, totem, new PlaceTotem(TotemElement.Fire, 2, 2, 2,
            new E1CombatComponent(E1ImpactKind.Physical, false, new E1Magnitude(new E1Amount(2)), E1Delivery.Pulse)));
        game.ConfigureAbilityEffects(caster, root, new TurnControl(2, false, false, roots: true));
        game.ConfigureExperimentalRecovery();
        var resolved = new ResolvedJournalTests.Proof(game);

        Send(Command("begin"));
        Send(Command("combat"));
        Send(Command("hp", completed, value: -100));
        int unfinishedCheckpointHp = Actor(game, unfinished).hp;
        Send(Command("move", ally, x: 3, y: 1), 2);
        Send(Command("combat"));
        Send(Command("nominate", caster), 1);
        Send(Command("accept", caster), 1);
        check(!Apply(Command("flee")), "REG-08 fuga rejeita grupo com sobrevivente fora da saída");
        Send(Command("ability", caster, caster, totem), 1);
        Send(Command("ability", caster, unfinished, strike), 1);
        Send(Command("hp", caster, value: -3));
        Send(Command("hp", ally, value: -100));
        check(!Apply(Command("revive", caster, ally), 1) && !Apply(Command("flee"), 1) &&
            game.FieldTotems.Count == 1 && Actor(game, unfinished).hp < Actor(game, unfinished).maxHp,
            "REG-08 combate recusa ressurreição e fuga sem autoridade");
        var midpoint = resolved.Checkpoint();
        int priorHealth = Actor(game, caster).hp;
        var flee = Command("flee");
        Send(flee);
        check(game.View(0, true).phase == "exploração" && game.View(0, true).encounters == 1 &&
            Actor(game, completed).hp == 0 && Actor(game, unfinished).hp == unfinishedCheckpointHp &&
            Actor(game, caster).hp == priorHealth && Actor(game, ally).hp == 0 && Mana(game) == 7 &&
            game.CooldownRemaining(caster, strike) == 2 && game.FieldTotems.Count == 0 &&
            game.RewardedEncounters.SequenceEqual(new[] { 1 }),
            "REG-08 fuga limpa o encontro abandonado e preserva morte, PV, mana, recarga e recompensa anterior");
        flee.sequence = ++sequence;
        flee.revision = game.Revision;
        check(!Apply(flee) && !Apply(Command("revive", caster, ally), 2),
            "REG-08 replay da fuga e comando de ressurreição por identidade alheia são rejeitados");

        var revive = Command("revive", caster, ally);
        Send(revive, 1);
        revive.sequence = ++sequence;
        revive.revision = game.Revision;
        check(Actor(game, ally).hp == (Actor(game, ally).maxHp + 3) / 4 && Mana(game) == 4 &&
            !Apply(revive, 1) && !Apply(Command("revive", caster, ally), 1) && Mana(game) == 4,
            "REG-08 ressurreição local recupera um quarto dos PV e cobra mana uma vez");
        resolved.Verify(midpoint, fork => Actor(fork, ally).hp == Actor(game, ally).hp &&
            Mana(fork) == 4 && fork.CooldownRemaining(caster, strike) == 2 && fork.FieldTotems.Count == 0 &&
            fork.RewardedEncounters.SequenceEqual(new[] { 1 }), check, "fuga e ressurreição preservam recursos e recompensa");

        Send(Command("combat"));
        Send(Command("nominate", caster), 1);
        Send(Command("accept", caster), 1);
        Send(Command("ability", caster, caster, totem), 1);
        Send(Command("ability", caster, unfinished, root), 1);
        check(game.FieldTotems.Count == 1 && Actor(game, unfinished).rooted,
            "REG-08 novo encontro tem totem e efeito de controle ativos antes do wipe");
        Send(Command("hp", ally, value: -100));
        Send(Command("hp", caster, value: -100));
        check(game.View(0, true).phase == "derrota" && game.FieldTotems.Count == 0 && !Actor(game, unfinished).rooted,
            "REG-08 wipe encerra totem e controle ativos");
        Send(Command("recover"));
        resolved.Verify(midpoint, fork => Actor(fork, caster).hp == Actor(fork, caster).maxHp &&
            Mana(fork) == 10 && Actor(fork, ally).hp == Actor(fork, ally).maxHp &&
            fork.CooldownRemaining(caster, strike) == 0 && fork.RewardedEncounters.SequenceEqual(new[] { 1 }),
            check, "wipe após fuga e ressurreição conserva o checkpoint e limpa recursos transitórios");
    }

}
