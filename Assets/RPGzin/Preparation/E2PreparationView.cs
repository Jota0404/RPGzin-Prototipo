using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using RPGzin.Core;
using RPGzin.Lab;
using RPGzin.Online;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;

namespace RPGzin.Preparation
{
    public sealed partial class E2PreparationView : MonoBehaviour
    {
        readonly Stopwatch clock = new Stopwatch();
        GameObject host, inputHost;
        PanelSettings panel;
        VisualElement root, content;
        ScrollView scroll;
        IVisualElementScheduledItem restoreFocus;
        bool renderedBoard;
        Action onClose;
        E2Text text;
        LocalProfileStore store;
        PreparationCatalog catalog;
        CharacterPreparation preparation;
        PlayerProfile profile;
        Guid selected;
        E1Role role = E1Role.Damage;
        string newName, messageKey, focusedKey;
        ProfileStorageError? storageError;
        E2LocalAdventure adventure;
        LocalAdventureCheckpoint resumable;
        string contentHash;
        ProfileStorageError? adventureError;
        bool unreadableAdventure;
        bool stale;
        int textScale = 100;

        internal bool IsOpen => host != null;
        internal string OpenLabel => (text ??= LoadText()).Get("menu.open");

        static E2Text LoadText()
        {
            using var source = new MemoryStream(Resources.Load<TextAsset>("E2/pt-BR").bytes);
            return new E2Text(source, Environment.GetCommandLineArgs().Contains("--e2-pseudo") ? "qps-ploc" : "pt-BR");
        }

        internal void Open(Action closed) => OpenWithProfile(closed, Path.Combine(Application.persistentDataPath, "E2"));

        internal void OpenWithProfile(Action closed, string profilePath)
        {
            if (IsOpen) return;
            onClose = closed;
            text ??= LoadText();
            store = new LocalProfileStore(profilePath);
            if (EventSystem.current == null)
                inputHost = new GameObject(nameof(E2PreparationView), typeof(EventSystem), typeof(InputSystemUIInputModule));
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("E2/Theme");
            host = new GameObject("E2 UI");
            host.transform.SetParent(transform, false);
            var document = host.AddComponent<UIDocument>();
            document.panelSettings = panel;
            root = document.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("E2/Preparation"));
            root.AddToClassList("e2-screen");
            scroll = new ScrollView { name = "e2-scroll" };
            scroll.style.flexGrow = 1;
            content = new VisualElement();
            content.AddToClassList("e2-content");
            scroll.Add(content);
            root.Add(scroll);
            renderedBoard = false;
            focusedKey = "back";
            Run(() =>
            {
                byte[] bytes = Resources.Load<TextAsset>("E1/" + PreparationCatalog.PackageId).bytes;
                contentHash = E2LocalAdventure.HashContent(bytes);
                using var source = new MemoryStream(bytes);
                catalog = new PreparationCatalog(E1AbilityPackage.Read(source));
                preparation = new CharacterPreparation(store, catalog);
                Reload();
            });
        }

        enum ExitDestination { Menu, Player }
        ExitDestination exitDestination;
        bool exitRunning, exitFailed, allowQuit;

        void OnEnable() => Application.wantsToQuit += WantsToQuit;
        void OnDisable() => Application.wantsToQuit -= WantsToQuit;

        bool WantsToQuit()
        {
            if (allowQuit || !IsOpen) return true;
            // A window/OS quit follows the same settlement as the menu button.
            if (!exitRunning && !exitFailed && !ExitHasWork) return true;
            BeginExit(ExitDestination.Player);
            return false;
        }

        bool ExitHasWork => network?.RewardWriteFailed == true || network?.WaitingForReward == true ||
            pendingReward is { settled: false };

        void BeginExit(ExitDestination destination)
        {
            if (exitRunning || exitFailed) return;
            exitDestination = destination;
            if (!ExitHasWork)
            {
                EndExit();
                return;
            }
            exitRunning = true;
            Render();
            StartCoroutine(SettleBeforeExit());
        }

        IEnumerator SettleBeforeExit()
        {
            yield return null;
            if (network?.RewardWriteFailed == true) network.RetryHostReward();
            if (pendingReward is { settled: false }) SaveNetworkVictory(pendingReward);

            float deadline = Time.realtimeSinceStartup + 2f;
            while (ExitHasWork && network?.Interrupted == false && Time.realtimeSinceStartup < deadline)
                yield return null;

            exitRunning = false;
            if (network?.RewardWriteFailed == true || pendingReward is { settled: false } && !victorySaved)
            {
                exitFailed = true;
                Render();
                yield break;
            }
            EndExit();
        }

        void EndExit()
        {
            exitRunning = exitFailed = false;
            switch (exitDestination)
            {
                case ExitDestination.Player:
                    allowQuit = true;
                    LeaveNetwork();
                    Application.Quit();
                    break;
                default:
                    Close();
                    break;
            }
        }

        void DrawExit()
        {
            Line(Text(exitRunning ? "exit.saving" : "exit.failed")).name =
                exitRunning ? "exit-saving" : "exit-failed";
            if (!exitFailed) return;
            ActionButton(content, "exit-retry", Text("exit.retry"), () =>
            {
                exitFailed = false;
                BeginExit(exitDestination);
            });
            if (network?.RewardWriteFailed != true && pendingReward is { settled: false })
            {
                Line(Text("exit.deferred"));
                ActionButton(content, "exit-defer", Text("exit.defer"), EndExit);
            }
            ActionButton(content, "exit-cancel", Text("exit.cancel"), () =>
            {
                exitFailed = false;
                Render();
            });
        }

        void Close()
        {
            restoreFocus?.Pause();
            host.SetActive(false);
            if (inputHost != null) inputHost.SetActive(false);
            Destroy(host);
            Destroy(inputHost);
            Destroy(panel);
            host = null;
            LeaveNetwork();
            StopAdventure();
            onClose?.Invoke();
        }

        void OnDestroy()
        {
            LeaveNetwork();
            if (inputHost != null) Destroy(inputHost);
            if (panel != null) Destroy(panel);
        }

        void Run(Action action)
        {
            try
            {
                messageKey = null;
                action();
                Render();
            }
            catch (ProfileStorageException failure)
            {
                StopAdventure();
                storageError = failure.Error;
                stale = true;
                preparation?.Clear();
                messageKey = "error." + failure.Error;
                Render();
            }
            catch (Exception failure) when (failure is IOException || failure is UnauthorizedAccessException || failure is InvalidDataException)
            {
                UnityEngine.Debug.LogWarning(failure);
                StopAdventure();
                stale = true;
                messageKey = "error.io";
                Render();
            }
            catch (Exception failure) when (failure is InvalidOperationException || failure is ArgumentException)
            {
                UnityEngine.Debug.LogWarning(failure);
                messageKey = catalog == null ? "error.catalog" : "error.start";
                Render();
            }
        }

        void Reload()
        {
            profile = null;
            var loaded = store.Open();
            ReadAdventure();
            LoadSelection(resumable == null ? loaded : store.Open());
        }

        void LoadSelection(PlayerProfile loaded)
        {
            profile = loaded;
            storageError = null;
            stale = false;
            textScale = profile.TextScale;
            selected = profile.ActiveCharacterId != Guid.Empty ? profile.ActiveCharacterId :
                profile.Characters.FirstOrDefault()?.Id ?? Guid.Empty;
            if (selected == Guid.Empty) preparation.Clear();
            else SelectCharacter(selected);
        }

        void SelectCharacter(Guid character)
        {
            preparation.Select(character);
            selected = character;
            role = preparation.Draft.RoleId == nameof(E1Role.Tank) ? E1Role.Tank : E1Role.Damage;
        }

        void Render()
        {
            if (!IsOpen) return;
            bool networkBoard = network?.View is { phase: not "preparação" };
            bool board = adventure != null || networkBoard;
            bool changedScreen = board != renderedBoard;
            Vector2 previousOffset = changedScreen ? Vector2.zero : scroll.scrollOffset;
            renderedBoard = board;

            content.Clear();
            content.style.fontSize = Math.Max(1, 16f * textScale / 100f);
            if (exitRunning || exitFailed) DrawExit();
            else if (networkBoard) DrawNetwork();
            else if (board) DrawBoard();
            else DrawPreparation();
            if (messageKey != null) Line(Text(messageKey));

            var preferred = focusedKey == null ? null : content.Q<VisualElement>(focusedKey);
            restoreFocus?.Pause();
            restoreFocus = root.schedule.Execute(() =>
            {
                if (preferred?.panel != null && preferred.enabledInHierarchy) preferred.Focus();
                scroll.scrollOffset = previousOffset;
            });
        }

        void DrawPreparation()
        {
            ActionButton(content, "back", Text("menu.back"), () => BeginExit(ExitDestination.Menu));
            Heading(Text("profile.title"));
            Line(Text("profile.experimental"));
            DrawNetwork();
            if (profile == null || stale)
            {
                ActionButton(content, "reload", Text("profile.reload"), () => Run(Reload));
                if (storageError is ProfileStorageError.Corrupt or ProfileStorageError.IncompatibleVersion or ProfileStorageError.RecoveryRequired)
                    ActionButton(content, "restore", Text("profile.recover"), () => Run(() =>
                    {
                        store.RestoreBackup();
                        Reload();
                        messageKey = "profile.recovered";
                    }));
                return;
            }

            if (network == null && resumable != null)
                ActionButton(content, "resume", Text("board.resume", resumable.CharacterName), ResumeAdventure);
            if (network == null && unreadableAdventure)
            {
                Line(Text("board.recoveryRequired"));
                if (adventureError.HasValue)
                    ActionButton(content, "restore-adventure", Text("board.restore"), () => Run(() =>
                    {
                        store.RestoreAdventureBackup();
                        Reload();
                    }));
            }

            Line(Text("profile.font", textScale));
            var scaling = Row();
            ActionButton(scaling, "font-down", Text("profile.fontDown"), () => Scale(Math.Max(1, textScale - 10)), textScale > 1);
            ActionButton(scaling, "font-up", Text("profile.fontUp"), () => Scale(checked(textScale + 10)));
            ActionButton(scaling, "font-reset", Text("profile.fontReset"), () => Scale(100), textScale != 100);

            var field = new TextField(Text("profile.name")) { name = "character-name", value = newName ?? "" };
            field.AddToClassList("e2-field");
            field.RegisterCallback<FocusInEvent>(_ =>
            {
                focusedKey = field.name;
                field.AddToClassList("e2-field-focused");
            });
            field.RegisterCallback<FocusOutEvent>(_ => field.RemoveFromClassList("e2-field-focused"));
            field.AddToClassList("unity-base-field__aligned");
            field.RegisterValueChangedCallback(change => newName = change.newValue);
            content.Add(field);
            ActionButton(content, "create", Text("profile.create"), CreateCharacter);
            if (selected == Guid.Empty) return;

            var hero = profile.Characters.Single(character => character.Id == selected);
            Heading(Text("profile.select"));
            var characters = Row();
            foreach (var character in profile.Characters)
            {
                string label = character.Id == selected ? Text("prep.selected", character.Name) : character.Name;
                ActionButton(characters, "hero-" + character.Id.ToString("N"), label, () => Run(() =>
                {
                    SelectCharacter(character.Id);
                }));
            }
            Line(Text("profile.identity", hero.Name, hero.Id));
            Line(Text("profile.experience", hero.Experience));
            Line(Text("profile.owned", Describe(hero.Inventory.Keys.Select(GearLabel)), Describe(hero.Unlocks.Select(AbilityLabel))));
            ActionButton(content, "fixture", Text("profile.fixture"), () => Run(() =>
            {
                Guid oldLoadout = preparation.Draft.Id;
                profile = store.Update(profile.Revision, data => catalog.InstallWarriorFixture(
                    data.Characters.Single(character => character.Id == selected)));
                var persisted = profile.Characters.Single(character => character.Id == selected).Loadouts;
                preparation.Select(selected, role, persisted.Any(config => config.Id == oldLoadout) ? oldLoadout : (Guid?)null);
                messageKey = "profile.fixtureAdded";
            }));
            DrawConfiguration(hero);
        }

        void DrawConfiguration(CharacterProfile hero)
        {
            var draft = preparation.Draft;
            Heading(Text("prep.role"));
            var roles = Row();
            foreach (var candidate in new[] { E1Role.Damage, E1Role.Tank })
                ActionButton(roles, "role-" + candidate, Selection(RoleLabel(candidate), role == candidate), () => Run(() =>
                {
                    role = candidate;
                    preparation.Select(selected, role);
                }));

            var configurations = Row();
            int index = 0;
            foreach (var config in hero.Loadouts.Where(loadout => loadout.RoleId == role.ToString()))
            {
                string label = Text("prep.loadout", ++index);
                ActionButton(configurations, "loadout-" + config.Id.ToString("N"), Selection(label, draft.Id == config.Id),
                    () => Run(() => preparation.Select(selected, role, config.Id)));
            }
            ActionButton(configurations, "new-loadout", Text("prep.new"),
                () => Run(() => preparation.Select(selected, role, newLoadout: true)));

            Heading(Text("prep.equipment"));
            var gears = Row();
            foreach (E1Gear gear in Enum.GetValues(typeof(E1Gear)))
            {
                if (gear == E1Gear.CasterFocus) continue;
                string id = gear.ToString();
                string label = OwnershipLabel(GearLabel(id), hero.Inventory.ContainsKey(id));
                ActionButton(gears, "gear-" + id, Selection(label, draft.Equipment.Contains(id)), () => Edit(config =>
                {
                    config.Equipment.Clear();
                    config.Equipment.Add(id);
                }));
            }

            Heading(Text("prep.abilities"));
            var abilities = Row();
            var available = catalog.Abilities(E1Race.Human, role);
            foreach (string id in available.Concat(draft.Abilities).Distinct(StringComparer.Ordinal))
            {
                bool active = draft.Abilities.Contains(id);
                string label = OwnershipLabel(AbilityLabel(id), hero.Unlocks.Contains(id));
                ActionButton(abilities, "ability-" + id, active ? Text("prep.remove", label) : label,
                    () => Edit(config => ToggleAbility(config, id, active)));
            }

            Heading(Text("prep.bar"));
            for (int i = 0; i < draft.Bar.Count; i++)
            {
                int slot = i;
                var controls = Row();
                string name = AbilityLabel(draft.Bar[slot]);
                Line(Text("prep.slot", slot + 1, name), controls);
                ActionButton(controls, "up-" + slot, Text("prep.up", name), () => MoveSlot(slot, -1), slot > 0);
                ActionButton(controls, "down-" + slot, Text("prep.down", name), () => MoveSlot(slot, 1), slot + 1 < draft.Bar.Count);
            }

            var issues = preparation.Issues();
            foreach (var issue in issues)
                Line(Text("issue." + issue.Issue, issue.ContentId));
            Line(Text(preparation.IsReady ? "prep.ready" : "prep.pending"));
            var actions = Row();
            ActionButton(actions, "save", Text("prep.save"), () => Run(() =>
            {
                preparation.Save();
                profile = store.Open();
                messageKey = "prep.saved";
            }));
            ActionButton(actions, "confirm", Text("prep.confirm"), () => Run(() => preparation.Confirm()), issues.Count == 0);
            if (network == null)
                ActionButton(actions, "start", Text(resumable == null ? "prep.start" : "prep.newAdventure"), Launch, preparation.IsReady && !unreadableAdventure);
            else if (network.View is { role: Online.E3Role.Player, sheetAdmitted: false } view && view.ownedActors.Length == 0)
                ActionButton(actions, "e3-sheet", "Enviar ficha confirmada à mesa", SubmitNetworkSheet, preparation.IsReady &&
                    (string.IsNullOrEmpty(view.rewardHost) || E3Authority.IsTicket(network.ReturnTicket)));
        }

        void CreateCharacter()
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                messageKey = "profile.invalidName";
                Render();
                return;
            }
            Run(() =>
            {
                var character = new CharacterProfile { Id = Guid.NewGuid(), Name = newName.Trim(),
                    ClassId = nameof(E1Class.Warrior), RaceId = nameof(E1Race.Human), PortraitId = "square" };
                profile = store.Update(profile.Revision, data =>
                {
                    data.Characters.Add(character);
                    data.ActiveCharacterId = character.Id;
                });
                newName = "";
                SelectCharacter(character.Id);
                messageKey = "profile.created";
            });
        }

        void Scale(int size) => Run(() =>
        {
            var draft = selected == Guid.Empty ? null : preparation.Draft;
            profile = store.Update(profile.Revision, data => data.TextScale = size);
            textScale = profile.TextScale;
            if (draft == null) return;
            var hero = profile.Characters.Single(character => character.Id == selected);
            bool saved = hero.Loadouts.Any(config => config.Id == draft.Id);
            preparation.Select(selected, role, saved ? draft.Id : (Guid?)null, newLoadout: !saved);
            preparation.Edit(config =>
            {
                config.Id = draft.Id;
                config.Equipment.Clear(); config.Equipment.AddRange(draft.Equipment);
                config.Abilities.Clear(); config.Abilities.AddRange(draft.Abilities);
                config.Talents.Clear(); config.Talents.AddRange(draft.Talents);
                config.Bar.Clear(); config.Bar.AddRange(draft.Bar);
            });
        });

        void Edit(Action<SavedLoadout> edit) => Run(() => preparation.Edit(edit));

        void MoveSlot(int slot, int delta) => Edit(config =>
        {
            int next = slot + delta;
            (config.Bar[slot], config.Bar[next]) = (config.Bar[next], config.Bar[slot]);
        });

        static void ToggleAbility(SavedLoadout config, string id, bool active)
        {
            if (active)
            {
                config.Abilities.Remove(id);
                config.Bar.Remove(id);
            }
            else
            {
                config.Abilities.Add(id);
                config.Bar.Add(id);
            }
        }

        string Text(string id, params object[] values) => text.Get(id, values);
        string RoleLabel(E1Role value) => Text("role." + value);
        string GearLabel(string id) => ContentLabel("gear.", id);
        string AbilityLabel(string id) => ContentLabel("ability.", id);
        string ContentLabel(string prefix, string id) => text.Has(prefix + id) ? Text(prefix + id) : Text("content.diagnostic", id);
        string OwnershipLabel(string label, bool owned) => owned ? label : Text("prep.missing", label);
        string Selection(string label, bool active) => active ? Text("prep.selected", label) : label;
        string Describe(System.Collections.Generic.IEnumerable<string> labels) => labels.Any() ? string.Join(", ", labels) : Text("profile.empty");

        VisualElement Row()
        {
            var row = new VisualElement();
            row.AddToClassList("e2-actions");
            content.Add(row);
            return row;
        }

        Label Line(string value, VisualElement parent = null)
        {
            var label = new Label(value);
            label.AddToClassList("e2-line");
            (parent ?? content).Add(label);
            return label;
        }

        void Heading(string value) => Line(value).AddToClassList("e2-heading");

        Button ActionButton(VisualElement parent, string key, string label, Action action, bool enabled = true)
        {
            var button = new Button(() =>
            {
                focusedKey = key;
                action();
            }) { text = label, name = key };
            button.AddToClassList("e2-button");
            button.RegisterCallback<FocusInEvent>(_ => focusedKey = key);
            button.SetEnabled(enabled);
            parent.Add(button);
            return button;
        }
    }
}
