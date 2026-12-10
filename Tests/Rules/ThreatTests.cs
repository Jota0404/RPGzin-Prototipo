using System;
using System.Linq;
using System.IO;
using System.Text;
using RPGzin.Core;

static class ThreatTests
{
    sealed class Tape : IDice
    {
        readonly int[] initiatives = { 20, 19, 2, 1 };
        int initiative;
        public int Roll(int sides) => sides switch
        {
            20 => initiatives[initiative++],
            10000 => 501,
            5 => 3,
            _ => throw new InvalidOperationException($"Dado inesperado: {sides}.")
        };
    }

    sealed class Table
    {
        public const int Healer = 1, Tank = 2, Enemy = 3, OtherEnemy = 4;
        public readonly DungeonGame Game = new DungeonGame(new Tape(), timing: new SchedulerTiming(() => 0, recordReplay: true));
        int sequence;

        public Table(E1ThreatRules rules, bool immune = false, bool corridor = false)
        {
            Send("hero", choice: "mago", sender: 7);
            Send("hero", choice: "guerreiro", sender: 8);
            Send("monster", choice: "lobo", x: 3, y: 1);
            Send("monster", choice: "lobo", x: 4, y: 1);
            if (corridor)
                for (int x = 1; x < DungeonGame.Width - 1; x++)
                    Send("tile", choice: nameof(Terrain.Wall), x: x, y: 2);
            Game.ConfigureThreat(rules, immune ? new[] { Enemy } : Array.Empty<int>());
            var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
            Game.SetE1Attributes(Healer, E1Class.Shaman, attributes);
            Game.SetE1Attributes(Tank, E1Class.Warrior, attributes);
            Game.SetE1Attributes(Enemy, E1Class.Npc, attributes);
            Game.SetE1Attributes(OtherEnemy, E1Class.Npc, attributes);

            static E1CombatComponent Basic(E1ImpactKind kind) =>
                E1CombatComponent.WeaponBasic(kind, false, new E1Amount(4), new E1Amount(1));
            Game.ConfigureNumericCombat(Healer, Basic(E1ImpactKind.RangedWeapon), range: 4);
            Game.ConfigureNumericCombat(Enemy, Basic(E1ImpactKind.MeleeWeapon));

            Game.ConfigureAbilities(Healer, new CombatResource(ResourceKind.Mana, 10, 10),
                new AbilityDefinition("cura", ResourceKind.Mana, 2, 4, AbilityAction.Main, false, true));
            Game.ConfigureAbilityEffects(Healer, "cura", new NumericImpact(new E1CombatComponent(
                E1ImpactKind.Healing, false, new E1Magnitude(new E1Amount(8)))));
            Game.ConfigureAbilities(Tank, new CombatResource(ResourceKind.Rage, 0, 100),
                new AbilityDefinition("provocar", ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false));
            Game.ConfigureAbilityEffects(Tank, "provocar", new TurnTaunt(1));
            Send("begin");
            Send("combat");
            Send("nominate", Healer, sender: 7);
            Send("accept", Healer, sender: 7);
            Send("hp", Tank, value: -5);
            Send("attack", Healer, Enemy, sender: 7);
            Send("ability", Healer, Tank, "cura", sender: 7);
            Send("turn", Healer, sender: 7);
        }

        public bool Apply(string action, int actor, int target, string choice, ulong sender, int x, int y, int value) =>
            Game.Apply(sender, sender == 0, new DungeonCommand { action = action, actor = actor, target = target,
                choice = choice, species = "elfo", x = x, y = y, value = value, sequence = ++sequence,
                revision = Game.Revision, commandId = $"ameaça-{sequence}" }, out _);

        public void Send(string action, int actor = 0, int target = 0, string choice = null, ulong sender = 0,
            int x = 0, int y = 0, int value = 0)
        {
            if (!Apply(action, actor, target, choice, sender, x, y, value)) throw new InvalidOperationException(action);
        }
    }

    public static void Run(Action<bool, string> check)
    {
        const int healer = Table.Healer, tank = Table.Tank, enemy = Table.Enemy, other = Table.OtherEnemy;
        string content = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "brasas-da-vigia.xml"));
        E1ThreatRules ReadRules(string data)
        {
            using var source = new MemoryStream(Encoding.UTF8.GetBytes(data));
            return E1AbilityPackage.Read(source).ThreatRules;
        }
        var rules = ReadRules(content);
        var table = new Table(rules);
        var game = table.Game;
        var resolved = new ResolvedJournalTests.Proof(game);
        int damage = game.NumericResults.First().HealthLost;
        check(damage > 0 && game.NumericResults.Last().HealthRestored == 5 && game.NumericResults.Last().Overheal == 3 &&
            game.ThreatFor(enemy, healer).Score == damage + 1 && game.ThreatFor(other, healer).Score == 1 &&
            game.ThreatFor(enemy, tank).Score == 0,
            "REG-03 dano efetivo gera ameaça e cura divide metade dos PV restaurados entre dois inimigos");

        table.Send("ability", tank, enemy, "provocar", sender: 8);
        check(game.ThreatFor(enemy, tank) == (damage + 1L, true) && game.ThreatFor(other, tank) == (0L, false),
            "REG-03 provocação alcança o topo e força apenas o inimigo alvo");
        table.Send("turn", tank, sender: 8);

        var midpoint = resolved.Checkpoint();
        int before = game.Revision;
        check(!table.Apply("attack", enemy, healer, null, 0, 0, 0, 0) && game.Revision == before &&
            game.View(0, true).turnId == enemy && game.BasicAvailable,
            "REG-03 mestre não pode desviar o básico de um inimigo provocado");
        table.Send("runauto", enemy);
        check(game.NumericResults.Last().SourceId == enemy && game.NumericResults.Last().TargetId == tank &&
            game.ThreatFor(enemy, tank) == (damage + 1L, false) &&
            game.TurnTransitions.Any(e => e.Kind == "provocação" && e.Reason == "expiração"),
            "REG-03 máquina ataca o alvo forçado e a provocação expira ao fechar a próxima ativação regular");
        resolved.Verify(midpoint, fork => fork.ThreatFor(enemy, tank) == (damage + 1L, false) &&
            fork.ThreatFor(enemy, healer) == (damage + 1L, false) &&
            fork.View(0, true).actors.Single(a => a.id == tank).hp < 20,
            check, "ameaça por alvo, dano recebido e expiração da provocação");
        var replay = game.Replay();
        check(replay.ThreatFor(enemy, tank) == game.ThreatFor(enemy, tank) &&
            replay.ThreatFor(enemy, healer) == game.ThreatFor(enemy, healer) && replay.NumericResults.Last().TargetId == tank,
            "REG-03 diário reproduz ameaça, alvo forçado e expiração");

        table.Send("turn", other);
        table.Send("nominate", healer, sender: 7);
        table.Send("accept", healer, sender: 7);
        table.Send("turn", healer, sender: 7);
        table.Send("turn", tank, sender: 8);
        table.Send("runauto", enemy);
        check(game.NumericResults.Last().SourceId == enemy && game.NumericResults.Last().TargetId == healer &&
            game.ThreatFor(enemy, tank).Score == game.ThreatFor(enemy, healer).Score,
            "IA-02 provocação expirada desempata a ameaça pelo menor ID e troca o alvo no turno automático");

        table.Send("hp", healer, value: -100);
        table.Send("turn", other);
        table.Send("turn", tank, sender: 8);
        table.Send("runauto", enemy);
        check(game.NumericResults.Last().SourceId == enemy && game.NumericResults.Last().TargetId == tank,
            "IA-02 perda do foco por morte reavalia a ameaça entre os alvos vivos");

        var blocked = new Table(rules, corridor: true);
        blocked.Send("turn", tank, sender: 8);
        blocked.Send("runauto", enemy);
        check(blocked.Game.ObserveMonster(enemy).Origin == (3, 1) &&
            blocked.Game.View(0, true).turnId == other &&
            blocked.Game.ThreatFor(enemy, healer).Score > blocked.Game.ThreatFor(enemy, tank).Score &&
            blocked.Game.NumericResults.All(r => r.SourceId != enemy) &&
            !blocked.Game.TurnTransitions.Any(e => e.Actor == enemy && e.Kind == "movimento"),
            "IA-02/03 foco visível inalcançável encerra o turno sem atravessar o tanque nem trocar de alvo");

        var immune = new Table(rules, immune: true);
        immune.Send("ability", tank, enemy, "provocar", sender: 8);
        check(immune.Game.ThreatFor(enemy, tank) == (0L, false), "REG-03 imunidade conserva ameaça e impede alvo forçado");
        immune.Send("turn", tank, sender: 8);
        immune.Send("runauto", enemy);
        check(immune.Game.NumericResults.Last().TargetId == healer,
            "REG-03 máquina segue a maior ameaça quando não há provocação");

        var changed = new Table(ReadRules(content.Replace("e1-ameaca-0", "e1-ameaca-fixture")
            .Replace("damagePerHealth=\"1\"", "damagePerHealth=\"2\"")
            .Replace("healingPerPoint=\"2\"", "healingPerPoint=\"1\"")));
        check(rules.Id == "e1-ameaca-0" && changed.Game.ThreatFor(enemy, healer).Score == damage * 2L + 3 &&
            changed.Game.ThreatFor(other, healer).Score == 2,
            "REG-03 pesos de dano e cura vêm do perfil versionado e sobras seguem ordem estável");
    }
}
