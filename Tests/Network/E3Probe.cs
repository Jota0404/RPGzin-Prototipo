using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RPGzin.Core;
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
        float stop = Time.realtimeSinceStartup + 40;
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
        Debug.Log($"PASS E3-A {mode} completed");
        Mark(mode + ".pass");
        Application.Quit();
    }

    IEnumerator Run()
    {
        ui = FindFirstObjectByType<E2PreparationView>();
        Check(ui != null, "menu da cena abre a preparação");
        ui.OpenWithProfile(() => {}, Path.Combine(directory, mode + "-profile"));
        yield return null;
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
        string[] invalid =
        {
            "", "[]", valid + "{}",
            valid.Replace("\"version\":2", "\"version\":1"),
            valid.Replace("\"version\":2", "\"version\":02"),
            valid.Replace("\"version\":2", "version:2"),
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
