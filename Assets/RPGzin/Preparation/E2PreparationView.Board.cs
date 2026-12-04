using System;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;
using UnityEngine.UIElements;

namespace RPGzin.Preparation
{
    public sealed partial class E2PreparationView
    {
        const ulong Player = 2;
        int x, y, target;
        bool master, explorationReady;

        void Launch() => Run(() =>
        {
            clock.Restart();
            adventure = preparation.Start(snapshot =>
            {
                var session = new E1LabSession(() => clock.ElapsedMilliseconds, snapshot, catalog.Package);
                started = snapshot;
                return session;
            });
            master = explorationReady = false;
            x = y = target = 0;
            focusedKey = "board-return";
        });

        void Update()
        {
            if (adventure != null && adventure.PollDeadline()) Render();
        }

        void DrawBoard()
        {
            var game = adventure.Game;
            ulong viewer = master ? 0 : Player;
            var board = game.View(viewer, master);
            int hero = adventure.UnitFor(Player);
            var active = board.actors.Find(actor => actor.id == board.turnId);
            var selectedActor = board.actors.Find(actor => actor.id == target);
            Heading(Text("board.title", started.Name, RoleLabel(started.Sheet.Role)));
            ActionButton(content, "board-return", Text("board.return"), () => Run(() =>
            {
                clock.Stop();
                adventure = null;
                started = null;
                Reload();
                focusedKey = "back";
            }));
            ActionButton(content, "board-view", Text(master ? "board.player" : "board.master"), () =>
            {
                master = !master;
                x = y = target = 0;
                Render();
            });
            Line(Text("board.state", Text("board.phase." + board.phase), board.round));
            if (active != null) Line(Text("board.turn", ActorLabel(active, hero)));
            if (board.phase == "exploração")
            {
                Line(Text(explorationReady ? "board.signaled" : "board.unsignaled"));
                ActionButton(content, "explore-ready", Text(explorationReady ? "board.unready" : "board.ready"), () =>
                {
                    explorationReady = !explorationReady;
                    Render();
                });
                if (master) Command(content, "combat", "board.combat", 0);
                else Command(content, "move", "board.move", hero);
            }
            if (board.phase == "derrota" && master) Command(content, "recover", "board.recover", 0);

            DrawGrid(board, hero);
            Line(Text("board.target", selectedActor == null ? Text("board.noTarget") : ActorLabel(selectedActor, hero)));
            if (master && selectedActor?.monster == true)
            {
                var threat = game.ThreatFor(selectedActor.id, hero);
                Line(Text("board.threatScore", threat.Score));
                if (threat.Forced) Line(Text("board.threat"));
            }
            foreach (var notice in board.casting)
            {
                var caster = board.actors.Find(actor => actor.id == notice.actor);
                if (caster?.monster == true) Line(Text("board.danger", ActorLabel(caster, hero)));
            }

            if (board.phase == "combate")
            {
                if (active == null)
                {
                    int candidate = board.nominated != 0 ? board.nominated : target;
                    var actions = Row();
                    if (master) Command(actions, "choose", "board.choose", target);
                    else Command(actions, "accept", "board.accept", candidate);
                }
                else if (master || active.id == hero)
                {
                    var actions = Row();
                    Command(actions, "move", "board.move", active.id);
                    Command(actions, "attack", "board.attack", active.id);
                    Command(actions, "turn", "board.pass", active.id);
                    if (master && active.monster)
                    {
                        Command(actions, "runauto", "board.auto", active.id);
                        ActionButton(actions, "prepare-enemy", Text("board.enemyCast"),
                            () => Send("ability", active.id, E1LabSession.Prepared));
                    }
                }
            }

            if (board.phase == "exploração" || active?.id == hero)
            {
                foreach (string id in started.Bar)
                {
                    if (!game.TryGetInstalledAbility(hero, id, out var definition)) continue;
                    int destination = definition.Range == 0 ? hero : target;
                    if (destination != 0)
                    {
                        bool inRange = game.TargetWithinAbilityReach(hero, destination, definition);
                        Line(Text("board.reach", AbilityLabel(id), definition.Range, Text(inRange ? "board.near" : "board.far")));
                    }
                    ActionButton(content, "cast-" + id, AbilityLabel(id), () => Send("ability", hero, id, destination));
                }
            }
        }

        void DrawGrid(DungeonState board, int hero)
        {
            var grid = new ScrollView(ScrollViewMode.Horizontal);
            content.Add(grid);
            var tiles = board.tiles.ToDictionary(tile => (tile.x, tile.y));
            for (int rowIndex = 0; rowIndex < board.height; rowIndex++)
            {
                var row = new VisualElement();
                row.AddToClassList("e2-board-row");
                grid.Add(row);
                for (int column = 0; column < board.width; column++)
                {
                    int cx = column, cy = rowIndex;
                    if (!tiles.TryGetValue((cx, cy), out var tile))
                    {
                        var empty = new VisualElement();
                        empty.AddToClassList("e2-tile");
                        row.Add(empty);
                        continue;
                    }

                    var actor = board.actors.Find(candidate => candidate.x == cx && candidate.y == cy && candidate.hp > 0);
                    string kind = actor == null ? (tile.kind == "Wall" ? "wall" : "floor") :
                        actor.id == hero ? "hero" : actor.monster ? "enemy" : "ally";
                    string label = Text("board.marker." + kind);
                    if (cx == x && cy == y) label = Text("board.marker.selected", label);
                    var button = ActionButton(row, $"cell-{cx}-{cy}", label, () =>
                    {
                        x = cx;
                        y = cy;
                        target = actor?.id ?? 0;
                        Render();
                    });
                    button.tooltip = Text("board.cell", cx, cy, actor == null ? Text("board.tile." + kind) : ActorLabel(actor, hero));
                    button.AddToClassList("e2-tile");
                    button.style.fontSize = 13;
                }
            }
        }

        string ActorLabel(DungeonActor actor, int hero) =>
            actor.id == hero ? started.Name : Text(actor.monster ? "board.enemy" : "board.ally", actor.id);

        void Command(VisualElement row, string action, string label, int actor) =>
            ActionButton(row, action, Text(label), () => Send(action, actor));

        void Send(string action, int actor, string choice = null, int? destination = null)
        {
            Run(() =>
            {
                bool ok = adventure.Send(master ? 0 : Player, new DungeonCommand
                {
                    action = action, actor = actor, choice = choice, x = x, y = y, target = destination ?? target
                }, out _);
                messageKey = ok ? "board.success" : "board.rejected";
            });
        }
    }
}
