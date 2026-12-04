using System;
using System.Diagnostics;
using System.Text;
using RPGzin.Core;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace RPGzin.Online
{
    internal sealed class E3NetworkSession : IDisposable
    {
        internal const ushort DefaultPort = 7783;
        const string Endpoint = "127.0.0.1";
        const string Protocol = "rpgzin-e3-a/1";
        const string RequestMessage = "rpgzin-e3-a/request";
        const string ViewMessage = "rpgzin-e3-a/view";
        const int RequestLimit = 8192, ViewLimit = 65536;
        readonly NetworkManager network;
        readonly E3Authority authority;
        readonly bool audit;
        readonly GameObject host;
        int sequence;
        bool disposed;

        internal E3Snapshot View { get; private set; }
        internal string Status { get; private set; }
        internal string RelayJoinCode { get; }
        internal event Action Changed;
        // Probe captures the same message bytes passed to deserialization on both routes.
        internal event Action<string> Received;

        internal E3NetworkSession(ushort port, string invite, E3Role? hostRole,
            E3Capacity capacity, E1AbilityPackage package, string auditContentHash = null)
            : this(port, null, invite, hostRole, capacity, package, auditContentHash) { }

        internal E3NetworkSession(E3Relay relay, string invite, E3Role? hostRole, E1AbilityPackage package)
            : this(0, relay, invite, hostRole, relay.HostCapacity, package, null) { }

        E3NetworkSession(ushort port, E3Relay relay, string invite, E3Role? hostRole,
            E3Capacity capacity, E1AbilityPackage package, string auditContentHash)
        {
            if ((relay == null && port == 0) || (invite?.Length ?? 0) > 64)
                throw new ArgumentException("Porta ou convite inválido.");
            if (NetworkManager.Singleton != null) throw new InvalidOperationException("Feche a outra mesa antes de conectar.");
            RelayJoinCode = hostRole.HasValue ? relay?.JoinCode : null;
            audit = auditContentHash != null;
            if (hostRole.HasValue)
            {
                var clock = Stopwatch.StartNew();
                authority = new E3Authority(capacity, package, () => clock.ElapsedMilliseconds, hostRole.Value, invite, auditContentHash);
            }

            Status = authority == null ? "Conectando…" : "Abrindo sala…";
            host = new GameObject("E3-A · Transporte");
            var transport = host.AddComponent<UnityTransport>();
            network = host.AddComponent<NetworkManager>();
            try
            {
                if (relay == null) transport.SetConnectionData(Endpoint, port, Endpoint);
                else transport.SetRelayServerData(relay.Data);
                network.NetworkConfig = new NetworkConfig
                {
                    NetworkTransport = transport, EnableSceneManagement = false, ConnectionApproval = true,
                    ConnectionData = Encoding.UTF8.GetBytes(Protocol + "\n" + (authority == null ? invite : ""))
                };
                network.ConnectionApprovalCallback = Approve;
                network.OnClientConnectedCallback += Connected;
                network.OnClientDisconnectCallback += Disconnected;
                network.OnTransportFailure += TransportFailed;
                bool started = authority != null ? network.StartHost() : network.StartClient();
                if (!started) throw new InvalidOperationException("Não foi possível abrir o transporte.");
                network.CustomMessagingManager.RegisterNamedMessageHandler(RequestMessage, ReceiveRequest);
                network.CustomMessagingManager.RegisterNamedMessageHandler(ViewMessage, ReceiveView);
                if (authority != null) Publish();
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            string error = null;
            if (request.ClientNetworkId != NetworkManager.ServerClientId)
            {
                var payload = request.Payload;
                string prefix = Protocol + "\n";
                string body = payload != null && payload.Length <= prefix.Length + 64
                    ? Encoding.UTF8.GetString(payload) : "";
                error = body.StartsWith(prefix, StringComparison.Ordinal)
                    ? authority.Reserve(request.ClientNetworkId, body.Substring(prefix.Length))
                    : "Versão da sessão incompatível.";
            }
            response.Approved = error == null;
            response.Reason = error ?? "";
            response.CreatePlayerObject = false;
            response.Pending = false;
            if (audit && error != null) UnityEngine.Debug.Log($"E3-A CAPACITY refused: {error}");
        }

        void Connected(ulong id)
        {
            if (authority == null) return;
            authority.Connected(id);
            if (id != NetworkManager.ServerClientId) Publish();
        }

        void Disconnected(ulong id)
        {
            if (disposed) return;
            if (authority != null)
            {
                authority.Disconnected(id);
                if (id != NetworkManager.ServerClientId && !network.ShutdownInProgress && network.CustomMessagingManager != null)
                    Publish();
                return;
            }

            View = null;
            Status = string.IsNullOrEmpty(network.DisconnectReason) ? "Conexão encerrada." : network.DisconnectReason;
            Changed?.Invoke();
        }

        void TransportFailed()
        {
            View = null;
            Status = "Falha no transporte da mesa.";
            Changed?.Invoke();
        }

        internal void Tick()
        {
            if (!disposed && authority != null && authority.Poll()) Publish();
        }

        internal void Send(E3Request command)
        {
            if (disposed || View == null) return;
            command.revision = View.revision;
            command.sequence = ++sequence;
            string json = JsonUtility.ToJson(command);
            if (authority == null) SendMessage(RequestMessage, NetworkManager.ServerClientId, json);
            else HandleRequest(NetworkManager.ServerClientId, json);
        }

        void ReceiveRequest(ulong sender, FastBufferReader reader)
        {
            if (authority == null || sender == NetworkManager.ServerClientId || !network.ConnectedClients.ContainsKey(sender)) return;
            if (Read(reader, RequestLimit, out var json)) HandleRequest(sender, json);
        }

        void HandleRequest(ulong sender, string json)
        {
            if (Encoding.UTF8.GetByteCount(json) > RequestLimit) return;
            E3Request request;
            try { request = JsonUtility.FromJson<E3Request>(json); }
            catch (ArgumentException) { return; }

            int previousRevision = authority.Game.Revision;
            string previousHash = audit ? authority.Game.ResolvedStateHash() : null;
            string error = authority.Execute(sender, request);
            if (audit)
            {
                string hash = authority.Game.ResolvedStateHash();
                UnityEngine.Debug.Log($"E3-A AUTH {authority.Project(sender, null).role} {request?.action} actor={request?.actor} " +
                    $"revision={previousRevision}->{authority.Game.Revision} stateEqual={previousHash == hash} result={error ?? "accepted"}");
            }

            if (error == null) Publish();
            else
            {
                if (previousRevision != authority.Game.Revision) Publish();
                PublishTo(sender, error);
            }
        }

        void Publish()
        {
            foreach (ulong id in network.ConnectedClientsIds) PublishTo(id, null);
        }

        void PublishTo(ulong id, string error)
        {
            string json = JsonUtility.ToJson(authority.Project(id, error));
            if (id == NetworkManager.ServerClientId) Deliver(json);
            else SendMessage(ViewMessage, id, json);
        }

        void ReceiveView(ulong sender, FastBufferReader reader)
        {
            if (authority == null && sender == NetworkManager.ServerClientId && Read(reader, ViewLimit, out var json))
                Deliver(json);
        }

        void Deliver(string json)
        {
            var snapshot = JsonUtility.FromJson<E3Snapshot>(json);
            if (snapshot == null || string.IsNullOrEmpty(snapshot.phase) ||
                (View != null && snapshot.revision < View.revision)) return;
            View = snapshot;
            Status = !string.IsNullOrEmpty(snapshot.error) ? snapshot.error :
                snapshot.masterPresent ? "" : "Aguardando o Mestre.";
            Received?.Invoke(json);
            Changed?.Invoke();
        }

        static bool Read(FastBufferReader reader, int limit, out string json)
        {
            json = null;
            if (reader.Length > limit * sizeof(char) + sizeof(int)) return false;
            try
            {
                reader.ReadValueSafe(out json, oneByteChars: false);
                return json != null && Encoding.UTF8.GetByteCount(json) <= limit && reader.Position == reader.Length;
            }
            catch (Exception failure) when (failure is OverflowException || failure is InvalidCastException) { return false; }
        }

        void SendMessage(string message, ulong id, string json)
        {
            using var writer = new FastBufferWriter(sizeof(int) + sizeof(char) * json.Length, Allocator.Temp);
            writer.WriteValueSafe(json);
            network.CustomMessagingManager.SendNamedMessage(message, id, writer, NetworkDelivery.ReliableFragmentedSequenced);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (network != null) network.Shutdown();
            UnityEngine.Object.Destroy(host);
        }
    }
}
