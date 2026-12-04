using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using RPGzin.Core;
using RPGzin.Online;
using RPGzin.Preparation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

[InitializeOnLoad]
public static class E2Smoke
{
    const string Requested = "RPGzin.E2.Smoke";
    static IEnumerator routine;
    static VisualElement root;
    static E2PreparationView view;
    static int passed, frames;
    static Type ViewType => typeof(E2PreparationView);

    static E2Smoke()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Requested, false)) return;
            routine = CheckFlow();
            EditorApplication.update += Tick;
        };
    }

    public static void Run()
    {
        PlayerSettings.companyName = "RPGzin-E2-Smoke-" + Guid.NewGuid().ToString("N");
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(Requested, true);
        EditorApplication.EnterPlaymode();
    }

    static void Tick()
    {
        if (++frames < 3) return;
        frames = 0;
        try
        {
            if (routine.MoveNext()) return;
            Debug.Log("E2 SMOKE TOTAL " + passed);
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            EditorApplication.Exit(1);
        }
    }

    static IEnumerator CheckFlow()
    {
        yield return null;
        view = UnityEngine.Object.FindFirstObjectByType<E2PreparationView>();
        Check(view != null, "SampleScene bootstraps E2 entry");
        Open();
        yield return null;
        Check(SessionMenu.BlocksBoard && root.Q<Button>("back") != null, "E2 panel blocks input behind it");
        Check(root.focusController.focusedElement == root.Q<Button>("back"), "entry focuses the first control");
        root.Q<TextField>().value = "Guerreiro do teste";
        Click("create");
        yield return null;
        Check(root.Q<Button>("fixture") != null && !root.Q<Button>("start").enabledSelf, "created character cannot start invalid");
        Click("fixture");
        yield return null;
        Click("gear-TwoHandedWeapon");
        yield return null;
        Click("ability-corte-do-braseiro");
        yield return null;
        Click("save");
        yield return null;
        Click("confirm");
        yield return null;
        Check(root.Q<Button>("start").enabledSelf, "Armas confirms in UI Toolkit");
        Click("role-Tank");
        yield return null;
        Check(!root.Q<Button>("start").enabledSelf, "switching role clears confirmation");
        Click("gear-WeaponAndShield");
        yield return null;
        var scroll = root.Q<ScrollView>("e2-scroll");
        scroll.style.flexGrow = 0;
        scroll.style.flexShrink = 0;
        scroll.style.height = 196;
        yield return null;
        Check(scroll.verticalScroller.highValue > 120, "test viewport has scrollable preparation controls");
        scroll.scrollOffset = new Vector2(0, 120);
        Click("ability-desafiar-da-vigia");
        yield return null;
        Check(root.Q<ScrollView>("e2-scroll") == scroll && Math.Abs(scroll.scrollOffset.y - 120) < 2,
            "changing a selection keeps the current scroll position");
        Click("ability-defesa-da-vigia");
        yield return null;
        Click("down-0");
        yield return null;
        Click("save");
        yield return null;
        Click("back");
        yield return null;
        Open();
        yield return null;
        Check(root.Q<Button>("role-Tank").text.Contains("Selecionado") &&
            root.Q<Button>("gear-WeaponAndShield").text.Contains("Selecionado") &&
            root.Query<Label>().ToList().Any(label => label.text == "1. Defesa da Vigia"),
            "reopening restores saved role, equipment, abilities and bar");
        Click("confirm");
        yield return null;
        Click("start");
        yield return null;
        Check(root.Q<Button>("board-return") != null && root.Q<Button>("cast-defesa-da-vigia") != null &&
            root.Q<Button>("cast-corte-do-braseiro") == null, "confirmed Proteção is installed and rendered");
        Check(root.focusController.focusedElement == root.Q<Button>("board-return"), "table receives its own focus");
        Click("explore-ready");
        yield return null;
        Check(root.Q<Button>("explore-ready") != null && root.Query<Label>().ToList().Any(label => label.text.Contains("Exploração")),
            "signaling ready stays in exploration");
        Click("cell-4-2");
        yield return null;
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("Alcance de Desafiar")),
            "range is communicated as text");
        Click("board-view");
        yield return null;
        Click("cell-4-2");
        yield return null;
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("Ameaça do guerreiro")),
            "threat is communicated as text in master view");
        Click("combat");
        yield return null;
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("Combate")), "master starts combat separately");
        var adventure = Get("adventure");
        var game = (DungeonGame)adventure.GetType().GetProperty("Game", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(adventure);
        int enemy = game.View(0, true).actors.Single(actor => actor.monster && actor.encounter == 1).id;
        var send = adventure.GetType().GetMethod("Send", BindingFlags.Instance | BindingFlags.NonPublic);
        object[] args = { 0UL, new DungeonCommand { action = "hp", actor = enemy, value = -100 }, false };
        Check((bool)send.Invoke(adventure, args) && (bool)args[2], "Mono persists a victory award");
        Click("board-return");
        yield return null;
        Check(root.focusController.focusedElement == root.Q<Button>("back") &&
            root.Query<Label>().ToList().Any(label => label.text.Contains("1 XP")), "preparation gets focus and displays saved XP");
        Click("resume");
        yield return null;
        Click("review-rewards");
        yield return null;
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("permaneceu igual")), "reprocessing reports no duplicate");
        Click("board-return");
        yield return null;
        Click("font-up");
        yield return null;
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("110%")), "font preference is changed in UI");
        Click("back");
        yield return null;
        Check(!SessionMenu.BlocksBoard, "return releases background input");
        Open();
        yield return null;
        string path = Path.Combine(Application.persistentDataPath, "E2", "profile.xml");
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("110%")), "font and profile reopen in Mono");
        Click("back");
        yield return null;
        File.WriteAllText(path, "<profileFile");
        Open();
        yield return null;
        Check(root.Q<Button>("restore") != null && File.ReadAllText(path) == "<profileFile", "damaged file prompts explicit recovery");
        Click("restore");
        yield return null;
        Check(root.Query<Label>().ToList().Any(label => label.text.Contains("1 XP")) &&
            Directory.GetFiles(Path.GetDirectoryName(path), "*.rejected-*").Length == 1, "Mono restores backup and retains original");
    }

    static object Get(string field) =>
        ViewType.GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(view);

    static void Open()
    {
        ViewType.GetMethod("Open", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(view, new object[] { (Action)(() => {}) });
        root = (VisualElement)Get("root");
    }

    static void Click(string id)
    {
        var button = root.Q<Button>(id);
        if (button == null || !button.enabledInHierarchy) throw new Exception("Unavailable E2 control " + id);
        using var submit = NavigationSubmitEvent.GetPooled();
        submit.target = button;
        button.SendEvent(submit);
    }

    static void Check(bool value, string label)
    {
        if (!value) throw new Exception("E2 smoke: " + label);
        passed++;
        Debug.Log("PASS E2 SMOKE " + label);
    }
}
