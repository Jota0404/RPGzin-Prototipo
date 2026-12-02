using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.UIElements;
using CanvasButton = UnityEngine.UI.Button;
using CanvasImage = UnityEngine.UI.Image;
using ToolkitButton = UnityEngine.UIElements.Button;

public sealed class E0UiProbe : MonoBehaviour
{
    [SerializeField] PanelSettings panelSettings;

    static readonly Color Ink = new(0.08f, 0.10f, 0.14f);
    static readonly Color Focus = new(1f, 0.83f, 0.33f);
    static readonly Color ButtonColor = new(0.19f, 0.23f, 0.30f);

    GameObject canvas;
    UIDocument document;
    Text canvasHeading;
    Text canvasStatus;
    CanvasButton canvasFirst;
    CanvasButton canvasSecond;
    Label toolkitHeading;
    Label toolkitStatus;
    ToolkitButton toolkitFirst;
    ToolkitButton toolkitSecond;
    bool usesCanvas = true;
    bool onSheet;
    bool ready;
    Vector2Int lastSize;

    void Start()
    {
        var events = new GameObject("Eventos", typeof(EventSystem), typeof(InputSystemUIInputModule));
        events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        CreateCanvas();
        CreateToolkit();
        Show();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.f1Key.wasPressedThisFrame) { usesCanvas = true; Show(); }
        if (keyboard.f2Key.wasPressedThisFrame) { usesCanvas = false; Show(); }
        if (keyboard.f3Key.wasPressedThisFrame) Screen.SetResolution(640, 480, false);
        if (keyboard.f4Key.wasPressedThisFrame) Screen.SetResolution(960, 680, false);
        if (keyboard.escapeKey.wasPressedThisFrame) Application.Quit();
        if (lastSize.x != Screen.width || lastSize.y != Screen.height) RefreshText();
    }

    void First()
    {
        if (onSheet)
        {
            ready = !ready;
            RefreshText();
        }
        else
        {
            onSheet = true;
            Show();
        }
    }

    void Second()
    {
        if (onSheet)
        {
            onSheet = false;
            Show();
        }
        else
        {
            ready = false;
            RefreshText();
        }
    }

    void Show()
    {
        canvas.SetActive(usesCanvas);
        var root = document.rootVisualElement;
        root.style.display = usesCanvas ? DisplayStyle.None : DisplayStyle.Flex;
        EventSystem.current.SetSelectedGameObject(null);
        if (usesCanvas) canvasFirst.Select();
        else root.schedule.Execute(() => { if (!usesCanvas) toolkitFirst.Focus(); });
        RefreshText();
    }

    void RefreshText()
    {
        lastSize = new Vector2Int(Screen.width, Screen.height);
        var heading = onSheet ? "Ficha" : "Índice";
        var status = (ready ? "Pronta" : "Pendente") + $"   {Screen.width} × {Screen.height}";
        canvasHeading.text = "uGUI · " + heading;
        toolkitHeading.text = "UI Toolkit · " + heading;
        canvasStatus.text = toolkitStatus.text = status;
        var first = onSheet ? "Alternar prontidão" : "Abrir ficha";
        var second = onSheet ? "Voltar" : "Repor ficha";
        canvasFirst.GetComponentInChildren<Text>().text = toolkitFirst.text = first;
        canvasSecond.GetComponentInChildren<Text>().text = toolkitSecond.text = second;
    }

    void CreateCanvas()
    {
        canvas = new GameObject("uGUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 680);
        scaler.matchWidthOrHeight = 0.5f;
        var panel = new GameObject("Página", typeof(RectTransform), typeof(VerticalLayoutGroup));
        panel.transform.SetParent(canvas.transform, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(440, 300);
        var layout = panel.GetComponent<VerticalLayoutGroup>();
        layout.spacing = 12;
        layout.childForceExpandHeight = false;
        layout.childAlignment = TextAnchor.MiddleCenter;
        canvasHeading = AddText(panel.transform, "Título", 34);
        canvasStatus = AddText(panel.transform, "Estado", 24);
        canvasFirst = AddButton(panel.transform, "Primeiro", First);
        canvasSecond = AddButton(panel.transform, "Segundo", Second);
        AddText(panel.transform, "Ajuda", 17).text = "F1 uGUI   F2 UI Toolkit   F3/F4 tamanho";
    }

    static Text AddText(Transform parent, string name, int size)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(LayoutElement));
        item.transform.SetParent(parent, false);
        item.GetComponent<LayoutElement>().preferredHeight = 44;
        var label = item.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    static CanvasButton AddButton(Transform parent, string name, Action act)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(CanvasImage), typeof(CanvasButton), typeof(LayoutElement));
        item.transform.SetParent(parent, false);
        item.GetComponent<LayoutElement>().preferredHeight = 52;
        var button = item.GetComponent<CanvasButton>();
        button.transition = Selectable.Transition.None;
        var image = item.GetComponent<CanvasImage>();
        image.color = ButtonColor;
        button.targetGraphic = image;
        var marker = item.AddComponent<EventTrigger>();
        var label = AddText(item.transform, "Rótulo", 23);
        var rect = label.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        AddFocusHandler(marker, EventTriggerType.Select, () => { image.color = Focus; label.color = Ink; });
        AddFocusHandler(marker, EventTriggerType.Deselect, () => { image.color = ButtonColor; label.color = Color.white; });
        button.onClick.AddListener(() => act());
        return button;
    }

    static void AddFocusHandler(EventTrigger trigger, EventTriggerType type, Action action)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    void CreateToolkit()
    {
        var host = new GameObject("UI Toolkit");
        host.SetActive(false);
        document = host.AddComponent<UIDocument>();
        document.panelSettings = panelSettings;
        host.SetActive(true);
        var root = document.rootVisualElement;
        root.style.alignItems = Align.Center;
        root.style.justifyContent = Justify.Center;
        toolkitHeading = AddToolkitLabel(root, 34);
        toolkitStatus = AddToolkitLabel(root, 24);
        toolkitFirst = AddToolkitButton(root, First);
        toolkitSecond = AddToolkitButton(root, Second);
        AddToolkitLabel(root, 17).text = "F1 uGUI   F2 UI Toolkit   F3/F4 tamanho";
    }

    static Label AddToolkitLabel(VisualElement root, int size)
    {
        var label = new Label();
        label.style.color = Color.white;
        label.style.fontSize = size;
        label.style.marginBottom = 12;
        root.Add(label);
        return label;
    }

    static ToolkitButton AddToolkitButton(VisualElement root, Action action)
    {
        var button = new ToolkitButton(action);
        button.style.width = 440;
        button.style.height = 52;
        button.style.marginBottom = 12;
        button.style.fontSize = 23;
        button.style.color = Color.white;
        button.style.backgroundColor = ButtonColor;
        button.RegisterCallback<FocusInEvent>(_ => { button.style.backgroundColor = Focus; button.style.color = Ink; });
        button.RegisterCallback<FocusOutEvent>(_ => { button.style.backgroundColor = ButtonColor; button.style.color = Color.white; });
        root.Add(button);
        return button;
    }
}
