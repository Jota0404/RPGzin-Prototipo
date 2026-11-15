using System;
using System.IO;
using UnityEngine;
namespace RPGzin.Online
{
    // Opt-in test driver. All actions still use the ordinary session and host validation.
    public sealed class MailboxProbe : MonoBehaviour
    {
        [Serializable] sealed class Instruction { public int serial,actor,x,y,target,value,endX,endY,stroke; public string action,choice,species; }
        string role,output,code; bool started; int revision=-1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var args=Environment.GetCommandLineArgs(); int i=Array.IndexOf(args,"-rpgMailbox");
            if(i<0 || i+3>=args.Length) return;
            var p=new GameObject("RPGzin · teste de rede").AddComponent<MailboxProbe>(); p.role=args[i+1]; p.output=args[i+2]; p.code=args[i+3];
        }
        void Update()
        {
            var session=TableSession.Current; if(session==null) return;
            try
            {
                if(!started) { started=true; session.Connect(role=="host",code,code=="LOCAL",true,Array.IndexOf(Environment.GetCommandLineArgs(),"-rpgEditorSession")>=0); }
                var state=session.DungeonState; if(state==null) return;
                if(revision!=state.revision) { File.WriteAllText(output+".state.tmp",JsonUtility.ToJson(state)); if(File.Exists(output+".state")) File.Delete(output+".state"); File.Move(output+".state.tmp",output+".state"); revision=state.revision; }
                if(role=="host" && !File.Exists(output+".code")) File.WriteAllText(output+".code",session.Code);
                string file=output+".command"; if(!File.Exists(file)) return;
                var c=JsonUtility.FromJson<Instruction>(File.ReadAllText(file)); File.Delete(file);
                session.SendDungeon(c.action,c.actor,c.x,c.y,c.target,c.value,c.choice,c.species,c.endX,c.endY,c.stroke);
                File.WriteAllText(output+".ack",c.serial+" "+session.Status);
            }
            catch(Exception e) { File.WriteAllText(output+".fail",e.ToString()); Application.Quit(1); }
        }
    }
}
