using System;
using System.Text;
using System.Threading.Tasks;
using RPGzin.Core;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace RPGzin.Online
{
    [Serializable] public sealed class Snapshot
    {
        public EncounterState state;
        public ulong controller;
        public string error;
    }
    [Serializable] public sealed class DungeonSnapshot { public DungeonState state; public string error; }
    public sealed class TableSession : MonoBehaviour
    {
        const string Request="rpg-request-v1", StateMessage="rpg-state-v1";
        const string Protocol="RPGzin-editor-2";
        public static TableSession Current { get; private set; }
        public EncounterState State { get; private set; }
        public string Status { get; private set; }="Escolha como jogar.";
        public string Code { get; private set; }="";
        public bool Active => DungeonMode ? DungeonState!=null : State!=null;
        public bool DungeonMode { get; private set; }
        public DungeonState DungeonState { get; private set; }
        public ulong LocalId => Local ? (localPlayer?1UL:0UL) : network.LocalClientId;
        bool localPlayer;
        DungeonGame dungeon;
        const string DungeonRequest="rpg-dungeon-request-v1", DungeonMessage="rpg-dungeon-state-v1";
        public bool Busy { get; private set; }
        public bool Local { get; private set; }
        public bool Master => Local ? !localPlayer : (network!=null && network.IsHost);
        public bool ControlsHero => Master || (network!=null && controller==network.LocalClientId);
        public ulong Controller => controller;
        public NetworkManager Network => network;
        public event Action<EncounterState> Changed;
        Encounter encounter;
        NetworkManager network;
        UnityTransport transport;
        ulong controller;
        int sequence;
        float connectedAt;
        bool wasConnected;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(Current!=null || FindFirstObjectByType<RPGzin.Lab.E1LabView>() != null) return;
            var go=new GameObject("RPGzin · Sessão"); go.AddComponent<TableSession>(); go.AddComponent<SessionMenu>();
        }
        void Awake() { Current=this; Application.runInBackground=true; }
        public void StartLocal(bool dungeonMode=false,bool asPlayer=false,bool editorSession=true)
        {
            DungeonMode=dungeonMode; localPlayer=asPlayer && dungeonMode;
            if(DungeonMode) { Local=true; sequence=0; dungeon=new DungeonGame(editorSession:editorSession); Status=localPlayer?"Local · Jogador":"Local · Mestre"; PublishDungeon(); return; }
            Local=true; encounter=new Encounter(); sequence=0; controller=0;
            Status="Local · Mestre"; Publish();
        }
        public void SwitchLocalRole()
        {
            if(!Local || !DungeonMode) return;
            localPlayer=!localPlayer;
            Status=localPlayer?"Local · Jogador":"Local · Mestre"; PublishDungeon();
        }
        void SetupNetwork()
        {
            var go=new GameObject("RPGzin · Rede");
            transport=go.AddComponent<UnityTransport>(); network=go.AddComponent<NetworkManager>();
            network.NetworkConfig=new NetworkConfig {NetworkTransport=transport, EnableSceneManagement=false, ConnectionApproval=true, ConnectionData=Encoding.UTF8.GetBytes(Protocol+(DungeonMode?"-dungeon":""))};
            network.ConnectionApprovalCallback+=(request,response)=> {
                if(network==null) { response.Approved=false; response.Pending=false; return; }
                response.Approved=Encoding.UTF8.GetString(request.Payload)==Protocol+(DungeonMode?"-dungeon":"") && network.ConnectedClientsIds.Count<3;
                response.CreatePlayerObject=false; response.Pending=false;
                response.Reason=response.Approved?"":"Sala cheia ou versão diferente do jogo.";
            };
            network.OnClientConnectedCallback+=id=> {
                if(network==null) return;
                if(network.IsServer)
                {
                    if(DungeonMode) PublishDungeon();
                    else { if(id!=NetworkManager.ServerClientId && controller==NetworkManager.ServerClientId) controller=id; encounter.Record(id==0?"Mestre abriu a sala.":"Jogador entrou na sala."); Publish(); }
                }
                if(id==network.LocalClientId) { wasConnected=true; Busy=false; Status=network.IsHost?"Online · Mestre":"Online · Jogador"; }
            };
            network.OnClientDisconnectCallback+=id=> {
                if(network==null) return;
                if(network.IsServer) { if(DungeonMode) PublishDungeon(); else { if(controller==id) controller=0; encounter.Record("Jogador saiu da sala."); Publish(); } }
                else if(id==network.LocalClientId) { State=null; DungeonState=null; Busy=false; Status="Conexão encerrada. Confira o código, a versão e se o Mestre mantém a sala aberta."; }
            };
            network.OnTransportFailure+=()=> { State=null; DungeonState=null; Busy=false; Status="A conexão falhou. Volte ao menu e tente novamente."; };
        }
        void RegisterMessages()
        {
            network.CustomMessagingManager.RegisterNamedMessageHandler(Request,ReceiveRequest);
            network.CustomMessagingManager.RegisterNamedMessageHandler(StateMessage,ReceiveState);
            network.CustomMessagingManager.RegisterNamedMessageHandler(DungeonRequest,ReceiveDungeonRequest);
            network.CustomMessagingManager.RegisterNamedMessageHandler(DungeonMessage,ReceiveDungeonState);
        }
        async Task Authenticate()
        {
            if(UnityServices.State!=ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync(new InitializationOptions().SetProfile("p"+Guid.NewGuid().ToString("N").Substring(0, 20)));
            if(!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        public async void Connect(bool host,string code,bool loopback=false,bool dungeonMode=false,bool editorSession=true)
        {
            if(Busy || network!=null) return;
            Busy=true; Status=host?"Abrindo sala…":"Conectando…";
            try
            {
                Local=false; DungeonMode=dungeonMode; sequence=0; controller=0; wasConnected=false; encounter=host && !DungeonMode?new Encounter():null; dungeon=host && DungeonMode?new DungeonGame(editorSession:editorSession):null;
                SetupNetwork();
                if(loopback) { transport.SetConnectionData("127.0.0.1",7777,"127.0.0.1"); Code="LOCAL"; }
                else
                {
                    await Authenticate();
                    if(host)
                    {
                        var allocation=await RelayService.Instance.CreateAllocationAsync(2);
                        transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation,"dtls"));
                        Code=await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                    }
                    else
                    {
                        var allocation=await RelayService.Instance.JoinAllocationAsync(code.Trim().ToUpperInvariant());
                        transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation,"dtls"));
                        Code=code.Trim().ToUpperInvariant();
                    }
                }
                bool started=host?network.StartHost():network.StartClient();
                if(!started) throw new InvalidOperationException("Não foi possível iniciar a conexão.");
                RegisterMessages(); connectedAt=Time.realtimeSinceStartup;
                if(host) { Busy=false; if(DungeonMode) PublishDungeon(); else Publish(); }
            }
            catch(Exception e)
            {
                Debug.LogWarning("Conexão RPGzin: "+e.GetType().Name+": "+e.Message);
                Leave(); Status="Não foi possível conectar. Confira a internet, o código e a ativação de Relay no Unity Cloud. Detalhe: "+e.Message;
            }
        }
        void Update()
        {
            if (dungeon != null && DungeonState?.phase == "combate" && dungeon.PollDeadline(dungeon.DeadlineToken))
                PublishDungeon();
            // A simulação local continua sendo host mesmo quando a interface mostra o jogador.
            if(Local && localPlayer && dungeon!=null && DungeonState?.phase=="combate") {
                var full=dungeon.View(0,true); var current=full.actors.Find(a=>a.id==full.turnId);
                if(current!=null && current.monster && current.automatic)
                    ExecuteDungeon(0,new DungeonCommand{sequence=++sequence,revision=full.revision,action="runauto",actor=current.id});
            }
            if(network!=null && !network.IsServer && network.IsClient && !wasConnected && Time.realtimeSinceStartup-connectedAt>25)
            { Leave(); Status="Tempo de conexão esgotado. Confira o código e tente novamente."; }
        }
        public void Send(string action,int x=0,int y=0,int index=0,int delta=0)
        {
            if(State==null) return;
            var command=new Command {sequence=++sequence,revision=State.revision,action=action,x=x,y=y,index=index,delta=delta};
            if(Master) Execute(0,command);
            else SendJson(Request,NetworkManager.ServerClientId,JsonUtility.ToJson(command));
        }
        void Execute(ulong sender,Command command)
        {
            if(encounter.Apply(sender,sender==0,sender==controller,command,out string error)) Publish();
            else if(sender==0) Status=error;
            else SendJson(StateMessage,sender,JsonUtility.ToJson(new Snapshot{state=encounter.State,controller=controller,error=error}));
        }
        void ReceiveRequest(ulong sender,FastBufferReader reader)
        {
            if(!network.IsServer || sender==0 || !network.ConnectedClients.ContainsKey(sender)) return;
            try { if(reader.Length>2048) return; reader.ReadValueSafe(out string json); Execute(sender,JsonUtility.FromJson<Command>(json)); }
            catch(Exception e) { Debug.LogWarning("Pedido inválido: "+e.GetType().Name); }
        }
        void ReceiveState(ulong sender,FastBufferReader reader)
        {
            if(network.IsServer || sender!=NetworkManager.ServerClientId) return;
            try
            {
                reader.ReadValueSafe(out string json); var snapshot=JsonUtility.FromJson<Snapshot>(json);
                if(snapshot.state==null || (State!=null && snapshot.state.revision<State.revision)) return;
                controller=snapshot.controller; State=snapshot.state;
                Status=string.IsNullOrEmpty(snapshot.error)?(ControlsHero?"Online · Você controla o mago":"Online · Acompanhando o mago"):snapshot.error;
                Changed?.Invoke(State);
            }
            catch(Exception e) { Debug.LogWarning("Estado inválido: "+e.GetType().Name); }
        }
        public void GiveControl(ulong id)
        {
            if(!Master || Local || !network.ConnectedClients.ContainsKey(id)) return;
            controller=id; encounter.Record(id==0?"Mestre assumiu o mago.":"Mestre passou o mago ao jogador "+id+"."); Publish();
        }
        void Publish()
        {
            State=JsonUtility.FromJson<EncounterState>(JsonUtility.ToJson(encounter.State)); Changed?.Invoke(State);
            if(!Local && network!=null && network.IsServer && network.CustomMessagingManager!=null)
            {
                string json=JsonUtility.ToJson(new Snapshot {state=State,controller=controller});
                foreach(ulong id in network.ConnectedClientsIds) if(id!=0) SendJson(StateMessage,id,json);
            }
        }
        public void SendDungeon(string action,int actor=0,int x=0,int y=0,int target=0,int value=0,string choice="",string species="",int endX=0,int endY=0,int stroke=0)
        {
            if(DungeonState==null) return;
            var c=new DungeonCommand {sequence=++sequence,revision=DungeonState.revision,action=action,actor=actor,x=x,y=y,target=target,value=value,choice=choice,species=species,endX=endX,endY=endY,stroke=stroke};
            if(Local || Master) ExecuteDungeon(LocalId,c); else SendJson(DungeonRequest,NetworkManager.ServerClientId,JsonUtility.ToJson(c));
        }
        void ExecuteDungeon(ulong sender,DungeonCommand command)
        {
            int previousRevision = dungeon.Revision;
            if(dungeon.Apply(sender,sender==0,command,out string error)) { Status=Local?(Master?"Local · Mestre":"Local · Jogador"):"Online · Mestre"; PublishDungeon(); }
            else
            {
                if (previousRevision != dungeon.Revision) PublishDungeon();
                if(Local || sender==0) Status=error;
                else SendJson(DungeonMessage,sender,JsonUtility.ToJson(new DungeonSnapshot {state=dungeon.View(sender,false),error=error}));
            }
        }
        void ReceiveDungeonRequest(ulong sender,FastBufferReader reader)
        {
            if(!DungeonMode || !network.IsServer || sender==0 || !network.ConnectedClients.ContainsKey(sender)) return;
            try { if(reader.Length>2048) return; reader.ReadValueSafe(out string json); ExecuteDungeon(sender,JsonUtility.FromJson<DungeonCommand>(json)); }
            catch(Exception e) { Debug.LogWarning("Pedido de dungeon inválido: "+e.GetType().Name); }
        }
        void ReceiveDungeonState(ulong sender,FastBufferReader reader)
        {
            if(!DungeonMode || network.IsServer || sender!=NetworkManager.ServerClientId) return;
            try { reader.ReadValueSafe(out string json); var packet=JsonUtility.FromJson<DungeonSnapshot>(json); if(packet.state==null || (DungeonState!=null && packet.state.revision<DungeonState.revision)) return; DungeonState=packet.state; Status=string.IsNullOrEmpty(packet.error)?"Online · Jogador":packet.error; }
            catch(Exception e) { Debug.LogWarning("Estado de dungeon inválido: "+e.GetType().Name); }
        }
        void PublishDungeon()
        {
            if(dungeon==null) return;
            DungeonState=dungeon.View(Local?LocalId:0,Master);
            if(!Local && network!=null && network.IsServer && network.CustomMessagingManager!=null)
                foreach(ulong id in network.ConnectedClientsIds) if(id!=0) SendJson(DungeonMessage,id,JsonUtility.ToJson(new DungeonSnapshot {state=dungeon.View(id,false)}));
        }
        void SendJson(string name,ulong recipient,string json)
        {
            using(var writer=new FastBufferWriter(Encoding.UTF8.GetByteCount(json)*2+64,Allocator.Temp))
            { writer.WriteValueSafe(json); network.CustomMessagingManager.SendNamedMessage(name,recipient,writer,NetworkDelivery.ReliableFragmentedSequenced); }
        }
        public void Leave()
        {
            if(network!=null) { network.Shutdown(); Destroy(network.gameObject); network=null; }
            State=null; DungeonState=null; encounter=null; dungeon=null; DungeonMode=false; Local=false; Busy=false; Code=""; Status="Escolha como jogar.";
        }
        void OnDestroy() { if(Current==this) { Leave(); Current=null; } }
    }
}
