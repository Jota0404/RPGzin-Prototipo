using System;
using System.Linq;
using RPGzin.Core;

static class VisibilityCombatTests
{
    public static void Run(Action<bool, string> check)
    {
        var game = new DungeonGame(new SequenceDice(12, 5, 20), timing: new SchedulerTiming(() => 0));
        int sequence = 0;
        void Send(string action, ulong owner = 0, string choice = null, int x = 0, int y = 0, int actor = 0, int target = 0)
        {
            if (!game.Apply(owner, true, new DungeonCommand { sequence = ++sequence, revision = game.Revision,
                action = action, choice = choice, x = x, y = y, actor = actor, target = target, species = "humano",
                commandId = "visão-" + sequence }, out string error))
                throw new InvalidOperationException(error);
        }

        Send("hero", 1, "mago", x: 1, y: 1);
        Send("hero", 2, "mago", x: 8, y: 1);
        Send("monster", choice: "lobo", x: 9, y: 1);
        game.ConfigureAbilities(3, new CombatResource(ResourceKind.Mana, 6, 6),
            new AbilityDefinition("aviso-fixture", ResourceKind.Mana, 3, 1, AbilityAction.Main, true, false));
        Send("begin");
        Send("combat");
        Send("ability", choice: "aviso-fixture", actor: 3, target: 2);
        var far = game.View(1, false);
        var near = game.View(2, false);
        var cast = near.casting.Single();
        check(far.casting.Count == 0 && far.actors.All(a => a.id != 3) && far.turnId == 0 &&
            far.eligible.Count == 0 && cast.actor == 3 && cast.ability == "aviso-fixture" && cast.readyRound == 2,
            "REG-06 aviso de preparação aparece só para quem vê o inimigo e não denuncia turno oculto");
        check(typeof(DungeonCastNotice).GetFields().Select(f => f.Name).OrderBy(name => name, StringComparer.Ordinal)
            .SequenceEqual(new[] { "ability", "actor", "readyRound" }),
            "REG-06 aviso de conjuração omite alvo, área, recurso e dono");
        Send("turn", actor: 3);
        Send("nominate", 2, actor: 2);
        Send("accept", 2, actor: 2);
        Send("turn", actor: 2);
        Send("turn", actor: 1);
        check(game.View(2, false).casting.Count == 0 && game.View(0, true).turnId == 3 &&
            game.AbilityEvents.Last().Stage == AbilityStage.Completed, "REG-07 aviso expira quando o preparo conclui");

    }
}
