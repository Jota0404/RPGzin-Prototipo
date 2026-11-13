using System;
using System.IO;
using UnityEngine;
namespace RPGzin.Online
{
    // Opt-in integration test in a standalone player. No extra network privileges.
    public sealed class NetworkProbe : MonoBehaviour
    {
        string role,output,code;
        bool relay,started,castRequested;
        float began;
        int stage;
        int writtenRevision = -1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            string[] args=Environment.GetCommandLineArgs(); int at=Array.IndexOf(args,"-rpgProbe");
            if(at<0 || at+3>=args.Length) return;
            var probe=new GameObject("RPGzin · Verificação de rede").AddComponent<NetworkProbe>();
            probe.role=args[at+1]; probe.output=args[at+2]; probe.code=args[at+3];
            probe.relay=probe.code!="LOCAL"; probe.began=Time.realtimeSinceStartup;
        }
        void Update()
        {
            var session=TableSession.Current; if(session==null) return;
            try
            {
                if(!started) { started=true; session.Connect(role=="host",code,!relay); }
                if(role=="host" && session.Active && stage==0)
                { File.WriteAllText(output+".code",session.Code); stage=1; }
                var s=session.State;
                if(s!=null)
                {
                    if(s.revision != writtenRevision) { File.WriteAllText(output+".state",JsonUtility.ToJson(s,true)); writtenRevision=s.revision; }
                    if(role=="host")
                    {
                        if(stage==1 && s.x==4 && s.y==4) { session.Send("start"); stage=2; }
                        if(stage==2 && s.spell==1)
                        {
                            if(s.hp[0]!=12-s.dieA-s.dieB || s.hp[1]!=s.hp[0]) throw new Exception("Dano divergente");
                            session.Send("hp",index:0,delta:1); session.Send("turn"); stage=3;
                        }
                        if(stage==3 && s.x==3 && s.y==4 && s.turn==2)
                        { File.WriteAllText(output+".pass","PASS: movimento, rolagem única, dano, ajuste de PV e turno no host"); stage=4; }
                    }
                    else
                    {
                        if(stage==0 && session.ControlsHero) { session.Send("move",4,4); stage=1; }
                        if(stage==1 && s.combat && !castRequested) { castRequested=true; session.Send("cast",5,3); stage=2; }
                        if(stage==2 && s.turn==2)
                        {
                            if(s.spell!=1 || s.dieA<1 || s.dieA>6 || s.dieB<1 || s.dieB>6 || s.hp[0]!=s.hp[1]+1) throw new Exception("Estado confirmado divergente");
                            session.Send("move",3,4); stage=3;
                        }
                        if(stage==3 && s.x==3 && s.y==4 && s.steps==2)
                        { File.WriteAllText(output+".pass","PASS: movimento, rolagem única, dano, ajuste de PV e turno no cliente"); stage=4; }
                    }
                }
                if(Time.realtimeSinceStartup-began>75 && stage!=4) { File.WriteAllText(output+".fail",session.Status); Application.Quit(1); }
            }
            catch(Exception e) { File.WriteAllText(output+".fail",e.ToString()); Application.Quit(1); }
        }
    }
}
