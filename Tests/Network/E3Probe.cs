using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RPGzin.Online;
using RPGzin.Preparation;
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
        E3Role? hostRole = mode == "host" ? E3Role.Player : mode == "capacity-host" ? E3Role.Master : (E3Role?)null;
        ui.ConnectNetwork(hostRole, port, mode is "host" or "master" ? invite : null, capacity, audit: true);
        ui.Network.Received += json => message = json;

        if (mode == "excess")
        {
            while (ui.Network.Status != E3Authority.Full) yield return null;
            Check(View == null, "excedente recusado sem snapshot");
            yield break;
        }

        while (View == null) yield return null;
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
        while (!Exists("host.release")) yield return null;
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
