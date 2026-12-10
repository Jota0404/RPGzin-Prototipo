using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;

static class E2RewardTests
{
    static E2LocalAdventure Create(LocalProfileStore store)
    {
        var catalog = PreparationTests.Catalog();
        var character = new CharacterProfile { Id = Guid.NewGuid(), Name = "Brasa", ClassId = "Warrior", RaceId = "Human" };
        catalog.InstallWarriorFixture(character);
        store.Update(store.Open().Revision, data => data.Characters.Add(character));
        var prep = new CharacterPreparation(store, catalog);
        prep.Select(character.Id, E1Role.Tank);
        prep.Edit(config => PreparationTests.Configure(config, E1Gear.WeaponAndShield, PreparationTests.Taunt));
        if (!prep.Confirm()) throw new Exception("E2 recovery fixture configuration invalid");
        return E2LocalAdventure.Begin(store, prep.Start(snapshot => snapshot), catalog.Package, Hash(), () => 0);
    }

    static string Hash() =>
        E2LocalAdventure.HashContent(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Content", "brasas-da-vigia.xml")));

    static bool Send(E2LocalAdventure game, string action, int actor = 0, int value = 0)
    {
        if (!game.Send(0, new DungeonCommand { action = action, actor = actor, value = value }, out bool granted))
            throw new Exception("E2 recovery fixture rejected " + action + " for " + actor);
        return granted;
    }

    static int Enemy(E2LocalAdventure game, int encounter) =>
        game.Game.View(0, true).actors.Single(actor => actor.monster && actor.encounter == encounter).id;

    static E2LocalAdventure Reopen(LocalProfileStore store) =>
        E2LocalAdventure.Resume(store, store.ReadAdventure(), Hash(), () => 0);

    internal static void InterruptReward(string directory)
    {
        int flushes = 0;
        var store = new LocalProfileStore(directory, point =>
        {
            if (point == ProfileWritePoint.AfterFlush && ++flushes == 2) Environment.Exit(91);
        });
        var adventure = Reopen(store);
        Send(adventure, "hp", Enemy(adventure, 1), -100);
        throw new Exception("E2 writer was expected to stop");
    }

    internal static void Run(Action<bool, string> check)
    {
        ProfileTests.WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var game = Create(store);
            Guid instance = game.Progress.AdventureId;
            Send(game, "combat");
            check(Send(game, "hp", Enemy(game, 1), -100) && store.Open().Characters.Single().Experience == 1,
                "E2 ARQ-09 vitória real no núcleo concede o XP experimental");
            var restored = Reopen(new LocalProfileStore(directory));
            check(restored.Progress.AdventureId == instance && restored.Game.RewardedEncounters.SequenceEqual(new[] { 1 }) &&
                !restored.SettleVictories() && store.Open().Characters.Single().Experience == 1,
                "E2 ARQ-09 reabertura e repetição da vitória preservam instância e total");

            for (int repeat = 0; repeat < 2; repeat++)
            {
                Send(restored, "combat");
                foreach (var hero in restored.Game.View(0, true).actors.Where(actor => !actor.monster))
                    Send(restored, "hp", hero.id, -100);
                check(restored.Game.View(0, true).phase == "derrota" && restored.Game.RewardedEncounters.SequenceEqual(new[] { 1 }),
                    "E2 ARQ-09 derrota não cria nova recompensa");
                restored = Reopen(store);
                Send(restored, "recover");
                check(restored.Progress.AdventureId == instance && !restored.SettleVictories() &&
                    restored.Game.View(0, true).phase == "exploração" && store.Open().Characters.Single().Experience == 1,
                    "E2 ARQ-09 recuperação repetida não paga novamente o encontro concluído");
            }

            Send(restored, "combat");
            check(Send(restored, "hp", Enemy(restored, 2), -100) &&
                Reopen(store).Game.RewardedEncounters.SequenceEqual(new[] { 1, 2 }) &&
                store.Open().Characters.Single().Experience == 2, "E2 ARQ-09 encontro retomado premia uma vez ao vencer");

            string path = Path.Combine(directory, "profile.xml");
            var backup = File.ReadAllBytes(path + ".bak");
            File.WriteAllText(path, "corrupt");
            var recovered = store.RestoreBackup();
            check(recovered.Characters.Single().Experience == 2 && !Reopen(store).SettleVictories() &&
                backup.SequenceEqual(File.ReadAllBytes(path + ".bak")),
                "E2 ARQ-09 recuperação de backup reaplica apenas concessão faltante e preserva backup");
        });

        for (int write = 1; write <= 3; write++)
        {
            foreach (var point in Enum.GetValues<ProfileWritePoint>())
            {
                ProfileTests.WithDirectory(directory =>
                {
                    var store = new LocalProfileStore(directory);
                    var game = Create(store);
                    Guid instance = game.Progress.AdventureId;
                    Send(game, "combat");
                    int count = 0;
                    var interrupting = new LocalProfileStore(directory, current =>
                    {
                        if (point == current && ++count == write) throw new IOException("fault");
                    });

                    var failing = Reopen(interrupting);
                    bool interrupted = false;
                    try { Send(failing, "hp", Enemy(failing, 1), -100); }
                    catch (IOException e) when (e.Message == "fault") { interrupted = true; }
                    if (!interrupted) throw new Exception("E2 missing write fault");

                    var reopened = Reopen(new LocalProfileStore(directory));
                    if (write == 1 && point != ProfileWritePoint.AfterReplace)
                    {
                        check(reopened.Game.RewardedEncounters.Count == 0 && store.Open().Characters.Single().Experience == 0,
                            "E2 ARQ-09 vitória ainda não gravada é repetível");
                        Send(reopened, "hp", Enemy(reopened, 1), -100);
                    }
                    check(reopened.Progress.AdventureId == instance && !reopened.SettleVictories() &&
                        Reopen(store).Game.RewardedEncounters.SequenceEqual(new[] { 1 }) &&
                        store.Open().Characters.Single().Experience == 1,
                        $"E2 ARQ-09 gravação {write} em {point}: uma concessão");
                });
            }
        }

        ProfileTests.WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var game = Create(store);
            Send(game, "combat");
            var args = new ProcessStartInfo(Environment.ProcessPath) { UseShellExecute = false };
            if (Path.GetFileNameWithoutExtension(args.FileName) == "dotnet")
                args.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);
            args.ArgumentList.Add("--e2-reward-crash");
            args.ArgumentList.Add(directory);
            using var child = Process.Start(args);
            child.WaitForExit();
            check(child.ExitCode == 91 && Reopen(store).Progress.AdventureId == game.Progress.AdventureId &&
                store.Open().Characters.Single().Experience == 1 && !Reopen(store).SettleVictories(),
                "E2 ARQ-09 encerramento de outro processo após flush da intenção mantém uma concessão");
        });

        ProfileTests.WithDirectory(directory =>
        {
            var store = new LocalProfileStore(directory);
            var game = Create(store);
            var profile = store.Open();
            var hero = profile.Characters.Single();
            var item = nameof(E1Gear.WeaponAndShield);
            Send(game, "combat");
            var award = new EncounterReward(game.Progress.AdventureId, 1, profile.Id, hero.Id,
                "fixture-inventory", experience: 0, itemId: item, quantity: 2);
            check(store.GrantReward(award) && !new LocalProfileStore(directory).GrantReward(award)
                && store.Open().Characters.Single().Inventory[item] == 3, "E2 ARQ-09 inventário e deduplicação na mesma gravação");
            bool conflict = false;
            try
            {
                store.GrantReward(new EncounterReward(game.Progress.AdventureId, 1, profile.Id, Guid.NewGuid(),
                    "fixture-inventory", experience: 0, itemId: item, quantity: 3));
            }
            catch (InvalidDataException) { conflict = true; }
            check(conflict && store.Open().Characters.Single().Inventory[item] == 3,
                "E2 ARQ-09 repetição com destinatário ou quantidade divergente é recusada");
        });

        ProfileTests.WithDirectory(directory =>
        {
            var client = new LocalProfileStore(Path.Combine(directory, "client"));
            var clientGame = Create(client);
            var owner = client.Open();
            var character = owner.Characters.Single();
            string hostPath = Path.Combine(directory, "host");
            var host = new LocalProfileStore(hostPath);
            Guid identity = host.OpenRewardHost();
            string key = RewardProof.Key(new string('A', 64));
            string locator = RewardProof.Locator(key);
            string proof = RewardProof.Sign(key, "first");
            var grant = E2LocalAdventure.VictoryReward(clientGame.Progress.AdventureId, 1, owner.Id, character.Id);

            client.SaveRewardKey(identity, owner.Id, character.Id, key);
            check(client.ReadRewardKeys(identity, owner.Id, character.Id).SequenceEqual(new[] { key }) &&
                client.ReadRewardKeys(identity, owner.Id, Guid.NewGuid()).Length == 0 &&
                client.ReadRewardKeys(Guid.NewGuid(), owner.Id, character.Id).Length == 0,
                "VS ARQ-09 credencial persistente tem escopo de anfitrião e ficha");
            var beforeWrite = new LocalProfileStore(hostPath, point =>
            {
                if (point == ProfileWritePoint.AfterFlush) throw new IOException("host write interrupted");
            });
            bool failed = false;
            try { beforeWrite.HoldReward(grant, key); }
            catch (IOException) { failed = true; }
            check(failed && host.ClaimReward(locator, "first", proof) == null,
                "VS ARQ-09 intenção interrompida antes da troca permanece invisível");

            host.HoldReward(grant, key);
            host = new LocalProfileStore(hostPath);
            var offer = host.ClaimReward(locator, "first", proof);
            check(host.OpenRewardHost() == identity && offer != null && !offer.Settled &&
                offer.Award.Id == grant.Id && host.ClaimReward(locator, "next", proof) == null,
                "VS ARQ-09 host reinicia com a mesma concessão e recusa prova de outro desafio");
            check(client.GrantReward(offer.Award) && !client.GrantReward(offer.Award),
                "VS ARQ-09 cliente mantém um recibo mesmo sem ACK");

            failed = false;
            try { beforeWrite.SettleReward(offer); }
            catch (IOException) { failed = true; }
            check(failed && !host.ClaimReward(locator, "first", proof).Settled,
                "VS ARQ-09 ACK interrompido antes da troca preserva o reenvio");
            var afterWrite = new LocalProfileStore(hostPath, point =>
            {
                if (point == ProfileWritePoint.AfterReplace) throw new IOException("host response interrupted");
            });
            failed = false;
            try { afterWrite.SettleReward(offer); }
            catch (IOException) { failed = true; }
            check(failed && host.SettleReward(offer).Settled &&
                host.HoldReward(grant, key).Settled && host.ClaimReward(locator, "first", proof).Settled &&
                client.Open().Characters.Single().Experience == 1,
                "VS ARQ-09 ACK reaplicado após a troca preserva a conclusão e o XP");
        });
    }
}
