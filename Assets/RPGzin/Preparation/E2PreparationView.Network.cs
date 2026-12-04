using System;
using System.Linq;
using RPGzin.Online;
using UnityEngine.UIElements;

namespace RPGzin.Preparation
{
    public sealed partial class E2PreparationView
    {
        bool networkOptions;
        string networkPort = E3NetworkSession.DefaultPort.ToString();
        int networkCapacity = E3Capacity.DefaultConnections;
        string networkInvite = "";
        E3NetworkSession network;

        internal E3NetworkSession Network => network;
        internal VisualElement NetworkControls => content;

        internal void ConnectNetwork(E3Role? hostRole, ushort port, string invite, int capacity, bool audit = false)
        {
            network = new E3NetworkSession(port, invite, hostRole, hostRole.HasValue ? new E3Capacity(capacity) : null,
                catalog.Package, audit && hostRole.HasValue ? contentHash : null);
            network.Changed += Render;
            networkOptions = true;
            Render();
        }

        void ConnectNetwork(E3Role? hostRole)
        {
            try
            {
                if (!ushort.TryParse(networkPort, out ushort port)) throw new ArgumentException("Porta inválida.");
                if (hostRole == E3Role.Player && !Guid.TryParseExact(networkInvite.Trim(), "N", out _))
                    throw new ArgumentException("Gere um convite para o Mestre antes de hospedar como Jogador.");
                ConnectNetwork(hostRole, port, networkInvite.Trim(), networkCapacity);
            }
            catch (Exception failure) when (failure is ArgumentException || failure is InvalidOperationException)
            {
                Line(failure.Message);
            }
        }

        void LeaveNetwork()
        {
            network?.Dispose();
            network = null;
        }

        void SubmitNetworkSheet() => Run(() => network.Send(new E3Request
        {
            action = "sheet", sheet = preparation.Start(E3Sheet.From)
        }));

        void DrawNetwork()
        {
            if (network == null)
            {
                ActionButton(content, "e3-options", "Sessão em rede local", () => { networkOptions = !networkOptions; Render(); });
                if (!networkOptions) return;

                var port = new TextField("Porta local") { value = networkPort };
                port.RegisterValueChangedCallback(e => networkPort = e.newValue);
                content.Add(port);
                var capacity = new IntegerField("Limite de conexões da bancada (2–4)") { value = networkCapacity };
                capacity.RegisterValueChangedCallback(e => networkCapacity = e.newValue);
                content.Add(capacity);
                var invite = new TextField("Convite de Mestre") { value = networkInvite, maxLength = 64 };
                invite.RegisterValueChangedCallback(e => networkInvite = e.newValue);
                content.Add(invite);
                ActionButton(content, "e3-generate", "Gerar convite de Mestre",
                    () => invite.value = Guid.NewGuid().ToString("N"));

                var actions = Row();
                ActionButton(actions, "e3-host-player", "Hospedar como Jogador", () => ConnectNetwork(E3Role.Player));
                ActionButton(actions, "e3-host-master", "Hospedar como Mestre", () => ConnectNetwork(E3Role.Master));
                ActionButton(actions, "e3-join", "Conectar à porta local", () => ConnectNetwork(null));
                return;
            }

            ActionButton(content, "e3-leave", "Sair da sessão em rede", () => { LeaveNetwork(); Render(); });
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
