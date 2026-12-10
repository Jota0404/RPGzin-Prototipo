using System;
using System.Collections.Generic;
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
        static readonly string Protocol = $"rpgzin-e3-a/{E3Wire.Version}";
        const string RequestMessage = "rpgzin-e3-a/request";
        const string ViewMessage = "rpgzin-e3-a/view";
        const string TicketMessage = "rpgzin-e3-a/return";
        const string SampleMessage = "rpgzin-e3-a/sample";
        const int ViewLimit = 65536;
        const long SampleInterval = 1000;
        readonly NetworkManager network;
        readonly UnityTransport transport;
        readonly E3Authority authority;
        readonly bool audit;
        readonly bool measure = Array.IndexOf(Environment.GetCommandLineArgs(), "--e3-metrics") >= 0;
        readonly string transportRegion;
        readonly Dictionary<ulong, long> lastSampleByClient = new Dictionary<ulong, long>();
        readonly GameObject host;
        readonly Stopwatch stopwatch = Stopwatch.StartNew();
        readonly E3Diagnostics diagnostics = new E3Diagnostics();
        int sequence;
        long submittedAt, lastViewAt;
        long lastSampleAt, lastProbeRtt;
        double jitter;
        int samplesSent, samplesReceived, lastEcho;
        bool disposed;

        internal E3Snapshot View { get; private set; }
        internal string Status { get; private set; }
        internal string RelayJoinCode { get; }
        internal string ReturnTicket { get; private set; }
        internal bool IsHost => authority != null;
        internal bool RewardWriteFailed => authority?.RewardWriteFailed == true;
        internal bool WaitingForReward => authority?.WaitingForReward == true;
        internal void RetryHostReward()
        {
            if (authority?.RecordVictory() == true) Publish();
        }

        internal bool Interrupted { get; private set; }
        internal long? ConfirmationMilliseconds { get; private set; }
        internal int ReceivedSamples => samplesReceived;
        internal long ReceivedBytes => diagnostics.receivedBytes;
        internal long DecisionMilliseconds => View == null ? 0 :
            Math.Max(0, View.decisionMilliseconds - (string.IsNullOrEmpty(View.pause) ? stopwatch.ElapsedMilliseconds - lastViewAt : 0));
        internal ulong CurrentRtt => !disposed && network.IsListening && authority == null
            ? transport.GetCurrentRtt(NetworkManager.ServerClientId) : 0;
        internal event Action Changed;
        // Probe captures the same message bytes passed to deserialization on both routes.
        internal event Action<string> Received;

        internal E3NetworkSession(ushort port, string invite, E3Role? hostRole,
            E3Capacity capacity, E1AbilityPackage package, string auditContentHash = null, string returnTicket = null, bool automatic = false,
            LocalProfileStore rewards = null)
            : this(port, null, invite, hostRole, capacity, package, auditContentHash, returnTicket, automatic, rewards) { }

        internal E3NetworkSession(E3Relay relay, string invite, E3Role? hostRole, E1AbilityPackage package, string returnTicket = null)
            : this(0, relay, invite, hostRole, relay.HostCapacity, package, null, returnTicket, false, null) { }

        E3NetworkSession(ushort port, E3Relay relay, string invite, E3Role? hostRole,
            E3Capacity capacity, E1AbilityPackage package, string auditContentHash, string returnTicket, bool automatic, LocalProfileStore rewards)
        {
            if ((relay == null && port == 0) || (invite?.Length ?? 0) > 64)
                throw new ArgumentException("Porta ou convite inválido.");
            if (NetworkManager.Singleton != null) throw new InvalidOperationException("Feche a outra mesa antes de conectar.");
            RelayJoinCode = hostRole.HasValue ? relay?.JoinCode : null;
            transportRegion = relay == null ? "loopback" : relay.Region ?? "indisponível";
            ReturnTicket = returnTicket;
            audit = auditContentHash != null;
            if (hostRole.HasValue)
                authority = new E3Authority(capacity, package, () => stopwatch.ElapsedMilliseconds, hostRole.Value, invite,
                    auditContentHash, automatic: automatic, rewards: rewards);

            Status = authority == null ? "Conectando…" : "Abrindo sala…";
            host = new GameObject("E3-A · Transporte");
            transport = host.AddComponent<UnityTransport>();
            network = host.AddComponent<NetworkManager>();
            try
            {
                if (relay == null) transport.SetConnectionData(Endpoint, port, Endpoint);
                else transport.SetRelayServerData(relay.Data);
                network.NetworkConfig = new NetworkConfig
                {
                    NetworkTransport = transport, EnableSceneManagement = false, ConnectionApproval = true,
                    ConnectionData = Encoding.UTF8.GetBytes(Protocol + "\n" +
                        (authority != null ? "" : returnTicket != null ? "retorno\n" + returnTicket : invite))
                };
                network.ConnectionApprovalCallback = Approve;
                network.OnClientConnectedCallback += Connected;
                network.OnClientDisconnectCallback += Disconnected;
                network.OnTransportFailure += TransportFailed;
                bool started = authority != null ? network.StartHost() : network.StartClient();
                if (!started) throw new InvalidOperationException("Não foi possível abrir o transporte.");
                network.CustomMessagingManager.RegisterNamedMessageHandler(RequestMessage, ReceiveRequest);
                network.CustomMessagingManager.RegisterNamedMessageHandler(ViewMessage, ReceiveView);
                network.CustomMessagingManager.RegisterNamedMessageHandler(TicketMessage, ReceiveTicket);
                network.CustomMessagingManager.RegisterNamedMessageHandler(SampleMessage, ReceiveSample);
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
                string body = payload != null && payload.Length <= prefix.Length + 72
                    ? Encoding.UTF8.GetString(payload) : "";
                if (!body.StartsWith(prefix, StringComparison.Ordinal))
                    error = "Versão da sessão incompatível.";
                else
                {
                    string identity = body.Substring(prefix.Length);
                    const string returning = "retorno\n";
                    if (identity.StartsWith(returning, StringComparison.Ordinal))
                        error = authority.Reserve(request.ClientNetworkId, null, identity.Substring(returning.Length));
                    else if (identity.Length != 0 && !Guid.TryParseExact(identity, "N", out _))
                        error = "Convite de Mestre inválido.";
                    else error = authority.Reserve(request.ClientNetworkId, identity);
                }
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
            var result = authority.Connected(id);
            if (id == NetworkManager.ServerClientId) return;
            if (result.Returned) diagnostics.returns++;
            SendMessage(TicketMessage, id, result.Ticket);
            Publish();
        }

        void Disconnected(ulong id)
        {
            if (disposed) return;
            if (authority != null)
            {
                if (network.ShutdownInProgress) return;
                diagnostics.departures++;
                lastSampleByClient.Remove(id);
                authority.Disconnected(id);
                if (id != NetworkManager.ServerClientId && !network.ShutdownInProgress && network.CustomMessagingManager != null)
                    Publish();
                return;
            }

            View = null;
            Interrupted = true;
            string reason = network.DisconnectReason;
            Status = reason == E3Authority.Full || reason == E3Authority.InvalidReturn ? reason : "";
            Changed?.Invoke();
        }

        void TransportFailed()
        {
            View = null;
            Interrupted = true;
            Status = "";
            Changed?.Invoke();
        }

        internal void Tick()
        {
            if (disposed || Interrupted || !network.IsListening) return;
            if (authority != null)
            {
                if (authority.Poll()) Publish();
                return;
            }
            if (measure && View != null && stopwatch.ElapsedMilliseconds - lastSampleAt >= SampleInterval)
            {
                if (samplesSent != 0)
                    UnityEngine.Debug.Log($"E3 métricas região={transportRegion} rttSdkMs={CurrentRtt} " +
                        $"rttAmostraMs={lastProbeRtt} jitterMs={jitter:0.0} semEco={samplesSent - samplesReceived}/{samplesSent} " +
                        $"bytesRecebidos={diagnostics.receivedBytes} bytesEnviados={diagnostics.sentBytes} " +
                        $"comandoAteUiMs={ConfirmationMilliseconds?.ToString() ?? "-"}");
                lastSampleAt = stopwatch.ElapsedMilliseconds;
                SendSample(NetworkManager.ServerClientId, ++samplesSent);
            }
        }

        void ReceiveSample(ulong sender, FastBufferReader reader)
        {
            if (reader.Length - reader.Position != sizeof(int)) return;
            reader.ReadValueSafe(out int sample);
            long receivedAt = stopwatch.ElapsedMilliseconds;
            if (authority != null)
            {
                if (sender == NetworkManager.ServerClientId || !network.ConnectedClients.ContainsKey(sender) ||
                    (lastSampleByClient.TryGetValue(sender, out long previous) && receivedAt - previous < SampleInterval / 2)) return;
                lastSampleByClient[sender] = receivedAt;
                diagnostics.receivedBytes += sizeof(int);
                SendSample(sender, sample);
            }
            else if (measure && sender == NetworkManager.ServerClientId && sample == samplesSent && sample > lastEcho)
            {
                diagnostics.receivedBytes += sizeof(int);
                long rtt = receivedAt - lastSampleAt;
                if (samplesReceived != 0) jitter += (Math.Abs(rtt - lastProbeRtt) - jitter) / 16;
                lastEcho = sample;
                lastProbeRtt = rtt;
                samplesReceived++;
            }
        }

        void SendSample(ulong recipient, int sample)
        {
            using var writer = new FastBufferWriter(sizeof(int), Allocator.Temp);
            writer.WriteValueSafe(sample);
            diagnostics.sentBytes += writer.Length;
            network.CustomMessagingManager.SendNamedMessage(SampleMessage, recipient, writer, NetworkDelivery.Unreliable);
        }

        internal int Send(E3Request command)
        {
            if (disposed || View == null) return 0;
            command.revision = View.revision;
            command.sequence = ++sequence;
            submittedAt = stopwatch.ElapsedMilliseconds;
            string json = E3Wire.Write(command);
            if (authority == null) SendMessage(RequestMessage, NetworkManager.ServerClientId, json);
            else HandleRequest(NetworkManager.ServerClientId, json);
            return command.sequence;
        }

        void ReceiveRequest(ulong sender, FastBufferReader reader)
        {
            if (authority == null || sender == NetworkManager.ServerClientId || !network.ConnectedClients.ContainsKey(sender)) return;
            diagnostics.receivedBytes += reader.Length - reader.Position;
            if (Read(reader, E3Wire.RequestBytes, out var json)) HandleRequest(sender, json);
            else RejectMalformed(sender);
        }

        void RejectMalformed(ulong sender)
        {
            diagnostics.rejected++;
            if (audit) UnityEngine.Debug.Log("E3 ARQ-10: formato rejeitado antes da autoridade.");
            PublishTo(sender, E3Wire.Invalid);
        }

        void HandleRequest(ulong sender, string json)
        {
            diagnostics.receivedCommands++;
            if (!E3Wire.TryRead(json, out var request))
            {
                RejectMalformed(sender);
                return;
            }

            int previousRevision = authority.Game.Revision;
            string previousHash = audit ? authority.Game.ResolvedStateHash() : null;
            string error = authority.Execute(sender, request);
            if (error == null) diagnostics.accepted++;
            else diagnostics.rejected++;
            if (audit)
            {
                string hash = authority.Game.ResolvedStateHash();
                UnityEngine.Debug.Log($"E3-A AUTH {authority.Project(sender, null).role} {request?.action} actor={request?.actor} " +
                    $"revision={previousRevision}->{authority.Game.Revision} stateEqual={previousHash == hash} result={error ?? "accepted"}");
            }

            if (error == null) Publish(sender, request.sequence);
            else
            {
                if (previousRevision != authority.Game.Revision) Publish();
                PublishTo(sender, error, request.sequence);
            }
        }

        void Publish(ulong? sender = null, int receipt = 0)
        {
            foreach (ulong id in network.ConnectedClientsIds) PublishTo(id, null, id == sender ? receipt : 0);
        }

        void PublishTo(ulong id, string error, int receipt = 0)
        {
            var snapshot = authority.Project(id, error);
            snapshot.acknowledged = receipt;
            snapshot.diagnostics = snapshot.role == E3Role.Master ? new[] { diagnostics } : Array.Empty<E3Diagnostics>();
            string json = JsonUtility.ToJson(snapshot);
            if (id == NetworkManager.ServerClientId) Deliver(json);
            else SendMessage(ViewMessage, id, json);
        }

        void ReceiveTicket(ulong sender, FastBufferReader reader)
        {
            int bytes = reader.Length - reader.Position;
            if (authority == null && sender == NetworkManager.ServerClientId &&
                Read(reader, 64, out var ticket) && E3Authority.IsTicket(ticket))
            {
                diagnostics.receivedBytes += bytes;
                ReturnTicket = ticket;
                Changed?.Invoke();
            }
        }

        void ReceiveView(ulong sender, FastBufferReader reader)
        {
            int bytes = reader.Length - reader.Position;
            if (authority == null && sender == NetworkManager.ServerClientId && Read(reader, ViewLimit, out var json))
            {
                diagnostics.receivedBytes += bytes;
                Deliver(json);
            }
        }

        void Deliver(string json)
        {
            var snapshot = JsonUtility.FromJson<E3Snapshot>(json);
            if (snapshot == null || string.IsNullOrEmpty(snapshot.phase) ||
                (View != null && snapshot.revision < View.revision)) return;
            View = snapshot;
            lastViewAt = stopwatch.ElapsedMilliseconds;
            Status = !string.IsNullOrEmpty(snapshot.error) ? snapshot.error :
                snapshot.masterPresent || snapshot.automatic ? "" : "Aguardando o Mestre.";
            Received?.Invoke(json);
            Changed?.Invoke();
            if (snapshot.acknowledged != 0 && snapshot.acknowledged == sequence)
                ConfirmationMilliseconds = stopwatch.ElapsedMilliseconds - submittedAt;
        }

        static bool Read(FastBufferReader reader, int limit, out string json)
        {
            json = null;
            // NGO advances past the message name hash before invoking the handler.
            if (reader.Length - reader.Position > limit * sizeof(char) + sizeof(int)) return false;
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
            diagnostics.sentBytes += writer.Length;
            network.CustomMessagingManager.SendNamedMessage(message, id, writer, NetworkDelivery.ReliableFragmentedSequenced);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (network != null && network.IsListening)
            {
                network.OnClientStopped += _ => UnityEngine.Object.Destroy(host);
                network.Shutdown();
            }
            else UnityEngine.Object.Destroy(host);
        }
    }
}
