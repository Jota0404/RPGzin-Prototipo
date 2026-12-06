using RPGzin.Core;
using RPGzin.Legacy;
using UnityEngine;

namespace RPGzin.Online
{
    public sealed class SessionMenu : MonoBehaviour
    {
        public static bool BlocksBoard { get; private set; }
        TableSession session;
        EncounterView view;
        EncounterDemoSession encounterDemo;
        DungeonView dungeonView;
        MoverHeroi legacy;
        bool legacyMode;
        Vector2 scroll;
        bool history, options;
        DisplayOptions display;
        Vector2 resolutionsScroll;
        AdventureSkin theme;
        GrimoireMenu grimoire;
        Preparation.E2PreparationView preparation;
        bool restorePreparationFocus;
        void Start()
        {
            session=GetComponent<TableSession>();
            grimoire=new GrimoireMenu();
            encounterDemo = new EncounterDemoSession(session);
            preparation=gameObject.AddComponent<Preparation.E2PreparationView>();
            display=gameObject.AddComponent<DisplayOptions>();
            var demos=FindObjectsByType<MoverHeroi>(FindObjectsSortMode.None);
            foreach(var demo in demos) { demo.enabled=false; if(demo.GetComponent<SpriteRenderer>()!=null) demo.GetComponent<SpriteRenderer>().enabled=false; if(legacy==null || demo.GetComponent<SpriteRenderer>()!=null) legacy=demo; }
        }
        void Update()
        {
            BlocksBoard = history || options || (preparation != null && preparation.IsOpen);
            if(session.Active && session.DungeonMode && dungeonView==null) dungeonView=gameObject.AddComponent<DungeonView>();
            if((!session.Active || !session.DungeonMode) && dungeonView!=null) { Destroy(dungeonView); dungeonView=null; }
            if(session.Active && !session.DungeonMode && view==null) view = EncounterView.Attach(gameObject, encounterDemo);
            if((!session.Active || session.DungeonMode) && view!=null) { Destroy(view); view=null; }
        }
        void OnDestroy() => theme?.Dispose();

        void OnGUI()
        {
            var previous=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(Vector3.one*ScreenLayout.Scale);
            var previousSkin=GUI.skin;
            if(theme==null) theme=new AdventureSkin(previousSkin);
            GUI.skin=theme.Skin;
            try { DrawMenu(); } finally { GUI.skin=previousSkin; GUI.matrix=previous; }
        }
        void DrawMenu()
        {
            if(session==null || preparation.IsOpen) return;
            GUI.depth=-10;
            if(options) { DrawOptions(); return; }
            if(legacyMode)
            {
                if(GUI.Button(new Rect(5,5,140,25),"Voltar ao menu")) { legacy.enabled=false; legacyMode=false; }
                return;
            }
            if(session.Active)
            {
                GUILayout.BeginArea(new Rect(10,3,ScreenLayout.Width-20,65));
                GUILayout.BeginHorizontal("box");
                GUILayout.Label(session.Status+(session.Code.Length>0?" · Código: "+session.Code:""));
                if(session.Local && session.DungeonMode && GUILayout.Button(session.Master?"Ver como jogador":"Ver como Mestre",GUILayout.Width(145))) session.SwitchLocalRole();
                if(session.Code.Length>0 && GUILayout.Button("Copiar código",GUILayout.Width(110))) GUIUtility.systemCopyBuffer=session.Code;
                if(GUILayout.Button("Opções",GUILayout.Width(80))) { display.Sync(); options=true; history=false; }
                if(!session.DungeonMode && GUILayout.Button("Histórico",GUILayout.Width(90))) history=!history;
                if(GUILayout.Button("Sair da mesa",GUILayout.Width(110))) { history=false; session.Leave(); }
                GUILayout.EndHorizontal();
                if(!session.DungeonMode && session.Master && !session.Local && session.Network!=null)
                {
                    GUILayout.BeginHorizontal(); GUILayout.Label("Controle do mago:",GUILayout.Width(130));
                    foreach(ulong id in session.Network.ConnectedClientsIds)
                        if(GUILayout.Button((id==0?"Mestre":"Jogador "+id)+(session.Controller==id?" ✓":""),GUILayout.Width(120))) session.GiveControl(id);
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndArea();
                if(history && session.State!=null && !session.DungeonMode)
                {
                    var previous=GUI.color; GUI.color=new Color(0.06f,0.075f,0.10f);
                    GUI.DrawTexture(new Rect(40,80,ScreenLayout.Width-80,ScreenLayout.Height-110),Texture2D.whiteTexture); GUI.color=previous;
                    GUILayout.BeginArea(new Rect(55,95,ScreenLayout.Width-110,ScreenLayout.Height-140));
                    GUILayout.Label("HISTÓRICO CONFIRMADO · últimos 40 eventos");
                    scroll=GUILayout.BeginScrollView(scroll);
                    foreach(string entry in session.State.history) GUILayout.Label(entry);
                    GUILayout.EndScrollView();
                    if(GUILayout.Button("Fechar histórico")) history=false;
                    GUILayout.EndArea();
                }
                return;
            }
            grimoire.Draw(theme, session, display, ref options, legacy != null ? (System.Action)OpenOriginalDemo : null,
                preparation.OpenLabel, () =>
                {
                    BlocksBoard = true;
                    preparation.Open(() =>
                    {
                        BlocksBoard = false;
                        restorePreparationFocus = true;
                    });
                }, ref restorePreparationFocus);
        }

        void DrawOptions()
        {
            theme.Backdrop(new Rect(0,0,ScreenLayout.Width,ScreenLayout.Height));
            var panel=new Rect((ScreenLayout.Width-630)/2,(ScreenLayout.Height-620)/2,630,620);
            GUI.Box(panel,GUIContent.none);
            theme.Title(new Rect(panel.x,panel.y+10,panel.width,50),"Opções de vídeo");
            GUILayout.BeginArea(new Rect(panel.x+26,panel.y+70,panel.width-52,panel.height-90));
            GUILayout.Label("O menu e os controles acompanham automaticamente o tamanho da tela.",new GUIStyle(GUI.skin.label){wordWrap=true});
            GUILayout.Space(16);
            GUILayout.Label($"Em uso: {Screen.width} × {Screen.height} · {(Screen.fullScreen?"Tela cheia":"Janela")}");
            GUI.enabled=!display.Pending;
            display.Fullscreen=GUILayout.Toolbar(display.Fullscreen?1:0,new[]{"Janela","Tela cheia"},GUILayout.Height(38))==1;
            GUILayout.Space(14); GUILayout.Label("Resolução");
            resolutionsScroll=GUILayout.BeginScrollView(resolutionsScroll,GUILayout.Height(190));
            display.Selected=GUILayout.SelectionGrid(display.Selected,display.Labels,2,GUILayout.MinHeight(36*((display.Labels.Length+1)/2)));
            GUILayout.EndScrollView();
            GUILayout.Label("Em tela cheia, o sistema pode usar a resolução nativa do monitor. Em janela, a resolução define o tamanho da área do jogo.",new GUIStyle(GUI.skin.label){wordWrap=true});
            GUILayout.Space(12);
            if(GUILayout.Button("Aplicar",GUILayout.Height(40))) display.Apply();
            GUI.enabled=true;
            if(display.Pending)
            {
                GUILayout.Label($"Manter esta configuração? Retorno automático em {display.Seconds} s.");
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("Manter",GUILayout.Height(40))) display.Confirm();
                if(GUILayout.Button("Reverter",GUILayout.Height(40))) display.Revert();
                GUILayout.EndHorizontal();
            }
            else GUILayout.Label("A configuração confirmada será lembrada ao abrir o jogo novamente.");
            GUILayout.Space(10);
            if(GUILayout.Button("Voltar",GUILayout.Height(36))) { display.Revert(); options=false; }
            GUILayout.EndArea();
        }

        void OpenOriginalDemo()
        {
            legacyMode = true;
            legacy.enabled = true;
        }

        sealed class EncounterDemoSession : IEncounterDemoSession
        {
            readonly TableSession session;

            public EncounterDemoSession(TableSession session) => this.session = session;

            public EncounterState State => session.State;
            public bool ControlsHero => session.ControlsHero;
            public bool Master => session.Master;
            public bool BlocksBoard => SessionMenu.BlocksBoard;
            public float LayoutScale => ScreenLayout.Scale;

            public event System.Action<EncounterState> Changed
            {
                add => session.Changed += value;
                remove => session.Changed -= value;
            }

            public void Send(string action, int x, int y, int index, int delta)
                => session.Send(action, x, y, index, delta);
        }
    }
}
