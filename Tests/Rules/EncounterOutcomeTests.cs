using System;
using System.IO;
using System.Linq;
using RPGzin.Core;

static class EncounterOutcomeTests
{
    enum Policy { Control, Protect, Heal, Damage }

    readonly record struct Outcome(bool Won, int Rounds, int DamageTaken, int Healed, int Overheal,
        int ShieldSpent, int ManaSpent, int ManaLeft);

    sealed class Dice : IDice
    {
        readonly int[] initiatives = { 20, 19, 18, 2, 1 };
        int next;
        public int Roll(int sides) => sides switch
        {
            20 => initiatives[next++],
            10000 => 501,
            5 => 3,
            _ => throw new InvalidOperationException($"Dado inesperado: {sides}.")
        };
    }

    static Outcome Simulate(Policy policy, E1AbilityPackage package)
    {
        const int tank = 1, healer = 2, mage = 3;
        var game = new DungeonGame(new Dice(), false, new SchedulerTiming(() => 0), E1NumericProfile.Experimental, heroLimit: 3);
        int serial = 0;
        void Send(string action, int actor = 0, int target = 0, string choice = null, int x = 0, int y = 0,
            ulong sender = 0, int value = 0)
        {
            var command = new DungeonCommand { action = action, actor = actor, target = target, choice = choice,
                x = x, y = y, value = value, species = "elfo", revision = game.Revision,
                sequence = ++serial, commandId = $"reg04-{serial}" };
            if (!game.Apply(sender, sender == 0, command, out string error))
                throw new InvalidOperationException($"REG-04 {policy} {action} {actor} → {target}: {error}");
        }

        for (ulong owner = 1; owner <= 3; owner++) Send("hero", choice: "mago", sender: owner);
        Send("monster", choice: "lobo", x: 1, y: 2);
        Send("monster", choice: "lobo", x: 2, y: 2);
        Send("hp", actor: 4, value: -6);
        Send("hp", actor: 5, value: -6);

        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        for (int actor = 1; actor <= 5; actor++)
        {
            var actorClass = actor switch { tank => E1Class.Paladin, healer => E1Class.Shaman, mage => E1Class.Mage, _ => E1Class.Npc };
            game.SetE1Attributes(actor, actorClass, attributes);
            var kind = actor == tank ? E1ImpactKind.MeleeWeapon : E1ImpactKind.RangedWeapon;
            var basic = E1CombatComponent.WeaponBasic(kind, canCrit: false,
                new E1Amount(actor <= 3 ? 3 : 2), new E1Amount(1));
            game.ConfigureNumericCombat(actor, basic, range: actor == tank ? 1 : 4);
        }

        var mana = new CombatResource(ResourceKind.Mana, 10, 10);
        game.ConfigurePlayableProfile(tank, new E1PlayableProfile(E1Race.Human, E1Class.Paladin,
            E1Role.Tank, E1Gear.WeaponAndShield), mana, package, "guarda-da-vigia");
        game.ConfigurePlayableProfile(healer, new E1PlayableProfile(E1Race.Orc, E1Class.Shaman,
            E1Role.Healer, E1Gear.CasterFocus), mana, package, "curativo-da-vigia");
        game.ConfigurePlayableProfile(mage, new E1PlayableProfile(E1Race.Gnome, E1Class.Mage,
            E1Role.Damage, E1Gear.CasterFocus), mana, package, "toque-de-fuligem");

        Send("begin");
        Send("combat");
        int actions = 0;
        var board = game.View(0, true);
        while (board.phase == "combate" && actions++ < 30)
        {
            if (board.turnId == 0)
            {
                int nominee = board.eligible.Min();
                Send("nominate", nominee, sender: 3);
                Send("accept", nominee, sender: (ulong)nominee);
            }
            else if (board.turnId <= 3)
            {
                int active = board.turnId;
                int victim = board.actors.Where(a => a.monster && a.hp > 0).Min(a => a.id);
                int tankHealth = board.actors.Single(a => a.id == tank).hp;
                if (active == tank && policy == Policy.Protect && tankHealth > 0)
                    Send("ability", tank, tank, "guarda-da-vigia", sender: 1);
                if (active == healer && policy == Policy.Heal && tankHealth > 0 && tankHealth < 20)
                    Send("ability", healer, tank, "curativo-da-vigia", sender: 2);
                if (active == mage && policy == Policy.Damage)
                    Send("ability", mage, victim, "toque-de-fuligem", sender: 3);

                board = game.View(0, true);
                if (board.turnId == active && active != healer)
                {
                    victim = board.actors.Where(a => a.monster && a.hp > 0).Min(a => a.id);
                    Send("attack", active, victim, sender: (ulong)active);
                }
                if (game.View(0, true).turnId == active) Send("turn", active, sender: (ulong)active);
            }
            else
            {
                int active = board.turnId;
                int target = board.actors.Where(a => !a.monster && a.hp > 0).Min(a => a.id);
                Send("attack", active, target);
                if (game.View(0, true).turnId == active) Send("turn", active);
            }
            board = game.View(0, true);
        }

        int left = 0;
        for (int actor = 1; actor <= 3; actor++)
            if (game.TryGetResource(actor, out var balance)) left += balance.Current;
        return new Outcome(board.phase == "exploração" && board.actors.Where(a => a.monster).All(a => a.hp == 0), board.round,
            game.NumericResults.Where(r => r.TargetId <= 3).Sum(r => r.HealthLost),
            game.NumericResults.Sum(r => r.HealthRestored), game.NumericResults.Sum(r => r.Overheal),
            game.NumericResults.Where(r => r.TargetId <= 3).Sum(r => r.Absorbed.FloorInt()),
            game.AbilityEvents.Where(e => e.Stage == AbilityStage.Started).Sum(e => e.Ability.Cost), left);
    }

    public static void Run(Action<bool, string> check)
    {
        using var source = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Content", "brasas-da-vigia.xml"));
        var package = E1AbilityPackage.Read(source);
        var baseline = Simulate(Policy.Control, package);
        var protection = Simulate(Policy.Protect, package);
        var healing = Simulate(Policy.Heal, package);
        var damage = Simulate(Policy.Damage, package);

        foreach (var (name, result) in new[] { ("controle", baseline), ("proteção", protection), ("cura", healing), ("dano", damage) })
            Console.WriteLine($"REG-04 {name}: rodadas={result.Rounds} dano={result.DamageTaken} cura={result.Healed} " +
                $"sobrecura={result.Overheal} absorção={result.ShieldSpent} manaGasta={result.ManaSpent} manaRestante={result.ManaLeft}");

        check(new[] { baseline, protection, healing, damage }.All(o => o.Won && o.Rounds <= 5),
            "REG-04 quatro variantes concluem o mesmo encontro em até cinco rodadas");
        check(protection.DamageTaken < baseline.DamageTaken && protection.ShieldSpent > 0 &&
            protection.ManaSpent > baseline.ManaSpent && protection.ManaLeft < baseline.ManaLeft,
            $"REG-04 proteção reduz PV perdidos de {baseline.DamageTaken} para {protection.DamageTaken}, absorve {protection.ShieldSpent}");
        check(healing.DamageTaken == baseline.DamageTaken && healing.Healed > 0 && healing.ManaSpent > baseline.ManaSpent &&
            healing.ManaLeft < baseline.ManaLeft,
            $"REG-04 cura recupera {healing.Healed} PV com {healing.Overheal} de sobrecura");
        check(damage.Rounds < baseline.Rounds && damage.ManaSpent > baseline.ManaSpent && damage.ManaLeft < baseline.ManaLeft,
            $"REG-04 dano encerra em {damage.Rounds} rodadas frente a {baseline.Rounds} no controle");
        check(Simulate(Policy.Control, package) == baseline && Simulate(Policy.Protect, package) == protection &&
            Simulate(Policy.Heal, package) == healing && Simulate(Policy.Damage, package) == damage,
            "REG-04 resultado, recursos e efeitos são iguais na repetição da matriz");
    }
}
