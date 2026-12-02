using System;
using System.Collections.Generic;
using System.Linq;
using RPGzin.Core;

static class NumericCombatTests
{
    static readonly E1NumericProfile Profile = E1NumericProfile.Experimental;
    static readonly E1Defense Defending = new E1Defense(canParry: true, hasParryWeapon: true, canBlock: true, hasShield: true);

    sealed class Dice : IDice
    {
        readonly int[] values;
        public readonly List<int> Ranges = new List<int>();
        public Dice(params int[] zeroBased) { values = zeroBased; }
        public int Roll(int sides)
        {
            Ranges.Add(sides);
            return values[Ranges.Count - 1] + 1;
        }
    }

    static E1Combatant Source(int physicalCritical = 1000, int spellCritical = 1000, E1NumericProfile profile = null)
        => new E1Combatant(1, profile ?? Profile, E1Class.Warrior, new E1AttributeInput(40, 0, 0, 0, 0,
            level: 10, spellPower: 12, healingPower: 25,
            physicalCriticalBonus: physicalCritical - 500, spellCriticalBonus: spellCritical - 500), 20);

    static E1Combatant Target(int health = 90, int armor = 0, int fire = 0, E1Defense? defense = null,
        int dodge = 500, int shield = 3, E1NumericProfile profile = null, int id = 2,
        E1Class actorClass = E1Class.Paladin)
    {
        var capabilities = defense ?? Defending;
        return new E1Combatant(id, profile ?? Profile, actorClass, new E1AttributeInput(40, 0, 35, 0, 0,
            equipmentArmor: armor, canBlockWithShield: capabilities.CanBlock && capabilities.HasShield,
            shieldBlockValue: shield, dodgeBonus: dodge - 500), health, capabilities, new E1Resistances(fire: fire));
    }

    static E1CombatComponent Component(E1ImpactKind kind, int center = 21, bool crit = false,
        E1Delivery delivery = E1Delivery.Direct, E1School school = E1School.None,
        E1ResistanceMode resistance = E1ResistanceMode.None, bool ignoresArmor = false)
        => new E1CombatComponent(kind, crit, new E1Magnitude(new E1Amount(center)), delivery, school, resistance, ignoresArmor);

    static E1CombatResult Roll(E1PreparedImpact prepared, params int[] values)
        => E1CombatResolver.Resolve(prepared, new Dice(values));

    static bool Rejects<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return true; }
        return false;
    }

    static void Chances(Action<bool, string> check)
    {
        var source = Source();
        var weapon = Component(E1ImpactKind.MeleeWeapon, crit: true);
        var prepared = E1CombatResolver.Prepare(weapon, source, Target());
        check(Roll(prepared, 9500).Outcome == E1Outcome.Miss &&
            Roll(prepared, 9499, 1500, 1000, 2).Applied, "N2 fronteira 9499/9500 para acerto");
        check(Roll(prepared, 0, 499).Defense == E1DefenseOutcome.Dodge &&
            Roll(prepared, 0, 500).Defense == E1DefenseOutcome.Parry &&
            Roll(prepared, 0, 999).Outcome == E1Outcome.Parried &&
            Roll(prepared, 0, 1000, 999, 2).Defense == E1DefenseOutcome.Block &&
            Roll(prepared, 0, 1499, 1000, 2).Defense == E1DefenseOutcome.Block &&
            Roll(prepared, 0, 1500, 1000, 2).Defense == E1DefenseOutcome.Normal,
            "N2 fronteiras consecutivas da tabela 500/500/500");
        var blockedCritical = Roll(prepared, 0, 1000, 999, 2);
        check(blockedCritical.Critical && !Roll(prepared, 0, 1000, 1000, 2).Critical &&
            blockedCritical.Rolls.Select(r => r.Stage).SequenceEqual(new[] {
                E1RollStage.Hit, E1RollStage.Defense, E1RollStage.Critical, E1RollStage.Variation }),
            "N2 crítico independente em bloqueio e fronteira 999/1000");

        var distribution = new int[5];
        var table = blockedCritical.DefenseChances;
        for (int roll = 0; roll < 10000; roll++) distribution[(int)table.Classify(roll)]++;
        long hit = blockedCritical.HitChance.Value;
        long critical = blockedCritical.CriticalChance.Value;
        long dodge = hit * distribution[(int)E1DefenseOutcome.Dodge];
        long parry = hit * distribution[(int)E1DefenseOutcome.Parry];
        long block = hit * distribution[(int)E1DefenseOutcome.Block];
        long normal = hit * distribution[(int)E1DefenseOutcome.Normal];
        long miss = (10000 - hit) * 10000;
        check(miss == 5000000 && dodge == 4750000 && parry == 4750000 && block == 4750000 && normal == 80750000 &&
            block + normal == 85500000 && (block + normal) * critical == 85500000000L && block * critical == 4750000000L &&
            (miss + dodge + parry) * 10000 + (block + normal) * critical + (block + normal) * (10000 - critical) == 1000000000000L,
            "N2 distribuição exata do contrato, com crítico total de 8,55% e soma terminal de 100%");

        var cappedDefense = new E1Defense(canParry: true, hasParryWeapon: true, canBlock: true, hasShield: true,
            parryBonus: 1500, blockBonus: int.MaxValue);
        var capped = E1CombatResolver.Prepare(weapon, source, Target(defense: cappedDefense, dodge: 2000));
        var last = Roll(capped, 0, 9999, 1000, 2);
        check(last.DefenseChances.Dodge == 2000 && last.DefenseChances.Parry == 2000 &&
            last.DefenseChances.Block == 6000 && last.DefenseChances.Normal == 0 &&
            Roll(capped, 0, 3999).Outcome == E1Outcome.Parried && last.Defense == E1DefenseOutcome.Block,
            "N2 tabela satura na ordem esquiva, aparo e bloqueio");

        var noHit = E1CombatResolver.Prepare(weapon, source, Target(), hitBonus: int.MinValue, hitPenalty: int.MaxValue);
        var sureHitCrit = E1CombatResolver.Prepare(weapon, Source(10000), Target(defense: default(E1Defense)), hitBonus: int.MaxValue);
        var noCrit = E1CombatResolver.Prepare(weapon, Source(0), Target(defense: default(E1Defense)), hitBonus: 500);
        var noEligibility = E1CombatResolver.Prepare(Component(E1ImpactKind.Physical), Source(10000), Target(), hitBonus: 500);
        check(Roll(noHit).Outcome == E1Outcome.Miss && Roll(noHit).Rolls.Count == 0 &&
            Roll(sureHitCrit, 2).Critical && Roll(sureHitCrit, 2).Rolls.Single().Stage == E1RollStage.Variation &&
            !Roll(noCrit, 2).Critical && Roll(noCrit, 2).CriticalChance == 0 &&
            !Roll(noEligibility, 2).Critical && Roll(noEligibility, 2).CriticalChance == null,
            "N2 saturação 0/100% e crítico inelegível dispensam rolagens");
        var immune = Roll(E1CombatResolver.Prepare(weapon, source, Target(), immune: true));
        check(immune.Outcome == E1Outcome.Immune && immune.Rolls.Count == 0 && immune.HealthAfter == 90,
            "N2 imunidade explícita precede todas as rolagens");
    }

    static void Eligibility(Action<bool, string> check)
    {
        var source = Source();
        var melee = Component(E1ImpactKind.MeleeWeapon);
        var ranged = Component(E1ImpactKind.RangedWeapon);
        var noWeapon = new E1Defense(canParry: true, canBlock: true, hasShield: true);
        var noShield = new E1Defense(canParry: true, hasParryWeapon: true, canBlock: true);
        var suppressed = new E1Defense(canParry: true, hasParryWeapon: true, canBlock: true, hasShield: true, preventsDefense: true);
        var untrained = new E1Defense(hasParryWeapon: true, hasShield: true);
        var noDefense = new E1Defense(canDefend: false, canParry: true, hasParryWeapon: true);
        E1DefenseTable Table(E1CombatComponent component, E1Defense capabilities) =>
            Roll(E1CombatResolver.Prepare(component, source, Target(defense: capabilities)), 9999).DefenseChances;

        var table = Table(melee, noWeapon);
        check(table.Dodge == 500 && table.Parry == 0 && table.Block == 500, "N2 retirar arma só desliga aparo");
        table = Table(melee, noShield);
        check(table.Dodge == 500 && table.Parry == 500 && table.Block == 0, "N2 retirar escudo só desliga bloqueio");
        table = Table(melee, untrained);
        check(table.Dodge == 500 && table.Parry == 0 && table.Block == 0 && Table(melee, noDefense).Normal == 10000,
            "N2 equipamento não concede capacidade e alvo incapaz não esquiva ou apara");
        table = Table(ranged, Defending);
        check(table.Dodge == 0 && table.Parry == 0 && table.Block == 500 && Table(melee, suppressed).Normal == 10000,
            "N2 arma à distância só permite bloqueio e controle impede todas as defesas");
        var dodge = Roll(E1CombatResolver.Prepare(melee, source, Target(dodge: 10000)), 0);
        check(dodge.Rolls.Count == 1 && dodge.EnablesRevenge &&
            Roll(E1CombatResolver.Prepare(melee, source, Target()), 0, 500).EnablesRevenge,
            "N2 defesa determinística dispensa dado e esquiva/aparo habilitam Revanche");
    }

    static void PhysicalAndAbsorption(Action<bool, string> check)
    {
        var source = Source();
        var target = Target(health: 9, armor: 300);
        var fast = E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, true, new E1Amount(8), new E1Amount(1));
        var slow = E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, true, new E1Amount(20), new E1Amount(5, 2));
        var shields = new[] { new E1Absorption(5, 1, new E1Amount(2)), new E1Absorption(8, 0, new E1Amount(1)) };
        var prepared = E1CombatResolver.Prepare(fast, source, target, shields);
        var result = Roll(prepared, 0, 1000, 0, 3);
        var slowResult = Roll(E1CombatResolver.Prepare(slow, source, target, shields), 0, 1000, 0, 3);
        check(result.Center.Equals(new E1Amount(20)) && slowResult.Center.Equals(result.Center) && slowResult.Raw.Equals(result.Raw),
            "N3 armas de mesmo DPS e velocidades distintas têm o mesmo básico");
        check(result.BeforeCritical.Equals(new E1Amount(21)) && result.Raw.Equals(new E1Amount(42)) &&
            result.AfterMitigation.Equals(new E1Amount(21)) && result.Blocked.Equals(new E1Amount(5)) &&
            result.Absorbed.Equals(new E1Amount(3)) && result.Absorptions.Select(use => use.Before.Id).SequenceEqual(new long[] { 8, 5 }) &&
            result.DamageFinal == 13 && result.HealthLost == 9 && result.Overkill == 4 && result.HealthAfter == 0 && result.EnablesRevenge,
            "N3 exemplo do básico, com 13 de dano para Vigor, 9 PV perdidos e 4 de excesso");

        var capped = Roll(E1CombatResolver.Prepare(Component(E1ImpactKind.Physical, 1), source, Target(armor: int.MaxValue)), 0, 2);
        var zeroBlock = Roll(E1CombatResolver.Prepare(Component(E1ImpactKind.RangedWeapon, 2), source, Target()), 0, 0, 2);
        check(capped.AfterMitigation.Equals(new E1Amount(1, 4)) && capped.DamageFinal == 0 && capped.HealthLost == 0 &&
            zeroBlock.DamageFinal == 0 && zeroBlock.Defense == E1DefenseOutcome.Block && zeroBlock.EnablesRevenge,
            "N3 teto de armadura, arredondamento em zero e bloqueio integral ainda habilita Revanche");

        var shieldTies = new[] { new E1Absorption(4, 1, new E1Amount(4)), new E1Absorption(2, 1, new E1Amount(1, 2)),
            new E1Absorption(8, 0, new E1Amount(1, 4)) };
        var tieImpact = E1CombatResolver.Prepare(Component(E1ImpactKind.Physical, 1), source, Target(), shieldTies);
        shieldTies[0] = new E1Absorption(100, 0, new E1Amount(100));
        var fullyAbsorbed = Roll(tieImpact, 0, 2);
        check(fullyAbsorbed.DamageFinal == 0 && fullyAbsorbed.Absorbed.Equals(new E1Amount(1)) &&
            fullyAbsorbed.Absorptions.Select(use => use.Before.Id).SequenceEqual(new long[] { 8, 2, 4 }) &&
            fullyAbsorbed.Absorptions[2].Remaining.Equals(new E1Amount(15, 4)) && !fullyAbsorbed.EnablesRevenge,
            "N3 absorção exata e congelada mantém a ordem de aplicação, desempata por ID e consome só o necessário");

        var pulse = Component(E1ImpactKind.Physical, 21, delivery: E1Delivery.Pulse);
        var bleed = Component(E1ImpactKind.Physical, 21, delivery: E1Delivery.Pulse, ignoresArmor: true);
        var tick = Roll(E1CombatResolver.Prepare(pulse, Source(10000), Target(armor: 300)), 2);
        check(tick.DamageFinal == 10 && !tick.Critical && tick.HitChance == null && tick.Defense == E1DefenseOutcome.NotTested &&
            tick.Rolls.Single().Stage == E1RollStage.Variation &&
            Roll(E1CombatResolver.Prepare(bleed, source, Target(armor: 300)), 2).DamageFinal == 21,
            "N3 pulso físico usa armadura sem acerto, defesa ou crítico implícito e aceita exceção explícita de armadura");
        var tank = Roll(E1CombatResolver.Prepare(fast, source, Target(health: 9, armor: 300, actorClass: E1Class.Warrior),
            shields), 0, 1000, 0, 3);
        var main = Roll(E1CombatResolver.Prepare(Component(E1ImpactKind.Physical, 22), source, Target(armor: 300)), 0, 2);
        check(tank.DamageFinal == result.DamageFinal && tank.Blocked.Equals(result.Blocked) &&
            main.DamageFinal + result.DamageFinal + tick.DamageFinal == 34,
            "N3 guerreiro e paladino com a mesma ficha mitigam igualmente e principal, básico e pulso usam o mesmo cálculo");

        var explicitCritPulse = Component(E1ImpactKind.Physical, crit: true, delivery: E1Delivery.Pulse);
        check(Roll(E1CombatResolver.Prepare(explicitCritPulse, Source(10000), Target()), 2).Critical,
            "N2 periódico só critica com permissão explícita");
    }

    static void MagicAndLinks(Action<bool, string> check)
    {
        var source = Source();
        var target = Target(armor: 300, fire: 50);
        var reduced = Component(E1ImpactKind.Magic, crit: true, school: E1School.Fire, resistance: E1ResistanceMode.Reduced);
        var binary = Component(E1ImpactKind.Magic, crit: true, school: E1School.Fire, resistance: E1ResistanceMode.Binary);
        var reducedStrike = Roll(E1CombatResolver.Prepare(reduced, source, target), 0, 0, 2);
        var binaryImpact = E1CombatResolver.Prepare(binary, source, target);
        var resisted = Roll(binaryImpact, 0, 2499);
        var landed = Roll(binaryImpact, 0, 2500, 0, 2);
        check(reducedStrike.Raw.Equals(new E1Amount(63, 2)) && reducedStrike.AfterMitigation.Equals(new E1Amount(189, 8)) &&
            reducedStrike.DamageFinal == 23 && reducedStrike.Defense == E1DefenseOutcome.NotTested &&
            reducedStrike.Rolls.Count == 3 && reducedStrike.BinaryResistanceChance == null,
            "N3 resistência reduzida usa só a escola, sem armadura, defesa ou rolagem de resistência");
        check(resisted.Outcome == E1Outcome.Resisted && resisted.BinaryResistanceChance == 2500 && resisted.Rolls.Count == 2 &&
            !resisted.Critical && resisted.DamageFinal == 0 && landed.Critical &&
            landed.DamageFinal == 31 && landed.AfterMitigation.Equals(landed.Raw),
            "N3 resistência binária tem fronteira 2499/2500 e não mitiga novamente no sucesso");

        var shields = new[] { new E1Absorption(1, 0, new E1Amount(7, 8)), new E1Absorption(2, 1, new E1Amount(1, 2)) };
        var absorbed = Roll(E1CombatResolver.Prepare(reduced, source, target, shields), 0, 0, 2);
        check(absorbed.Absorbed.Equals(new E1Amount(11, 8)) && absorbed.DamageFinal == 22 && absorbed.HealthLost == 22,
            "N3 resistência e absorções fracionárias precedem o único arredondamento");

        var frost = Component(E1ImpactKind.Magic, school: E1School.Frost, resistance: E1ResistanceMode.Reduced);
        var holy = Component(E1ImpactKind.Magic, school: E1School.Holy, resistance: E1ResistanceMode.Binary);
        var holyImpact = E1CombatResolver.Prepare(holy, source, target);
        var highResistance = E1CombatResolver.Prepare(binary, source, Target(fire: int.MaxValue));
        check(Roll(E1CombatResolver.Prepare(frost, source, target), 0, 2).DamageFinal == 21 &&
            Roll(holyImpact, 0, 2).BinaryResistanceChance == 0 && Roll(holyImpact, 0, 2).DamageFinal == 21 &&
            Roll(E1CombatResolver.Prepare(holy, source, target, immune: true)).Outcome == E1Outcome.Immune &&
            Roll(highResistance, 0, 7499).Outcome == E1Outcome.Resisted &&
            Roll(highResistance, 0, 7500, 0, 2).DamageFinal == 31,
            "N3 escolas separadas, sagrado sem resistência com imunidade explícita e teto de 75% não imune");
        var fractional = Roll(E1CombatResolver.Prepare(binary, source, Target(fire: 1)), 0, 66, 1000, 2);
        check(fractional.BinaryResistanceChance == 66 && fractional.Applied,
            "N3 resistência binária trunca em pontos-base antes do teste");

        var control = Component(E1ImpactKind.Control, 0, school: E1School.Fire, resistance: E1ResistanceMode.Binary);
        var gate = E1CombatResolver.Prepare(control, source, target);
        var linkedMagic = Component(E1ImpactKind.Magic, 25, delivery: E1Delivery.Linked, school: E1School.Fire,
            resistance: E1ResistanceMode.Binary);
        var linked = E1CombatResolver.Prepare(linkedMagic, source, target, application: gate);
        var linkedPhysical = E1CombatResolver.Prepare(Component(E1ImpactKind.Physical, 25, delivery: E1Delivery.Linked),
            source, target, application: gate);
        var failedGate = Roll(gate, 0, 0);
        var passedGate = Roll(gate, 0, 2500);
        var skipped = E1CombatResolver.Resolve(linked, new Dice(), failedGate);
        var skippedByMiss = E1CombatResolver.Resolve(linked, new Dice(), Roll(gate, 9500));
        var following = E1CombatResolver.Resolve(linked, new Dice(2), passedGate);
        var followingPhysical = E1CombatResolver.Resolve(linkedPhysical, new Dice(2), passedGate);
        check(!failedGate.Applied && failedGate.DamageFinal == 0 && passedGate.Applied && passedGate.Rolls.Count == 2 &&
            skipped.Outcome == E1Outcome.Resisted && skipped.Rolls.Count == 0 && skippedByMiss.Outcome == E1Outcome.Miss &&
            skippedByMiss.Rolls.Count == 0 && following.DamageFinal == 25 && following.Rolls.Single().Stage == E1RollStage.Variation &&
            followingPhysical.DamageFinal == 12 && followingPhysical.Rolls.Single().Stage == E1RollStage.Variation,
            "N2/N3 controle e danos vinculados compartilham acerto e resistência binária do mesmo alvo");
        var plainApplication = E1CombatResolver.Prepare(Component(E1ImpactKind.Application, 0), source, target);
        var linkedReduced = Component(E1ImpactKind.Magic, 20, delivery: E1Delivery.Linked, school: E1School.Fire,
            resistance: E1ResistanceMode.Reduced);
        var reducedLink = E1CombatResolver.Prepare(linkedReduced, source, target, application: plainApplication);
        check(E1CombatResolver.Resolve(reducedLink, new Dice(2), Roll(plainApplication, 0)).DamageFinal == 15 &&
            E1CombatResolver.Replay(linked, following.Rolls, E1CombatResolver.Replay(gate, passedGate.Rolls)).DamageFinal == 25,
            "N2/N3 aplicação simples compartilha só acerto e replay vinculado usa o resultado gravado");
        var pulse = Component(E1ImpactKind.Magic, delivery: E1Delivery.Pulse, school: E1School.Fire,
            resistance: E1ResistanceMode.Reduced);
        var tick = Roll(E1CombatResolver.Prepare(pulse, Source(spellCritical: 10000), target), 2);
        check(tick.DamageFinal == 15 && !tick.Critical && tick.HitChance == null &&
            tick.BinaryResistanceChance == null && tick.Rolls.Single().Stage == E1RollStage.Variation,
            "N3 pulso mágico declara redução própria e não repete os dados da aplicação");
    }

    static void HealingAndRange(Action<bool, string> check)
    {
        var source = Source();
        var patient = Target(health: 80, armor: 300, fire: 50);
        var heal = Component(E1ImpactKind.Healing, crit: true);
        var prepared = E1CombatResolver.Prepare(heal, source, patient, hitBonus: int.MinValue, immune: true,
            absorptions: new[] { new E1Absorption(1, 0, new E1Amount(100)) });
        var result = Roll(prepared, 0, 2);
        check(result.HealingFinal == 31 && result.HealthRestored == 10 && result.Overheal == 21 && result.HealthAfter == 90 &&
            result.HealthLost == 0 && result.DamageFinal == 0 && result.Absorptions.Count == 0 && result.HitChance == null &&
            result.Rolls.Select(r => r.Stage).SequenceEqual(new[] { E1RollStage.Critical, E1RollStage.Variation }),
            "N3 cura crítica ignora acerto, defesa, resistência e absorção e separa sobrecura");
        var physicalCritOnly = Roll(E1CombatResolver.Prepare(heal, Source(10000, 0), patient), 2);
        var spellCritOnly = Roll(E1CombatResolver.Prepare(heal, Source(0, 10000), patient), 2);
        check(!physicalCritOnly.Critical && physicalCritOnly.HealingFinal == 21 && spellCritOnly.Critical &&
            spellCritOnly.HealingFinal == 31, "N2 cura usa a chance crítica mágica de N1");
        var ordinaryHeal = Component(E1ImpactKind.Healing);
        check(Roll(E1CombatResolver.Prepare(ordinaryHeal, source, patient), 3).HealingFinal == 22 &&
            Roll(E1CombatResolver.Prepare(ordinaryHeal, source, Target()), 2).Overheal == 21 &&
            Rejects<ArgumentException>(() => E1CombatResolver.Prepare(heal, source, Target(health: 0))),
            "N3 cura normal arredonda para baixo, respeita o máximo e rejeita alvo morto");

        var scaled = new E1CombatComponent(E1ImpactKind.Healing, false, new E1Magnitude(new E1Amount(1), new E1Amount(1, 20),
            new E1Amount(1, 2), new E1Amount(1, 5)));
        check(Roll(E1CombatResolver.Prepare(scaled, source, patient), 2).Center.Equals(new E1Amount(16)),
            "N3 magnitude combina bases e coeficientes explícitos de AP, poder mágico e poder de cura");

        var variation = E1CombatResolver.Prepare(Component(E1ImpactKind.Healing, 100), source, patient);
        check(Enumerable.Range(0, 5).Select(index => Roll(variation, index).Final)
            .SequenceEqual(new[] { 90, 95, 100, 105, 110 }), "N3 alcança os cinco fatores de variação exatos");
        int[] points = { 0, 1, 300, 900, int.MaxValue };
        check(points.Select(armor => Roll(E1CombatResolver.Prepare(Component(E1ImpactKind.Physical, 100), source,
                    Target(armor: armor)), 0, 2).DamageFinal).SequenceEqual(new[] { 100, 99, 50, 25, 25 }) &&
            points.Select(resistance => Roll(E1CombatResolver.Prepare(Component(E1ImpactKind.Magic, 100, school: E1School.Fire,
                    resistance: E1ResistanceMode.Reduced), source, Target(fire: resistance)), 0, 2).DamageFinal)
                    .SequenceEqual(new[] { 100, 99, 33, 25, 25 }),
            "N3 dano não cresce com armadura ou resistência e ambas respeitam teto de redução");
    }

    static void ValidityAndReplay(Action<bool, string> check)
    {
        var source = Source();
        var target = Target(health: 20, armor: 300);
        var component = Component(E1ImpactKind.MeleeWeapon, crit: true);
        var shields = new[] { new E1Absorption(1, 0, new E1Amount(1, 2)) };
        var prepared = E1CombatResolver.Prepare(component, source, target, shields);
        var dice = new Dice(9499, 1000, 999, 3);
        var original = E1CombatResolver.Resolve(prepared, dice);
        var restored = E1CombatResolver.Replay(prepared, original.Rolls);
        check(dice.Ranges.SequenceEqual(new[] { 10000, 10000, 10000, 5 }) && original.Defense == restored.Defense &&
            original.Critical == restored.Critical && original.Raw.Equals(restored.Raw) && original.Final == restored.Final &&
            original.HealthAfter == restored.HealthAfter && original.Absorptions[0].Consumed.Equals(restored.Absorptions[0].Consumed) &&
            original.Rolls.SequenceEqual(restored.Rolls) &&
            Roll(prepared, 9499, 1000, 999, 3).Final == original.Final &&
            target.Health == 20 && shields[0].Remaining.Equals(new E1Amount(1, 2)),
            "N2/N3 replay e resolução repetível preservam dados, resultado e entradas sem nova rolagem");
        check(Rejects<ArgumentException>(() => E1CombatResolver.Replay(prepared, original.Rolls.Skip(1).ToArray())) &&
            Rejects<ArgumentException>(() => E1CombatResolver.Replay(prepared, original.Rolls.Take(3).ToArray())) &&
            Rejects<ArgumentException>(() => E1CombatResolver.Replay(prepared, original.Rolls.Concat(original.Rolls).ToArray())) &&
            Rejects<ArgumentException>(() => E1CombatResolver.Replay(prepared, new[] { new E1CombatRoll(E1RollStage.Hit, 10000) })) &&
            Rejects<InvalidOperationException>(() => Roll(prepared, -1)),
            "N2 replay rejeita fita fora de ordem, incompleta, excedente ou com valor inválido");
        check(Rejects<ArgumentOutOfRangeException>(() => new E1CombatRules(armorBase: 0)) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1CombatRules(basicAttackPowerDivisor: 0)) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1CombatRules(reductionCap: 10001)) &&
            Rejects<ArgumentException>(() => new E1NumericProfile(Profile.Id, combat: new E1CombatRules())) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1Amount(-1)) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1Amount(1, 0)) &&
            Rejects<ArgumentOutOfRangeException>(() => new E1Resistances(fire: -1)) &&
            Rejects<ArgumentOutOfRangeException>(() => E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false, new E1Amount(8), default)),
            "N3 rejeita configuração inválida, resistência negativa e arma sem velocidade");
        var profile = new E1NumericProfile("e1-num-calibrado-teste", combat: new E1CombatRules(hit: 10000, physicalCriticalPercent: 250));
        var calibrated = Roll(E1CombatResolver.Prepare(Component(E1ImpactKind.Physical, 20, crit: true),
            Source(10000, profile: profile), Target(profile: profile)), 2);
        check(calibrated.Profile == profile && calibrated.HitChance == 10000 && calibrated.DamageFinal == 50 &&
            Rejects<ArgumentException>(() => E1CombatResolver.Prepare(component, source, Target(profile: profile))),
            "N2/N3 resolvedor usa o perfil congelado do combate e rejeita mistura de perfis");
        check(Rejects<ArgumentException>(() => Component(E1ImpactKind.Magic)) &&
            Rejects<ArgumentException>(() => Component(E1ImpactKind.Control, 0)) &&
            Rejects<ArgumentException>(() => Component(E1ImpactKind.Application, 1)) &&
            Rejects<ArgumentException>(() => Component(E1ImpactKind.Control, 0, school: E1School.Fire, resistance: E1ResistanceMode.Reduced)) &&
            Rejects<ArgumentException>(() => Component(E1ImpactKind.Magic, delivery: E1Delivery.Pulse, school: E1School.Fire,
                resistance: E1ResistanceMode.Binary)) &&
            Rejects<ArgumentException>(() => Component(E1ImpactKind.Healing, ignoresArmor: true)),
            "N2/N3 rejeita definições sem escola/modo, controle sem binário e pulso com novo teste binário");
        var linked = Component(E1ImpactKind.Physical, delivery: E1Delivery.Linked);
        var gate = E1CombatResolver.Prepare(Component(E1ImpactKind.Application, 0), source, target);
        var preparedLink = E1CombatResolver.Prepare(linked, source, target, application: gate);
        check(Rejects<ArgumentException>(() => E1CombatResolver.Prepare(linked, source, target)) &&
            Rejects<ArgumentException>(() => E1CombatResolver.Prepare(linked, source, Target(id: 3), application: gate)) &&
            Rejects<ArgumentException>(() => E1CombatResolver.Prepare(component, source, target, application: gate)) &&
            Rejects<ArgumentException>(() => Roll(preparedLink, 2)),
            "N2 recusa vínculos ausentes, cruzados ou associados a componente independente");
        var criticalOverflow = Component(E1ImpactKind.Physical, int.MaxValue / 2, crit: true);
        var multiplicationOverflow = new E1CombatComponent(E1ImpactKind.Physical, false, new E1Magnitude(
            new E1Amount(long.MaxValue), new E1Amount(1)));
        check(Rejects<OverflowException>(() => E1CombatResolver.ValidateDefinition(criticalOverflow, Source(0))) &&
            Rejects<OverflowException>(() => E1CombatResolver.Prepare(criticalOverflow, source, Target(armor: 900), shields)) &&
            Rejects<OverflowException>(() => E1CombatResolver.Prepare(multiplicationOverflow, source, Target())) &&
            Rejects<OverflowException>(() => E1CombatResolver.Prepare(component, source, target, new[] {
                new E1Absorption(1, 0, new E1Amount(1, long.MaxValue)) })) &&
            Rejects<ArgumentException>(() => E1CombatResolver.Prepare(component, source, target, new[] { shields[0], shields[0] })) &&
            target.Health == 20 && shields[0].Remaining.Equals(new E1Amount(1, 2)),
            "N3 valida inclusive o pior crítico antes das rolagens e rejeita overflow sem mutar PV ou absorções");
    }

    public static void Run(Action<bool, string> check)
    {
        Chances(check);
        Eligibility(check);
        PhysicalAndAbsorption(check);
        MagicAndLinks(check);
        HealingAndRange(check);
        ValidityAndReplay(check);
    }
}
