using UnityEngine;

namespace RPGzin.Online
{
    public sealed class SessionMenu : MonoBehaviour
    {
        public static bool BlocksBoard { get; private set; }
        TableSession session;
        EncounterView view;
        DungeonView dungeonView;
        bool dungeonMode=true;
        MoverHeroi legacy;
        bool legacyMode, diagnostic;
        string code="";
        Vector2 scroll;
        bool history, options;
        DisplayOptions display;
        Vector2 resolutionsScroll, menuScroll;
        AdventureSkin theme;
        Texture2D adventureMap;
        void Start()
        {
            session=GetComponent<TableSession>();
            adventureMap=Resources.Load<Texture2D>("Visual/interface/mapa-menu");
            display=gameObject.AddComponent<DisplayOptions>();
            var demos=FindObjectsByType<MoverHeroi>(FindObjectsSortMode.None);
            foreach(var demo in demos) { demo.enabled=false; if(demo.GetComponent<SpriteRenderer>()!=null) demo.GetComponent<SpriteRenderer>().enabled=false; if(legacy==null || demo.GetComponent<SpriteRenderer>()!=null) legacy=demo; }
        }
        void Update()
        {
            BlocksBoard = history || options;
            if(session.Active && session.DungeonMode && !AmostraVisual.Ativa && dungeonView==null) dungeonView=gameObject.AddComponent<DungeonView>();
            if((!session.Active || !session.DungeonMode || AmostraVisual.Ativa) && dungeonView!=null) { Destroy(dungeonView); dungeonView=null; }
            if(session.Active && !session.DungeonMode && view==null) view=gameObject.AddComponent<EncounterView>();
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
            if(session==null) return;
            GUI.depth=-10;
            if(options) { DrawOptions(); return; }
            if(legacyMode)
            {
                if(GUI.Button(new Rect(5,5,140,25),"Voltar ao menu")) { legacy.enabled=false; legacyMode=false; }
                return;
            }
            if(AmostraVisual.Ativa) return;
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
            theme.Backdrop(new Rect(0,0,ScreenLayout.Width,ScreenLayout.Height));
            float left=(ScreenLayout.Width-1000)/2, top=(ScreenLayout.Height-650)/2;
            GUI.Box(new Rect(left,top,1000,650),GUIContent.none);
            if(adventureMap!=null) GUI.DrawTexture(new Rect(left+515,top+24,465,602),adventureMap,ScaleMode.ScaleToFit);
            theme.LogoTitle(new Rect(left+30,top+16,455,60),"RPGzin pros crias");
            GUILayout.BeginArea(new Rect(left+30,top+90,455,530));
            menuScroll=GUILayout.BeginScrollView(menuScroll);
            GUILayout.Label("Um Mestre e até dois jogadores.");
            dungeonMode=GUILayout.Toolbar(dungeonMode?0:1,new[]{"Masmorra (em desenvolvimento)","Demo do mago"})==0;
            GUILayout.Space(20); GUI.enabled=!session.Busy && session.Network==null;
            if(dungeonMode) {
                GUILayout.Label("Jogo local · um computador, duas visões");
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("Jogar como Mestre",GUILayout.Height(42))) session.StartLocal(true);
                if(GUILayout.Button("Jogar como jogador",GUILayout.Height(42))) session.StartLocal(true,true);
                GUILayout.EndHorizontal();
                GUILayout.Label("Alterne a visão pela barra superior. O jogador espera no lobby enquanto o Mestre prepara a masmorra.");
            } else if(GUILayout.Button("Jogar localmente",GUILayout.Height(42))) session.StartLocal();
            if(GUILayout.Button("Hospedar sala",GUILayout.Height(42))) session.Connect(true,"",false,dungeonMode);
            GUILayout.Space(12); GUILayout.Label("Código da sala"); code=GUILayout.TextField(code,12);
            if(GUILayout.Button("Entrar na sala",GUILayout.Height(42)) && !string.IsNullOrWhiteSpace(code)) session.Connect(false,code,false,dungeonMode);
            GUILayout.Space(10);
            if(legacy!=null && GUILayout.Button("Abrir demo original (local)")) { legacyMode=true; legacy.enabled=true; }
            diagnostic=GUILayout.Toggle(diagnostic,"Teste de conexão no mesmo computador (sem internet)");
            if(diagnostic)
            {
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("Hospedar teste local")) session.Connect(true,"",true,dungeonMode);
                if(GUILayout.Button("Entrar no teste local")) session.Connect(false,"",true,dungeonMode);
                GUILayout.EndHorizontal();
            }
            GUI.enabled=true;
            if(GUILayout.Button("Opções de vídeo",GUILayout.Height(36))) { display.Sync(); options=true; }
            GUILayout.Space(15); GUILayout.Label(session.Status,new GUIStyle(GUI.skin.label){wordWrap=true});
            if(!session.Busy && session.Network!=null && GUILayout.Button("Voltar e tentar novamente")) { history=false; session.Leave(); }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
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

    }
}