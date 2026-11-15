using System;
using RPGzin.Core;
using UnityEngine;

namespace RPGzin.Online
{
    // Amostra local e isolada: usa os comandos e a validação da mesa real.
    public sealed class AmostraVisual : MonoBehaviour
    {
        public static bool Ativa { get; private set; }
        TableSession session; Texture2D sheet, tile; string tool="move"; int hero, px=-1, py=-1, previewRevision=-1; bool history, character;
        GUIStyle title, label, button;
        public void Iniciar(TableSession s)
        {
            session=s; Ativa=true; s.StartLocal(true,editorSession:false);
            s.SendDungeon("hero",x:3,y:3,choice:"mago",species:"humano");
            hero=s.DungeonState.actors.Find(a=>!a.monster).id;
            s.SendDungeon("monster",x:6,y:3,choice:"goblin",value:1);
            s.SendDungeon("monster",x:6,y:6,choice:"lobo",value:1);
            s.SendDungeon("begin"); s.SendDungeon("combat");
            sheet=Resources.Load<Texture2D>("VisualAmostra/personagens-origem"); if(sheet!=null) sheet.filterMode=FilterMode.Point;
            tile=new Texture2D(64,32,TextureFormat.RGBA32,false); tile.filterMode=FilterMode.Point;
            for(int y=0;y<32;y++) for(int x=0;x<64;x++) { float d=Mathf.Abs(x-31.5f)/32f+Mathf.Abs(y-15.5f)/16f; tile.SetPixel(x,y,d<=1?Color.white:Color.clear); } tile.Apply();
        }
        void OnDestroy() { Ativa=false; if(tile!=null) Destroy(tile); }
        void Update()
        {
            if(!Ativa || session.DungeonState==null) return;
            var s=session.DungeonState;
            if(previewRevision>=0 && s.revision!=previewRevision) Cancelar();
            var active=s.actors.Find(a=>a.id==s.turnId);
            if(active!=null && active.monster && active.automatic) session.SendDungeon("runauto",actor:active.id);
        }
        void Cancelar() { px=py=-1; previewRevision=-1; }
        Vector2 Pos(int x,int y) => new Vector2(600+(x-y)*38,135+(x+y)*19);
        void Cor(Rect r,Color c) { var old=GUI.color; GUI.color=c; GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=old; }
        void Losango(int x,int y,Color c) { var p=Pos(x,y); var old=GUI.color; GUI.color=c; GUI.DrawTexture(new Rect(p.x-38,p.y-19,76,38),tile); GUI.color=old; }
        void OnGUI()
        {
            if(!Ativa || session.DungeonState==null) return;
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape || Event.current.type==EventType.MouseDown && Event.current.button==1) { Cancelar(); Event.current.Use(); }
            var s=session.DungeonState; var h=s.actors.Find(a=>a.id==hero); if(h==null) return;
            var old=GUI.matrix; float scale=Mathf.Min(Screen.width/1200f,Screen.height/760f); GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1200*scale)/2,(Screen.height-760*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            title=new GUIStyle(GUI.skin.label){fontSize=23,fontStyle=FontStyle.Bold,normal={textColor=new Color(1,.84f,.42f)}};
            label=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true,normal={textColor=new Color(.94f,.92f,.84f)}};
            button=new GUIStyle(GUI.skin.button){fontSize=15,fontStyle=FontStyle.Bold};
            Cor(new Rect(0,0,1200,760),new Color(.035f,.045f,.09f));
            Cor(new Rect(20,75,1160,535),new Color(.09f,.10f,.15f));
            for(int sum=0;sum<22;sum++) for(int y=0;y<10;y++) { int x=sum-y; if(x<0 || x>=12) continue; var c=s.tiles.Find(t=>t.x==x && t.y==y); if(c==null) continue;
                bool wall=c.kind=="Wall"; var baseColor=wall?new Color(.28f,.27f,.34f):((x+y)%2==0?new Color(.39f,.37f,.40f):new Color(.34f,.33f,.37f));
                Losango(x,y,new Color(.12f,.12f,.16f)); var p=Pos(x,y); var col=GUI.color; GUI.color=baseColor; GUI.DrawTexture(new Rect(p.x-36,p.y-17,72,34),tile); GUI.color=col;
                if(wall) { Cor(new Rect(p.x-34,p.y-27,68,10),new Color(.32f,.30f,.37f)); }
                if(tool=="move" && Mathf.Max(Mathf.Abs(x-h.x),Mathf.Abs(y-h.y))==1 && !wall && !s.actors.Exists(a=>a.x==x && a.y==y)) Losango(x,y,new Color(.15f,.8f,.95f,.35f));
                if(x==px && y==py) Losango(x,y,new Color(1,.78f,.2f,.6f));
                var a=s.actors.Find(z=>z.x==x && z.y==y); if(a!=null) { if(a.id==hero) Losango(x,y,new Color(.1f,.9f,1,.65f));
                    if(sheet!=null) { int i=a.kind=="mago"?0:a.kind=="goblin"?1:2; GUI.DrawTextureWithTexCoords(new Rect(p.x-40,p.y-92,80,92),sheet,new Rect(i/3f,0,1/3f,1)); }
                    GUI.Label(new Rect(p.x-55,p.y+10,110,22),a.kind,label);
                }
            }
            GUI.Label(new Rect(24,15,210,38),"⚔  INICIATIVA",title); float ix=225;
            foreach(var a in s.actors) { bool turn=a.id==s.turnId; Cor(new Rect(ix,12,145,48),turn?new Color(.1f,.55f,.7f):new Color(.15f,.16f,.23f)); GUI.Label(new Rect(ix+8,24,135,26),a.name,label); ix+=150; }
            if(GUI.Button(new Rect(1045,16,125,40),"Sair",button)) { session.Leave(); Destroy(this); GUI.matrix=old; return; }
            if(GUI.Button(new Rect(1070,110,95,45),"Ficha",button)) character=!character;
            if(GUI.Button(new Rect(1070,165,95,45),"Histórico",button)) history=!history;
            if(character || history) { Cor(new Rect(820,220,345,335),new Color(.07f,.08f,.13f,.96f)); if(character) GUI.Label(new Rect(840,235,305,110),$"{h.name}\nPV {h.hp}/{h.maxHp}  ·  CA {h.armor}\nMovimento {h.movement}  ·  magia {h.shieldSlots}",label); if(history) { int y=character?345:235; for(int i=Mathf.Max(0,s.history.Count-8);i<s.history.Count;i++) { GUI.Label(new Rect(840,y,305,30),s.history[i],label); y+=32; } } }
            Cor(new Rect(20,625,1160,115),new Color(.08f,.09f,.15f)); GUI.Label(new Rect(35,638,210,32),s.turnId==hero?"✦  SUA VEZ":"Aguardando turno",title);
            GUI.Label(new Rect(38,675,270,46),px>=0?"Prévia: clique de novo para confirmar":"Escolha uma ação e clique no mapa",label);
            if(GUI.Button(new Rect(345,655,130,50),"Mover",button)) {tool="move"; Cancelar();}
            GUI.enabled=s.turnId==hero && h.action && h.shieldSlots>0;
            if(GUI.Button(new Rect(485,655,150,50),"Mísseis",button)) {tool="missiles"; Cancelar();}
            GUI.enabled=s.turnId==hero && h.action && h.fireballs>0;
            if(GUI.Button(new Rect(645,655,150,50),"Bola de Fogo",button)) {tool="fireball"; Cancelar();}
            GUI.enabled=s.turnId==hero; if(GUI.Button(new Rect(960,655,185,50),"Encerrar turno",button)) { Cancelar(); session.SendDungeon("turn",actor:hero); } GUI.enabled=true;
            GUI.Label(new Rect(810,660,140,55),"Esc / botão direito: cancelar",label);
            Event e=Event.current; if(e.type==EventType.MouseDown && e.button==0 && e.mousePosition.y>75 && e.mousePosition.y<610 && e.mousePosition.x<1050) {
                var m=e.mousePosition; float dx=(m.x-600)/38f,dy=(m.y-135)/19f; int x=Mathf.RoundToInt((dx+dy)/2), y=Mathf.RoundToInt((dy-dx)/2);
                var cell=s.tiles.Find(t=>t.x==x && t.y==y); if(cell!=null && s.turnId==hero) { var target=s.actors.Find(a=>a.x==x && a.y==y && a.monster); bool valid=tool!="missiles" || target!=null;
                    if(valid) { if(px==x && py==y && previewRevision==s.revision) { if(tool=="move") session.SendDungeon("move",actor:hero,x:x,y:y); else if(tool=="fireball") session.SendDungeon("fireball",actor:hero,x:x,y:y); else if(target!=null) session.SendDungeon("missiles",actor:hero,target:target.id); Cancelar(); }
                        else {px=x;py=y;previewRevision=s.revision;} } } e.Use(); }
            GUI.matrix=old;
        }
    }
}
