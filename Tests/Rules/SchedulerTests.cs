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

        public Table(IDice dice, string first = "mago", string second = "mago", bool begin = true,
            bool recordReplay = false)
        {
            Game = new DungeonGame(dice, timing: new SchedulerTiming(() => Now, recordReplay: recordReplay));
            Must("hero", 7, choice: first);
            Must("hero", 8, choice: second);
            Must("monster", choice: "goblin", x: 4, y: 1);
            Must("monster", choice: "lobo", x: 5, y: 1, value: 2);
            var units = State.actors;
            First = units[0].id;
            Second = units[1].id;
            Enemy = units[2].id;
            Late = units[3].id;
            if (begin) Must("begin");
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

    sealed class SeededDice : IDice
    {
        readonly Random random;
        public SeededDice(int seed) => random = new Random(seed);
        public int Roll(int sides) => random.Next(1, sides + 1);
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

        NumericDeathBetweenBlocks(check);
        SimulateNumericRounds(check);
    }

    static Table NumericTable(IDice dice)
    {
        var table = new Table(dice, begin: false, recordReplay: true);
        table.Game.SetE1Attributes(table.First, E1Class.Mage, new E1AttributeInput(0, 4, 0, 0, 0));
        table.Game.SetE1Attributes(table.Second, E1Class.Mage, new E1AttributeInput(0, 8, 0, 0, 0));
        table.Game.SetE1Attributes(table.Enemy, E1Class.Npc, new E1AttributeInput(0, 12, 0, 0, 0));
        table.Game.SetE1Attributes(table.Late, E1Class.Npc, new E1AttributeInput(0, 6, 0, 0, 0));
        table.Must("begin");
        table.Must("combat");
        table.Must("joincombat", actor: table.Late);
        return table;
    }

    static void NumericDeathBetweenBlocks(Action<bool, string> check)
    {
        var table = NumericTable(new SequenceDice(3, 18, 11, 1));
        var resolved = new ResolvedJournalTests.Proof(table.Game);
        check(table.State.turnId == table.Second && table.State.actors.Single(a => a.id == table.Late).initiative == 0,
            "perfil numérico preserva a abertura e deixa o ingressante fora da rodada atual");
        table.Must("hp", actor: table.Enemy, value: -100);
        var checkpoint = resolved.Checkpoint();
        table.Must("turn", sender: 8, actor: table.Second);
        check(table.State.round == 1 && table.State.turnId == table.First && table.Game.Activation == 2,
            "morte no bloco intermediário não cria ativação nem antecipa o ingressante no perfil numérico");
        table.Must("turn", sender: 7, actor: table.First);
        check(table.State.round == 2 && table.State.eligible.SequenceEqual(new[] { table.Second, table.First }) &&
            table.State.actors.Single(a => a.id == table.Late).initiative > 0,
            "perfil numérico recompõe os blocos e sorteia a iniciativa do ingressante na rodada seguinte");
        resolved.Verify(checkpoint, fork => fork.View(0, true).round == 2 &&
            fork.View(0, true).eligible.SequenceEqual(new[] { table.Second, table.First }) &&
            fork.View(0, true).actors.Single(a => a.id == table.Enemy).hp == 0 &&
            fork.View(0, true).actors.Single(a => a.id == table.Late).initiative == 1,
            check, "morte intermediária, inscrição tardia e blocos recomputados");
    }

    static void SimulateNumericRounds(Action<bool, string> check)
    {
        const int seedCount = 32;
        const int rounds = 12;
        int fallbacks = 0, choices = 0;
        for (int seed = 1; seed <= seedCount; seed++)
        {
            var table = NumericTable(new SeededDice(seed));

            for (int step = 0; step < rounds * 8; step++)
            {
                var state = table.State;
                if (state.round > rounds) break;
                if (state.turnId != 0)
                {
                    var active = state.actors.Single(actor => actor.id == state.turnId);
                    table.Must("turn", sender: active.owner, actor: active.id);
                    continue;
                }

                int first = state.eligible.First();
                var chosen = state.actors.Single(actor => actor.id == state.eligible.Last());
                if ((seed + state.round) % 2 == 0)
                {
                    if (!chosen.monster) table.Must("nominate", sender: chosen.owner, actor: chosen.id);
                    long token = table.Game.DeadlineToken;
                    table.Now += 10000;
                    if (!table.Game.PollDeadline(token) || table.State.turnId != first || table.Game.PollDeadline(token))
                        throw new InvalidOperationException($"Prazo divergente na semente {seed}, rodada {state.round}.");
                    fallbacks++;
                }
                else
                {
                    if (chosen.monster) table.Must("choose", actor: chosen.id);
                    else
                    {
                        table.Must("nominate", sender: chosen.owner, actor: chosen.id);
                        table.Must("accept", sender: chosen.owner, actor: chosen.id);
                    }
                    if (table.State.turnId != chosen.id)
                        throw new InvalidOperationException($"Escolha divergente na semente {seed}, rodada {state.round}.");
                    choices++;
                }
            }

            var transitions = table.Game.TurnTransitions;
            var openings = transitions.Where(e => e.Kind == "abertura" && e.Round <= rounds).ToArray();
            var closures = transitions.Where(e => e.Kind == "encerramento" && e.Round <= rounds).ToArray();
            var initial = new[] { table.First, table.Second, table.Enemy }.OrderBy(id => id).ToArray();
            var full = initial.Append(table.Late).OrderBy(id => id).ToArray();
            bool expectedRounds = Enumerable.Range(1, rounds).All(round => openings
                .Where(e => e.Round == round).Select(e => e.Actor).OrderBy(id => id)
                .SequenceEqual(round == 1 ? initial : full));
            check(table.State.round == rounds + 1 && expectedRounds &&
                openings.All(e => e.Reason == "regular") &&
                openings.Select(e => (e.Round, e.Actor, e.Activation))
                    .SequenceEqual(closures.Select(e => (e.Round, e.Actor, e.Activation))),
                $"agendador numérico sem ativações extras ou omitidas na semente {seed}");

            var replay = table.Game.Replay();
            var stateAfter = table.State;
            var replayed = replay.View(0, true);
            check(transitions.Select(Transition).SequenceEqual(replay.TurnTransitions.Select(Transition)) &&
                (stateAfter.round, stateAfter.turnId, stateAfter.nominated, stateAfter.revision) ==
                (replayed.round, replayed.turnId, replayed.nominated, replayed.revision) &&
                stateAfter.eligible.SequenceEqual(replayed.eligible) &&
                stateAfter.actors.Select(a => (a.id, a.initiative)).SequenceEqual(
                    replayed.actors.Select(a => (a.id, a.initiative))),
                $"replay reproduz o agendador numérico na semente {seed}");
        }

        check(fallbacks > 0 && choices > 0,
            $"simulação alterna escolhas aceitas ({choices}) e vencimentos do prazo de escolha ({fallbacks})");
    }

    static (int, int, long, int, string, string) Transition(TurnTransition transition) =>
        (transition.Encounter, transition.Round, transition.Activation, transition.Actor, transition.Kind, transition.Reason);
}
