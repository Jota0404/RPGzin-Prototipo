using System;
using System.IO;
using System.Linq;
using RPGzin.Core;

static class TotemBoardTests
{
    public static void Run(Action<bool, string> check)
    {
        const int shaman = 1, enemy = 2;
        const string fire = "fogo-da-vigia", water = "agua-da-vigia";
        var game = new DungeonGame(new SequenceDice(20, 1, 3, 501, 3, 3, 3),
            timing: new SchedulerTiming(() => 0, recordReplay: true));
        int sequence = 0;
        bool Try(string action, int actor = 0, int target = 0, string choice = null, ulong sender = 0,
            int x = 0, int y = 0, int value = 0) =>
            game.Apply(sender, sender == 0, new DungeonCommand { action = action, actor = actor, target = target,
                choice = choice, sequence = ++sequence, commandId = $"totem-tabuleiro-{sequence}", revision = game.Revision,
                species = "elfo", x = x, y = y, value = value }, out _);

        void Send(string action, int actor = 0, int target = 0, string choice = null, ulong sender = 0,
            int x = 0, int y = 0, int value = 0)
        {
            if (!Try(action, actor, target, choice, sender, x, y, value)) throw new InvalidOperationException($"Totem: {action}");
        }

        int Health(int id) => game.View(0, true).actors.Single(a => a.id == id).hp;
        int Mana() => game.TryGetResource(shaman, out var balance) ? balance.Current : -1;

        Send("hero", choice: "mago", sender: 1);
        Send("monster", choice: "lobo", x: 3, y: 1);
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(shaman, E1Class.Shaman, attributes);
        game.SetE1Attributes(enemy, E1Class.Npc, attributes);
        game.ConfigureNumericCombat(enemy, E1CombatComponent.WeaponBasic(
            E1ImpactKind.RangedWeapon, false, new E1Amount(4), new E1Amount(1)), range: 4);
        using var input = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Content", "brasas-da-vigia.xml"));
        game.ConfigurePlayableProfile(shaman, new E1PlayableProfile(E1Race.Orc, E1Class.Shaman,
            E1Role.Healer, E1Gear.CasterFocus), new CombatResource(ResourceKind.Mana, 10, 10),
            E1AbilityPackage.Read(input), fire, water);
        var resolved = new ResolvedJournalTests.Proof(game);
        Send("begin");
        Send("combat");
        Send("ability", shaman, shaman, fire, sender: 1);
        var first = game.FieldTotems.Single();
        var midpoint = resolved.Checkpoint();
        var notice = game.View(1, false).totems.Single();
        check(notice.id == first.Id && notice.owner == shaman && notice.hp == 2 &&
            game.View(99, false).totems.Count == 0 && game.View(0, true).totems.Single().hp == 2,
            "REG-07 visão filtra a peça pela casa e o dono recebe seus relógios");
        check(Mana() == 8 && (first.X, first.Y, first.Health, first.PulsesRemaining) == (1, 1, 2, 2) &&
            Health(enemy) == 20 && !Try("ability", shaman, shaman, water, sender: 1),
            "REG-07 totem fixo cobra bônus e mana e não pulsa ao ser colocado");
        Send("path", shaman, choice: "1,2;1,3;1,4", sender: 1, x: 1, y: 4);
        Send("turn", shaman, sender: 1);
        Send("turn", enemy);
        check(Health(enemy) == 16 && Mana() == 9 && game.FieldTotems.Single().PulsesRemaining == 1,
            "REG-07 pulso usa o alcance da casa do totem na abertura regular do xamã");

        Send("ability", shaman, shaman, fire, sender: 1);
        var second = game.FieldTotems.Single();
        check(second.Id != first.Id && (second.X, second.Y) == (1, 4) && Mana() == 7,
            "REG-07 recolocar o mesmo elemento conserva uma única peça na nova casa");
        Send("turn", shaman, sender: 1);
        Send("attacktotem", enemy, second.Id);
        check(game.FieldTotems.Count == 0 && !game.BasicAvailable && !Try("attacktotem", enemy, second.Id),
            "REG-07 ataque autoritativo destrói o totem e consome um básico");
        Send("turn", enemy);
        check(Health(enemy) == 16, "REG-07 totem destruído deixa de pulsar");

        Send("hp", shaman, value: -4);
        Send("ability", shaman, shaman, water, sender: 1);
        Send("turn", shaman, sender: 1);
        Send("turn", enemy);
        check(Health(shaman) == 19 && game.FieldTotems.Single().Element == TotemElement.Water,
            "REG-07 pulso de água usa o mesmo relógio e cura a partir da casa da peça");
        Send("ability", shaman, shaman, fire, sender: 1);
        check(game.FieldTotems.Select(t => t.Element).SequenceEqual(new[] { TotemElement.Water, TotemElement.Fire }),
            "REG-07 elementos diferentes coexistem");
        Send("turn", shaman, sender: 1);
        Send("turn", enemy);
        var live = game.FieldTotems.Single();
        check(Health(enemy) == 16 && Health(shaman) == 20 && live.Element == TotemElement.Fire && live.PulsesRemaining == 1,
            "REG-07 água expira e fogo fora de alcance gasta o pulso sem aplicar dano");

        resolved.Verify(midpoint, fork => fork.FieldTotems.Single().Equals(live) &&
            fork.View(0, true).actors.Single(a => a.id == shaman).hp == 20 &&
            fork.View(0, true).actors.Single(a => a.id == enemy).hp == 16,
            check, "totem ativo, posição, destruição, pulsos e saldos após as curas");
        var replay = game.Replay();
        check(replay.FieldTotems.Single().Equals(live) &&
            replay.NumericResults.Select(result => (result.SourceId, result.TargetId, result.Final, result.HealthAfter))
                .SequenceEqual(game.NumericResults.Select(result => (result.SourceId, result.TargetId, result.Final, result.HealthAfter))) &&
            replay.NumericResults.SelectMany(result => result.Rolls).SequenceEqual(game.NumericResults.SelectMany(result => result.Rolls)),
            "REG-07 diário reproduz posição, pulsos, destruição e resultados numéricos dos totens");
    }
}
