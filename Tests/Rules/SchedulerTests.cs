using System;
using System.Linq;
using RPGzin.Core;

static class SchedulerTests
{
    sealed class Table
    {
        public DungeonGame Game;
        public int First, Second, Enemy, Late;
        public long Now;
        int sequence;
        public DungeonState State => Game.View(0, true);

        public Table(IDice dice, string first = "mago", string second = "mago")
        {
            Game = new DungeonGame(dice, timing: new SchedulerTiming(() => Now));
            Must("hero", 7, choice: first);
            Must("hero", 8, choice: second);
            Must("monster", choice: "goblin", x: 4, y: 1);
            Must("monster", choice: "lobo", x: 5, y: 1, value: 2);
            var units = State.actors;
            First = units[0].id;
            Second = units[1].id;
            Enemy = units[2].id;
            Late = units[3].id;
            Must("begin");
        }

        public bool Send(string act, ulong sender = 0, int actor = 0, string choice = "", int x = 0,
            int y = 0, int value = 0, int target = 0)
            => Game.Apply(sender, sender == 0, new DungeonCommand {sequence = ++sequence, revision = Game.Revision,
                actor = actor, action = act, choice = choice, x = x, y = y, value = value, species = "humano",
                target = target}, out _);

        public void Must(string act, ulong sender = 0, int actor = 0, string choice = "", int x = 0,
            int y = 0, int value = 0, int target = 0)
        {
            if (!Send(act, sender, actor, choice, x, y, value, target)) throw new Exception("scheduler: " + act);
        }
    }

    public static void Run(Action<bool,string> check)
    {
        // Equal total, different attributes: ranger > goblin > warrior.
        var mixed = new Table(new SequenceDice(15, 13, 14, 1), "guerreiro", "ranger");
        check(!mixed.Send("detect", 8, mixed.Enemy, target: mixed.Second) &&
            !mixed.Send("detect", actor: mixed.Late, target: mixed.Second), "detecção exige autoridade e hostil presente");
        mixed.Must("detect", actor: mixed.Enemy, target: mixed.Second);
        check(mixed.State.turnId == mixed.Second && mixed.State.eligible.Count == 0,
            "desempate por Agilidade abre bloco unitário do ranger");
        mixed.Must("joincombat", actor: mixed.Late);
        mixed.Must("hp", actor: mixed.Enemy, value: -100);
        check(mixed.State.turnId == mixed.Second && mixed.State.actors.Single(a => a.id == mixed.Late).initiative == 0,
            "ingressante presente fora da iniciativa até a próxima rodada");
        mixed.Must("turn", 8, mixed.Second);
        check(mixed.State.turnId == mixed.First && mixed.State.round == 1 && !mixed.Send("choose", actor: mixed.Late),
            "morte do separador não funde nem adianta blocos nesta rodada");
        mixed.Must("turn", 7, mixed.First);
        check(mixed.State.round == 2 && mixed.State.eligible.SequenceEqual(new[]{mixed.Second, mixed.First}),
            "rodada seguinte recompõe blocos sem ressorteio dos sobreviventes");

        // Exact tie. Roll 1 on d2 inserts the second mage before the first one.
        var team = new Table(new SequenceDice(15, 15, 1, 2));
        team.Must("combat");
        check(team.State.eligible.SequenceEqual(new[]{team.Second, team.First}) &&
            team.State.history.Any(s => s.Contains("desempate")), "sorteio registrado desempata Agilidade igual");
        team.Must("nominate", 7, team.First);
        check(!team.Send("accept", 8, team.First) && !team.Send("accept", 7, team.Second) &&
            !team.Send("choose", actor: team.First), "dono aceita apenas a indicação vigente");
        team.Must("accept", 7, team.First);
        check(!team.Send("accept", 7, team.First) && team.Game.Activation == 1 && team.State.nominated == 0,
            "aceite abre uma ativação e limpa a indicação; novo aceite é recusado");
        team.Must("turn", 7, team.First);
        team.Must("turn", 8, team.Second);
        team.Must("turn", actor: team.Enemy);
        team.Must("nominate", 8, team.First);
        long token = team.Game.DeadlineToken;
        team.Now = 9999;
        check(!team.Game.PollDeadline(token) && team.State.turnId == 0, "indicação mantém o prazo do bloco");
        team.Now = 10000;
        check(team.Game.PollDeadline(token) && team.State.turnId == team.Second &&
            !team.Game.PollDeadline(token), "igualdade sem aceite abre somente o primeiro elegível original");
        check(!team.Send("accept", 7, team.First) && team.State.turnId == team.Second,
            "aceite depois da expiração preserva a ativação aberta pelo fallback");
        var openings = team.Game.TurnTransitions.Where(e => e.Kind == "abertura").ToArray();
        check(openings.Select(e => (e.Round, e.Actor)).Distinct().Count() == openings.Length &&
            openings.Count(e => e.Round == 1) == 3, "cada participante abre exatamente uma vaga na primeira rodada");

        var separated = new Table(new SequenceDice(16, 15, 1));
        separated.Must("move", 8, separated.Second, x: 3, y: 2);
        for (int x = 4; x <= 7; x++)
            separated.Must("move", 8, separated.Second, x: x, y: 2);
        separated.Must("combat");
        separated.Must("nominate", 8, separated.Second);
        var firstView = separated.Game.View(7, false);
        var ownerView = separated.Game.View(8, false);
        check(firstView.eligible.SequenceEqual(new[]{separated.First}) && firstView.nominated == 0 &&
            firstView.actors.All(a => a.id != separated.Second) &&
            ownerView.eligible.SequenceEqual(new[]{separated.Second}) && ownerView.nominated == separated.Second,
            "snapshot de escolha entrega apenas candidatos visíveis e oculta a indicação fora da visão");

        var enemies = new Table(new SequenceDice(3, 1, 18, 19));
        enemies.Must("auto", actor: enemies.Enemy);
        enemies.Must("auto", actor: enemies.Late);
        enemies.Must("combat");
        enemies.Must("joincombat", actor: enemies.Late);
        enemies.Must("turn", actor: enemies.Enemy);
        enemies.Must("nominate", 7, enemies.First);
        enemies.Must("accept", 7, enemies.First);
        enemies.Must("turn", actor: enemies.First);
        enemies.Must("turn", actor: enemies.Second);
        check(enemies.State.eligible.SequenceEqual(new[]{enemies.Late,enemies.Enemy}) &&
            !enemies.Send("choose", 7, enemies.Enemy), "bloco inimigo rejeita escolha de jogador");
        enemies.Must("choose", actor: enemies.Enemy);
        check(enemies.State.turnId == enemies.Enemy && enemies.State.round == 2,
            "mestre pode inverter a ordem do bloco inimigo");
    }
}
