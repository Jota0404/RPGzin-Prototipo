using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using RPGzin.Core;
using RPGzin.Lab;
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
        string returnCode, returnTicket;
        ushort returnPort;
        int returnAttempt;
        bool waitingForTransport;
        Label networkDeadline;
        long lastDecisionSecond;
        CancellationTokenSource openingRelay;
        E3NetworkSession network;
        E3Sheet submittedSheet;
        readonly Queue<string> rewardKeys = new Queue<string>();
        Guid rewardClaimCharacter;
        int claimSequence;
        E3Reward pendingReward;
        string attemptedReward;
        bool victorySaved;

        internal E3NetworkSession Network => network;
        internal VisualElement NetworkControls => content;

        internal void ConnectNetwork(E3Role? hostRole, ushort port, string invite, int capacity, bool audit = false,
            string ticket = null, bool automatic = false)
        {
            var limit = hostRole.HasValue ? new E3Capacity(capacity) : null;
            returnPort = port;
            returnCode = null;
            AttachNetwork(new E3NetworkSession(port, invite, hostRole, limit, catalog.Package,
                audit && hostRole.HasValue ? contentHash : null, ticket, automatic, hostRole.HasValue ? store : null));
        }

        void AttachNetwork(E3NetworkSession session)
        {
            network = session;
            network.Changed += UpdateNetworkView;
            networkOptions = true;
            Render();
        }

        void ConnectNetwork(E3Role? hostRole, bool automatic = false)
        {
            returnTicket = null;
            string invite = automatic ? null : networkInvite.Trim();
            if (!automatic && hostRole == E3Role.Player && !Guid.TryParseExact(invite, "N", out _))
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
                ConnectNetwork(hostRole, port, invite, networkCapacity, automatic: automatic);
            }
            catch (Exception failure) when (failure is ArgumentException || failure is InvalidOperationException)
            {
                ShowNetworkStatus("network.error.local");
            }
            catch (Exception failure) when (failure is IOException || failure is UnauthorizedAccessException ||
                failure is InvalidDataException)
            {
                ShowNetworkStatus("network.rewardHostError");
            }
        }

        async void OpenRelay(E3Role? hostRole, string invite, string codeToReturn = null, string ticket = null)
        {
            var limit = hostRole.HasValue ? new E3Capacity(networkCapacity) : null;
            string code = codeToReturn ?? relayCode;
            using var attempt = new CancellationTokenSource();
            openingRelay = attempt;
            ShowNetworkStatus("network.relayOpening");
            try
            {
                var service = await E3Relay.AuthenticateAsync(attempt.Token);
                var relay = await E3Relay.PrepareAsync(service, limit, code, attempt.Token);
                attempt.Token.ThrowIfCancellationRequested();
                networkStatusKey = null;
                returnCode = hostRole.HasValue ? null : code;
                AttachNetwork(new E3NetworkSession(relay, invite, hostRole, catalog.Package, ticket));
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
            returnAttempt++;
            waitingForTransport = false;
            returnTicket = null;
            openingRelay?.Cancel();
            openingRelay = null;
            networkStatusKey = null;
            network?.Dispose();
            network = null;
            submittedSheet = null;
            pendingReward = null;
            attemptedReward = null;
            rewardKeys.Clear();
            claimSequence = 0;
            rewardClaimCharacter = Guid.Empty;
            victorySaved = false;
        }

        void ReturnToNetwork()
        {
            returnTicket = network?.ReturnTicket ?? returnTicket;
            if (returnTicket == null) return;
            network?.Dispose();
            network = null;
            claimSequence = 0;
            waitingForTransport = true;
            ShowNetworkStatus("network.returning");
            StartCoroutine(ReturnAfterShutdown(++returnAttempt));
        }

        IEnumerator ReturnAfterShutdown(int attempt)
        {
            yield return null;
            float giveUp = UnityEngine.Time.realtimeSinceStartup + 3;
            while (Unity.Netcode.NetworkManager.Singleton != null && UnityEngine.Time.realtimeSinceStartup < giveUp &&
                attempt == returnAttempt) yield return null;
            if (!IsOpen || attempt != returnAttempt) yield break;
            waitingForTransport = false;
            if (returnCode != null)
            {
                OpenRelay(null, null, returnCode, returnTicket);
                yield break;
            }
            try
            {
                networkStatusKey = null;
                ConnectNetwork(null, returnPort, null, networkCapacity, ticket: returnTicket);
            }
            catch (Exception failure) when (failure is ArgumentException || failure is InvalidOperationException)
            {
                ShowNetworkStatus("network.error.local");
            }
        }

        void SubmitNetworkSheet() => Run(() =>
        {
            var sheet = preparation.Start(E3Sheet.From);
            if (Guid.TryParse(network.View.rewardHost, out var rewardHost))
            {
                if (!E3Authority.IsTicket(network.ReturnTicket)) throw new InvalidOperationException("reward.ticket");
                try
                {
                    store.SaveRewardKey(rewardHost, Guid.Parse(sheet.profileId), Guid.Parse(sheet.characterId),
                        RewardProof.Key(network.ReturnTicket));
                }
                catch (Exception failure) when (failure is IOException || failure is UnauthorizedAccessException ||
                    failure is InvalidDataException)
                {
                    ShowNetworkStatus("network.rewardRecoveryError");
                    return;
                }
            }
            submittedSheet = sheet;
            network.Send(new E3Request { action = "sheet", sheet = sheet });
        });

        void UpdateNetworkView()
        {
            var view = network.View;
            var offer = view?.Reward;
            if (KnownReward(offer))
            {
                pendingReward = offer;
                if (attemptedReward != offer.receipt) SaveNetworkVictory(offer);
            }
            if (claimSequence != 0 && view?.acknowledged == claimSequence)
                claimSequence = 0;
            if (claimSequence == 0 && view != null && string.IsNullOrEmpty(view.error) &&
                (offer == null || offer.settled))
                RequestNextReward();
            Render();
        }

        bool KnownReward(E3Reward offer) =>
            offer != null && Guid.TryParseExact(offer.profile, "D", out var owner) && owner == profile?.Id &&
            Guid.TryParseExact(offer.character, "D", out var character) &&
            (character == rewardClaimCharacter || offer.character == submittedSheet?.characterId) &&
            Guid.TryParseExact(offer.instance, "D", out var instance) && instance != Guid.Empty;

        void SaveNetworkVictory(E3Reward offer)
        {
            attemptedReward = offer.receipt;
            try
            {
                var award = E2LocalAdventure.VictoryReward(Guid.Parse(offer.instance), 1,
                    Guid.Parse(offer.profile), Guid.Parse(offer.character));
                if (offer.receipt != award.Id) throw new InvalidDataException("reward.receipt");
                store.GrantReward(award);
                LoadSelection(store.Open());
                victorySaved = true;
                if (!offer.settled && network?.View?.Reward?.receipt == offer.receipt)
                    network.Send(new E3Request { action = "reward-ack", receipt = offer.receipt });
            }
            catch (Exception failure) when (failure is IOException || failure is UnauthorizedAccessException ||
                failure is InvalidDataException || failure is OverflowException)
            {
                victorySaved = false;
            }
        }

        void RecoverNetworkRewards()
        {
            if (profile == null || selected == Guid.Empty || !Guid.TryParse(network.View.rewardHost, out var rewardHost))
                return;
            try
            {
                rewardKeys.Clear();
                rewardClaimCharacter = selected;
                foreach (string key in store.ReadRewardKeys(rewardHost, profile.Id, selected))
                    rewardKeys.Enqueue(key);
                RequestNextReward();
            }
            catch (Exception failure) when (failure is IOException || failure is UnauthorizedAccessException ||
                failure is InvalidDataException)
            {
                ShowNetworkStatus("network.rewardRecoveryError");
            }
        }

        void RequestNextReward()
        {
            if (rewardKeys.Count == 0 || network?.View?.rewardChallenge == null) return;
            string key = rewardKeys.Dequeue();
            claimSequence = network.Send(new E3Request
            {
                action = "reward-claim", locator = RewardProof.Locator(key),
                proof = RewardProof.Sign(key, network.View.rewardChallenge)
            });
        }

        void DrawNetwork()
        {
            networkDeadline = null;
            if (networkStatusKey != null)
                Line(Text(networkStatusKey, E3Capacity.MinConnections, E3Capacity.MaxConnections));
            if (openingRelay != null || waitingForTransport)
            {
                ActionButton(content, "e3-cancel", Text("network.cancel"), () => { LeaveNetwork(); Render(); });
                return;
            }
            if (network == null)
            {
                if (returnTicket != null)
                    ActionButton(content, "e3-return", Text("network.reconnect"), ReturnToNetwork);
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
                    var port = new TextField(Text("network.port")) { name = "e3-port", value = networkPort };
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
                if (!useRelay)
                    ActionButton(actions, "e3-host-machine", "Hospedar encontro com Máquina", () =>
                        ConnectNetwork(E3Role.Player, automatic: true));
                ActionButton(actions, "e3-join", Text(useRelay ? "network.joinRelay" : "network.joinLocal"), () => ConnectNetwork(null));
                return;
            }

            ActionButton(content, "e3-leave", Text("menu.back"), () => BeginExit(ExitDestination.Menu));
            if (network.RelayJoinCode is string joinCode)
            {
                Line(Text("network.shareCode", joinCode));
                ActionButton(content, "e3-copy", Text("network.copyCode"), () => UnityEngine.GUIUtility.systemCopyBuffer = joinCode);
            }
            if (!string.IsNullOrEmpty(network.Status)) Line(network.Status);
            var view = network.View;
            if (view == null)
            {
                if (network.Interrupted)
                {
                    Line(Text("network.interrupted"));
                    if (network.ReturnTicket != null)
                        ActionButton(content, "e3-return", Text("network.reconnect"), ReturnToNetwork);
                }
                return;
            }

            bool master = view.role == E3Role.Master;
            Heading(view.automatic ? "Sessão · Máquina × Jogadores" : master ? "Sessão · Mestre" : "Sessão · Jogador");
            if (view.encounterWon)
                Line("Primeiro encontro vencido").name = "e3-encounter-won";
            if (network.RewardWriteFailed)
            {
                Line(Text("network.rewardHostError")).name = "e3-reward-host-error";
                ActionButton(content, "e3-reward-host-retry", Text("exit.retry"), network.RetryHostReward);
            }
            if (KnownReward(view.Reward))
            {
                var offer = view.Reward;
                Line(Text(victorySaved ? "network.rewardSaved" : "network.rewardPending")).name =
                    victorySaved ? "e3-reward-saved" : "e3-reward-pending";
                ActionButton(content, "e3-reward-review", Text("board.rewardReview"),
                    () => { SaveNetworkVictory(offer); Render(); });
            }
            if (view.rewardChallenge != null && selected != Guid.Empty && claimSequence == 0 &&
                (view.Reward == null || view.Reward.settled))
                ActionButton(content, "e3-reward-recover", Text("network.rewardRecover"), RecoverNetworkRewards);
            Line($"{view.phase} · Revisão {view.revision} · Conexões {view.connections}/{view.maxConnections} · " +
                $"{view.characterSlots} vagas de personagem").name = "e3-revision";
            if (!string.IsNullOrEmpty(view.pause))
                Line(Text("network.pause." + view.pause)).name = "e3-paused";
            if (view.decisionMilliseconds > 0)
            {
                networkDeadline = Line("");
                networkDeadline.name = "e3-deadline";
                lastDecisionSecond = -1;
                UpdateNetworkDeadline();
            }
            if (view.nominated != 0) Line(Text("network.nominated", view.nominated));
            if (master && view.diagnostics is { Length: 1 })
            {
                var stats = view.diagnostics[0];
                Line(Text("network.diagnostics", stats.accepted, stats.rejected, stats.departures, stats.returns,
                    stats.receivedBytes, stats.sentBytes)).name = "e3-diagnostics";
            }
            if (view.OwnSheet != null)
            {
                Line(view.OwnSheet.name).enableRichText = false;
                Line(string.Join(" · ", view.OwnSheet.bar)).name = "e3-confirmed-bar";
            }

            if (view.phase == "preparação")
            {
                if (view.canPlay)
                    ActionButton(content, "e3-play", "Jogar encontro", () => SendNetwork("play"));
                if (master)
                    ActionButton(content, "e3-begin", "Iniciar aventura", () => SendNetwork("begin"), view.sheetAdmitted);
                foreach (int actor in view.controllerCandidates)
                    ActionButton(content, "e3-share-" + actor, $"Autorizar personagem adicional ao controlador de #{actor}",
                        () => SendNetwork("share", actor), view.controllerCandidates.Length >= 2);
            }
            else if (master && view.phase == "exploração")
                ActionButton(content, "e3-combat", "Iniciar combate", () => SendNetwork("combat"));
            else if (master && view.phase == "derrota")
                ActionButton(content, "e3-recover", Text("network.recover"), () => SendNetwork("recover"));
            else if (view.canRetry)
                ActionButton(content, "e3-retry", Text("network.retry"), () => SendNetwork("retry"));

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
                bool enemy = view.actors.Any(entry => entry.id == actor && entry.monster);
                if (enemy != master) continue;
                bool mine = view.ownedActors.Contains(actor);
                ActionButton(content, "e3-select-" + actor,
                    Text(master ? "network.choose" : "network.nominate", actor),
                    () => SendNetwork(master ? "choose" : "nominate", actor));
                if (!master && mine)
                    ActionButton(content, "e3-accept-" + actor, Text("network.accept", actor),
                        () => SendNetwork("accept", actor), view.nominated == actor);
            }
            if (view.turn != 0 && view.turn == view.actionActor)
                ActionButton(content, "e3-pass", Text("network.pass"), () => SendNetwork("turn", view.turn));
            DrawNetworkGrid(view);
            foreach (string entry in view.history.TakeLast(6)) Line(entry).enableRichText = false;
        }

        void UpdateNetworkDeadline()
        {
            if (networkDeadline?.panel == null || network == null) return;
            long second = (network.DecisionMilliseconds + 999) / 1000;
            if (lastDecisionSecond == second) return;
            lastDecisionSecond = second;
            networkDeadline.text = Text("network.decision", second);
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
                    if (tile != null && actor == null && tile.kind == "Floor" && view.actionActor != 0)
                    {
                        var move = ActionButton(row, $"e3-cell-{x}-{y}", "·",
                            () => SendNetwork("move", view.actionActor, tx, ty));
                        move.tooltip = Text("network.move", x, y);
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
            if (view.turn != view.actionActor || view.actionActor == 0) return;
            bool sourceIsMonster = view.role == E3Role.Master;
            foreach (var target in view.actors)
            {
                int id = target.id;
                if (target.monster != sourceIsMonster)
                    ActionButton(content, "e3-attack-" + id, Text("network.attack", id),
                        () => SendNetwork("attack", view.actionActor, target: id));
                foreach (string ability in view.actionBar)
                    ActionButton(content, $"e3-ability-{id}-{ability}", Text("network.ability", AbilityLabel(ability), id),
                        () => SendNetwork("ability", view.actionActor, target: id, ability: ability));
            }
        }

        void SendNetwork(string action, int actor = 0, int x = 0, int y = 0, int target = 0, string ability = null) =>
            network.Send(new E3Request { action = action, actor = actor, x = x, y = y, target = target, ability = ability });
    }
}
