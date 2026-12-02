using System;
using System.Collections.Generic;
using System.Linq;
using RPGzin.Core;

static class NumericStatsTests
{
    sealed class Table
    {
        public readonly DungeonGame Game;
        public readonly int Hero, Enemy;
        int sequence;

        public Table(IDice dice, E1NumericProfile profile = null, string heroClass = "mago")
        {
            Game = new DungeonGame(dice, timing: new SchedulerTiming(() => 0, recordReplay: true), numericProfile: profile);
            Send("hero", sender: 7, choice: heroClass);
            Send("monster", x: 2, y: 1, choice: "goblin");
            Hero = State.actors.Single(actor => !actor.monster).id;
            Enemy = State.actors.Single(actor => actor.monster).id;
        }

        public DungeonState State => Game.View(0, true);
        public DungeonActor Actor(int id) => State.actors.Single(actor => actor.id == id);
        public CombatResource Mana => Game.TryGetResource(Hero, out var resource) ? resource : throw new Exception("Mana");
        public void Start() { Send("begin"); Send("combat"); }
        public void Pass() => Send("turn", State.turnId);

        public void Send(string action, int actor = 0, string choice = null, int target = 0,
            int x = 0, int y = 0, int value = 0, ulong sender = 0)
        {
            var command = new DungeonCommand { action = action, actor = actor, choice = choice, target = target,
                x = x, y = y, value = value, species = "humano", sequence = ++sequence, revision = Game.Revision,
                commandId = "numeric-" + sequence };
            if (!Game.Apply(sender, sender == 0, command, out var error)) throw new Exception(action + ": " + error);
        }
    }

    static bool Rejects<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return true; }
        return false;
    }

    static void Conversion(Action<bool, string> check)
    {
        var profile = E1NumericProfile.Experimental;
        var paladinInput = new E1AttributeInput(40, 30, 35, 20, 40,
            equipmentArmor: 240, canBlockWithShield: true, shieldBlockValue: 3);
        var stats = profile.Derive(E1Class.Paladin, paladinInput);
        check(stats.AttackPower == 80 && stats.Armor == 300 && stats.BlockValue == 5 &&
            stats.MaxHealth == 90 && stats.MaxMana == 50 && stats.ManaRegen == 3 &&
            stats.InitiativeBonus == 3 && stats.PreparationBonus == 3 &&
            stats.RequestedDodge == 650 && stats.RequestedPhysicalCritical == 650 && stats.RequestedSpellCritical == 600,
            "N1 reproduz integralmente o exemplo do paladino da seção 7");

        var warrior = profile.Derive(E1Class.Warrior, paladinInput);
        check(warrior.AttackPower == 80 && !warrior.UsesMana && warrior.MaxMana == 0 && warrior.ManaRegen == 0 &&
            profile.Derive(E1Class.Shaman, paladinInput).AttackPower == 80 &&
            profile.Derive(E1Class.Mage, paladinInput).AttackPower == 40 &&
            !profile.Derive(E1Class.Npc, paladinInput).UsesMana &&
            profile.Derive(E1Class.Npc, paladinInput, npcUsesMana: true).MaxMana == 50,
            "N1 diferencia classes e exige que o NPC declare uso de mana");

        var overrides = new Dictionary<E1Class, E1ClassCoefficients> {
            [E1Class.Paladin] = new E1ClassCoefficients(attackPowerPerStrength: 3, manaRegenBase: 2, dodgePerAgility: 7)
        };
        var calibrated = new E1NumericProfile("e1-num-0-teste", overrides);
        overrides[E1Class.Paladin] = new E1ClassCoefficients(attackPowerPerStrength: 8);
        var adjusted = calibrated.Derive(E1Class.Paladin, paladinInput);
        check(adjusted.AttackPower == 120 && adjusted.ManaRegen == 4 && adjusted.RequestedDodge == 710 &&
            calibrated.Derive(E1Class.Shaman, paladinInput).AttackPower == 80 &&
            calibrated.Derive(E1Class.Mage, paladinInput).AttackPower == 40,
            "N1 calibra classes independentemente e congela os coeficientes de entrada");

        var modifiers = new E1AttributeInput(1, 1, 0, 1, 19, armorEffects: -500, shieldBlockValue: 99,
            extraAttackPower: 5, spellPower: 12, healingPower: 15, dodgeBonus: -1000, physicalCriticalBonus: 10000);
        stats = profile.Derive(E1Class.Mage, modifiers);
        check(stats.AttackPower == 6 && stats.Armor == 0 && stats.BlockValue == 0 && stats.ManaRegen == 1 &&
            stats.RequestedDodge == -495 && stats.RequestedPhysicalCritical == 10505 &&
            modifiers.SpellPower == 12 && modifiers.HealingPower == 15,
            "N1 aplica efeitos assinados, arredondamento e elegibilidade do escudo aos derivados");
        check(Rejects<ArgumentOutOfRangeException>(() => new E1ClassCoefficients(spiritPerManaRegen: 0)) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1ClassCoefficients(armorPerAgility: -1)) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1ClassCoefficients(healthBase: 0)) &&
            Rejects<ArgumentException>(() => new E1NumericProfile(" ")) &&
            Rejects<ArgumentException>(() => new E1NumericProfile(profile.Id, overrides)) &&
            Rejects<ArgumentOutOfRangeException>(() => profile.Derive(E1Class.Paladin, default)) &&
            Rejects<ArgumentOutOfRangeException>(() => profile.Derive(E1Class.Paladin, new E1AttributeInput(0, 0, 0, 0, -1))) &&
            Rejects<ArgumentOutOfRangeException>(() => profile.Derive(E1Class.Warrior, paladinInput, npcUsesMana: true)),
            "N1 recusa coeficientes, versão, nível, atributos e flags inválidos");

        var unsafeD20 = new E1NumericProfile("d20-teste", new Dictionary<E1Class, E1ClassCoefficients> {
            [E1Class.Warrior] = new E1ClassCoefficients(armorPerAgility: 0, agilityPerInitiative: 1)
        });
        check(Rejects<OverflowException>(() => unsafeD20.Derive(E1Class.Warrior, new E1AttributeInput(0, int.MaxValue, 0, 0, 0))) &&
            Rejects<OverflowException>(() => profile.Derive(E1Class.Warrior, new E1AttributeInput(int.MaxValue, 0, 0, 0, 0))) &&
            Rejects<OverflowException>(() => profile.Derive(E1Class.Mage, new E1AttributeInput(0, 0, 0, int.MaxValue, 0))) &&
            profile.Derive(E1Class.Warrior, new E1AttributeInput(0, int.MaxValue / 2, 0, 0, 0)).RequestedDodge > int.MaxValue,
            "N1 detecta overflow de dados, AP e mana e mantém chances brutas em 64 bits");
    }

    static void Pools(Action<bool, string> check)
    {
        var table = new Table(new SequenceDice());
        var game = table.Game;
        int hero = table.Hero;
        int initialHp = table.Actor(hero).hp;
        check(!game.TryGetE1Attributes(hero, out _, out _), "N1 exige atribuição explícita da ficha");
        game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Mana, 30, 40));
        game.SetE1Attributes(hero, E1Class.Mage, new E1AttributeInput(0, 0, 35, 20, 0));
        check(table.Actor(hero).maxHp == 90 && table.Actor(hero).hp == initialHp &&
            table.Mana.Maximum == 50 && table.Mana.Current == 30,
            "N1 aumenta máximos sem repor PV ou mana");

        game.SetE1Attributes(hero, E1Class.Mage, new E1AttributeInput(0, 0, 0, 0, 0));
        check(table.Actor(hero).hp == 20 && table.Actor(hero).maxHp == 20 &&
            table.Mana.Maximum == 10 && table.Mana.Current == 10,
            "N1 reduz os saldos ao novo máximo");
        int revision = game.Revision;
        check(Rejects<OverflowException>(() => game.SetE1Attributes(hero, E1Class.Mage,
                new E1AttributeInput(0, 3, 0, int.MaxValue, 0))) &&
            Rejects<ArgumentOutOfRangeException>(() => game.SetE1Attributes(hero, E1Class.Mage,
                new E1AttributeInput(0, 0, -1, 0, 0))) &&
            Rejects<ArgumentException>(() => game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Mana, 5, 20))) &&
            game.Revision == revision && game.TryGetE1Attributes(hero, out var input, out var stats) && input.Agility == 0 &&
            stats.MaxHealth == 20 && table.Actor(hero).hp == 20 && table.Mana.Current == 10,
            "N1 rejeita entrada e recurso incompatíveis sem mutação parcial");

        table.Send("hp", hero, value: -20);
        game.SetE1Attributes(hero, E1Class.Mage, new E1AttributeInput(0, 0, 35, 20, 0));
        check(table.Actor(hero).hp == 0 && table.Actor(hero).maxHp == 90 &&
            table.Mana.Current == 10 && table.Mana.Maximum == 50,
            "N1 mantém morto com zero PV ao alterar máximo");

        var warrior = new Table(new SequenceDice(), heroClass: "guerreiro");
        warrior.Game.SetE1Attributes(warrior.Hero, E1Class.Warrior, new E1AttributeInput(0, 0, 0, 30, 30));
        check(!warrior.Game.TryGetResource(warrior.Hero, out _) &&
            Rejects<ArgumentException>(() => warrior.Game.ConfigureAbilities(warrior.Hero, new CombatResource(ResourceKind.Mana, 0, 0))),
            "N1 não concede mana ao guerreiro");
        warrior.Game.ConfigureAbilities(warrior.Hero, new CombatResource(ResourceKind.Rage, 4, 10));
        warrior.Game.SetE1Attributes(warrior.Hero, E1Class.Warrior, new E1AttributeInput(0, 0, 10, 30, 30));
        check(warrior.Game.TryGetResource(warrior.Hero, out var rage) && rage.Kind == ResourceKind.Rage && rage.Current == 4,
            "N1 deixa o saldo de raiva sob as regras existentes");
    }

    static void Initiative(Action<bool, string> check)
    {
        var overrides = new Dictionary<E1Class, E1ClassCoefficients> {
            [E1Class.Mage] = new E1ClassCoefficients(attackPowerPerStrength: 3)
        };
        var profile = new E1NumericProfile("e1-num-iniciativa-teste", overrides);
        var table = new Table(new SequenceDice(12, 12, 12), profile);
        var game = table.Game;
        table.Send("monster", choice: "lobo", x: 3, y: 1, value: 2);
        int late = table.State.actors.Single(actor => actor.encounter == 2).id;
        table.Send("auto", table.Enemy);
        table.Send("auto", late);
        table.Send("surprise", table.Hero);
        game.SetE1Attributes(table.Hero, E1Class.Mage, new E1AttributeInput(0, 30, 10, 0, 0));
        game.SetE1Attributes(table.Enemy, E1Class.Npc, new E1AttributeInput(0, 39, 0, 0, 0));
        game.SetE1Attributes(late, E1Class.Npc, new E1AttributeInput(0, 35, 0, 0, 0));
        table.Start();

        check(table.State.turnId == table.Enemy && table.Actor(table.Enemy).initiative == 15 &&
            table.Actor(table.Hero).initiative == 15,
            "N1 usa Agilidade bruta no empate, sem herdar desvantagem legada");
        game.SetE1Attributes(table.Enemy, E1Class.Npc, new E1AttributeInput(0, 0, 0, 0, 0));
        overrides[E1Class.Mage] = new E1ClassCoefficients(attackPowerPerStrength: 10);
        game.SetE1Attributes(table.Hero, E1Class.Mage, new E1AttributeInput(5, 100, 10, 0, 0));
        table.Send("joincombat", late);
        table.Pass();
        check(table.State.turnId == table.Hero && table.Actor(table.Hero).initiative == 15,
            "N1 preserva iniciativa do participante após alterar atributos");
        table.Pass();
        check(table.State.round == 2 && table.State.eligible.SequenceEqual(new[] { table.Enemy, late }),
            "N1 compara o ingressante com a Agilidade fotografada na entrada");

        var replay = game.Replay();
        check(game.TryGetCombatNumericProfile(1, out var recordedProfile) &&
            replay.TryGetCombatNumericProfile(1, out var replayProfile) && recordedProfile.Id == profile.Id &&
            ReferenceEquals(recordedProfile, profile) && ReferenceEquals(recordedProfile, replayProfile) &&
            replay.View(0, true).eligible.SequenceEqual(table.State.eligible) &&
            replay.TryGetE1Attributes(table.Hero, out var input, out var stats) && input.Agility == 100 && stats.InitiativeBonus == 10 && stats.AttackPower == 15,
            "N1 reproduz perfil calibrado, valores vigentes e iniciativa original no replay");
    }

    static void MapUndo(Action<bool, string> check)
    {
        var table = new Table(new SequenceDice());
        table.Send("monster", choice: "lobo", x: 3, y: 1);
        var input = new E1AttributeInput(0, 0, 20, 0, 0);
        table.Game.SetE1Attributes(table.Enemy, E1Class.Npc, input);
        table.Send("undo");
        check(table.Actor(table.Enemy).maxHp == 60 && table.Actor(table.Enemy).hp == 18 &&
            table.Game.TryGetE1Attributes(table.Enemy, out _, out var stats) && stats.MaxHealth == 60,
            "N1 mantém ficha e máximos consistentes ao desfazer uma edição do mapa");
    }

    static void TurnClocks(Action<bool, string> check)
    {
        var table = new Table(new SequenceDice(20, 1, 1, 3, 9));
        var game = table.Game;
        int hero = table.Hero, enemy = table.Enemy;
        game.SetE1Attributes(hero, E1Class.Mage, new E1AttributeInput(0, 0, 10, 20, 0));
        check(table.Mana.Current == 0 && table.Mana.Maximum == 50, "N1 cria saldo sem reposição implícita");
        game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Mana, 10, 50),
            new AbilityDefinition("prep", ResourceKind.Mana, 3, 4, AbilityAction.Main, true, false));
        game.SetE1Attributes(enemy, E1Class.Npc, new E1AttributeInput(0, 0, 0, 0, 0), npcUsesMana: true);
        game.ConfigureAbilities(enemy, new CombatResource(ResourceKind.Mana, 10, 10),
            new AbilityDefinition("pulse", ResourceKind.Mana, 3, 4, AbilityAction.Main, false, false));
        game.ConfigureAbilityEffects(enemy, "pulse", new PeriodicDamage(PulseClock.Target,
            new E1CombatComponent(E1ImpactKind.Application, false),
            new E1CombatComponent(E1ImpactKind.Physical, false, new E1Magnitude(new E1Amount(25)), E1Delivery.Pulse),
            1, false));
        table.Start();
        table.Send("ability", hero, "prep", enemy);
        game.SetE1Attributes(hero, E1Class.Mage, new E1AttributeInput(0, 0, 35, 20, 40));
        check(table.Mana.Current == 8, "N1 aplica Espírito somente na próxima abertura regular");
        table.Pass();
        table.Send("ability", enemy, "pulse", hero);
        table.Pass();
        check(table.Actor(hero).hp == 7 && table.Mana.Current == 11 &&
            game.AbilityEvents.Any(e => e.Actor == hero && e.Stage == AbilityStage.Completed),
            "N1 usa Vigor vigente no dano real e Espírito vigente após concluir a preparação");
    }

    public static void Run(Action<bool, string> check)
    {
        Conversion(check);
        Pools(check);
        Initiative(check);
        MapUndo(check);
        TurnClocks(check);
    }
}
