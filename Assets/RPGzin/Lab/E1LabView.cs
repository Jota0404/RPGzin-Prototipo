using System.Diagnostics;
using System.Linq;
using RPGzin.Core;
using UnityEngine;

namespace RPGzin.Lab
{
    public sealed class E1LabView : MonoBehaviour
    {
        const int Cell = 35;
        const float PanelWidth = 840, PanelHeight = 520, Margin = 8;
        readonly Stopwatch clock = new Stopwatch();
        E1LabSession session;
        long timeOffset;
        ulong identity;
        int x, y, target;
        string feedback;
        Vector2 scroll;

        void Awake()
        {
            var camera = gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.10f, 0.10f);
            camera.cullingMask = 0;
            Restart();
        }

        void Restart()
        {
            timeOffset = 0;
            clock.Reset();
            session = new E1LabSession(() => clock.ElapsedMilliseconds + timeOffset);
            identity = 1;
            x = y = target = 0;
            feedback = "Encontro reiniciado.";
        }

        void Update()
        {
            if (clock.IsRunning) Poll();
        }

        void Poll()
        {
            if (session != null && session.PollDeadline())
                feedback = "Prazo vencido. O agendador avançou.";
        }

        void OnGUI()
        {
            if (session == null) return;
            var state = session.Board;
            var active = state.actors.Find(a => a.id == state.turnId);
            var center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            float availableWidth = Screen.width - 2 * Margin;
            float availableHeight = Screen.height - 2 * Margin;
            float scale = Mathf.Max(1f, Mathf.Min(availableWidth / PanelWidth, availableHeight / PanelHeight));
            float width = Mathf.Min(PanelWidth, availableWidth / scale);
            float height = Mathf.Min(PanelHeight, availableHeight / scale);
            var matrix = GUI.matrix;
            GUIUtility.ScaleAroundPivot(Vector2.one * scale, center);
            GUILayout.BeginArea(new Rect(center.x - width / 2, center.y - height / 2, width, height));
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label($"Laboratório E1 · {session.Profile.Id} · semente {E1LabSession.Seed} · fichas e habilidades sintéticas");
            GUILayout.BeginHorizontal();
            Identity(1, "J1 Mago");
            Identity(2, "J2 Guerreiro");
            Identity(3, "J3 Xamã");
            Identity(0, "Mestre");
            if (GUILayout.Button("Reiniciar")) Restart();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical(GUILayout.Width(state.width * Cell));
            GUILayout.Label("Tabuleiro de inspeção do laboratório");
            DrawBoard(state);
            GUILayout.Label($"Casa ({x},{y}) · alvo {Name(target)}");
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUILayout.Width(395));
            DrawState(state, active);
            DrawControls(state, active);
            GUILayout.Label(feedback);
            GUILayout.Space(8);
            DrawEvents();
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            GUI.matrix = matrix;
        }

        void Identity(ulong id, string label)
        {
            if (GUILayout.Toggle(identity == id, label, GUI.skin.button) && identity != id)
                identity = id;
        }

        void DrawBoard(DungeonState state)
        {
            var board = GUILayoutUtility.GetRect(state.width * Cell, state.height * Cell);
            foreach (var tile in state.tiles)
            {
                var cell = new Rect(board.x + tile.x * Cell, board.y + tile.y * Cell, Cell - 1, Cell - 1);
                var actor = state.actors.Find(a => a.hp > 0 && a.x == tile.x && a.y == tile.y)
                    ?? state.actors.Find(a => a.x == tile.x && a.y == tile.y);
                Color color = tile.kind == "Wall" ? Color.gray : new Color(.23f, .23f, .23f);
                if (actor != null)
                    color = actor.hp == 0 ? Color.black : actor.monster ? new Color(.55f, .15f, .15f)
                        : new Color(.12f, .35f, .55f);
                Fill(cell, color);
                if (tile.x == x && tile.y == y)
                    Fill(new Rect(cell.x, cell.yMax - 3, cell.width, 3), Color.yellow);
                if (actor != null)
                {
                    if (actor.id == state.turnId)
                        Fill(new Rect(cell.x, cell.y, cell.width, 3), Color.white);
                    GUI.Label(new Rect(cell.x + 4, cell.y + 7, cell.width - 4, 20), Tag(actor.id));
                }
                if (GUI.Button(cell, GUIContent.none, GUIStyle.none))
                {
                    x = tile.x;
                    y = tile.y;
                    target = actor?.id ?? 0;
                }
            }
        }

        static void Fill(Rect rect, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        void DrawState(DungeonState state, DungeonActor active)
        {
            var view = session.Game.View(identity, identity == 0);
            string phase = state.phase == "combate" ? (active == null ? "combate / escolha" : "combate / decisão") : state.phase;
            GUILayout.Label($"Fase {phase} · rodada {state.round} · ativo {Name(state.turnId)}");
            GUILayout.Label("Candidatos da identidade: " + (view.eligible.Count == 0
                ? "—" : string.Join(", ", view.eligible.Select(Name))));
            GUILayout.Label("Indicado: " + Name(view.nominated));
            foreach (var actor in state.actors)
            {
                bool hasMana = session.Game.TryGetResource(actor.id, out var resource);
                string mana = hasMana ? $" · mana {resource.Current}/{resource.Maximum}" : "";
                string budget = actor.id == state.turnId
                    ? $" · mov {actor.movement} · P:{Bit(actor.action)} B:{Bit(actor.bonus)} A:{actor.attacks}" : "";
                var preparation = session.Game.AbilityEvents.LastOrDefault(e => e.Actor == actor.id && e.Ability.Prepared);
                string pending = preparation?.Stage == AbilityStage.Started ? " · preparando" : "";
                GUILayout.Label($"{Name(actor.id)} · PV {actor.hp}/{actor.maxHp}{mana}{budget}{pending}");
            }
        }

        void DrawControls(DungeonState state, DungeonActor active)
        {
            if (state.phase != "combate") return;
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(clock.IsRunning, "Tempo real", GUILayout.ExpandWidth(false)))
                clock.Start();
            else
                clock.Stop();
            bool expire = GUILayout.Button(active == null ? "Vencer prazo de escolha (30 s)" : "Vencer prazo de decisão (60 s)");
            GUILayout.EndHorizontal();

            if (expire)
            {
                timeOffset += active == null ? E1LabSession.ChoiceMilliseconds : E1LabSession.DecisionMilliseconds;
                Poll();
                return;
            }

            if (active == null)
            {
                GUILayout.BeginHorizontal();
                Button("Indicar", "nominate", target);
                Button("Aceitar", "accept", target);
                if (identity == 0) Button("Escolher inimigo", "choose", target);
                GUILayout.EndHorizontal();
                return;
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Passo")) Send("move", active.id);
            if (GUILayout.Button("Rota")) MoveRoute(active.id);
            Button("Básico", "attack", active.id);
            Button("Passar turno", "turn", active.id);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (active.owner == 1 || active.monster) Skill("Direta", active.id, E1LabSession.Direct);
            if (active.owner == 1) Skill("Preparar", active.id, E1LabSession.Prepared);
            if (active.owner == 3) Skill("Curar", active.id, E1LabSession.Heal);
            if (active.owner == 3 || active.monster) Skill("Periódico", active.id, E1LabSession.Periodic);
            if (active.monster) Skill("Letal", active.id, E1LabSession.Lethal);
            GUILayout.EndHorizontal();
        }

        void MoveRoute(int actor)
        {
            var view = session.Game.View(identity, identity == 0);
            var mover = view.actors.Find(a => a.id == actor);
            var route = PathPreview.Path(view, mover, mover == null ? 0 : mover.movement / mover.movementStepCost, x, y);
            if (route == null)
                feedback = "Sem rota no orçamento e na visão da identidade. Use Passo para testar a rejeição de uma aresta.";
            else
                Send("path", actor, PathPreview.Encode(route, view.width));
        }

        void Button(string label, string action, int actor)
        {
            if (GUILayout.Button(label)) Send(action, actor);
        }

        void Skill(string label, int actor, string ability)
        {
            if (GUILayout.Button(label)) Send("ability", actor, ability);
        }

        void Send(string action, int actor, string choice = null)
        {
            var command = new DungeonCommand { action = action, actor = actor, target = target, x = x, y = y, choice = choice };
            feedback = session.Send(identity, command, out string error) ? $"Aceito · {choice ?? action}" : $"Recusado · {error}";
        }

        void DrawEvents()
        {
            GUILayout.Label("Eventos recentes do executor");
            var game = session.Game;
            foreach (var turn in game.TurnTransitions.AsEnumerable().Reverse().Take(3))
                GUILayout.Label($"{Tag(turn.Actor)} · {turn.Kind} · {turn.Reason}");
            foreach (var ability in game.AbilityEvents.AsEnumerable().Reverse().Take(3))
                GUILayout.Label($"{Tag(ability.Actor)} → {Tag(ability.Target)} · {ability.Ability.Id} · {ability.Stage}");
            foreach (var impact in game.NumericResults.AsEnumerable().Reverse().Take(3))
                GUILayout.Label($"{Tag(impact.SourceId)} → {Tag(impact.TargetId)} · {impact.Component.Delivery}/{impact.Component.Kind} · "
                    + $"{impact.Outcome} · PV {impact.HealthBefore} → {impact.HealthAfter}");
        }

        static int Bit(bool value) => value ? 1 : 0;
        static string Tag(int actor) => actor switch { 1 => "J1", 2 => "J2", 3 => "J3", 4 => "I1", 5 => "I2", _ => "—" };
        static string Name(int actor) => actor switch
        {
            1 => "J1 Mago", 2 => "J2 Guerreiro", 3 => "J3 Xamã",
            4 => "I1 Vigia", 5 => "I2 Sentinela", _ => "—"
        };
    }
}
