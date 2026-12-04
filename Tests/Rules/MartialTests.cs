using System;
using System.Linq;
using System.IO;
using RPGzin.Core;

static class MartialTests
{
    public static void Run(Action<bool, string> check)
    {
        const int warrior = 1, enemy = 2;
        const string gain = "firmeza-da-vigia", defend = "defesa-da-vigia", battle = "batalha-da-vigia", shieldStrike = "repelir-da-vigia";
        var game = new DungeonGame(new SequenceDice(20, 1, 501, 501, 3, 501, 501, 3, 501, 3),
            timing: new SchedulerTiming(() => 0, recordReplay: true));
        int sequence = 0;
        bool Send(string action, int actor = 0, int target = 0, string choice = null, ulong sender = 0, int value = 0) =>
            game.Apply(sender, sender == 0, new DungeonCommand { action = action, actor = actor, target = target,
                choice = choice, sequence = ++sequence, commandId = $"marcial-{sequence}", revision = game.Revision,
                species = "humano", x = 2, y = 1, value = value }, out _);
        int Rage(DungeonGame current) => current.TryGetResource(warrior, out var balance) ? balance.Current : -1;

        check(Send("hero", choice: "guerreiro", sender: 1) && Send("monster", choice: "lobo"),
            "E1 marcial: guerreiro e inimigo entram na fixture");
        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(warrior, E1Class.Warrior, attributes);
        game.SetE1Attributes(enemy, E1Class.Npc, attributes);
        var basic = E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false, new E1Amount(3), new E1Amount(1));
        game.ConfigureNumericCombat(warrior, basic);
        game.ConfigureNumericCombat(enemy, basic);
        game.ConfigureExperimentalMartial();
        using var content = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Content", "brasas-da-vigia.xml"));
        var package = E1AbilityPackage.Read(content);
        game.ConfigurePlayableProfile(warrior, new E1PlayableProfile(E1Race.Human, E1Class.Warrior,
            E1Role.Tank, E1Gear.WeaponAndShield), new CombatResource(ResourceKind.Rage, 6, 6),
            package, gain, defend, battle, shieldStrike);

        var resolved = new ResolvedJournalTests.Proof(game);
        check(Send("begin") && Send("combat") && Rage(game) == 0 && game.StanceOf(warrior) == E1Stance.Battle,
            "E1 marcial: combate começa com raiva zero e postura de batalha");
        check(!Send("ability", warrior, enemy, shieldStrike, sender: 1) &&
            Send("ability", warrior, warrior, gain, sender: 1) && Rage(game) == 3 &&
            Send("attack", warrior, enemy, sender: 1) && Rage(game) == 5,
            "E1 marcial: técnica exige postura e gerador explícito e básico efetivo creditam raiva separadamente");
        check(Send("ability", warrior, warrior, defend, sender: 1) && game.StanceOf(warrior) == E1Stance.Defensive &&
            Rage(game) == 5 && !Send("ability", warrior, warrior, battle, sender: 1),
            "E1 marcial: postura usa uma única bônus e preserva a raiva");
        var midpoint = resolved.Checkpoint();
        check(Send("turn", warrior, sender: 1) && Send("attack", enemy, warrior) &&
            Rage(game) == 6 && Send("turn", enemy),
            "E1 marcial: dano recebido credita raiva até o teto");
        check(Send("ability", warrior, enemy, shieldStrike, sender: 1) && Rage(game) == 4,
            "E1 marcial: impacto de habilidade gasta raiva e não gera reembolso automático");
        resolved.Verify(midpoint, fork => Rage(fork) == 4 && fork.StanceOf(warrior) == E1Stance.Defensive &&
            fork.View(0, true).actors.Single(a => a.id == enemy).rooted,
            check, "raiva debitada, postura defensiva e efeito de controle ainda ativo");
        var replay = game.Replay();
        check(Rage(replay) == 4 && replay.StanceOf(warrior) == E1Stance.Defensive &&
            Send("hp", enemy, value: -100) && Rage(game) == 0 && game.StanceOf(warrior) == E1Stance.Battle,
            "E1 marcial: diário preserva saldo e postura e o fim do combate descarta o saldo");
    }
}
