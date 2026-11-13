using System;
using RPGzin.Core;
using UnityEngine;

namespace RPGzin.Online
{
    public sealed class DungeonView : MonoBehaviour
    {
        TableSession Session => TableSession.Current;
        string tool="select", hero="guerreiro", species="humano", monster="goblin", terrain="Wall", door="destreza";
        int selected, observedAnimation, encounter=1;
        float animationTime;
        string animationEffect;
        int animFromX,animFromY,animToX,animToY;
        Vector2 scroll;
        static readonly string[] HeroNames={"guerreiro","mago","ranger"}, Species={"humano","elfo","anão"};
        static readonly string[] Terrains={"Floor","Wall","ClosedDoor","LockedDoor","OpenDoor"};
        void Update()
        {
            var s=Session.DungeonState;
            if(s==null) return;
            if(animationTime>0) animationTime-=Time.deltaTime;
            if(s.animation>observedAnimation) { observedAnimation=s.animation; animationTime=.5f; animationEffect=s.effect; animFromX=s.fromX; animFromY=s.fromY; animToX=s.toX; animToY=s.toY; }
            if(!Session.Master || s.phase!="combate") return;
            var current=s.actors.Find(a=>a.id==s.turnId);
            if(current!=null && current.monster && current.automatic) Session.SendDungeon("runauto",actor:current.id);
        }
        void OnGUI()
        {
            var s=Session.DungeonState; if(s==null || SessionMenu.BlocksBoard) return;
            var previous=GUI.matrix; float scale=Mathf.Min(Screen.width/1120f,(Screen.height-70*ScreenLayout.Scale)/740f);
            float offsetX=(Screen.width-1120*scale)/2, offsetY=70*ScreenLayout.Scale;
            GUI.matrix=Matrix4x4.TRS(new Vector3(offsetX,offsetY,0),Quaternion.identity,new Vector3(scale,scale,1));
            Color old=GUI.color; GUI.color=new Color(.06f,.07f,.09f); GUI.DrawTexture(new Rect(0,0,1120,740),Texture2D.whiteTexture); GUI.color=old;
            GUI.Label(new Rect(20,8,650,30),"MASMORRA · "+s.phase+" · rodada "+s.round);
            for(int y=0;y<DungeonGame.Height;y++) for(int x=0;x<DungeonGame.Width;x++)
            {
                var cell=s.tiles.Find(t=>t.x==x && t.y==y); var unit=s.actors.Find(a=>a.x==x && a.y==y);
                Color color=cell==null?new Color(.09f,.09f,.1f):cell.kind=="Wall"?new Color(.28f,.28f,.3f):cell.kind=="LockedDoor"?new Color(.5f,.25f,.1f):cell.kind=="ClosedDoor"?new Color(.55f,.4f,.2f):new Color(.21f,.24f,.26f);
                if(unit!=null) color=unit.monster?new Color(.55f,.2f,.18f):unit.id==selected?new Color(.15f,.6f,.8f):new Color(.2f,.45f,.7f);
                GUI.backgroundColor=color;
                string label=unit!=null?(unit.hp<=0?"†":unit.monster?(unit.kind=="lobo"?"L":"G"):(unit.kind=="mago"?"M":unit.kind=="ranger"?"R":"G")):cell==null?"?":cell.kind=="Wall"?"#":cell.kind=="ClosedDoor"?"P":cell.kind=="LockedDoor"?"T":cell.kind=="OpenDoor"?"/":"";
                if(GUI.Button(new Rect(20+x*49,44+y*49,47,47),label) && cell!=null) Click(s,x,y,unit);
            }
            GUI.backgroundColor=Color.white;
            if(animationTime>0)
            {
                float p=1-animationTime/.5f;
                var from=new Vector2(43+animFromX*49,67+animFromY*49); var to=new Vector2(43+animToX*49,67+animToY*49);
                var point=Vector2.Lerp(from,to,p); var oldColor=GUI.color;
                GUI.color=animationEffect=="escudo"?Color.cyan:animationEffect=="magia"?new Color(1,.4f,.1f):Color.yellow;
                float size=animationEffect=="escudo"?30:12; GUI.DrawTexture(new Rect(point.x-size/2,point.y-size/2,size,size),Texture2D.whiteTexture); GUI.color=oldColor;
            }
            GUILayout.BeginArea(new Rect(630,20,470,700),GUI.skin.box);
            scroll=GUILayout.BeginScrollView(scroll);
            GUILayout.Label("PERSONAGEM / AÇÕES",new GUIStyle(GUI.skin.label){fontSize=19,fontStyle=FontStyle.Bold});
            var actor=s.actors.Find(a=>a.id==selected);
            if(actor!=null) GUILayout.Label(actor.name+" · "+(actor.maxHp>0?$"PV {actor.hp}/{actor.maxHp} · CA {actor.armor}\nMovimento {actor.movement} · ataques {actor.attacks}":"visível"));
            if(actor!=null && actor.maxHp>0 && !actor.monster)
            {
                if(actor.kind=="mago") GUILayout.Label($"Bolas de Fogo: {actor.fireballs} · espaços de 1º: {actor.shieldSlots} · Escudo: {(actor.shieldReady?"preparado":"desligado")}");
                else if(actor.kind=="guerreiro") GUILayout.Label($"Segundo Fôlego: {actor.healing} · Surto: {actor.surge}");
                else if(actor.kind=="ranger") GUILayout.Label($"Marca: {actor.marks} · Curar: {actor.cureSlots}");
            }
            GUILayout.Label("Clique em uma peça para selecionar; escolha uma ação e clique no mapa.");
            if(s.phase=="preparação")
            {
                GUILayout.Label(Session.Master?"Escolha sua ficha e clique numa casa livre:":"Escolha sua ficha; ela aparecerá na entrada:");
                int h=GUILayout.SelectionGrid(Array.IndexOf(HeroNames,hero),HeroNames,3); hero=HeroNames[Mathf.Clamp(h,0,2)];
                int sp=GUILayout.SelectionGrid(Array.IndexOf(Species,species),Species,3); species=Species[Mathf.Clamp(sp,0,2)];
                if(GUILayout.Button("Colocar minha ficha")) { if(Session.Master) tool="hero"; else Session.SendDungeon("hero",choice:hero,species:species); }
                if(Session.Master)
                {
                    if(GUILayout.Button("Selecionar peça")) tool="select";
                    if(actor!=null && actor.monster) { GUILayout.Label("Controle: "+(actor.automatic?"automático":"manual")+" · encontro "+actor.encounter); if(GUILayout.Button("Alternar controle do monstro")) Session.SendDungeon("auto",actor:selected); }
                    GUILayout.Space(8); GUILayout.Label("Preparar mapa e monstros:\nDeixe livre a área 3 × 3 do canto superior esquerdo para a entrada dos jogadores.");
                    int t=GUILayout.SelectionGrid(Array.IndexOf(Terrains,terrain),new[]{"Piso","Parede","Porta","Trancada","Aberta"},3); terrain=Terrains[Mathf.Clamp(t,0,4)];
                    if(GUILayout.Button("Pintar casas")) tool="tile";
                    int m=GUILayout.Toolbar(monster=="goblin"?0:1,new[]{"Goblin","Lobo"}); monster=m==0?"goblin":"lobo";
                    GUILayout.Label("Encontro do monstro:"); encounter=GUILayout.Toolbar(encounter-1,new[]{"1","2","3"})+1;
                    if(GUILayout.Button("Colocar monstro")) tool="monster";
                    if(actor!=null && GUILayout.Button("Remover selecionado")) { Session.SendDungeon("remove",actor:selected); selected=0; }
                    if(actor!=null && GUILayout.Button("Marcar/desmarcar surpresa")) Session.SendDungeon("surprise",actor:selected);
                    if(GUILayout.Button("Iniciar aventura")) { Session.SendDungeon("begin"); tool="select"; }
                }
            }
            else
            {
                GUILayout.BeginHorizontal(); if(GUILayout.Button("Selecionar")) tool="select"; if(GUILayout.Button("Mover")) tool="move"; if(GUILayout.Button("Atacar")) tool="attack"; GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal(); if(GUILayout.Button("Abrir / destrancar porta")) tool="door"; door=GUILayout.Toolbar(door=="destreza"?0:1,new[]{"Destreza","Força"})==0?"destreza":"força"; GUILayout.EndHorizontal();
                if(actor!=null && actor.kind=="mago") { if(GUILayout.Button("Bola de Fogo")) tool="fireball"; if(GUILayout.Button("Mísseis Mágicos")) tool="missiles"; if(GUILayout.Button("Alternar reação Escudo")) Session.SendDungeon("shield",actor:selected); }
                if(actor!=null && actor.kind=="guerreiro" && GUILayout.Button("Surto de Ação")) Session.SendDungeon("surge",actor:selected);
                if(actor!=null && actor.kind=="ranger") { if(GUILayout.Button("Marca do Caçador")) tool="mark"; if(GUILayout.Button("Curar Ferimentos")) tool="cure"; }
                if(actor!=null && actor.prone && GUILayout.Button("Levantar")) Session.SendDungeon("stand",actor:selected);
                if(actor!=null && actor.kind=="guerreiro" && GUILayout.Button("Segundo Fôlego")) Session.SendDungeon("heal",actor:selected);
                if(s.phase=="combate" && GUILayout.Button("Desengajar (ação)")) Session.SendDungeon("disengage",actor:selected);
                if(s.phase=="combate" && GUILayout.Button("Encerrar meu turno")) Session.SendDungeon("turn",actor:selected);
                if(Session.Master)
                {
                    if(s.phase=="exploração" && GUILayout.Button("Rolar iniciativa")) Session.SendDungeon("combat");
                    if(s.phase=="combate" && GUILayout.Button("Encerrar combate")) Session.SendDungeon("endcombat");
                    if(actor!=null && actor.monster && GUILayout.Button("Alternar controle automático")) Session.SendDungeon("auto",actor:selected);
                    if(actor!=null) { GUILayout.BeginHorizontal(); if(GUILayout.Button("−1 PV")) Session.SendDungeon("hp",actor:selected,value:-1); if(GUILayout.Button("+1 PV")) Session.SendDungeon("hp",actor:selected,value:1); GUILayout.EndHorizontal(); }
                }
            }
            GUILayout.Label("Ação: "+ToolName(tool)+" · turno: "+(s.actors.Find(z=>z.id==s.turnId)?.name??"—"));
            GUILayout.Space(8); GUILayout.Label("HISTÓRICO"); foreach(var line in s.history) GUILayout.Label(line);
            GUILayout.EndScrollView(); GUILayout.EndArea(); GUI.matrix=previous;
        }
        static string ToolName(string value)
        {
            switch(value)
            {
                case "select": return "selecionar"; case "hero": return "colocar ficha"; case "tile": return "pintar mapa";
                case "monster": return "colocar monstro"; case "move": return "mover"; case "attack": return "atacar";
                case "door": return "porta"; case "fireball": return "Bola de Fogo"; case "missiles": return "Mísseis Mágicos";
                case "mark": return "Marca do Caçador"; case "cure": return "Curar Ferimentos"; default: return value;
            }
        }
        void Click(DungeonState s,int x,int y,DungeonActor target)
        {
            switch(tool)
            {
                case "select": if(target!=null) selected=target.id; break;
                case "hero": Session.SendDungeon("hero",x:x,y:y,choice:hero,species:species); tool="select"; break;
                case "tile": Session.SendDungeon("tile",x:x,y:y,choice:terrain); break;
                case "monster": Session.SendDungeon("monster",x:x,y:y,choice:monster,value:encounter); break;
                case "move": Session.SendDungeon("move",actor:selected,x:x,y:y); break;
                case "door": Session.SendDungeon("door",actor:selected,x:x,y:y,choice:door); break;
                case "missiles": if(target!=null) Session.SendDungeon("missiles",actor:selected,target:target.id); break;
                case "cure": if(target!=null) Session.SendDungeon("cure",actor:selected,target:target.id); break;
                case "mark": if(target!=null) Session.SendDungeon("mark",actor:selected,target:target.id); break;
                case "attack": if(target!=null) Session.SendDungeon("attack",actor:selected,target:target.id); break;
                case "fireball": Session.SendDungeon("fireball",actor:selected,x:x,y:y); tool="select"; break;
            }
        }
    }
}
