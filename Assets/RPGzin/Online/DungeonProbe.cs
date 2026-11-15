using System;
using System.IO;
using UnityEngine;
namespace RPGzin.Online
{
    // Opt-in three-process test; all requests travel through the same host validation as the UI.
    public sealed class DungeonProbe : MonoBehaviour
    {
        string role, output, code;
        int stage, written=-1;
        float started, nextTry;
        bool connecting;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var args=Environment.GetCommandLineArgs(); int i=Array.IndexOf(args,"-rpgDungeonProbe");
            if(i<0 || i+3>=args.Length) return;
            var p=new GameObject("Dungeon probe").AddComponent<DungeonProbe>(); p.role=args[i+1]; p.output=args[i+2]; p.code=args[i+3]; p.started=Time.realtimeSinceStartup;
        }
        void Update()
        {
            var session=TableSession.Current; if(session==null) return;
            try
            {
                if(!connecting) { connecting=true; session.Connect(role=="host",code,code=="LOCAL",true,false); }
                var s=session.DungeonState;
                if(s==null) { Timeout(session.Status); return; }
                if(s.revision!=written) { File.WriteAllText(output+".state",JsonUtility.ToJson(s,true)); written=s.revision; }
                if(role=="host")
                {
                    if(stage==0)
                    {
                        File.WriteAllText(output+".code",session.Code);
                        for(int y=1;y<9;y++) session.SendDungeon("tile",x:5,y:y,choice:y==2?"ClosedDoor":"Wall");
                        session.SendDungeon("monster",x:9,y:2,choice:"goblin",value:1);
                        var fixture=session.DungeonState.actors.Find(a=>a.monster);
                        session.SendDungeon("hp",actor:fixture.id,value:-17); stage=1;
                    }
                    if(stage==1 && s.actors.FindAll(a=>!a.monster).Count==2) { session.SendDungeon("begin"); stage=2; }
                    if(stage==2 && s.tiles.Exists(t=>t.x==5 && t.y==2 && t.kind=="OpenDoor")) { session.SendDungeon("combat"); stage=3; }
                    if(stage==3 && s.actors.Exists(a=>a.monster && a.hp==0) && s.history.Exists(h=>h.Contains("Bola de Fogo")))
                    { File.WriteAllText(output+".pass","PASS host: duas fichas, porta, iniciativa e magia confirmada"); stage=4; }
                }
                else
                {
                    var mine=s.actors.Find(a=>!a.monster && a.owner==session.LocalId);
                    if(s.revision>=9 && mine==null && s.phase=="preparação" && Time.realtimeSinceStartup>=nextTry)
                    {
                        if(s.actors.Exists(a=>a.monster)) throw new Exception("Monstro oculto recebido antes da abertura.");
                        session.SendDungeon("hero",x:1,y:role=="one"?2:4,choice:role=="one"?"mago":"ranger",species:"humano"); nextTry=Time.realtimeSinceStartup+.5f;
                    }
                    string otherDone=Path.Combine(Path.GetDirectoryName(output),"two.pass");
                    if(mine!=null && s.phase=="exploração" && Time.realtimeSinceStartup>=nextTry)
                    {
                        if(role=="two" && mine.y<3) { var route=RPGzin.Core.PathPreview.Path(s,mine,6,1,3); if(route!=null) session.SendDungeon("path",actor:mine.id,x:1,y:3,choice:RPGzin.Core.PathPreview.Encode(route)); }
                        if(role=="one" && File.Exists(otherDone))
                        {
                            if(mine.y==1) session.SendDungeon("move",actor:mine.id,x:mine.x,y:2);
                            else if(mine.x<4) session.SendDungeon("move",actor:mine.id,x:mine.x+1,y:2);
                            else if(!s.tiles.Exists(t=>t.x==5 && t.y==2 && t.kind=="OpenDoor")) session.SendDungeon("door",actor:mine.id,x:5,y:2);
                        }
                        nextTry=Time.realtimeSinceStartup+.5f;
                    }
                    if(s.phase=="combate" && mine!=null && s.turnId==mine.id && Time.realtimeSinceStartup>=nextTry)
                    {
                        var foe=s.actors.Find(a=>a.monster && a.hp>0);
                        if(role=="one" && foe!=null) session.SendDungeon("fireball",actor:mine.id,x:foe.x,y:foe.y);
                        else session.SendDungeon("turn",actor:mine.id);
                        nextTry=Time.realtimeSinceStartup+.5f;
                    }
                    if(role=="one" && s.history.Exists(h=>h.Contains("Bola de Fogo")) && s.history.Exists(h=>h.Contains("resistência"))) File.WriteAllText(output+".pass","PASS cliente 1: ficha, porta e magia confirmada");
                    if(role=="two" && mine!=null && mine.x==1 && mine.y==3) File.WriteAllText(output+".pass","PASS cliente 2: ficha e movimento independentes");
                }
                Timeout(session.Status);
            }
            catch(Exception e) { File.WriteAllText(output+".fail",e.ToString()); Application.Quit(1); }
        }
        void Timeout(string status) { if(Time.realtimeSinceStartup-started>100 && !File.Exists(output+".pass")) { File.WriteAllText(output+".fail",status+" stage="+stage); Application.Quit(1); } }
    }
}
