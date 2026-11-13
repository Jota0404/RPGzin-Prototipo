using UnityEngine;

namespace RPGzin.Online
{
    public sealed class SessionMenu : MonoBehaviour
    {
        public static bool BlocksBoard { get; private set; }
        TableSession session;
        EncounterView view;
        MoverHeroi legacy;
        bool legacyMode, diagnostic;
        string code="";
        Vector2 scroll;
        bool history;
        void Start()
        {
            session=GetComponent<TableSession>();
            var demos=FindObjectsByType<MoverHeroi>(FindObjectsSortMode.None);
            foreach(var demo in demos) { demo.enabled=false; if(demo.GetComponent<SpriteRenderer>()!=null) demo.GetComponent<SpriteRenderer>().enabled=false; if(legacy==null || demo.GetComponent<SpriteRenderer>()!=null) legacy=demo; }
        }
        void Update()
        {
            BlocksBoard = history;
            if(session.Active && view==null) view=gameObject.AddComponent<EncounterView>();
            if(!session.Active && view!=null) { Destroy(view); view=null; }
        }
        void OnGUI()
        {
            if(session==null) return;
            GUI.depth=-10;
            if(legacyMode)
            {
                if(GUI.Button(new Rect(5,5,140,25),"Voltar ao menu")) { legacy.enabled=false; legacyMode=false; }
                return;
            }
            if(session.Active)
            {
                GUILayout.BeginArea(new Rect(10,3,Screen.width-20,65));
                GUILayout.BeginHorizontal("box");
                GUILayout.Label(session.Status+(session.Code.Length>0?" · Código: "+session.Code:""));
                if(session.Code.Length>0 && GUILayout.Button("Copiar código",GUILayout.Width(110))) GUIUtility.systemCopyBuffer=session.Code;
                if(GUILayout.Button("Histórico",GUILayout.Width(90))) history=!history;
                if(GUILayout.Button("Sair da mesa",GUILayout.Width(110))) { history=false; session.Leave(); }
                GUILayout.EndHorizontal();
                if(session.Master && !session.Local && session.Network!=null)
                {
                    GUILayout.BeginHorizontal(); GUILayout.Label("Controle do mago:",GUILayout.Width(130));
                    foreach(ulong id in session.Network.ConnectedClientsIds)
                        if(GUILayout.Button((id==0?"Mestre":"Jogador "+id)+(session.Controller==id?" ✓":""),GUILayout.Width(120))) session.GiveControl(id);
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndArea();
                if(history && session.State!=null)
                {
                    var previous=GUI.color; GUI.color=new Color(0.06f,0.075f,0.10f);
                    GUI.DrawTexture(new Rect(40,80,Screen.width-80,Screen.height-110),Texture2D.whiteTexture); GUI.color=previous;
                    GUILayout.BeginArea(new Rect(55,95,Screen.width-110,Screen.height-140));
                    GUILayout.Label("HISTÓRICO CONFIRMADO · últimos 40 eventos");
                    scroll=GUILayout.BeginScrollView(scroll);
                    foreach(string entry in session.State.history) GUILayout.Label(entry);
                    GUILayout.EndScrollView();
                    if(GUILayout.Button("Fechar histórico")) history=false;
                    GUILayout.EndArea();
                }
                return;
            }
            var tint=GUI.color; GUI.color=new Color(0.06f,0.075f,0.10f);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture); GUI.color=tint;
            float width=Mathf.Min(560,Screen.width-30);
            GUILayout.BeginArea(new Rect((Screen.width-width)/2,50,width,Screen.height-65),GUI.skin.box);
            GUILayout.Label("RPGzin pros crias",new GUIStyle(GUI.skin.label){fontSize=30,fontStyle=FontStyle.Bold});
            GUILayout.Label("PROVA ONLINE · Encontro do mago\nUm Mestre e até dois convidados. O Mestre escolhe quem controla o mago.");
            GUILayout.Space(20); GUI.enabled=!session.Busy && session.Network==null;
            if(GUILayout.Button("Jogar localmente",GUILayout.Height(42))) session.StartLocal();
            if(GUILayout.Button("Hospedar sala",GUILayout.Height(42))) session.Connect(true,"");
            GUILayout.Space(12); GUILayout.Label("Código da sala"); code=GUILayout.TextField(code,12);
            if(GUILayout.Button("Entrar na sala",GUILayout.Height(42)) && !string.IsNullOrWhiteSpace(code)) session.Connect(false,code);
            GUILayout.Space(10);
            if(legacy!=null && GUILayout.Button("Abrir demo original (local)")) { legacyMode=true; legacy.enabled=true; }
            diagnostic=GUILayout.Toggle(diagnostic,"Teste de conexão no mesmo computador (sem internet)");
            if(diagnostic)
            {
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("Hospedar teste local")) session.Connect(true,"",true);
                if(GUILayout.Button("Entrar no teste local")) session.Connect(false,"",true);
                GUILayout.EndHorizontal();
            }
            GUI.enabled=true;
            GUILayout.Space(15); GUILayout.Label(session.Status,new GUIStyle(GUI.skin.label){wordWrap=true});
            if(!session.Busy && session.Network!=null && GUILayout.Button("Voltar e tentar novamente")) { history=false; session.Leave(); }
            GUILayout.EndArea();
        }
    }
}
