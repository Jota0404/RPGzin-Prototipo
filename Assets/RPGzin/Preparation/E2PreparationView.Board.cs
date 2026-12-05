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
            var prepared = preparation.Start(snapshot => snapshot);
            clock.Restart();
            adventure = E2LocalAdventure.Begin(store, prepared, catalog.Package, contentHash, () => clock.ElapsedMilliseconds);
            ResetBoardFocus();
        });

        void ReadAdventure()
        {
            resumable = null;
            adventureError = null;
            unreadableAdventure = false;
            try
            {
                var checkpoint = store.ReadAdventure();
                if (checkpoint == null) return;
                E2LocalAdventure.Resume(store, checkpoint, contentHash, () => 0);
                resumable = checkpoint;
            }
            catch (ProfileStorageException failure)
            {
                adventureError = failure.Error;
                unreadableAdventure = true;
            }
            catch (System.IO.InvalidDataException failure)
            {
                UnityEngine.Debug.LogWarning(failure);
                unreadableAdventure = true;
            }
        }

        void ResumeAdventure() => Run(() =>
        {
            clock.Restart();
            adventure = E2LocalAdventure.Resume(store, resumable, contentHash, () => clock.ElapsedMilliseconds);
            ResetBoardFocus();
        });

        void ResetBoardFocus()
        {
            master = explorationReady = false;
            x = y = target = 0;
            focusedKey = "board-return";
        }

        void StopAdventure()
        {
            clock.Stop();
            adventure = null;
        }

        void Update()
        {
            network?.Tick();
            UpdateNetworkDeadline();
            if (adventure == null) return;
            try
            {
                if (adventure.PollDeadline()) Render();
            }
            catch (Exception failure) when (failure is System.IO.IOException || failure is UnauthorizedAccessException
                || failure is System.IO.InvalidDataException)
            {
                Run(() => throw failure);
            }
        }

        void DrawBoard()
        {
            var game = adventure.Game;
            ulong viewer = master ? 0 : Player;
            var board = game.View(viewer, master);
            int hero = adventure.UnitFor(Player);
            var active = board.actors.Find(actor => actor.id == board.turnId);
            var selectedActor = board.actors.Find(actor => actor.id == target);
            game.TryGetPlayableProfile(hero, out var sheet);
            Heading(Text("board.title", adventure.Progress.CharacterName, RoleLabel(sheet.Role)));
            ActionButton(content, "board-return", Text("board.return"), () => Run(() =>
            {
                StopAdventure();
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

            if (game.RewardedEncounters.Count != 0)
                ActionButton(content, "review-rewards", Text("board.rewardReview"), () => Run(() =>
                    messageKey = adventure.SettleVictories() ? "board.rewardGranted" : "board.rewardUnchanged"));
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
                    var actions = Row();
                    if (master && selectedActor?.monster == true)
                        Command(actions, "choose", "board.choose", selectedActor.id);
                    var candidate = master ? selectedActor : board.actors.Find(actor => actor.id == hero);
                    if (candidate != null && !candidate.monster && board.eligible.Contains(candidate.id))
                    {
                        ulong owner = master ? candidate.owner : Player;
                        if (board.nominated == candidate.id)
                            ActionButton(actions, "accept", Text("board.accept"), () => Send("accept", candidate.id, sender: owner));
                        else
                            ActionButton(actions, "nominate", Text("board.nominate"), () => Send("nominate", candidate.id, sender: owner));
                    }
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
                foreach (string id in adventure.Progress.Bar)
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
            float tileWidth = 34 * Math.Max(1f, textScale / 100f);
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
                        empty.style.width = tileWidth;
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
                    button.style.width = tileWidth;
                    button.style.height = tileWidth;
                    button.style.fontSize = 13 * textScale / 100f;
                }
            }
        }

        string ActorLabel(DungeonActor actor, int hero) =>
            actor.id == hero ? adventure.Progress.CharacterName : Text(actor.monster ? "board.enemy" : "board.ally", actor.id);

        void Command(VisualElement row, string action, string label, int actor) =>
            ActionButton(row, action, Text(label), () => Send(action, actor));

        void Send(string action, int actor, string choice = null, int? destination = null, ulong? sender = null)
        {
            Run(() =>
            {
                bool ok = adventure.Send(sender ?? (master ? 0 : Player), new DungeonCommand
                {
                    action = action, actor = actor, choice = choice, x = x, y = y, target = destination ?? target
                }, out bool newReward);
                messageKey = newReward ? "board.rewardGranted" : ok ? "board.success" : "board.rejected";
            });
        }
    }
}
