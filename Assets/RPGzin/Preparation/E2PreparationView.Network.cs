using System;
using System.Linq;
using System.Threading;
using RPGzin.Online;
using UnityEngine.UIElements;

namespace RPGzin.Preparation
{
    public sealed partial class E2PreparationView
    {
        bool networkOptions, useRelay;
        string networkPort = E3NetworkSession.DefaultPort.ToString();
        int networkCapacity = E3Capacity.DefaultConnections;
        string networkInvite = "";
        string relayCode = "", networkStatusKey;
        CancellationTokenSource openingRelay;
        E3NetworkSession network;

        internal E3NetworkSession Network => network;
        internal VisualElement NetworkControls => content;

        internal void ConnectNetwork(E3Role? hostRole, ushort port, string invite, int capacity, bool audit = false)
        {
            var limit = hostRole.HasValue ? new E3Capacity(capacity) : null;
            AttachNetwork(new E3NetworkSession(port, invite, hostRole, limit, catalog.Package,
                audit && hostRole.HasValue ? contentHash : null));
        }

        void AttachNetwork(E3NetworkSession session)
        {
            network = session;
            network.Changed += Render;
            networkOptions = true;
            Render();
        }

        void ConnectNetwork(E3Role? hostRole)
        {
            string invite = networkInvite.Trim();
            if (hostRole == E3Role.Player && !Guid.TryParseExact(invite, "N", out _))
            {
                ShowNetworkStatus("network.error.invite");
                return;
            }
            if (hostRole.HasValue && (networkCapacity < E3Capacity.MinConnections || networkCapacity > E3Capacity.MaxConnections))
            {
                ShowNetworkStatus("network.error.capacity");
                return;
            }

            networkStatusKey = null;
            if (useRelay)
            {
                if (!hostRole.HasValue && string.IsNullOrWhiteSpace(relayCode))
                    ShowNetworkStatus("network.error.code");
                else
                    OpenRelay(hostRole, invite);
                return;
            }
            if (!ushort.TryParse(networkPort, out ushort port) || port == 0)
            {
                ShowNetworkStatus("network.error.port");
                return;
            }
            try
            {
                ConnectNetwork(hostRole, port, invite, networkCapacity);
            }
            catch (Exception failure) when (failure is ArgumentException || failure is InvalidOperationException)
            {
                ShowNetworkStatus("network.error.local");
            }
        }

        async void OpenRelay(E3Role? hostRole, string invite)
        {
            var limit = hostRole.HasValue ? new E3Capacity(networkCapacity) : null;
            string code = relayCode;
            using var attempt = new CancellationTokenSource();
            openingRelay = attempt;
            ShowNetworkStatus("network.relayOpening");
            try
            {
                var service = await E3Relay.AuthenticateAsync(attempt.Token);
                var relay = await E3Relay.PrepareAsync(service, limit, code, attempt.Token);
                attempt.Token.ThrowIfCancellationRequested();
                networkStatusKey = null;
                AttachNetwork(new E3NetworkSession(relay, invite, hostRole, catalog.Package));
            }
            catch (OperationCanceledException) when (attempt.IsCancellationRequested) { }
            catch (Exception failure)
            {
                if (attempt.IsCancellationRequested) return;
                UnityEngine.Debug.LogWarning($"RPGzin Relay: {failure.GetType().Name}");
                networkStatusKey = "network.error.relay";
            }
            finally
            {
                if (openingRelay == attempt)
                {
                    openingRelay = null;
                    Render();
                }
            }
        }

        void ShowNetworkStatus(string key)
        {
            networkStatusKey = key;
            Render();
        }

        void LeaveNetwork()
        {
            openingRelay?.Cancel();
            openingRelay = null;
            networkStatusKey = null;
            network?.Dispose();
            network = null;
        }

        void SubmitNetworkSheet() => Run(() => network.Send(new E3Request
        {
            action = "sheet", sheet = preparation.Start(E3Sheet.From)
        }));

        void DrawNetwork()
        {
            if (networkStatusKey != null)
                Line(Text(networkStatusKey, E3Capacity.MinConnections, E3Capacity.MaxConnections));
            if (openingRelay != null)
            {
                ActionButton(content, "e3-cancel", Text("network.cancel"), () => { LeaveNetwork(); Render(); });
                return;
            }
            if (network == null)
            {
                ActionButton(content, "e3-options", Text("network.options"), () => { networkOptions = !networkOptions; Render(); });
                if (!networkOptions) return;

                ActionButton(content, "e3-transport", Text(useRelay ? "network.useLocal" : "network.useRelay"), () =>
                {
                    useRelay = !useRelay;
                    ShowNetworkStatus(null);
                });
                if (useRelay)
                {
                    var code = new TextField(Text("network.relayCode")) { value = relayCode, maxLength = 32 };
                    code.RegisterValueChangedCallback(e => relayCode = e.newValue);
                    content.Add(code);
                }
                else
                {
                    var port = new TextField(Text("network.port")) { value = networkPort };
                    port.RegisterValueChangedCallback(e => networkPort = e.newValue);
                    content.Add(port);
                }
                var capacity = new IntegerField(Text("network.capacity", E3Capacity.MinConnections, E3Capacity.MaxConnections))
                    { value = networkCapacity };
                capacity.RegisterValueChangedCallback(e => networkCapacity = e.newValue);
                content.Add(capacity);
                var invite = new TextField(Text("network.masterInvite")) { value = networkInvite, maxLength = 64 };
                invite.RegisterValueChangedCallback(e => networkInvite = e.newValue);
                content.Add(invite);
                ActionButton(content, "e3-generate", Text("network.generateInvite"),
                    () => invite.value = Guid.NewGuid().ToString("N"));

                var actions = Row();
                ActionButton(actions, "e3-host-player", Text("network.hostPlayer"), () => ConnectNetwork(E3Role.Player));
                ActionButton(actions, "e3-host-master", Text("network.hostMaster"), () => ConnectNetwork(E3Role.Master));
                ActionButton(actions, "e3-join", Text(useRelay ? "network.joinRelay" : "network.joinLocal"), () => ConnectNetwork(null));
                return;
            }

            ActionButton(content, "e3-leave", Text("network.leave"), () => { LeaveNetwork(); Render(); });
            if (network.RelayJoinCode is string joinCode)
            {
                Line(Text("network.shareCode", joinCode));
                ActionButton(content, "e3-copy", Text("network.copyCode"), () => UnityEngine.GUIUtility.systemCopyBuffer = joinCode);
            }
            if (!string.IsNullOrEmpty(network.Status)) Line(network.Status);
            var view = network.View;
            if (view == null) return;

            bool master = view.role == E3Role.Master;
            Heading(master ? "Sessão · Mestre" : "Sessão · Jogador");
            Line($"{view.phase} · Revisão {view.revision} · Conexões {view.connections}/{view.maxConnections} · " +
                $"{view.characterSlots} vagas de personagem").name = "e3-revision";
            if (view.OwnSheet != null)
            {
                Line(view.OwnSheet.name).enableRichText = false;
                Line(string.Join(" · ", view.OwnSheet.bar)).name = "e3-confirmed-bar";
            }

            if (view.phase == "preparação")
            {
                if (master)
                    ActionButton(content, "e3-begin", "Iniciar aventura", () => SendNetwork("begin"), view.sheetAdmitted);
                foreach (int actor in view.controllerCandidates)
                    ActionButton(content, "e3-share-" + actor, $"Autorizar personagem adicional ao controlador de #{actor}",
                        () => SendNetwork("share", actor), view.controllerCandidates.Length >= 2);
            }
            else if (master && view.phase == "exploração")
                ActionButton(content, "e3-combat", "Iniciar combate", () => SendNetwork("combat"));

            foreach (int actor in view.ownedActors)
            {
                var entry = view.actors.FirstOrDefault(a => a.id == actor);
                ActionButton(content, "e3-view-" + actor, $"Controlar {entry?.name ?? "#" + actor}",
                    () => SendNetwork("view", actor), view.activeActor != actor).enableRichText = false;
            }

            foreach (var actor in view.actors)
                Line($"#{actor.id} {actor.name} {actor.health}").enableRichText = false;
            foreach (var cast in view.casting)
                Line($"#{cast.actor} prepara {cast.ability} até a rodada {cast.readyRound}");

            if (view.phase == "preparação") return;

            foreach (int actor in view.eligible)
            {
                bool mine = view.ownedActors.Contains(actor);
                ActionButton(content, "e3-select-" + actor,
                    master ? $"Escolher #{actor}" : $"Indicar #{actor}",
                    () => SendNetwork(master ? "choose" : "nominate", actor));
                if (!master && mine)
                    ActionButton(content, "e3-accept-" + actor, $"Aceitar #{actor}", () => SendNetwork("accept", actor));
            }
            if (view.turn != 0 && (view.turn == view.activeActor || (master && view.actors.Any(a => a.id == view.turn && a.monster))))
                ActionButton(content, "e3-pass", "Passar turno", () => SendNetwork("turn", view.turn));
            DrawNetworkGrid(view);
            foreach (string entry in view.history.TakeLast(6)) Line(entry).enableRichText = false;
        }

        void DrawNetworkGrid(E3Snapshot view)
        {
            for (int y = 0; y < 10; y++)
            {
                var row = new VisualElement();
                row.AddToClassList("e2-board-row");
                content.Add(row);
                for (int x = 0; x < 12; x++)
                {
                    var tile = view.tiles.FirstOrDefault(t => t.x == x && t.y == y);
                    var actor = view.actors.FirstOrDefault(a => a.x == x && a.y == y);
                    int tx = x, ty = y;
                    if (tile != null && actor == null && tile.kind == "Floor" && view.activeActor != 0)
                    {
                        var move = ActionButton(row, $"e3-cell-{x}-{y}", "·",
                            () => SendNetwork("move", view.activeActor, tx, ty));
                        move.tooltip = $"Mover para {x}, {y}";
                        move.AddToClassList("e2-tile");
                    }
                    else
                    {
                        string mark = actor != null ? actor.id.ToString() : tile?.kind switch
                        {
                            "Floor" => "·", "Wall" => "■", null => "", _ => "□"
                        };
                        var cell = Line(mark, row);
                        cell.name = actor != null ? "e3-position-" + actor.id : null;
                        cell.tooltip = actor != null ? $"{x}, {y}" : null;
                        cell.AddToClassList("e2-tile");
                    }
                }
            }
            if (view.turn != view.activeActor || view.activeActor == 0) return;
            foreach (var target in view.actors.Where(actor => actor.monster))
            {
                int id = target.id;
                ActionButton(content, "e3-attack-" + id, $"Atacar #{id}",
                    () => SendNetwork("attack", view.activeActor, target: id));
                foreach (string ability in view.OwnSheet?.bar ?? Array.Empty<string>())
                    ActionButton(content, $"e3-ability-{id}-{ability}", $"{AbilityLabel(ability)} em #{id}",
                        () => SendNetwork("ability", view.activeActor, target: id, ability: ability));
            }
        }

        void SendNetwork(string action, int actor = 0, int x = 0, int y = 0, int target = 0, string ability = null) =>
            network.Send(new E3Request { action = action, actor = actor, x = x, y = y, target = target, ability = ability });
    }
}
