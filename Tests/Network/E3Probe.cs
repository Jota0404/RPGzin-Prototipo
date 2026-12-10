using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RPGzin.Core;
using RPGzin.Lab;
using RPGzin.Online;
using RPGzin.Preparation;
using Unity.Netcode;
using Unity.Networking.Transport.Relay;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class E3Probe : MonoBehaviour
{
    string mode, directory, invite, message;
    int capacity;
    ushort port;
    E2PreparationView ui;
    E3Snapshot View => ui.Network.View;
    string Proof => mode.StartsWith("vs-01-", StringComparison.Ordinal) ? "VS-01" :
        mode.StartsWith("vs-02-", StringComparison.Ordinal) ? "VS-02" : "E3-A";
    string VsProfile => Path.Combine(directory, "vs-02-profile");
    string DurableCase => Environment.GetEnvironmentVariable("RPGZIN_VS_DURABLE");
    string RewardProfile => Path.Combine(directory, "vs-01-warrior-profile");
    string VsExpected => Path.Combine(directory, "vs-02-expected.json");
    const string VsCharacter = "Vigia da bancada VS";
    static readonly string[] VsBar = { "defesa-da-vigia", "desafiar-da-vigia" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-rpgE3Probe");
        if (index == -1) return;
        var probe = new GameObject("E3-A · Probe").AddComponent<E3Probe>();
        probe.mode = args[index + 1];
        probe.directory = args[index + 2];
        probe.port = ushort.Parse(args[index + 3]);
        probe.capacity = int.Parse(args[index + 4]);
        probe.invite = Environment.GetEnvironmentVariable("RPGZIN_E3_INVITE");
    }

    IEnumerator Start()
    {
        // Start after the normal scene/menu initialization.
        yield return null;
        var scenario = Run();
        float stop = Time.realtimeSinceStartup + (Proof == "VS-01" ? 120 : 40);
        while (true)
        {
            try
            {
                if (Time.realtimeSinceStartup > stop)
                    throw new Exception($"Tempo esgotado em {mode}. Estado: {ui?.Network?.Status}");
                if (!scenario.MoveNext()) break;
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                Mark(mode + ".fail");
                Application.Quit(1);
                yield break;
            }
            yield return scenario.Current;
        }
        Debug.Log($"PASS {Proof} {mode} completed");
        Mark(mode + ".pass");
        Application.Quit();
    }

    IEnumerator Run()
    {
        ui = FindFirstObjectByType<E2PreparationView>();
        Check(ui != null, "menu da cena abre a preparação");
        string profile = mode switch
        {
            "vs-02-save" or "vs-02-join" => VsProfile,
            "vs-01-reopen" or "vs-01-reclaim" or "vs-01-quit" => RewardProfile,
            "vs-01-rehost" => Path.Combine(directory, "vs-01-host-profile"),
            _ => Path.Combine(directory, mode + "-profile")
        };
        ui.OpenWithProfile(() => {}, profile);
        yield return null;
        if (mode.StartsWith("vs-02-", StringComparison.Ordinal))
        {
            var proof = CheckSavedSheet();
            while (proof.MoveNext()) yield return proof.Current;
            yield break;
        }
        if (mode == "vs-01-reopen")
        {
            var written = new LocalProfileStore(RewardProfile).Open();
            var character = written.Characters.Single();
            CheckProof(character.Id == written.ActiveCharacterId && character.Name == "Guerreiro E3" &&
                character.Loadouts.Single().Bar.SequenceEqual(new[] { "corte-do-braseiro" }) &&
                character.Experience == 1 && character.RewardReceipts.Count == 1 &&
                ui.NetworkControls.Query<Label>().ToList().Any(label => label.text == "Experiência: 1 XP"),
                "novo processo reabre a mesma ficha com 1 XP e um recibo no XML");
            yield break;
        }
        if (mode is "vs-01-rehost" or "vs-01-reclaim" or "vs-01-impostor" or "vs-01-quit")
        {
            var replay = CheckRewardReplay();
            while (replay.MoveNext()) yield return replay.Current;
            yield break;
        }
        if (mode.StartsWith("vs-01-", StringComparison.Ordinal))
        {
            var proof = CheckEncounter();
            while (proof.MoveNext()) yield return proof.Current;
            yield break;
        }
        if (mode == "relay-offline")
        {
            var proof = CheckRelay();
            while (proof.MoveNext()) yield return proof.Current;
            yield break;
        }
        if (mode == "contracts-offline")
        {
            CheckContracts();
            yield break;
        }
        E3Role? hostRole = mode == "host" ? E3Role.Player :
            mode is "capacity-host" or "loss-host" ? E3Role.Master : (E3Role?)null;
        ui.ConnectNetwork(hostRole, port, mode is "host" or "master" ? invite : null, capacity, audit: true,
            ticket: mode == "wrong-return" ? new string('A', 64) : null);
        ui.Network.Received += json => message = json;

        if (mode == "excess")
        {
            while (ui.Network.Status != E3Authority.Full) yield return null;
            Check(View == null, "excedente recusado sem snapshot");
            yield break;
        }
        if (mode == "wrong-return")
        {
            while (ui.Network.Status != E3Authority.InvalidReturn) yield return null;
            Check(View == null, "aprovação em loopback recusa credencial inválida sem snapshot");
            yield break;
        }

        while (View == null) yield return null;
        if (mode is "loss-host" or "loss-player")
        {
            if (mode == "loss-host")
            {
                Mark(mode + ".ready");
                while (true) yield return null;
            }
            Check(E3Authority.IsTicket(ui.Network.ReturnTicket), "cliente obteve credencial individual");
            while (ui.Network.ReceivedSamples < 2) yield return null;
            Check(ui.Network.ReceivedBytes > 2 * sizeof(int), "telemetria recebe ecos e contabiliza a projeção do cliente");
            Mark(mode + ".ready");
            while (!ui.Network.Interrupted) yield return null;
            Check(View == null && ui.NetworkControls.Q<Button>("e3-return") != null &&
                ui.NetworkControls.Q<Button>("e3-begin") == null, "perda do host termina mesa local com opção de retorno");
            yield break;
        }
        if (mode.StartsWith("capacity-", StringComparison.Ordinal))
        {
            Mark(mode + ".ready");
            while (View.connections != capacity) yield return null;
            Check(View.maxConnections == capacity && View.characterSlots == 3 && View.masterPresent, "limite propagado com trio separado");
            Mark(mode + ".limit");
            if (mode == "capacity-host")
            {
                while (!View.sheetAdmitted) yield return null;
                Button("e3-begin");
                while (View.phase != "exploração" || View.actors.All(a => a.id != 2 || a.x != 3)) yield return null;
                VerifyPosition(2, 3, 2);
                Mark("capacity-host.replicated");
                while (!Exists("capacity-player.pass")) yield return null;
            }
            else
            {
                yield return PrepareSheet();
                while (View.phase != "exploração") yield return null;
                int previous = View.revision;
                Send("move", 2, -1, 2);
                while (View.error != E3Wire.Invalid) yield return null;
                Check(View.revision == previous, "handler de rede recusa coordenada inválida sem mudança de revisão");
                Button("e3-cell-3-2");
                while (View.actors.All(a => a.id != 2 || a.x != 3)) yield return null;
                VerifyPosition(2, 3, 2);
                Capture("resolved");
                while (!Exists("capacity-host.replicated")) yield return null;
            }
            while (!Exists("excess.pass")) yield return null;
            yield break;
        }

        if (mode == "host")
        {
            Check(View.role == E3Role.Player && View.connections == 1, "autoridade local inicia como Jogador");
            Mark("host.ready");
            while (View.connections != capacity || !View.sheetAdmitted) yield return null;
            CheckPlayerPreparation();
            Capture("preparation");
            int revision = View.revision;
            Send("begin");
            Check(View.error == E3Authority.Denied && View.revision == revision, "handler local recusa início de Mestre");
            Send("move", 2, 3, 2);
            Check(View.error == E3Authority.NotOwned && View.revision == revision, "handler local recusa ator alheio");
            Button("e3-share-1");
            Check(View.ownedActors.Length == 1, "voto isolado preserva propriedade");
            Mark("host.denials");
            while (View.phase != "exploração") yield return null;
            CheckPlayerAdventure();
            Capture("adventure");
            while (!Exists("player.moved") || View.actors.All(a => a.id != 2 || a.x != 3)) yield return null;
            Check(View.ownedActors.SequenceEqual(new[] { 1, 3 }), "controle múltiplo após autorização do grupo");
            Button("e3-cell-1-3");
            VerifyPosition(1, 1, 3);
            Capture("resolved");
            Mark("host.moved");
            while (!Exists("master.checked") || !Exists("player.checked")) yield return null;
            while (View.phase != "combate") yield return null;
            Check(!View.actors.Any(a => a.name.StartsWith("lobo")), "combate mantém o inimigo oculto no host-jogador");
            Capture("combat");
            Mark("host.combat");
            while (!Exists("player.id")) yield return null;
            NetworkManager.Singleton.DisconnectClient(ulong.Parse(File.ReadAllText(Path.Combine(directory, "player.id"))));
            while (View.pause != "player") yield return null;
            Check(ui.NetworkControls.Q<Label>("e3-paused") != null && View.diagnostics.Length == 0,
                "host-Jogador recebe pausa e omite diagnósticos do Mestre");
            Mark("host.player-paused");
            while (!Exists("player.returned") || View.pause.Length != 0) yield return null;
            Mark("host.player-resumed");
            while (!Exists("master.id")) yield return null;
            NetworkManager.Singleton.DisconnectClient(ulong.Parse(File.ReadAllText(Path.Combine(directory, "master.id"))));
            while (View.pause != "master") yield return null;
            Check(!View.masterPresent, "saída do Mestre pausa combate com host-Jogador vivo");
            Mark("host.master-paused");
            while (!Exists("master.returned") || View.pause.Length != 0) yield return null;
            Mark("host.release");
            while (!Exists("master.pass") || !Exists("player.pass")) yield return null;
            yield break;
        }

        if (mode == "player")
        {
            Check(View.role == E3Role.Player && View.ownedActors.Length == 0, "Jogador remoto recebe conexão sem controle");
            yield return PrepareSheet();
            while (!View.sheetAdmitted) yield return null;
            Check(View.ownedActors.SequenceEqual(new[] { 2 }) && View.OwnSheet.bar.SequenceEqual(new[] { "corte-do-braseiro" }),
                "recebe ficha E2 confirmada, personagem e barra");
            var stored = new RPGzin.Core.LocalProfileStore(Path.Combine(directory, mode + "-profile")).Open();
            Check(stored.Id.ToString("D") == View.OwnSheet.profileId && stored.ActiveCharacterId.ToString("D") == View.OwnSheet.characterId,
                "GUIDs persistidos iguais à admissão");
            Mark("player.admitted");
            while (!Exists("host.denials")) yield return null;
            CheckPlayerPreparation();
            Capture("preparation");
            int revision = View.revision;
            Send("begin");
            while (string.IsNullOrEmpty(View.error)) yield return null;
            Check(View.error == E3Authority.Denied && View.revision == revision, "handler remoto recusa início de Mestre");
            Send("move", 1, 1, 3);
            while (View.error == E3Authority.Denied) yield return null;
            Check(View.error == E3Authority.NotOwned && View.revision == revision, "handler remoto recusa ator alheio");
            Button("e3-share-1");
            Mark("player.denials");
            while (View.phase != "exploração") yield return null;
            CheckPlayerAdventure();
            Capture("adventure");
            Button("e3-cell-3-2");
            while (View.actors.All(a => a.id != 2 || a.x != 3)) yield return null;
            VerifyPosition(2, 3, 2);
            Capture("resolved");
            Mark("player.moved");
            while (!Exists("host.moved") || View.actors.All(a => a.id != 1 || a.y != 3)) yield return null;
            VerifyPosition(1, 1, 3);
            Mark("player.checked");
            while (View.phase != "combate") yield return null;
            Check(!View.actors.Any(a => a.name.StartsWith("lobo")), "cliente recebe combate sem o inimigo oculto");
            Capture("combat");
            while (!Exists("host.combat")) yield return null;
            var returnConnection = ui.Network;
            var ticket = returnConnection.ReturnTicket;
            Check(E3Authority.IsTicket(ticket), "Jogador recebe credencial individual fora do snapshot");
            int before = View.revision;
            File.WriteAllText(Path.Combine(directory, "player.id"), NetworkManager.Singleton.LocalClientId.ToString());
            while (!returnConnection.Interrupted || !Exists("host.player-paused")) yield return null;
            Button("e3-return");
            while (ui.Network == null || View == null) yield return null;
            message = JsonUtility.ToJson(View);
            Check(View.phase == "combate" && View.ownedActors.SequenceEqual(new[] { 2 }) &&
                View.revision == before && !message.Contains(ticket) && View.diagnostics.Length == 0,
                "retorno do Jogador recupera mesmo ator, revisão e projeção sem segredo");
            Mark("player.returned");
            while (!Exists("host.release")) yield return null;
            yield break;
        }

        Check(View.role == E3Role.Master && View.connections == capacity && View.phase == "preparação", "Mestre remoto aprovado no limite configurado");
        Check(View.spawns.Length == 1 && View.tiles.Length == 120 && View.actors.Count(a => a.monster) == 2 &&
            View.OwnSheet == null && View.ownedActors.Length == 0 && ui.NetworkControls.Q<Button>("e3-begin") != null,
            "Mestre recebe visão de preparação e ferramenta reservada");
        Capture("preparation");
        Mark("master.limit");
        while (!Exists("player.denials") || !Exists("excess.pass")) yield return null;
        Button("e3-begin");
        while (View.phase != "exploração") yield return null;
        Check(View.spawns.Length == 1 && View.tiles.Length == 120 && View.actors.Any(a => a.name.StartsWith("lobo")) &&
            ui.NetworkControls.Q<Button>("e3-combat") != null, "Mestre recebe visão de aventura e inicia a aventura");
        Capture("adventure");
        while (!Exists("host.moved") || View.actors.All(a => a.id != 1 || a.y != 3)) yield return null;
        VerifyPosition(1, 1, 3);
        VerifyPosition(2, 3, 2);
        Button("e3-combat");
        while (View.phase != "combate") yield return null;
        Check(View.actors.Any(a => a.name.StartsWith("lobo")), "Mestre inicia combate autoritativo");
        Capture("combat");
        Mark("master.checked");
        while (!Exists("host.player-resumed")) yield return null;
        int combatRevision = View.revision;
        var masterTicket = ui.Network.ReturnTicket;
        Check(E3Authority.IsTicket(masterTicket), "Mestre recebe credencial individual fora do snapshot");
        File.WriteAllText(Path.Combine(directory, "master.id"), NetworkManager.Singleton.LocalClientId.ToString());
        while (!ui.Network.Interrupted || !Exists("host.master-paused")) yield return null;
        Button("e3-return");
        while (ui.Network == null || View == null) yield return null;
        Check(View.role == E3Role.Master && View.phase == "combate" && View.revision == combatRevision &&
            View.diagnostics is { Length: 1 } && View.diagnostics[0].returns == 2 &&
            ui.NetworkControls.Q<Label>("e3-diagnostics") != null, "Mestre retoma com estado preservado e recebe métricas agregadas");
        Mark("master.returned");
        while (!Exists("host.release")) yield return null;
    }

    IEnumerator CheckEncounter()
    {
        bool machine = capacity == 3;
        bool host = mode == "vs-01-host";
        Button("e3-options");
        ui.NetworkControls.Q<TextField>("e3-port").value = port.ToString();
        ui.NetworkControls.Q<IntegerField>().value = capacity;
        Button(host ? (machine ? "e3-host-machine" : "e3-host-master") : "e3-join");
        while (View == null) yield return null;
        if (host)
        {
            CheckProof(ui.NetworkControls.Q<Button>("e3-play") == null, "abertura aguarda o grupo");
            Mark(mode + ".ready");
        }
        if (mode == "vs-01-mage")
        {
            while (!View.ownedActors.Contains(1)) yield return null;
            Mark(mode + ".ready");
        }
        if (mode == "vs-01-warrior")
        {
            var prepare = PrepareSheet();
            while (prepare.MoveNext()) yield return prepare.Current;
            while (!View.sheetAdmitted) yield return null;
            Mark(mode + ".admitted");
        }

        while (View.connections != capacity || !View.sheetAdmitted ||
            (View.role == E3Role.Player && View.ownedActors.Length == 0)) yield return null;
        int actor = mode switch
        {
            "vs-01-warrior" => 2, "vs-01-shaman" => 3, "vs-01-mage" => 1,
            _ => machine ? 1 : 0
        };
        CheckProof(View.automatic == machine && View.masterPresent == !machine &&
            (actor == 0 ? View.role == E3Role.Master && View.ownedActors.Length == 0 :
                View.role == E3Role.Player && View.ownedActors.SequenceEqual(new[] { actor })),
            actor == 0 ? "Mestre conduz sem vaga de personagem" : $"Jogador controla o personagem #{actor}");
        if (machine) CheckMachineView();
        Mark(mode + ".seated");

        string[] guests = machine ? new[] { "vs-01-warrior", "vs-01-shaman" } :
            new[] { "vs-01-warrior", "vs-01-mage", "vs-01-shaman" };
        if (host)
        {
            while (!guests.All(guest => Exists(guest + ".seated"))) yield return null;
            if (machine) Button("e3-play");
            else
            {
                Button("e3-begin");
                Button("e3-combat");
            }
        }
        while (View.phase != "combate") yield return null;
        var enemy = View.actors.Single(a => a.monster && a.name.StartsWith("goblin"));
        CheckProof(enemy.id == 4, "núcleo abre o encontro de bancada contra o mesmo goblin");

        var defeat = PlayEncounter(actor, machine, winning: false);
        while (defeat.MoveNext()) yield return null;
        CheckProof(View.phase == "derrota" && !View.encounterWon && View.Reward == null &&
            ui.NetworkControls.Q<Label>("e3-reward-saved") == null,
            "derrota pelo combate sem prêmio confirmado");
        if (actor == 2)
        {
            AssertWarriorReward(0);
            if (machine && DurableCase == null)
                File.WriteAllText(Path.Combine(RewardProfile, "rewards"), "bloqueio de escrita da prova");
        }
        string recover = machine ? "e3-retry" : "e3-recover";
        CheckProof((ui.NetworkControls.Q<Button>(recover) != null) == host,
            "controle de retomada aparece somente para o condutor autorizado");
        Mark(mode + ".defeated");
        if (host)
        {
            while (!guests.All(guest => Exists(guest + ".defeated"))) yield return null;
            Button(recover);
            if (!machine) Button("e3-combat");
        }
        while (View.phase != "combate") yield return null;
        var restored = actor == 0 ? View.actors.Where(a => !a.monster).ToArray() :
            View.actors.Where(a => a.id == actor).ToArray();
        CheckProof(restored.Length == (actor == 0 ? 3 : 1) &&
            restored.All(a => a.health.Contains("/") && a.health.Split('/')[0] == a.health.Split('/')[1]) &&
            !View.encounterWon, "checkpoint recupera os PV e mantém o encontro sem prêmio");
        Mark(mode + ".restored");
        if (host)
        {
            while (!guests.All(guest => Exists(guest + ".restored"))) yield return null;
            Mark(mode + ".continue");
        }
        else while (!Exists("vs-01-host.continue")) yield return null;

        if (actor == 2 && DurableCase != null)
        {
            ui.Network.Received += _ =>
            {
                if (View.Reward is not { settled: false } offer) return;
                if (DurableCase == "after")
                {
                    var award = E2LocalAdventure.VictoryReward(Guid.Parse(offer.instance), 1,
                        Guid.Parse(offer.profile), Guid.Parse(offer.character));
                    new LocalProfileStore(RewardProfile).GrantReward(award);
                    AssertWarriorReward(1);
                }
                else AssertWarriorReward(0);
                File.WriteAllText(Path.Combine(directory, "expected-award"), offer.receipt);
                CheckProof(true, DurableCase == "after" ? "interrupção após persistir e antes do ACK" :
                    "interrupção antes de registrar a intenção no cliente");
                Mark("reward.interrupted");
                // Stop before the application can dispatch the offer to the save/ACK handler.
                Thread.Sleep(Timeout.Infinite);
            };
        }
        var victory = PlayEncounter(actor, machine, winning: true);
        while (victory.MoveNext()) yield return null;
        CheckProof(View.phase == "exploração" && View.encounterWon &&
            ui.NetworkControls.Q<Label>("e3-encounter-won") != null,
            "mesmo encontro termina com vitória autoritativa visível");
        if (DurableCase != null)
        {
            if (!host) Mark("reward.observed");
            while (!Exists("reward.interrupted")) yield return null;
            if (host)
            {
                while (!Exists("reward.observed")) yield return null;
                var owner = new LocalProfileStore(RewardProfile).Open();
                var hostStore = new LocalProfileStore(Path.Combine(directory, mode + "-profile"));
                var key = new LocalProfileStore(RewardProfile)
                    .ReadRewardKeys(hostStore.OpenRewardHost(), owner.Id, owner.ActiveCharacterId).Single();
                var record = hostStore.ClaimReward(RewardProof.Locator(key), "probe", RewardProof.Sign(key, "probe"));
                CheckProof(ui.Network.IsHost && record != null && !record.Settled &&
                    record.Award.Id == File.ReadAllText(Path.Combine(directory, "expected-award")),
                    "anfitrião preserva o prêmio pendente em disco antes do ACK");
                Mark("reward.host-interrupted");
                Thread.Sleep(Timeout.Infinite);
            }
            yield break;
        }
        if (actor == 2)
        {
            CheckProof(Guid.TryParseExact(View.Reward?.instance, "D", out var instance) && instance != Guid.Empty,
                "autoridade confirma prêmio à ficha admitida");
            if (machine)
            {
                CheckProof(ui.NetworkControls.Q<Label>("e3-reward-pending") != null &&
                    ui.NetworkControls.Q<Label>("e3-reward-saved") == null,
                    "falha de escrita mantém a confirmação pendente na interface");
                AssertWarriorReward(0);
                Button("e3-leave");
                CheckProof(ui.NetworkControls.Q<Label>("exit-saving") != null && ui.Network != null,
                    "voltar ao menu mantém o transporte durante a tentativa de gravação");
                while (ui.NetworkControls.Q<Label>("exit-failed") == null) yield return null;
                Button("exit-cancel");
                File.Delete(Path.Combine(RewardProfile, "rewards"));
            }
            else
            {
                CheckProof(ui.NetworkControls.Q<Label>("e3-reward-saved") != null,
                    "vitória dispara a gravação pelo fluxo normal");
                AssertWarriorReward(1);
            }

            Button("e3-reward-review");
            AssertWarriorReward(1);
            var rewardStore = new LocalProfileStore(RewardProfile);
            var revision = rewardStore.Open().Revision;
            Button("e3-reward-review");
            CheckProof(rewardStore.Open().Revision == revision &&
                ui.NetworkControls.Q<Label>("e3-reward-saved") != null,
                "reprocessamento da mesma confirmação preserva a revisão e o recibo");
            AssertWarriorReward(1);
            while (!View.Reward.settled) yield return null;
            CheckProof(true, "o anfitrião conclui o registro após o ACK durável");
        }
        else
        {
            var other = new LocalProfileStore(Path.Combine(directory, mode + "-profile")).Open();
            CheckProof(View.Reward == null &&
                ui.NetworkControls.Q<Button>("e3-reward-review") == null &&
                other.Characters.All(c => c.Experience == 0 && c.RewardReceipts.Count == 0),
                "demais papéis veem a vitória sem concessão de ficha");
        }
        Mark(mode + ".won");
        if (host)
        {
            while (!guests.All(guest => Exists(guest + ".won"))) yield return null;
            Mark(mode + ".release");
        }
        else while (!Exists("vs-01-host.release")) yield return null;
    }

    IEnumerator CheckRewardReplay()
    {
        bool host = mode == "vs-01-rehost";
        Button("e3-options");
        ui.NetworkControls.Q<TextField>("e3-port").value = port.ToString();
        ui.NetworkControls.Q<IntegerField>().value = capacity;
        Button(host ? "e3-host-master" : "e3-join");
        while (View == null) yield return null;
        var expected = File.ReadAllText(Path.Combine(directory, "expected-award"));
        if (host)
        {
            CheckProof(View.phase == "preparação" && !View.encounterWon && !View.sheetAdmitted,
                "host reiniciado abre nova mesa sem estado de combate");
            Mark(mode + ".ready");
            while (!Exists("reward.reclaimed")) yield return null;
            yield break;
        }
        CheckProof(View.Reward == null && View.phase == "preparação",
            "nova conexão não recebe oferta sem prova");
        if (mode == "vs-01-impostor")
        {
            var profile = new LocalProfileStore(RewardProfile).Open();
            var victim = profile.Characters.Single();
            var key = new LocalProfileStore(RewardProfile)
                .ReadRewardKeys(Guid.Parse(View.rewardHost), profile.Id, victim.Id).Single();
            // The copied XML carries the same GUIDs, but the profile directory has no recovery key.
            Button("e3-reward-recover");
            int request = ui.Network.Send(new E3Request
            {
                action = "reward-claim", locator = RewardProof.Locator(key), proof = new string('A', 64)
            });
            while (View.acknowledged != request) yield return null;
            CheckProof(View.Reward == null, "GUIDs copiados e comprovante inválido não liberam a oferta");
            request = ui.Network.Send(new E3Request { action = "reward-ack", receipt = expected });
            while (View.acknowledged != request) yield return null;
            CheckProof(View.Reward == null && !string.IsNullOrEmpty(View.error),
                "conexão sem oferta não conclui o prêmio mesmo conhecendo o recibo");
            yield break;
        }

        if (mode == "vs-01-quit")
        {
            string journal = Path.Combine(RewardProfile, "rewards");
            File.WriteAllText(journal, "bloqueio de escrita da prova");
            Button("e3-reward-recover");
            while (View.Reward == null) yield return null;
            CheckProof(View.Reward.receipt == expected && !View.Reward.settled &&
                ui.NetworkControls.Q<Label>("e3-reward-pending") != null,
                "reinício oferece o mesmo prêmio ainda pendente");
            Application.Quit();
            while (ui.NetworkControls.Q<Label>("exit-saving") == null) yield return null;
            CheckProof(ui.Network != null,
                "pedido de encerramento do player adia a saída e mantém a rede");
            while (ui.NetworkControls.Q<Label>("exit-failed") == null) yield return null;
            CheckProof(ui.NetworkControls.Q<Button>("exit-defer") != null,
                "falha real permanece visível e prêmio durável permite sair para recuperar depois");
            File.Delete(journal);
            Mark("reward.quit");
            Button("exit-defer");
            while (true) yield return null;
        }

        AssertWarriorReward(DurableCase == "after" ? 1 : 0);
        Button("e3-reward-recover");
        while (View.Reward == null || !View.Reward.settled) yield return null;
        CheckProof(View.Reward.receipt == expected && ui.NetworkControls.Q<Label>("e3-reward-saved") != null,
            "prova legítima recupera o mesmo prêmio e confirma a conclusão no host");
        AssertWarriorReward(1);
        Button("e3-reward-review");
        AssertWarriorReward(1);
        Button("e3-leave");
        CheckProof(!ui.IsOpen, "sair pelo controle volta ao menu após a gravação");
        Mark("reward.reclaimed");
    }

    void AssertWarriorReward(int amount)
    {
        var character = new LocalProfileStore(RewardProfile).Open().Characters.Single();
        CheckProof(character.Experience == amount && character.RewardReceipts.Count == amount,
            $"XML descartável contém {amount} XP e {amount} recibo(s)");
    }

    IEnumerator PlayEncounter(int actor, bool machine, bool winning)
    {
        bool enemyActed = false;
        int turns = 0;
        while (View.phase == "combate")
        {
            if (machine)
            {
                CheckMachineView();
                enemyActed |= View.actors.Any(a => a.id == 4 && (a.x != 4 || a.y != 2)) ||
                    View.history.Any(entry => entry.Contains("goblin 4 →"));
            }
            if (actor > 0 && View.eligible.FirstOrDefault() == actor)
            {
                if (View.nominated != actor)
                {
                    var nominate = PressAndConfirm("e3-select-" + actor);
                    while (nominate.MoveNext()) yield return null;
                }
                var accept = PressAndConfirm("e3-accept-" + actor);
                while (accept.MoveNext()) yield return null;
            }
            bool playerTurn = actor > 0 && View.turn == actor;
            bool masterTurn = actor == 0 && View.turn == 4;
            if (!playerTurn && !masterTurn)
            {
                yield return null;
                continue;
            }

            turns++;
            int active = View.turn;
            if (masterTurn && !winning)
            {
                int victim = View.actors.First(a => !a.monster && !a.health.StartsWith("0/")).id;
                var attack = PressAndConfirm("e3-ability-" + victim + "-lab-letal");
                while (attack.MoveNext()) yield return null;
            }
            if (winning && (masterTurn || actor == 2 && DistanceFrom(actor, View.actors.Single(a => a.id == 4)) > 1) &&
                ui.NetworkControls.Q<Button>("e3-cell-3-2") != null)
            {
                var move = PressAndConfirm("e3-cell-3-2");
                while (move.MoveNext()) yield return null;
            }
            if (winning && playerTurn && DistanceFrom(actor, View.actors.Single(a => a.id == 4)) <= (actor == 2 ? 1 : 3))
            {
                var attack = PressAndConfirm("e3-attack-4");
                while (attack.MoveNext()) yield return null;
            }
            if (View.phase == "combate" && View.turn == active)
            {
                var pass = PressAndConfirm("e3-pass");
                while (pass.MoveNext()) yield return null;
            }
            yield return null;
        }

        if (!winning && mode == "vs-01-host")
            CheckProof(machine ? enemyActed : turns > 0, machine
                ? "núcleo executou ação automática do goblin" : "Mestre conduziu o goblin pelos controles do encontro");
    }

    void CheckMachineView()
    {
        if (View.role != E3Role.Player || View.masterPresent || View.pause == "master" ||
            ui.Network.Status.Contains("Mestre") || View.spawns.Length != 0 || View.diagnostics.Length != 0 ||
            new[] { "e3-begin", "e3-combat", "e3-recover", "e3-select-4" }.Any(id => ui.NetworkControls.Q<Button>(id) != null))
            throw new Exception("Mesa automática expôs papel ou ferramenta de Mestre.");
    }

    int DistanceFrom(int actor, E3Actor other)
    {
        var origin = View.actors.Single(a => a.id == actor);
        return Math.Max(Math.Abs(origin.x - other.x), Math.Abs(origin.y - other.y));
    }

    IEnumerator PressAndConfirm(string control)
    {
        int previous = View.revision;
        Button(control);
        while (View.revision == previous && string.IsNullOrEmpty(View.error)) yield return null;
        if (!string.IsNullOrEmpty(View.error)) throw new Exception($"{control}: {View.error}");
    }

    IEnumerator CheckSavedSheet()
    {
        if (mode == "vs-02-save")
        {
            ui.NetworkControls.Q<TextField>("character-name").value = VsCharacter;
            foreach (string control in new[] { "create", "fixture", "role-Tank", "gear-WeaponAndShield",
                "ability-desafiar-da-vigia", "ability-defesa-da-vigia", "down-0", "save", "confirm" })
            {
                Button(control);
                yield return null;
            }
            CheckProof(ui.NetworkControls.Q<Button>("start").enabledInHierarchy, "processo de gravação confirma ficha válida");
            var profile = new LocalProfileStore(VsProfile).Open();
            var character = profile.Characters.Single(c => c.Id == profile.ActiveCharacterId);
            var loadout = character.Loadouts.Single(c => c.Id == character.ActiveLoadoutId);
            CheckProof(profile.Id != Guid.Empty && character.Id != Guid.Empty && loadout.Id != Guid.Empty &&
                character.Name == VsCharacter && character.RaceId == nameof(E1Race.Human) &&
                character.ClassId == nameof(E1Class.Warrior) && loadout.RoleId == nameof(E1Role.Tank) &&
                loadout.Equipment.SequenceEqual(new[] { nameof(E1Gear.WeaponAndShield) }) &&
                loadout.Bar.SequenceEqual(VsBar) && File.Exists(Path.Combine(VsProfile, "profile.xml")),
                "XML contém a ficha de Proteção e a barra na ordem escolhida");
            File.WriteAllText(VsExpected, JsonUtility.ToJson(new E3Sheet
            {
                profileId = profile.Id.ToString("D"), characterId = character.Id.ToString("D"),
                loadoutId = loadout.Id.ToString("D"), name = character.Name,
                race = (int)E1Race.Human, actorClass = (int)E1Class.Warrior, role = (int)E1Role.Tank,
                gear = (int)E1Gear.WeaponAndShield, bar = loadout.Bar.ToArray()
            }));
            yield break;
        }

        if (mode == "vs-02-host")
        {
            ui.ConnectNetwork(E3Role.Master, port, null, capacity);
            while (View == null) yield return null;
            Mark(mode + ".ready");
            while (!View.sheetAdmitted) yield return null;
            CheckProof(View.role == E3Role.Master && View.connections == 2 && View.OwnSheet == null &&
                View.actors.Any(actor => actor.id == 2 && actor.name == VsCharacter),
                "autoridade admite o guerreiro e mantém os dados privados fora da visão do Mestre");
            Button("e3-begin");
            while (!Exists("vs-02-join.pass")) yield return null;
            yield break;
        }

        CheckProof(mode == "vs-02-join", "processo separado abre a preparação");
        var expected = JsonUtility.FromJson<E3Sheet>(File.ReadAllText(VsExpected));
        CheckProof(ui.NetworkControls.Q<Button>("role-Tank").text.Contains("Selecionado") &&
            ui.NetworkControls.Q<Button>("gear-WeaponAndShield").text.Contains("Selecionado") &&
            ui.NetworkControls.Q<Button>("loadout-" + Guid.Parse(expected.loadoutId).ToString("N")).text.Contains("Selecionado") &&
            ui.NetworkControls.Query<Label>().ToList().Where(label => label.text == "1. Defesa da Vigia" ||
                label.text == "2. Desafiar da Vigia").Select(label => label.text)
                .SequenceEqual(new[] { "1. Defesa da Vigia", "2. Desafiar da Vigia" }),
            "preparação reabre na configuração gravada e restaura a ordem visível da barra");

        ui.ConnectNetwork(null, port, null, capacity);
        while (View == null) yield return null;
        var submit = ui.NetworkControls.Q<Button>("e3-sheet");
        CheckProof(View.role == E3Role.Player && View.ownedActors.Length == 0 && !submit.enabledInHierarchy,
            "Jogador entra sem ator e precisa confirmar novamente a ficha reaberta");
        Button("confirm");
        Button("e3-sheet");
        while (!View.sheetAdmitted) yield return null;
        var admitted = View.OwnSheet;
        CheckProof(admitted != null && admitted.profileId == expected.profileId &&
            admitted.characterId == expected.characterId && admitted.loadoutId == expected.loadoutId &&
            admitted.name == expected.name && admitted.race == expected.race && admitted.actorClass == expected.actorClass &&
            admitted.role == expected.role && admitted.gear == expected.gear && admitted.bar.SequenceEqual(expected.bar) &&
            View.ownedActors.SequenceEqual(new[] { 2 }) &&
            ui.NetworkControls.Q<Label>("e3-confirmed-bar")?.text == string.Join(" · ", expected.bar),
            "projeção da autoridade confirma os mesmos IDs de perfil, personagem e configuração e a mesma barra");
        while (View.phase != "exploração") yield return null;
        CheckProof(View.ownedActors.SequenceEqual(new[] { 2 }) && View.OwnSheet.loadoutId == expected.loadoutId,
            "ficha admitida entra em exploração com controle sobre o guerreiro");
    }

    void CheckProof(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Debug.Log($"PASS {Proof} {description}");
    }

    static void CheckContracts()
    {
        using var source = new MemoryStream(Resources.Load<TextAsset>("E1/" + PreparationCatalog.PackageId).bytes);
        var package = E1AbilityPackage.Read(source);
        long time = 0;
        var authority = new E3Authority(new E3Capacity(3), package, () => time, E3Role.Master, null, new string('a', 64));
        authority.Connected(0);
        Check(authority.Reserve(4, null) == null, "conexão inicial reservada");
        string ticket = authority.Connected(4).Ticket;
        var sheet = new E3Sheet
        {
            profileId = Guid.NewGuid().ToString("D"), characterId = Guid.NewGuid().ToString("D"),
            loadoutId = Guid.NewGuid().ToString("D"), name = "Ficha de teste",
            race = (int)E1Race.Human, actorClass = (int)E1Class.Warrior,
            role = (int)E1Role.Damage, gear = (int)E1Gear.TwoHandedWeapon,
            bar = new[] { "corte-do-braseiro" }
        };
        string Wire(string action, int sequence = 1, int actor = 0, int x = 0, int y = 0) =>
            E3Wire.Write(new E3Request { action = action, revision = authority.Game.Revision,
                sequence = sequence, actor = actor, x = x, y = y, sheet = sheet });
        string Apply(ulong sender, string encoded) => E3Wire.TryRead(encoded, out var request)
            ? authority.Execute(sender, request) : E3Wire.Invalid;

        string valid = Wire("sheet");
        string version = $"\"version\":{E3Wire.Version}";
        string[] invalid =
        {
            "", "[]", valid + "{}",
            valid.Replace(version, $"\"version\":{E3Wire.Version - 1}"),
            valid.Replace(version, $"\"version\":0{E3Wire.Version}"),
            valid.Replace(version, $"version:{E3Wire.Version}"),
            valid.Replace("\"sequence\":1,", ""),
            valid.Replace("\"sequence\":1", "\"sequence\":\"1\""),
            valid.Replace("\"sequence\":1", "\"sequence\":1,\"sequence\":2"),
            valid.Replace("\"sequence\":1", "\"sequence\":9223372036854775807"),
            valid.Insert(valid.Length - 1, ",\"other\":0"),
            valid.Insert(valid.Length - 1, ","),
            valid.Replace("\"name\":", "\"name\":/* comentário */"),
            valid.Replace(sheet.characterId, "inválido"),
            valid.Replace("corte-do-braseiro", new string('x', 129)),
            valid.Replace("corte-do-braseiro", new string('x', E3Wire.RequestBytes)),
            valid.Replace("\"corte-do-braseiro\"", string.Join(",", Enumerable.Repeat("\"id\"", 33))),
            valid.Replace("\"corte-do-braseiro\"", "\"corte-do-braseiro\",\"corte-do-braseiro\""),
            Wire("move", actor: 2, x: -1),
            Wire("move", actor: 2, x: DungeonGame.Width),
            Wire("move", actor: 0, x: 1),
            Wire("não-existe")
        };
        string hash = authority.Game.ResolvedStateHash();
        int revision = authority.Game.Revision;
        Check(invalid.All(input => Apply(4, input) == E3Wire.Invalid) && authority.Game.Revision == revision &&
            authority.Game.ResolvedStateHash() == hash, $"ARQ-10: {invalid.Length} envelopes recusados e hash autoritativo preservado");
        Check(Apply(4, valid.Replace("corte-do-braseiro", "desconhecida")) != null &&
            authority.Game.ResolvedStateHash() == hash, "habilidade inelegível recusada sem alterar estado");
        Check(Apply(4, valid) == null && authority.Project(4, null).ownedActors.SequenceEqual(new[] { 2 }),
            "ficha válida admite o ator confirmado");
        Check(Apply(4, valid) != null, "repetição da ficha não altera propriedade");
        authority.Disconnected(4);
        Check(authority.Reserve(5, null, sheet.characterId) == E3Authority.InvalidReturn &&
            authority.Reserve(5, null, new string('A', 64)) == E3Authority.InvalidReturn &&
            authority.Reserve(5, null) == null && authority.Connected(5).Ticket != ticket &&
            !authority.Project(5, null).ownedActors.Contains(2), "retorno sem credencial não reassocia o guerreiro");
        Check(authority.Reserve(6, null, ticket) == null && authority.Connected(6).Returned &&
            authority.Project(6, null).ownedActors.SequenceEqual(new[] { 2 }) &&
            authority.Reserve(7, null, ticket) == E3Authority.InvalidReturn, "retorno legítimo reassocia e descarta uso concorrente");

        Check(Apply(0, Wire("begin")) == null && Apply(0, Wire("combat", 2)) == null, "Mestre inicia combate");
        long deadline = authority.Game.RemainingDecisionMilliseconds;
        Check(deadline is 10000 or 60000, "núcleo abre decisão de 10 ou 60 segundos");
        authority.Disconnected(6);
        time += 20000;
        authority.Poll();
        Check(authority.Project(0, null).pause == "player" && authority.Game.RemainingDecisionMilliseconds == deadline,
            "perda no combate suspende decisão no adaptador");
        Check(authority.Reserve(8, null, ticket) == null && authority.Connected(8).Returned, "retorno restaura participante");
        authority.Disconnected(8);
        time += 40000;
        authority.Poll();
        Check(authority.Project(0, null).pause == "" && authority.Game.RemainingDecisionMilliseconds == deadline,
            "segunda queda esgota saldo sem renovação");
        time += deadline;
        Check(authority.Poll(), "núcleo resolve a borda do prazo após suspensão");

        Check(authority.Reserve(9, null, ticket) == null && authority.Connected(9).Returned,
            "retorno após gastar o saldo ainda recupera propriedade na alocação viva");
        E3Snapshot choosing = authority.Project(0, null);
        for (int step = 0; step < 10 && !choosing.eligible.Any(id => id == 1 || id == 2); step++)
        {
            time += authority.Game.RemainingDecisionMilliseconds;
            authority.Poll();
            choosing = authority.Project(0, null);
        }
        int selected = choosing.eligible.First(id => id == 1 || id == 2);
        ulong owner = selected == 1 ? 5UL : 9UL;
        ulong other = selected == 1 ? 9UL : 5UL;
        Check(choosing.decisionMilliseconds == 10000 && Apply(other, Wire("nominate", 2, selected)) == null &&
            authority.Project(owner, null).nominated == selected, "indicação de aliado chega ao controlador durante escolha");
        Check(Apply(other, Wire("accept", 3, selected)) == E3Authority.NotOwned &&
            Apply(owner, Wire("accept", 3, selected)) == null && authority.Project(owner, null).turn == selected &&
            authority.Game.RemainingDecisionMilliseconds == 60000,
            "aceite exclusivo do controlador abre decisão de 60 s");
        string pass = Wire("turn", 4, selected);
        Check(Apply(owner, pass) == null, "passagem de turno autorizada pelo adaptador");
        hash = authority.Game.ResolvedStateHash();
        revision = authority.Game.Revision;
        Check(Apply(owner, pass) != null && authority.Game.Revision == revision && authority.Game.ResolvedStateHash() == hash,
            "duplicata de turno não exerce segunda ação");

        int trustedSequence = 0;
        bool SetDefeated(int actor) => authority.Game.Apply(900, true,
            new DungeonCommand { action = "hp", actor = actor, value = -100,
                revision = authority.Game.Revision, sequence = ++trustedSequence }, out _);
        Check(new[] { 1, 2, 3 }.All(SetDefeated) && authority.Project(0, null).phase == "derrota",
            "bancada de E1 acumula derrota sem alterar o save pessoal");
        Check(Apply(owner, Wire("recover", 5)) == E3Authority.Denied && Apply(0, Wire("recover", 3)) == null &&
            authority.Project(0, null).phase == "exploração" && authority.Project(owner, null).ownedActors.Contains(selected),
            "Mestre recupera o checkpoint vivo após derrota e mantém controle de personagem");
        Check(Apply(0, Wire("combat", 4)) == null && SetDefeated(4) && authority.Game.RewardedEncounters.Count == 1,
            "vitória gera um registro de recompensa na mesa");
        authority.Disconnected(9);
        Check(authority.Reserve(10, null, ticket) == null && authority.Connected(10).Returned &&
            authority.Game.RewardedEncounters.Count == 1 && authority.Project(10, null).ownedActors.Contains(2),
            "saída e retorno após recompensa preservam o registro sem duplicá-lo");

        long elapsed = 0;
        var clock = new E3PauseClock(() => elapsed);
        clock.SetCombat(true);
        clock.SetPlayerMissing(1, true);
        elapsed = 10000;
        clock.SetPlayerMissing(2, true);
        clock.SetMasterMissing(true);
        elapsed = 90000;
        clock.SetMasterMissing(false);
        Check(clock.Remaining(1) == 50000 && clock.Remaining(2) == 60000, "pausa do Mestre preserva saldos dos Jogadores");
        elapsed = 145000;
        Check(clock.Advance() == 0 && clock.Remaining(1) == 0 && clock.Remaining(2) == 5000,
            "saldos sobrepostos correm em paralelo");
        elapsed = 152000;
        Check(clock.Advance() == 2000 && !clock.PlayerPause, "retoma após o último saldo, com excedente de tempo exato");

        var configured = new E3Authority(new E3Capacity(2), package, () => 0, E3Role.Master, null, null,
            choiceMilliseconds: 4000, decisionMilliseconds: 9000);
        configured.Connected(0);
        configured.Reserve(1, null);
        configured.Connected(1);
        string Configure(ulong sender, string action, int sequence) => configured.Execute(sender,
            new E3Request { action = action, sequence = sequence, revision = configured.Game.Revision, sheet = sheet });
        Check(Configure(1, "sheet", 1) == null && Configure(0, "begin", 1) == null &&
            Configure(0, "combat", 2) == null && configured.Game.RemainingDecisionMilliseconds is 4000 or 9000,
            "configuração alternativa de prazos chega ao agendador autoritativo");

        CheckSliceRecovery(package, sheet);
    }

    static void CheckSliceRecovery(E1AbilityPackage package, E3Sheet sheet)
    {
        var authority = new E3Authority(new E3Capacity(3), package, () => 0, E3Role.Player, null, new string('a', 64),
            automatic: true);
        var game = authority.Game;
        authority.Connected(0);
        foreach (ulong connection in new ulong[] { 1, 2 })
        {
            Check(authority.Reserve(connection, null) == null, "VS retoma com três conexões de Jogador");
            authority.Connected(connection);
        }

        string Apply(ulong connection, string action, int sequence)
        {
            string message = E3Wire.Write(new E3Request
                { action = action, sequence = sequence, revision = game.Revision, sheet = sheet });
            return E3Wire.TryRead(message, out var request) ? authority.Execute(connection, request) : E3Wire.Invalid;
        }
        Check(Apply(1, "sheet", 1) == null && Apply(0, "play", 1) == null && authority.Poll() &&
            authority.Project(0, null).phase == "combate", "VS abre encontro automático com o trio admitido");
        int sequence = 0;
        foreach (int actor in new[] { 1, 2, 3 })
            Check(game.Apply(900, true, new DungeonCommand { action = "hp", actor = actor, value = -100,
                sequence = ++sequence, revision = game.Revision }, out _), "VS prepara derrota controlada");
        var defeated = authority.Project(0, null);
        Check(defeated.phase == "derrota" && !defeated.masterPresent && defeated.canRetry &&
            !authority.Project(1, null).canRetry && !authority.Project(2, null).canRetry && !authority.Poll(),
            "VS derrota aguarda retentativa explícita do host-jogador, sem ferramentas de Mestre");
        string hash = game.ResolvedStateHash();
        Check(Apply(1, "retry", 2) == E3Authority.Denied && Apply(0, "recover", 2) == E3Authority.Denied &&
            game.ResolvedStateHash() == hash, "VS recusa retentativa de convidado e preserva o comando reservado ao Mestre");
        Check(Apply(0, "retry", 2) == null && authority.Project(0, null).phase == "exploração" &&
            authority.Project(1, null).ownedActors.SequenceEqual(new[] { 2 }) &&
            game.View(0, true).actors.Where(actor => !actor.monster).All(actor => actor.hp == actor.maxHp) &&
            game.RewardedEncounters.Count == 0, "VS host-jogador recupera o trio e a ficha sem conceder recompensa pela derrota");
        Check(Apply(0, "retry", 3) == E3Authority.Denied && authority.Poll() &&
            authority.Project(0, null).phase == "combate", "VS retomada reabre o encontro uma vez");
    }
    IEnumerator CheckRelay()
    {
        int[] totals = { 2, 3, 4 };
        int[] guests = { 1, 2, 3 };
        for (int i = 0; i < totals.Length; i++)
        {
            var service = new FakeRelay();
            var limit = new E3Capacity(totals[i]);
            var host = E3Relay.PrepareAsync(service, limit, null, CancellationToken.None).GetAwaiter().GetResult();
            Check(service.RequestedGuests == guests[i] && service.CodeRequestedFor == service.AllocationId &&
                host.JoinCode == FakeRelay.Code && ReferenceEquals(host.HostCapacity, limit) &&
                host.Data.IsSecure == 1 && host.Data.Endpoint.Port == FakeRelay.SecurePort,
                $"Relay isolado: {totals[i]} conexões totais, alocação de {guests[i]} convidados por DTLS");
        }

        var joining = new FakeRelay();
        var client = E3Relay.PrepareAsync(joining, null, " abc123 ", CancellationToken.None).GetAwaiter().GetResult();
        Check(joining.JoinedCode == FakeRelay.Code && joining.RequestedGuests == 0 && joining.CodeRequestedFor == Guid.Empty &&
            client.HostCapacity == null && client.Data.IsSecure == 1 && client.Data.Endpoint.Port == FakeRelay.SecurePort,
            "Relay isolado: cliente normaliza código e usa JoinAllocation sem alocar vagas");

        var delayed = new FakeRelay { Pending = new TaskCompletionSource<Allocation>() };
        using var cancellation = new CancellationTokenSource();
        var opening = E3Relay.PrepareAsync(delayed, new E3Capacity(2), null, cancellation.Token);
        cancellation.Cancel();
        delayed.Pending.SetResult(delayed.HostAllocation());
        while (!opening.IsCompleted) yield return null;
        Check(opening.IsCanceled && delayed.CodeRequestedFor == Guid.Empty,
            "Relay isolado: cancelar alocação em curso impede pedir código ou iniciar o transporte");

        Button("e3-options");
        Check(ui.NetworkControls.Q<Button>("e3-join").text.StartsWith("⟦"), "controle local segue as chaves de localização");
        Button("e3-transport");
        Check(ui.NetworkControls.Q<Button>("e3-join").text.Contains("Conectar pelo Relay") &&
            ui.NetworkControls.Q<Button>("e3-join").text.StartsWith("⟦"), "seletor de Relay e ação localizada na interface");
        Button("e3-join");
        Check(ui.Network == null && ui.NetworkControls.Query<Label>().ToList()
            .Any(label => label.text.StartsWith("⟦Informe o código Relay")),
            "interface rejeita código vazio antes de autenticar");
    }

    sealed class FakeRelay : IRelayService
    {
        internal const string Code = "ABC123";
        internal const int SecurePort = 8071;
        internal readonly Guid AllocationId = Guid.NewGuid();
        internal int RequestedGuests;
        internal string JoinedCode;
        internal Guid CodeRequestedFor;
        internal TaskCompletionSource<Allocation> Pending;

        static List<RelayServerEndpoint> Endpoints() => new List<RelayServerEndpoint>
        {
            new RelayServerEndpoint("udp", default, false, false, "127.0.0.1", 8070),
            new RelayServerEndpoint("dtls", default, false, true, "127.0.0.1", SecurePort)
        };

        static byte[] Key() => new byte[RelayHMACKey.k_Length];
        static byte[] ConnectionData() => new byte[RelayConnectionData.k_Length];
        internal Allocation HostAllocation() => new Allocation(AllocationId, Endpoints(), null, Key(), ConnectionData(),
            AllocationId.ToByteArray(), "fixture");

        public Task<Allocation> CreateAllocationAsync(int maxConnections, string region = null)
        {
            RequestedGuests = maxConnections;
            return Pending?.Task ?? Task.FromResult(HostAllocation());
        }

        public Task<string> GetJoinCodeAsync(Guid allocationId)
        {
            CodeRequestedFor = allocationId;
            return Task.FromResult(Code);
        }

        public Task<JoinAllocation> JoinAllocationAsync(string joinCode)
        {
            JoinedCode = joinCode;
            return Task.FromResult(new JoinAllocation(AllocationId, Endpoints(), null, Key(), ConnectionData(),
                AllocationId.ToByteArray(), "fixture", ConnectionData()));
        }

        public Task<List<Region>> ListRegionsAsync() => throw new NotSupportedException();
    }

    IEnumerator PrepareSheet()
    {
        ui.NetworkControls.Q<TextField>("character-name").value = "Guerreiro E3";
        foreach (string control in new[] { "create", "fixture", "gear-TwoHandedWeapon", "ability-corte-do-braseiro", "save", "confirm", "e3-sheet" })
        {
            Button(control);
            yield return null;
        }
    }

    void CheckPlayerPreparation()
    {
        Check(View.role == E3Role.Player && View.phase == "preparação" && View.tiles.Length == 0 && View.spawns.Length == 0 &&
            View.actors.All(a => a.controlled && a.x == -1 && a.y == -1) &&
            ui.NetworkControls.Q<Button>("e3-begin") == null, "preparação do Jogador omite mapa, posições e ferramentas do Mestre");
        Check(mode == "player" ? View.OwnSheet != null : View.OwnSheet == null, "ficha publicada apenas para seu controlador");
    }

    void CheckPlayerAdventure()
    {
        Check(View.tiles.Length > 0 && View.tiles.Length < 120 && View.spawns.Length == 0 &&
            View.actors.All(a => !a.name.StartsWith("lobo")) && ui.NetworkControls.Q<Button>("e3-combat") == null,
            "aventura do Jogador omite entrada, inimigo oculto e ferramenta do Mestre");
        Check(!message.Contains("\"owner\"") && !message.Contains("\"armor\"") &&
            (mode == "player" || !message.Contains("corte-do-braseiro")), "campos privados ausentes da publicação");
    }

    void VerifyPosition(int actor, int x, int y)
    {
        Check(View.actors.Any(a => a.id == actor && a.x == x && a.y == y) &&
            ui.NetworkControls.Q<Label>("e3-position-" + actor)?.tooltip == $"{x}, {y}" &&
            ui.NetworkControls.Q<Label>("e3-revision").text.Contains($"Revisão {View.revision}"),
            $"revisão {View.revision} e posição confirmada de #{actor} em {x},{y} chegam à interface");
    }

    void Send(string action, int actor = 0, int x = 0, int y = 0) =>
        ui.Network.Send(new E3Request { action = action, actor = actor, x = x, y = y });

    void Button(string id)
    {
        var button = ui.NetworkControls.Q<Button>(id);
        if (button == null || !button.enabledInHierarchy) throw new Exception("Controle indisponível: " + id);
        using var submit = NavigationSubmitEvent.GetPooled();
        submit.target = button;
        button.SendEvent(submit);
    }

    void Capture(string phase) => File.WriteAllText(Path.Combine(directory, mode + "-" + phase + ".json"), message);
    bool Exists(string name) => File.Exists(Path.Combine(directory, name));
    void Mark(string name) => File.WriteAllText(Path.Combine(directory, name), "");
    static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Debug.Log("PASS E3-A " + description);
    }
}
