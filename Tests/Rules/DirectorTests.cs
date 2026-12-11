using System;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;
using static RPGzin.Lab.E4BossLab;

static class DirectorTests
{
    sealed class CampaignDice : IDice
    {
        readonly MatrixDice rolls;
        int initiative;
        internal CampaignDice(int? seed = null) => rolls = seed.HasValue ? new MatrixDice(seed.Value) : null;
        public int Roll(int sides) => sides switch
        {
            20 => initiative++ % 2 == 0 ? 20 : 1,
            10000 => rolls?.Roll(sides) ?? 501,
            _ => (sides + 1) / 2
        };
    }

    internal static void Run(Action<bool, string> check) =>
        ProfileTests.WithDirectory(directory => Campaign(new LocalProfileStore(directory), check));

    static DungeonActor Actor(DungeonGame game, int id) =>
        game.View(0, true).actors.Single(actor => actor.id == id);

    static void Require(bool allowed, string description)
    {
        if (!allowed) throw new InvalidOperationException(description);
    }

    // All live inputs in the test come from the player or from the director.
    static void PlayerAction(E4BossLab lab, string action, string ability = null, int target = 0, int x = 0, int y = 0)
    {
        bool accepted = lab.Send(Player, new DungeonCommand { action = action, actor = Hero, target = target,
            choice = ability, x = x, y = y }, out string error);
        Require(accepted, $"{action}: {error}");
    }

    internal static void RunPilot(int seed, E4Matrix.Recorder recorder) =>
        ProfileTests.WithDirectory(directory => Campaign(new LocalProfileStore(directory),
            (pass, name) => Require(pass, name), seed, recorder));

    static void Campaign(LocalProfileStore store, Action<bool, string> check, int? seed = null,
        E4Matrix.Recorder recorder = null)
    {
        var lab = new E4BossLab(new CampaignDice(seed), new SchedulerTiming(() => 0, recordReplay: true),
            includeOpeningEncounter: true);
        var game = lab.Game;
        var proof = new ResolvedJournalTests.Proof(game);
        recorder?.Begin(game);
        bool Advance(string kind) => recorder == null ? lab.PollAdventure() : recorder.Measure(kind, lab.PollAdventure);
        bool Request(AdventureDirective request) => recorder == null ? lab.RequestAdventure(Player, request) :
            recorder.Measure(request.ToString(), () => lab.RequestAdventure(Player, request));
        var profile = store.Open();
        Guid characterId = Guid.NewGuid(), instanceId = Guid.NewGuid();
        store.Update(profile.Revision, data => data.Characters.Add(new CharacterProfile
            { Id = characterId, Name = "Brasa", ClassId = "Warrior", RaceId = "Human" }));

        bool Paid(int total)
        {
            var character = store.Open().Characters.Single();
            return character.Experience == total && character.RewardReceipts.Count == total;
        }

        int Settle(DungeonGame authority) => authority.RewardedEncounters.Count(encounter =>
            store.GrantReward(E2LocalAdventure.VictoryReward(instanceId, encounter, profile.Id, characterId)));

        var ids = game.View(0, true).actors.Select(actor => actor.id).ToArray();
        check(!lab.PollAdventure() && !lab.RequestAdventure(8, AdventureDirective.Start) &&
            Request(AdventureDirective.Start) && !Request(AdventureDirective.Start),
            "IA-01 diretor aguarda a solicitação autorizada para abrir a aventura uma vez");

        Require(Advance("detectar"), "O primeiro encontro precisa detectar o grupo.");
        check(lab.Board.encounters == 1 && lab.Board.turnId == Hero && Actor(game, Boss).initiative == 0 &&
            !lab.PollAdventure(), "IA-01 detecção abre somente o encontro previsto e o diretor respeita a vez do jogador");
        PlayerAction(lab, "turn");
        Require(Advance("inimigo"), "Esperado o turno automático do primeiro inimigo.");
        check(lab.Board.turnId == Hero && game.NumericResults.Any(result => result.SourceId == OpeningEnemy),
            "IA-01 turno inimigo executa pelo despachante comum sem comando humano de mestre");

        PlayerAction(lab, "ability", Finish, OpeningEnemy);
        check(lab.Board.phase == "exploração" && game.RewardedEncounters.SequenceEqual(new[] { 1 }) &&
            Settle(game) == 1 && Settle(game) == 0 && Paid(1) &&
            game.PlanAdventure(AdventureDirective.Advance, stopAfterEncounter: 1) == null,
            "IA-01/07 vitória fixa o primeiro checkpoint e a fatia de um encontro para no limite");
        var firstVictory = proof.Checkpoint();

        Require(Advance("detectar"), "O segundo encontro precisa detectar o grupo.");
        PlayerAction(lab, "move", x: 2, y: 3);
        PlayerAction(lab, "move", x: 2, y: 4);
        string before = game.ResolvedStateHash();
        check(!Request(AdventureDirective.Retreat) && game.ResolvedStateHash() == before,
            "IA-07 executor recusa fuga fora da saída sem alterar o estado autoritativo");
        PlayerAction(lab, "move", x: 2, y: 3);
        PlayerAction(lab, "move", x: 2, y: 2);
        int health = Actor(game, Hero).hp;
        check(Request(AdventureDirective.Retreat) && lab.Board.phase == "exploração" &&
            lab.Board.encounters == 1 && Actor(game, Hero).hp == health &&
            !Request(AdventureDirective.Retreat) && Actor(game, OpeningEnemy).hp == 0 &&
            game.RewardedEncounters.SequenceEqual(new[] { 1 }) && Settle(game) == 0 && Paid(1),
            "IA-07 fuga válida volta ao checkpoint e preserva a vitória e o recibo anteriores");

        for (int attempt = 0; attempt < 2; attempt++)
        {
            Require(Advance("detectar"), "O encontro abandonado deve voltar a ser detectável.");
            PlayerAction(lab, "ability", Pressure, Boss);
            PlayerAction(lab, "turn");
            Require(Advance("chefe"), "Esperado o sinal automático do chefe.");
            check(lab.Board.casting.Single().ability == Wounded && lab.Board.turnId == Hero,
                $"IA-01 diretor entrega a ativação ao script de chefe na tentativa {attempt + 1}");
            PlayerAction(lab, "turn");
            check(lab.Board.phase == "derrota" && !lab.PollAdventure() &&
                !lab.RequestAdventure(8, AdventureDirective.Recover) && Settle(game) == 0 && Paid(1),
                $"IA-07 derrota {attempt + 1} aguarda retomada autorizada e conserva o total");

            var fork = DungeonGame.RestoreResolved(game.CaptureResolvedCheckpoint(), Array.Empty<byte[]>(),
                ResolvedJournalTests.Content, now: () => 0, dice: new CampaignDice());
            var resumed = new E4BossLab(fork, lab.CommandSequence);
            check(resumed.RequestAdventure(Player, AdventureDirective.Recover) &&
                Request(AdventureDirective.Recover) &&
                fork.ResolvedStateHash() == game.ResolvedStateHash() &&
                !Request(AdventureDirective.Recover) && lab.Board.encounters == 1 &&
                Actor(game, OpeningEnemy).hp == 0 && Actor(game, Boss).hp == 20 &&
                ids.SequenceEqual(game.View(0, true).actors.Select(actor => actor.id)),
                $"IA-07 checkpoint da derrota {attempt + 1} restaura os mesmos atores e reinicia só o encontro aberto");
        }

        Require(Advance("detectar"), "O chefe precisa voltar após as retomadas.");
        PlayerAction(lab, "ability", Finish, Boss);
        check(!lab.Send(Player, new DungeonCommand { action = "complete" }, out _) &&
            Advance("concluir") && lab.Board.phase == "concluída" && !lab.PollAdventure() &&
            !Request(AdventureDirective.Recover) &&
            game.RewardedEncounters.SequenceEqual(new[] { 1, 2 }) && Settle(game) == 1 && Settle(game) == 0 && Paid(2),
            "IA-01/07 diretor conclui após o último objetivo e cada vitória paga uma vez");

        var replay = game.Replay();
        check(replay.View(Player, false).phase == "concluída" &&
            replay.RewardedEncounters.SequenceEqual(game.RewardedEncounters) && Settle(replay) == 0 && Paid(2),
            "IA-01/07 replay da aventura preserva conclusão e deduplicação da recompensa");
        proof.Verify(firstVictory, fork => fork.View(Player, false).phase == "concluída" &&
            fork.RewardedEncounters.SequenceEqual(new[] { 1, 2 }) &&
            ids.SequenceEqual(fork.View(0, true).actors.Select(actor => actor.id)) && Settle(fork) == 0 && Paid(2),
            check, "diretor restaura objetivos, participantes e recompensas pelos dois caminhos ARQ-08");
    }
}
