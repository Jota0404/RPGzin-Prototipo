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

    static readonly Color ButtonColor = new(0.19f, 0.23f, 0.30f);
    enum Page { Menu, Preparation, Sheet }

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
    Page page;
    bool ready;
    Vector2Int lastSize;

    void Start()
    {
        new GameObject("Eventos", typeof(EventSystem), typeof(InputSystemUIInputModule));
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
        if (page == Page.Sheet)
        {
            ready = !ready;
            RefreshText();
        }
        else
        {
            page = page == Page.Menu ? Page.Preparation : Page.Sheet;
            Show();
        }
    }

    void Second()
    {
        if (page != Page.Menu)
        {
            page = page == Page.Sheet ? Page.Preparation : Page.Menu;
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
        var (heading, first, second) = page switch
        {
            Page.Preparation => ("Preparação", "Abrir ficha", "Voltar ao menu"),
            Page.Sheet => ("Ficha", "Alternar prontidão", "Voltar à preparação"),
            _ => ("Menu", "Abrir preparação", "Repor ficha")
        };
        var status = (ready ? "Pronta" : "Pendente") + $"   {Screen.width} × {Screen.height}";
        canvasHeading.text = "uGUI · " + heading;
        toolkitHeading.text = "UI Toolkit · " + heading;
        canvasStatus.text = toolkitStatus.text = status;
        canvasFirst.transform.Find("Rótulo").GetComponent<Text>().text = toolkitFirst.text = first;
        canvasSecond.transform.Find("Rótulo").GetComponent<Text>().text = toolkitSecond.text = second;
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
        var indicator = AddText(item.transform, "Foco", 23);
        indicator.text = ">";
        indicator.rectTransform.anchorMin = new Vector2(0, 0);
        indicator.rectTransform.anchorMax = new Vector2(0, 1);
        indicator.rectTransform.offsetMin = new Vector2(12, 0);
        indicator.rectTransform.offsetMax = new Vector2(44, 0);
        indicator.enabled = false;
        AddFocusHandler(marker, EventTriggerType.Select, () => indicator.enabled = true);
        AddFocusHandler(marker, EventTriggerType.Deselect, () => indicator.enabled = false);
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
        var indicator = new Label(">") { pickingMode = PickingMode.Ignore };
        indicator.style.position = Position.Absolute;
        indicator.style.left = 14;
        indicator.style.top = 0;
        indicator.style.bottom = 0;
        indicator.style.unityTextAlign = TextAnchor.MiddleLeft;
        indicator.style.visibility = Visibility.Hidden;
        button.Add(indicator);
        button.RegisterCallback<FocusInEvent>(_ => indicator.style.visibility = Visibility.Visible);
        button.RegisterCallback<FocusOutEvent>(_ => indicator.style.visibility = Visibility.Hidden);
        root.Add(button);
        return button;
    }
}
