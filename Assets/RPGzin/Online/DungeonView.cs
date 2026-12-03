using System;
using RPGzin.Core;
using UnityEngine;

namespace RPGzin.Online
{
    public sealed class DungeonView : MonoBehaviour
    {
        TableSession Session => TableSession.Current;
        string tool="select", hero="guerreiro", species="humano", monster="goblin", terrain="Wall", door="destreza";
        int selected, observedAnimation, encounter=1, lastPaintX=-1, lastPaintY=-1;
        int editorTab, spawnSlot, strokeId, areaX=-1, areaY=-1; bool areaDragging;
        string editorHint="Escolha Piso por área e arraste para desenhar uma sala.";
        float animationTime;
        float zoom=1f, panX,panY, originX=300, originY=90; bool showSheet,showHistory,shiftCameraDrag;
        string cameraPhase; bool following=true, knownRole, lastMaster; int cameraRotation, cameraTurn; float cameraTurnStarted, cameraAngle, cameraStartAngle; Vector2 cameraAnchor; const float CameraTurnSeconds=.32f;
        readonly System.Collections.Generic.Dictionary<ulong,System.Collections.Generic.Dictionary<int,DungeonTile>> remembered = new System.Collections.Generic.Dictionary<ulong,System.Collections.Generic.Dictionary<int,DungeonTile>>();
        string animationEffect;
        int animFromX,animFromY,animToX,animToY;
        Vector2 scroll,sideScroll,initiativeScroll;
        DungeonAudio audio;
        readonly ActionPreview preview=new ActionPreview(); System.Collections.Generic.List<int> previewPath;
        Texture2D diamond;
        AdventureSkin theme;
        DungeonScenery scenery;
        bool choosingClass;
        sealed class Motion { public Vector2 from; public float started; public System.Collections.Generic.List<int> route; }
        readonly System.Collections.Generic.Dictionary<int,Vector2> positions=new System.Collections.Generic.Dictionary<int,Vector2>();
        readonly System.Collections.Generic.Dictionary<int,Motion> motions=new System.Collections.Generic.Dictionary<int,Motion>();
        readonly System.Collections.Generic.Dictionary<string,Texture2D> sprites=new System.Collections.Generic.Dictionary<string,Texture2D>();
        void OnEnable() { audio=gameObject.AddComponent<DungeonAudio>(); scenery=new DungeonScenery();
            diamond=new Texture2D(64,32,TextureFormat.RGBA32,false); diamond.filterMode=FilterMode.Point;
            for(int y=0;y<32;y++) for(int x=0;x<64;x++) diamond.SetPixel(x,y,Mathf.Abs(x-31.5f)/32f+Mathf.Abs(y-15.5f)/16f<=1?Color.white:Color.clear); diamond.Apply();
            foreach(string kind in HeroNames) foreach(string race in Species) LoadSprite(kind+"_"+(race=="anão"?"anao":race)); LoadSprite("goblin"); LoadSprite("lobo");
        }
        void LoadSprite(string key)
        {
            var art=Resources.Load<Texture2D>("Visual/sprites/"+key);
            if(art!=null) { art.filterMode=FilterMode.Point; sprites[key]=art; }
        }
        Texture2D Art(string kind,string race) { string key=kind=="goblin" || kind=="lobo"?kind:kind+"_"+(race=="anão"?"anao":race); return sprites.TryGetValue(key,out var t)?t:null; }
        Vector2 Pos(float x,float y) { CameraGrid.Rotate(x,y,cameraAngle,out float vx,out float vy); return new Vector2(originX+panX+(vx-vy)*26*zoom,originY+panY+(vx+vy)*13*zoom); }
        Vector2 GridAt(float screenX,float screenY) {
            float a=(screenX-originX-panX)/(26f*zoom), b=(screenY-originY-panY)/(13f*zoom);
            CameraGrid.Unrotate((a+b)/2,(b-a)/2,cameraAngle,out float x,out float y); return new Vector2(x,y);
        }
        void TurnCamera(int direction,float centerX,float centerY) {
            if(cameraTurn!=0) return;
            cameraAnchor=GridAt(centerX,centerY); cameraStartAngle=cameraAngle;
            cameraTurn=direction; cameraTurnStarted=Time.unscaledTime;
        }
        void AdvanceCameraTurn(float centerX,float centerY) {
            if(cameraTurn==0) return;
            float t=Mathf.Clamp01((Time.unscaledTime-cameraTurnStarted)/CameraTurnSeconds);
            float eased=t*t*(3-2*t);
            cameraAngle=cameraStartAngle+cameraTurn*(Mathf.PI/4)*eased;
            var p=Pos(cameraAnchor.x,cameraAnchor.y); panX+=centerX-p.x; panY+=centerY-p.y;
            if(t>=1f) { cameraRotation=(cameraRotation+cameraTurn+8)%8; cameraAngle=cameraRotation*(Mathf.PI/4); cameraTurn=0; }
        }
        void GroundTexture(Texture2D texture,Rect rect,Vector2 center) {
            var old=GUI.matrix; float c=Mathf.Cos(cameraAngle), sin=Mathf.Sin(cameraAngle);
            var rotation=Matrix4x4.identity; rotation.m00=c; rotation.m01=-2*sin; rotation.m10=.5f*sin; rotation.m11=c;
            GUI.matrix=old*Matrix4x4.Translate(center)*rotation*Matrix4x4.Translate(-center);
            GUI.DrawTexture(rect,texture,ScaleMode.StretchToFill,true); GUI.matrix=old;
        }
        void Tile(int x,int y,Color color,float inset=0) { var p=Pos(x,y); var old=GUI.color; GUI.color=color; GroundTexture(diamond,new Rect(p.x-26*zoom+inset,p.y-13*zoom+inset,52*zoom-2*inset,26*zoom-2*inset),p); GUI.color=old; }
        void GridLine(Vector2 a,Vector2 b) { var m=GUI.matrix; var c=GUI.color; var d=b-a; GUI.matrix=m*Matrix4x4.TRS(new Vector3(a.x,a.y,0),Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one); GUI.color=new Color(.45f,.68f,.8f,.65f); GUI.DrawTexture(new Rect(0,0,d.magnitude,1.2f*zoom),Texture2D.whiteTexture); GUI.color=c; GUI.matrix=m; }
        void Grid(int x,int y) { var top=Pos(x-.5f,y-.5f); var right=Pos(x+.5f,y-.5f); var bottom=Pos(x+.5f,y+.5f); var left=Pos(x-.5f,y+.5f); GridLine(top,right); GridLine(right,bottom); GridLine(bottom,left); GridLine(left,top); }
        void Highlight(int x,int y,Color fill,Color edge,string symbol)
        {
            Tile(x,y,fill); var p=Pos(x,y); var old=GUI.color; var matrix=GUI.matrix;
            var points=new[]{Pos(x-.5f,y-.5f),Pos(x+.5f,y-.5f),Pos(x+.5f,y+.5f),Pos(x-.5f,y+.5f)};
            for(int i=0;i<4;i++) { var a=points[i]; var d=points[(i+1)%4]-a; GUI.matrix=matrix*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one); GUI.color=edge; GUI.DrawTexture(new Rect(0,0,d.magnitude,Mathf.Max(1.5f,2*zoom)),Texture2D.whiteTexture); }
            GUI.color=old; GUI.matrix=matrix;
            var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(9,Mathf.RoundToInt(10*zoom)),alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,normal={textColor=Color.white}};
            GUI.Label(new Rect(p.x-8*zoom,p.y-8*zoom,16*zoom,16*zoom),symbol,style);
        }
        static DungeonMap KnownMap(DungeonState s)
        {
            var map=new DungeonMap(s.width,s.height);
            for(int y=0;y<s.height;y++) for(int x=0;x<s.width;x++) map.Set(x,y,RPGzin.Core.Terrain.Wall);
            foreach(var cell in s.tiles) if(Enum.TryParse(cell.kind,out RPGzin.Core.Terrain terrain)) map.Set(cell.x,cell.y,terrain);
            return map;
        }
        static bool PreviewSight(DungeonMap map,DungeonActor actor,int x,int y)
        {
            if(actor==null) return false; int radius=actor.monster?12:actor.species=="anão"?24:actor.species=="elfo"?12:5;
            return Mathf.Max(Mathf.Abs(actor.x-x),Mathf.Abs(actor.y-y))<=radius && map.HasLineOfSight(actor.x,actor.y,x,y);
        }
        bool CanPreviewMove(DungeonState s,DungeonActor a) => a!=null && a.hp>0 && !a.rooted && (Session.Master || (!a.monster && a.owner==Session.LocalId)) && (s.phase!="combate" || s.turnId==a.id);
        static int PreviewSteps(DungeonState s,DungeonActor a) => s.phase=="combate"?Mathf.Max(0,a.movement/Mathf.Max(1,a.movementStepCost)):6;
        static string PreviewCost(string action) { switch(action) { case "move": return "1 casa de movimento"; case "attack": return "1 ataque"; case "fireball": return "1 ação e 1 Bola de Fogo · raio 4"; case "missiles": return "1 ação e 1 espaço de magia"; case "cure": return "1 ação e 1 espaço de cura"; case "mark": return "ação bônus e 1 marca"; case "door": return "interação ou ação para destrancar"; case "heal": return "ação bônus e 1 uso"; case "surge": return "1 uso de Surto"; case "stand": return "3 casas de movimento"; case "disengage": return "1 ação"; case "shield": return "alternar reação"; default: return "confirme a ação"; } }
        bool Confirm(string action,int x=0,int y=0,int target=0) => preview.Confirm(action,selected,x,y,target,Session.DungeonState.revision);
        void Immediate(string action) { if(Confirm(action)) Session.SendDungeon(action,actor:selected); }
        void OnDisable() { if(audio!=null) Destroy(audio); if(diamond!=null) Destroy(diamond); theme?.Dispose(); theme=null; scenery?.Dispose(); scenery=null; }
        static readonly string[] HeroNames={"guerreiro","mago","ranger"}, Species={"humano","anão","elfo"};
        static readonly string[] Terrains={"Floor","Wall","ClosedDoor","LockedDoor","OpenDoor"};
        void Update()
        {
            var s=Session.DungeonState;
            if(s==null) { remembered.Clear(); positions.Clear(); motions.Clear(); knownRole=false; shiftCameraDrag=false; cameraPhase=null; cameraRotation=0; cameraAngle=0; cameraTurn=0; return; }
            if(s.phase=="preparação") remembered.Clear();
            if(!knownRole || lastMaster!=Session.Master) { positions.Clear(); motions.Clear(); lastMaster=Session.Master; knownRole=true; }
            preview.Invalidate(s.revision);
            if(s.phase=="combate" && tool!="select" && selected!=s.turnId) { tool="select"; preview.Cancel(); }
            // Peças fora do snapshot atual não permanecem na memória de animação.
            var missing=new System.Collections.Generic.List<int>();
            foreach(var id in positions.Keys) if(!s.actors.Exists(a=>a.id==id)) missing.Add(id);
            foreach(var id in missing) { positions.Remove(id); motions.Remove(id); }
            foreach(var unit in s.actors) {
                var next=new Vector2(unit.x,unit.y);
                if(positions.TryGetValue(unit.id,out var oldPos) && oldPos!=next) {
                    var known=new DungeonState {tiles=s.tiles,width=s.width,height=s.height}; foreach(var other in s.actors) if(other.id!=unit.id) known.actors.Add(other);
                    var start=new DungeonActor{id=unit.id,x=(int)oldPos.x,y=(int)oldPos.y,hp=unit.hp}; known.actors.Add(start);
                    var route=PathPreview.Path(known,start,6,unit.x,unit.y); if(route!=null) motions[unit.id]=new Motion{from=oldPos,started=Time.time,route=route}; else motions.Remove(unit.id);
                }
                positions[unit.id]=next;
            }
            if(animationTime>0) animationTime-=Time.deltaTime;
            if(s.animation>observedAnimation) { observedAnimation=s.animation; animationTime=.5f; animationEffect=s.effect; if(audio!=null) audio.Play(s.effect); animFromX=s.fromX; animFromY=s.fromY; animToX=s.toX; animToY=s.toY; }
            if(!Session.Master || s.phase!="combate") return;
            var current=s.actors.Find(a=>a.id==s.turnId);
            if(current!=null && current.monster && current.automatic) Session.SendDungeon("runauto",actor:current.id);
        }
        void OnGUI()
        {
            var s=Session.DungeonState; if(s==null || SessionMenu.BlocksBoard) return;
            if(knownRole && lastMaster!=Session.Master) { positions.Clear(); motions.Clear(); lastMaster=Session.Master; }
            var previousSkin=GUI.skin; if(theme==null) theme=new AdventureSkin(previousSkin); GUI.skin=theme.Skin;
            string previousTool=tool;
            var previous=GUI.matrix; float scale=Mathf.Min(Screen.width/1120f,(Screen.height-70*ScreenLayout.Scale)/740f);
            float offsetX=(Screen.width-1120*scale)/2, offsetY=70*ScreenLayout.Scale;
            GUI.matrix=Matrix4x4.TRS(new Vector3(offsetX,offsetY,0),Quaternion.identity,new Vector3(scale,scale,1));
            Color old=GUI.color; GUI.color=new Color(.06f,.07f,.09f); GUI.DrawTexture(new Rect(0,0,1120,740),Texture2D.whiteTexture); GUI.color=old;
            if(s.phase=="preparação" && !Session.Master) {
                DrawLobby(s); GUI.skin=previousSkin; GUI.matrix=previous; return;
            }
            bool editing=s.phase=="preparação";
            if(editing) theme.Title(new Rect(20,3,750,40),"Preparação da masmorra");
            string cameraKey=s.phase+"/"+Session.Master;
            if(cameraPhase!=cameraKey) {
                if(cameraPhase==null || cameraPhase.StartsWith("preparação")!=editing || !cameraPhase.EndsWith("/"+Session.Master)) {
                    zoom=editing?.55f:1.25f; panX=panY=0; selected=0; following=!editing && !Session.Master; preview.Cancel();
                    if(!editing) { var focus=s.actors.Find(a=>!a.monster && (Session.Master || a.owner==Session.LocalId)); if(focus!=null) { panX=-(focus.x-focus.y)*26*zoom; panY=160-(focus.x+focus.y)*13*zoom; } }
                }
                cameraPhase=cameraKey;
            }
            originX=editing?330:455; originY=editing?80:125;
            var evt=Event.current;
            float mapRight=editing?770:((showSheet || showHistory)?815:920);
            var focusActor=!editing && !Session.Master?s.actors.Find(a=>!a.monster && a.owner==Session.LocalId):null;
            if(!editing && !Session.Master) {
                if(!remembered.TryGetValue(Session.LocalId,out var memory)) { memory=new System.Collections.Generic.Dictionary<int,DungeonTile>(); remembered[Session.LocalId]=memory; }
                foreach(var t in s.tiles) memory[t.y*s.width+t.x]=new DungeonTile{x=t.x,y=t.y,kind=t.kind};
            }
            AdvanceCameraTurn(mapRight*.5f,300);
            bool overMap=cameraTurn==0 && evt.mousePosition.x>=0 && evt.mousePosition.x<mapRight && evt.mousePosition.y>=40 && evt.mousePosition.y<560 && !(!editing && (showSheet || showHistory) && evt.mousePosition.x>=815 && evt.mousePosition.y>=150);
            if(!editing && evt.type==EventType.KeyDown && GUIUtility.keyboardControl==0) {
                if(evt.keyCode==KeyCode.Q || evt.keyCode==KeyCode.E) { TurnCamera(evt.keyCode==KeyCode.Q?-1:1,mapRight*.5f,300); evt.Use(); }
                else if(!Session.Master && (evt.keyCode==KeyCode.Space || evt.keyCode==KeyCode.F)) { following=true; evt.Use(); }
            }
            if(overMap && evt.type==EventType.ScrollWheel) {
                float oldZoom=zoom; zoom=Mathf.Clamp(zoom-evt.delta.y*.05f,.3f,2f);
                panX=evt.mousePosition.x-originX-(evt.mousePosition.x-originX-panX)*zoom/oldZoom;
                panY=evt.mousePosition.y-originY-(evt.mousePosition.y-originY-panY)*zoom/oldZoom;
                preview.Cancel(); evt.Use();
            }
            if(evt.type==EventType.MouseDown && evt.button==0 && evt.shift && overMap) { shiftCameraDrag=true; areaDragging=false; evt.Use(); }
            else if(evt.type==EventType.MouseDrag && ((evt.button==0 && shiftCameraDrag) || (evt.button==2 && overMap))) {
                if(overMap) { following=false; panX+=evt.delta.x; panY+=evt.delta.y; }
                evt.Use();
            }
            else if(evt.type==EventType.MouseUp && evt.button==0 && shiftCameraDrag) { shiftCameraDrag=false; evt.Use(); }
            if(focusActor!=null && following) { var focus=Pos(focusActor.x,focusActor.y); panX+=mapRight*.5f-focus.x; panY+=300-focus.y; }
            else if(!editing && !Session.Master && remembered.TryGetValue(Session.LocalId,out var explored) && explored.Count>0) {
                float best=float.MaxValue; DungeonTile closest=null;
                foreach(var t in explored.Values) { var pos=Pos(t.x,t.y); float dist=(pos-new Vector2(mapRight*.5f,300)).sqrMagnitude; if(dist<best) { best=dist; closest=t; } }
                if(closest!=null && best>Mathf.Pow(20*zoom,2)) { var pos=Pos(closest.x,closest.y); var delta=new Vector2(mapRight*.5f,300)-pos; var correction=delta.normalized*(delta.magnitude-20*zoom); panX+=correction.x; panY+=correction.y; }
            }
            if(editing && evt.type==EventType.KeyDown && GUIUtility.keyboardControl==0 && (evt.keyCode==KeyCode.Delete || evt.keyCode==KeyCode.Backspace || evt.keyCode==KeyCode.E)) { tool="erase"; areaDragging=false; evt.Use(); }
            if((evt.type==EventType.KeyDown && evt.keyCode==KeyCode.Escape) || (evt.type==EventType.MouseDown && evt.button==1)) { preview.Cancel(); areaDragging=false; if(editing) tool="select"; evt.Use(); }
            var gridPoint=GridAt(evt.mousePosition.x,evt.mousePosition.y); float gx=gridPoint.x, gy=gridPoint.y;
            // A base da peça é um losango de uma casa: o maior recobrimento escolhe a casa mais próxima.
            int hoverX=(int)Math.Floor(gx+.5f),hoverY=(int)Math.Floor(gy+.5f);
            bool inGrid=hoverX>=0 && hoverY>=0 && hoverX<s.width && hoverY<s.height;
            var cells=new DungeonTile[s.width,s.height];
            if(!editing && !Session.Master && remembered.TryGetValue(Session.LocalId,out var knownTiles)) foreach(var tile in knownTiles.Values) if(tile.x>=0 && tile.y>=0 && tile.x<s.width && tile.y<s.height) cells[tile.x,tile.y]=tile;
            foreach(var tile in s.tiles) if(tile.x>=0 && tile.y>=0 && tile.x<s.width && tile.y<s.height) cells[tile.x,tile.y]=tile;
            var moveActor=s.actors.Find(a=>a.id==selected);
            var sightMap=(tool=="attack" || tool=="missiles" || tool=="fireball" || tool=="cure" || tool=="mark")?KnownMap(s):null;
            var reachable=CanPreviewMove(s,moveActor) && tool=="move" ? PathPreview.Reachable(s,moveActor,PreviewSteps(s,moveActor)) : null;
            int impactX=-1,impactY=-1;
            if(tool=="fireball" && moveActor!=null) {
                if(preview.Pending && preview.Action=="fireball") { impactX=preview.X; impactY=preview.Y; }
                else if(overMap && inGrid && s.tiles.Exists(t=>t.x==hoverX && t.y==hoverY) && PreviewSight(sightMap,moveActor,hoverX,hoverY)) { impactX=hoverX; impactY=hoverY; }
            }
            // A profundidade e a seleção seguem a grade já rotacionada.
            var drawOrder=new System.Collections.Generic.List<int>();
            for(int y=0;y<s.height;y++) for(int x=0;x<s.width;x++) drawOrder.Add(y*s.width+x);
            drawOrder.Sort((left,right)=> { CameraGrid.Rotate(left%s.width,left/s.width,cameraAngle,out float lx,out float ly); CameraGrid.Rotate(right%s.width,right/s.width,cameraAngle,out float rx,out float ry); int depth=(lx+ly).CompareTo(rx+ry); return depth!=0?depth:ly.CompareTo(ry); });
            GUI.BeginGroup(new Rect(0,0,mapRight,560));
            // Primeiro o chão e os marcadores; depois peças e paredes em ordem de profundidade.
            foreach(int cellIndex in drawOrder)
            {
                int x=cellIndex%s.width, y=cellIndex/s.width;
                var cell=cells[x,y]; if(cell==null) continue;
                var unit=s.actors.Find(a=>a.x==x && a.y==y);
                if(cell.kind=="Empty") { if(editing) { Tile(x,y,new Color(.08f,.12f,.17f)); Grid(x,y); } continue; }
                scenery.Floor(x,y,Pos);
                Grid(x,y);
                bool currentlyVisible=Session.Master || s.tiles.Exists(t=>t.x==x && t.y==y);
                if(!currentlyVisible) { Tile(x,y,new Color(.02f,.025f,.04f,.62f)); continue; }
                if(cameraTurn!=0) continue;
                var selectedUnit=s.actors.Find(a=>a.id==selected);
                if(selectedUnit!=null && (tool=="attack" || tool=="missiles" || tool=="fireball" || tool=="cure" || tool=="mark")) {
                    int range=tool=="attack"?(selectedUnit.kind=="ranger"?10:1):tool=="missiles"?12:tool=="cure"?1:30;
                    if(Mathf.Max(Mathf.Abs(x-selectedUnit.x),Mathf.Abs(y-selectedUnit.y))<=range && PreviewSight(sightMap,selectedUnit,x,y)) Highlight(x,y,new Color(.08f,.35f,1,.55f),new Color(.55f,.8f,1,.95f),"·");
                }
                if(reachable!=null && reachable.ContainsKey(y*s.width+x)) Highlight(x,y,new Color(.05f,1,.16f,.65f),new Color(.65f,1,.55f,1),"+");
                if(preview.Pending && preview.Action=="move" && previewPath!=null && previewPath.Contains(y*s.width+x)) Highlight(x,y,new Color(.65f,1,.1f,.85f),new Color(1,1,.7f,1),"•");
                if(unit!=null && unit.id==selected) Tile(x,y,new Color(.1f,.9f,1,.65f));
                if(impactX>=0 && (x-impactX)*(x-impactX)+(y-impactY)*(y-impactY)<=16 && sightMap!=null && sightMap.HasLineOfSight(impactX,impactY,x,y)) Highlight(x,y,new Color(1,.06f,.06f,.65f),new Color(1,.7f,.62f,1),"×");
                if(preview.Pending && preview.X==x && preview.Y==y && (tool=="move" || tool=="attack" || tool=="fireball" || tool=="missiles" || tool=="mark" || tool=="cure" || tool=="door")) Tile(x,y,new Color(1,.75f,.15f,.55f));
            }
            foreach(int cellIndex in drawOrder)
            {
                int x=cellIndex%s.width, y=cellIndex/s.width;
                var cell=cells[x,y]; if(cell==null) continue;
                var unit=s.actors.Find(a=>a.x==x && a.y==y);
                if(cell.kind!="Floor" && cell.kind!="Empty" && Event.current.type==EventType.Repaint) {
                    var center=Pos(x,y);
                    var bounds=scenery.WallBounds(center,zoom);
                    bool occludes=false;
                    foreach(var visibleActor in s.actors) {
                        var actorPos=Pos(visibleActor.x,visibleActor.y);
                        if(actorPos.y<center.y && bounds.Overlaps(new Rect(actorPos.x-20*zoom,actorPos.y-42*zoom,40*zoom,42*zoom))) {
                            occludes=true;
                            break;
                        }
                    }
                    Color tint=Session.Master || s.tiles.Exists(t=>t.x==x && t.y==y)
                        ? Color.white : new Color(.48f,.48f,.54f);
                    if(occludes) tint.a=.55f;
                    scenery.Wall(cells,x,y,zoom,tint,Pos);
                }
                if(unit!=null) { var p=Pos(x,y);
                    if(motions.TryGetValue(unit.id,out var motion)) { float step=(Time.time-motion.started)/.16f; int index=Mathf.FloorToInt(step); if(index<motion.route.Count) { int routeCell=motion.route[index]; Vector2 destination=new Vector2(routeCell%s.width,routeCell/s.width); Vector2 origin=motion.from; if(index>0) { int before=motion.route[index-1]; origin=new Vector2(before%s.width,before/s.width); } float phase=step-index; var q=Vector2.Lerp(origin,destination,phase); p=Pos(q.x,q.y); p.y-=Mathf.Abs(Mathf.Sin(phase*Mathf.PI))*2*zoom; } else motions.Remove(unit.id); }
                    if(unit.hp>0) p.y+=Mathf.Sin(Time.time*3+unit.id)*.8f*zoom;
                    if(animationTime>0 && unit.x==animFromX && unit.y==animFromY && animationEffect!="escudo") p+= (Pos(animToX,animToY)-Pos(animFromX,animFromY))*(.16f*Mathf.Sin((1-animationTime/.5f)*Mathf.PI));
                    var art=Art(unit.kind,unit.species); if(art!=null) { var oldColor=GUI.color; if(animationTime>0 && unit.x==animToX && unit.y==animToY && animationTime<.25f) GUI.color=new Color(1,.55f,.55f); GUI.DrawTexture(unit.hp<=0?new Rect(p.x-27*zoom,p.y-16*zoom,54*zoom,20*zoom):new Rect(p.x-27*zoom,p.y-50*zoom,54*zoom,54*zoom),art,ScaleMode.StretchToFill,true); GUI.color=oldColor; } if(unit.monster && !Session.Master && !string.IsNullOrEmpty(unit.health)) GUI.Label(new Rect(p.x-30*zoom,p.y+6*zoom,110*zoom,22*zoom),unit.health); }
            }
            if(editing) {
                for(int i=0;i<s.spawns.Count;i++) { var entry=s.spawns[i]; Tile(entry.x,entry.y,new Color(.2f,1,.55f,.65f)); var pos=Pos(entry.x,entry.y); GUI.Label(new Rect(pos.x-15,pos.y-20,60,24),"E"+(i+1)); }
                if(overMap && inGrid) {
                    var cell=cells[hoverX,hoverY];
                    bool valid=cell!=null && (tool!="monster" && tool!="spawn" || (cell.kind=="Floor" || cell.kind=="OpenDoor") && !s.actors.Exists(a=>a.x==hoverX && a.y==hoverY) && !s.spawns.Exists(a=>a.x==hoverX && a.y==hoverY));
                    if(tool=="tile" && terrain.Contains("Door")) valid=cell!=null && (cell.kind=="Wall" || cell.kind.Contains("Door"));
                    Tile(hoverX,hoverY,valid?new Color(.25f,.9f,1,.7f):new Color(1,.2f,.15f,.7f));
                    if(tool=="monster" && Art(monster,"") is Texture2D ghost) { var at=Pos(hoverX,hoverY); var color=GUI.color; GUI.color=new Color(1,1,1,.65f); GUI.DrawTexture(new Rect(at.x-27*zoom,at.y-50*zoom,54*zoom,54*zoom),ghost); GUI.color=color; }
                    if(areaDragging) for(int yy=Math.Min(areaY,hoverY);yy<=Math.Max(areaY,hoverY);yy++) for(int xx=Math.Min(areaX,hoverX);xx<=Math.Max(areaX,hoverX);xx++) if(cells[xx,yy]?.kind=="Empty") Tile(xx,yy,new Color(.2f,1,.55f,.5f));
                }
            }
            GUI.EndGroup();
            if(editing && tool=="area" && evt.button==0) {
                if(evt.type==EventType.MouseDown && overMap && inGrid) { areaX=hoverX; areaY=hoverY; areaDragging=true; evt.Use(); }
                else if(evt.type==EventType.MouseUp && areaDragging) {
                    if(overMap && inGrid) Session.SendDungeon("floorarea",x:areaX,y:areaY,endX:hoverX,endY:hoverY);
                    areaDragging=false; evt.Use();
                }
            }
            if((evt.type==EventType.MouseDown || (evt.type==EventType.MouseDrag && (tool=="tile" || tool=="erase") && editing)) && tool!="area" && evt.button==0 && overMap && inGrid)
            {
                int x=hoverX,y=hoverY;
                if(evt.type==EventType.MouseDown) { strokeId++; lastPaintX=lastPaintY=-1; }
                if(tool=="select" || tool=="attack" || tool=="missiles" || tool=="mark" || tool=="cure")
                {
                    for(int i=drawOrder.Count-1;i>=0;i--) { int xx=drawOrder[i]%s.width,yy=drawOrder[i]/s.width; var unit=s.actors.Find(a=>a.x==xx && a.y==yy); if(unit==null) continue; var pt=Pos(xx,yy); if(new Rect(pt.x-27*zoom,pt.y-50*zoom,54*zoom,54*zoom).Contains(evt.mousePosition)) { x=xx; y=yy; break; } }
                }
                bool paint=tool=="tile" || tool=="erase";
                var cell=s.tiles.Find(t=>t.x==x && t.y==y);
                if(cell!=null && paint && evt.type==EventType.MouseDrag && lastPaintX>=0) {
                    var stroke=GridStroke.Cells(lastPaintX,lastPaintY,x,y);
                    for(int i=1;i<stroke.Count;i++) { int xx=stroke[i].x,yy=stroke[i].y; if(s.tiles.Exists(t=>t.x==xx && t.y==yy)) Click(Session.DungeonState,xx,yy,Session.DungeonState.actors.Find(a=>a.x==xx && a.y==yy)); }
                } else if(cell!=null) Click(s,x,y,s.actors.Find(a=>a.x==x && a.y==y));
                lastPaintX=x; lastPaintY=y; evt.Use();
            }
            if(evt.type==EventType.MouseUp && evt.button==0) lastPaintX=lastPaintY=-1;
            if(animationTime>0 && cameraTurn==0) {
                GUI.BeginGroup(new Rect(0,0,mapRight,560));
                float progress=1-animationTime/.5f; DungeonEffects.Draw(animationEffect,Pos(animFromX,animFromY),Pos(animToX,animToY),progress);
                foreach(var damage in s.damageEvents) { var point=Pos(damage.x,damage.y); var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.RoundToInt(20*zoom),fontStyle=FontStyle.Bold,normal={textColor=new Color(1,.3f,.12f)}}; GUI.Label(new Rect(point.x-16*zoom,point.y-(55+progress*30)*zoom,100*zoom,30*zoom),"−"+damage.amount,style); }
                GUI.EndGroup();
            }
            if(!editing) {
                if(GUI.Button(new Rect(20,565,85,28),"↶ Q")) TurnCamera(-1,mapRight*.5f,300);
                if(GUI.Button(new Rect(110,565,85,28),"E ↷")) TurnCamera(1,mapRight*.5f,300);
                GUI.Label(new Rect(205,565,500,28),"Girar câmera · Espaço: seguir personagem");
            }
            if(s.phase!="preparação") { DrawActiveUI(s); if(previousTool!=tool) preview.Cancel(); GUI.skin=previousSkin; GUI.matrix=previous; return; }
            DrawEditor(s,overMap && inGrid?"Casa "+(hoverX+1)+", "+(hoverY+1):"");
            if(previousTool!=tool) { preview.Cancel(); areaDragging=false; }
            GUI.skin=previousSkin; GUI.matrix=previous;
        }
        static readonly string[] RaceTitles={"Humano","Anão","Elfo"};
        static readonly string[] ClassTitles={"Guerreiro","Mago","Arqueiro"};
        static readonly string[] RaceStories={
            "Nas estradas entre pequenos reinos, humanos aprenderam a negociar, viajar e recomeçar.",
            "Sob antigas montanhas, anões guardam os caminhos abertos por gerações de artesãos.",
            "Elfos crescem entre ruínas e florestas, atentos às mudanças que passam despercebidas."
        };
        static readonly string[] RaceTraits={
            "Em jogo: visão de 5 casas, com iluminação presumida.",
            "Em jogo: +5 PV e visão de 24 casas.",
            "Em jogo: visão de 12 casas."
        };
        static readonly string[] ClassStories={
            "Da guarda de uma vila às ruínas, jurou manter os companheiros de pé.",
            "Carrega as anotações de seu primeiro mestre, ainda cheias de marcas de fumaça.",
            "Aprendeu a seguir rastros e a trazer de volta quem se perde nas trilhas."
        };
        static readonly string[] ClassRoles={
            "Linha de frente. Dois ataques de espada por ação, Segundo Fôlego e Surto de Ação.",
            "Dano à distância. Mísseis Mágicos e Bola de Fogo, que também atinge aliados. Escudo como reação.",
            "Ataca duas vezes com arco por ação. Marca do Caçador reforça o dano. Curar Ferimentos alcança aliados próximos."
        };

        // Valores iguais aos de DungeonGame.cs (PV, CA e bônus de +5 PV do anão). Se a regra mudar lá, atualize aqui.
        static readonly string[][] ClassDetails={
            new[]{"PV: 44","CA: 19","Habilidades: Ataque Extra, Segundo Fôlego e Surto de Ação"},
            new[]{"PV: 32","CA: 12","Habilidades: Mísseis Mágicos, Bola de Fogo e Escudo"},
            new[]{"PV: 44","CA: 15","Habilidades: Ataque Extra, Marca do Caçador e Curar Ferimentos"}
        };
        // Coluna da raça no atlas de retratos: humano, elfo, anão (diferente da ordem de Species).
        static int PortraitRaceIndex(string race) { switch(race) { case "humano": return 0; case "elfo": return 1; case "anão": return 2; default: return 0; } }
        static string[] ClassDetailsFor(int classIndex,string race)
        {
            classIndex=Mathf.Clamp(classIndex,0,2);
            var details=(string[])ClassDetails[classIndex].Clone();
            int hp=classIndex==1?32:44;
            if(race=="anão") hp+=5;
            details[0]="PV: "+hp;
            return details;
        }

        void DrawLobby(DungeonState s)
        {
            // O lobby tem referência própria de 1648x927, com escala uniforme (sem distorcer) e centralizada
            // na área abaixo da barra superior da sessão.
            const float designWidth=1648f, designHeight=927f;
            var previousMatrix=GUI.matrix;
            GUI.matrix=Matrix4x4.identity;
            theme.Backdrop(new Rect(0,0,Screen.width,Screen.height));
            float topBar=70f*ScreenLayout.Scale;
            float availableHeight=Mathf.Max(1f,Screen.height-topBar);
            float scale=Mathf.Min(Screen.width/designWidth,availableHeight/designHeight);
            float offsetX=(Screen.width-designWidth*scale)/2f;
            float offsetY=topBar+(availableHeight-designHeight*scale)/2f;
            GUI.matrix=Matrix4x4.TRS(new Vector3(offsetX,offsetY,0),Quaternion.identity,new Vector3(scale,scale,1));
            GUI.Box(new Rect(100,56,1448,815),GUIContent.none);
            var own=s.actors.Find(a=>!a.monster && a.owner==Session.LocalId);
            if(own!=null) {
                theme.LobbyTitle(new Rect(400,45,848,60),"Personagem pronto");
                var art=Art(own.kind,own.species);
                if(art!=null) {
                    // Sprite 32x32 ampliado 7x (inteiro) para manter o pixel art nítido.
                    float spriteWidth=art.width*7, spriteHeight=art.height*7;
                    GUI.DrawTexture(new Rect((designWidth-spriteWidth)/2f,180,spriteWidth,spriteHeight),art,ScaleMode.StretchToFill,true);
                }
                string name=ClassTitles[Array.IndexOf(HeroNames,own.kind)]+" · "+RaceTitles[Array.IndexOf(Species,own.species)];
                theme.LobbyTitle(new Rect(400,445,848,55),name);
                theme.LobbySubtitle(new Rect(400,515,848,45),"Aguardando o Mestre iniciar a aventura…");
            } else {
                theme.LobbyTitle(new Rect(500,24,648,68),choosingClass?"Selecione a classe":"Selecione a raça");
                int race=Array.IndexOf(Species,species); if(race<0) race=0;
                theme.LobbySubtitle(new Rect(500,108,648,48),choosingClass?"Raça escolhida: "+RaceTitles[race]:"Escolha a origem do seu personagem.");
                const float cardWidth=230f, cardHeight=315f, cardGap=78f;
                float startX=(designWidth-(cardWidth*3+cardGap*2))/2f;
                int currentClass=Array.IndexOf(HeroNames,hero); if(currentClass<0) currentClass=0;
                for(int i=0;i<3;i++) {
                    var rect=new Rect(startX+i*(cardWidth+cardGap),178,cardWidth,cardHeight);
                    // Seleção de classe: cada cartão é uma classe, com a raça já escolhida.
                    // Seleção de raça: cada cartão é uma raça, com a classe atual.
                    string kind=choosingClass?HeroNames[i]:hero;
                    string shownRace=choosingClass?species:Species[i];
                    string title=choosingClass?ClassTitles[i]:RaceTitles[i];
                    bool selectedCard=choosingClass?hero==kind:species==shownRace;
                    int portraitClass=choosingClass?i:currentClass;
                    if(theme.LobbyCard(rect,title,portraitClass,PortraitRaceIndex(shownRace),selectedCard,Art(kind,shownRace))) {
                        if(choosingClass) hero=kind;
                        else species=shownRace;
                    }
                }
                if(choosingClass) theme.LobbyDescription(new Rect(400,520,848,180),ClassTitles[currentClass],ClassStories[currentClass],ClassDetailsFor(currentClass,species));
                else theme.LobbyDescription(new Rect(400,520,848,180),RaceTitles[race],RaceStories[race],new[]{RaceTraits[race]});
                if(choosingClass && theme.LobbyButton(new Rect(402,765,200,58),"Voltar")) choosingClass=false;
                if(theme.LobbyButton(new Rect(980,765,265,58),choosingClass?"Confirmar ficha":"Continuar")) {
                    if(choosingClass) Session.SendDungeon("hero",choice:hero,species:species);
                    else choosingClass=true;
                }
            }
            if(Session.Local) theme.LobbyHint(new Rect(400,834,848,28),"Use “Ver como Mestre” para preparar o mapa e iniciar.");
            GUI.matrix=previousMatrix;
        }

        void Brush(string name,string nextTool,string nextTerrain=null)
        {
            bool active=tool==nextTool && (nextTerrain==null || terrain==nextTerrain);
            if(GUILayout.Button((active?"▶ ":"")+name,GUILayout.Height(32))) { tool=nextTool; if(nextTerrain!=null) terrain=nextTerrain; }
        }
        void DrawEditor(DungeonState s,string hover)
        {
            GUILayout.BeginArea(new Rect(790,48,310,670),GUI.skin.box); scroll=GUILayout.BeginScrollView(scroll);
            GUILayout.Label("EDITOR DO MESTRE",new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold});
            GUILayout.Label(s.width+" × "+s.height+" casas · "+hover);
            GUILayout.Label("Roda: zoom · Shift + arrastar: câmera");
            editorTab=GUILayout.Toolbar(editorTab,new[]{"Estruturas","Entidades","Sessão"});
            GUILayout.Space(10);
            if(editorTab==0) {
                Brush("Piso por área · clique e arraste","area");
                Brush("Piso · pincel","tile","Floor"); Brush("Parede · pincel","tile","Wall");
                GUILayout.Label("Portas: clique numa parede existente");
                Brush("Porta fechada","tile","ClosedDoor"); Brush("Porta trancada","tile","LockedDoor"); Brush("Porta aberta","tile","OpenDoor");
                GUILayout.Label("Área adiciona piso no vazio sem destruir paredes ou peças.");
            } else if(editorTab==1) {
                monster=GUILayout.Toolbar(monster=="goblin"?0:1,new[]{"Goblin","Lobo"})==0?"goblin":"lobo";
                var art=Art(monster,""); if(art!=null) GUI.DrawTexture(GUILayoutUtility.GetRect(80,80),art,ScaleMode.ScaleToFit);
                GUILayout.Label("Grupo de encontro"); encounter=GUILayout.Toolbar(encounter-1,new[]{"1","2","3"})+1;
                Brush("Colocar "+monster,"monster"); Brush("Selecionar entidade","select");
                var actor=s.actors.Find(a=>a.id==selected && a.monster);
                if(actor!=null) {
                    GUILayout.Label(actor.name+" · "+(actor.automatic?"automático":"manual"));
                    if(GUILayout.Button("Alternar controle")) Session.SendDungeon("auto",actor:actor.id);
                    if(GUILayout.Button("Surpresa: "+(actor.surprised?"sim":"não"))) Session.SendDungeon("surprise",actor:actor.id);
                }
                GUILayout.Label("A prévia encaixa a base da peça na casa com maior sobreposição. Clique apenas em piso livre.");
            } else {
                GUILayout.Label("Entradas dos jogadores"); spawnSlot=GUILayout.Toolbar(spawnSlot,new[]{"Entrada 1","Entrada 2"});
                Brush("Definir entrada no piso","spawn");
                GUILayout.Label("Entradas definidas: "+s.spawns.Count+" / 2");
                var players=s.actors.FindAll(a=>!a.monster); GUILayout.Label("Jogadores prontos: "+players.Count+" / 2");
                foreach(var a in players) GUILayout.Label("✓ "+a.name);
                GUILayout.Label("Cada jogador aguarda no lobby. Defina entradas distintas e livres antes de iniciar.");
                GUI.enabled=players.Count>0 && s.spawns.Count>=players.Count;
                if(GUILayout.Button("Masmorra pronta · iniciar aventura",GUILayout.Height(45))) { Session.SendDungeon("begin"); tool="select"; }
                GUI.enabled=true;
            }
            GUILayout.Space(14); Brush("Borracha · E / Delete","erase");
            GUILayout.Label("Apaga a peça ou entrada primeiro; porta volta a parede, parede volta a piso e piso vira vazio. Continua ativa até trocar de pincel.");
            if(GUILayout.Button("Desfazer última edição",GUILayout.Height(32))) Session.SendDungeon("undo");
            GUILayout.Label("Pincel: "+ToolName(tool));
            GUILayout.EndScrollView(); GUILayout.EndArea();
            GUI.Label(new Rect(20,585,740,60),"PREPARAÇÃO · "+(tool=="area"?"Arraste um retângulo; solte para criar piso. Esc cancela.":tool=="erase"?"Borracha ativa. Clique ou arraste; troque de pincel para terminar.":"Clique na casa destacada. Portas precisam de parede; entidades precisam de piso livre."));
            GUI.Label(new Rect(20,650,740,40),"O histórico de aventura começa somente ao iniciar a sessão.");
        }
        void ActionIcon(Rect buttonRect,string effect)
        {
            var old=GUI.matrix; GUI.matrix=old*Matrix4x4.TRS(new Vector3(buttonRect.x+17,buttonRect.y+buttonRect.height/2,0),Quaternion.identity,Vector3.one*.42f);
            if(effect=="porta") { var c=GUI.color; GUI.color=new Color(.65f,.35f,.12f); GUI.DrawTexture(new Rect(-13,-21,27,42),Texture2D.whiteTexture); GUI.color=new Color(1,.8f,.3f); GUI.DrawTexture(new Rect(3,-2,5,5),Texture2D.whiteTexture); GUI.color=c; }
            else DungeonEffects.Draw(effect,new Vector2(-9,0),new Vector2(12,0),.65f);
            GUI.matrix=old;
        }
        void DrawActiveUI(DungeonState s)
        {
            var current=s.actors.Find(a=>a.id==s.turnId); var actor=s.actors.Find(a=>a.id==selected);
            bool mine=actor!=null && (Session.Master || (!actor.monster && actor.owner==Session.LocalId)); bool canAct=mine && actor.hp>0 && (s.phase!="combate" || s.turnId==actor.id);
            GUI.Box(new Rect(10,5,1100,38),GUIContent.none); GUI.Box(new Rect(10,598,1100,132),GUIContent.none);
            GUI.Label(new Rect(20,10,90,28),"INICIATIVA"); float ix=110;
            if(s.phase=="combate") foreach(var a in s.actors) { if(ix>800) break; bool active=a.id==s.turnId; var tint=GUI.backgroundColor; if(active) GUI.backgroundColor=new Color(1f,.82f,.48f); GUI.Box(new Rect(ix,7,120,30),(active?"▶  ":"")+a.name); GUI.backgroundColor=tint; ix+=124; }
            if(s.eligible.Count>0 && (Session.Master || s.actors.Exists(a=>!a.monster && s.eligible.Contains(a.id))))
                DrawInitiativeChoice(s);
            else
            {
                initiativeScroll=Vector2.zero;
                DrawTurnActions(s,current,actor,canAct);
            }
            if(!Session.Master && GUI.Button(new Rect(960,6,135,34),following?"Seguindo":"Seguir")) following=true;
            if(GUI.Button(new Rect(960,55,135,40),"Ficha / ações")) showSheet=!showSheet;
            if(GUI.Button(new Rect(960,100,135,40),"Histórico")) showHistory=!showHistory;
            if(showSheet || showHistory) {
                GUILayout.BeginArea(new Rect(815,150,280,430),GUI.skin.box); sideScroll=GUILayout.BeginScrollView(sideScroll);
                if(showSheet) {
                    GUILayout.Label("FICHA / AÇÕES",new GUIStyle(GUI.skin.label){fontSize=17,fontStyle=FontStyle.Bold});
                    if(actor!=null) {
                        GUILayout.Label(actor.name+" · "+(actor.maxHp>0?$"PV {actor.hp}/{actor.maxHp} · CA {actor.armor}":actor.health??"visível"));
                        if(actor.kind=="mago") { GUILayout.Label($"Bolas de Fogo {actor.fireballs} · espaços {actor.shieldSlots}"); GUI.enabled=mine && actor.hp>0; if(GUILayout.Button("Alternar Escudo (confirme)")) Immediate("shield"); GUI.enabled=true; }
                        if(actor.kind=="guerreiro") { GUI.enabled=canAct && s.phase=="combate" && !actor.action && actor.surge>0; if(GUILayout.Button("Surto (confirme)")) Immediate("surge"); GUI.enabled=canAct && s.phase=="combate" && actor.bonus && actor.healing>0 && actor.hp<actor.maxHp; if(GUILayout.Button("Segundo Fôlego (confirme)")) Immediate("heal"); GUI.enabled=true; }
                        GUI.enabled=canAct && (s.phase!="combate" || actor.movement>=3); if(actor.prone && GUILayout.Button("Levantar (confirme)")) Immediate("stand"); GUI.enabled=true;
                        GUI.enabled=canAct && actor.action && !actor.attackCommitted; if(s.phase=="combate" && GUILayout.Button("Desengajar (confirme)")) Immediate("disengage"); GUI.enabled=true;
                        if(Session.Master && actor.monster && GUILayout.Button("Alternar controle automático")) Session.SendDungeon("auto",actor:selected);
                        if(Session.Master) { GUILayout.BeginHorizontal(); if(GUILayout.Button("−1 PV")) Session.SendDungeon("hp",actor:selected,value:-1); if(GUILayout.Button("+1 PV")) Session.SendDungeon("hp",actor:selected,value:1); GUILayout.EndHorizontal(); }
                    }
                    if(tool=="door") { GUILayout.Label("Destrancar usando:"); string oldDoor=door; door=GUILayout.Toolbar(door=="destreza"?0:1,new[]{"Destreza","Força"})==0?"destreza":"força"; if(oldDoor!=door) preview.Cancel(); }
                    if(Session.Master && s.phase=="exploração" && GUILayout.Button("Rolar iniciativa")) Session.SendDungeon("combat");
                    if(Session.Master && s.phase=="combate" && GUILayout.Button("Encerrar combate")) Session.SendDungeon("endcombat");
                }
                if(showHistory) { GUILayout.Label("HISTÓRICO"); foreach(var line in s.history) GUILayout.Label(line); }
                GUILayout.EndScrollView(); GUILayout.EndArea();
            }
            if(!string.IsNullOrEmpty(GUI.tooltip)) GUI.Label(new Rect(305,704,600,22),GUI.tooltip);
        }
        void DrawInitiativeChoice(DungeonState s)
        {
            ulong localId=Session.LocalId;
            bool canNominate=s.actors.Exists(a=>!a.monster && a.hp>0 && a.owner==localId);
            GUI.Label(new Rect(20,610,275,25),"Próximo turno do bloco");
            if(canNominate && s.actors.Exists(a=>!a.monster && s.eligible.Contains(a.id)))
                GUI.Label(new Rect(20,638,275,60),"Indique um aliado. O dono aceita a indicação.");

            GUILayout.BeginArea(new Rect(300,605,795,118));
            initiativeScroll=GUILayout.BeginScrollView(initiativeScroll);
            foreach(int id in s.eligible)
            {
                var candidate=s.actors.Find(a=>a.id==id);
                if(candidate==null || (candidate.monster && !Session.Master)) continue;

                bool own=!candidate.monster && candidate.owner==localId;
                bool indicated=s.nominated==id;
                GUILayout.BeginHorizontal();
                GUILayout.Label(candidate.name+(own?" (você)":"")+(indicated?" · indicado":""));
                if(candidate.monster)
                {
                    if(GUILayout.Button("Escolher",GUILayout.Width(125)))
                        Session.SendDungeon("choose",actor:id);
                }
                else if(canNominate)
                {
                    GUI.enabled=!indicated;
                    if(GUILayout.Button("Indicar",GUILayout.Width(125)))
                        Session.SendDungeon("nominate",actor:id);
                    GUI.enabled=own && indicated;
                    if(own && GUILayout.Button("Aceitar",GUILayout.Width(125)))
                        Session.SendDungeon("accept",actor:id);
                    GUI.enabled=true;
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void DrawTurnActions(DungeonState s,DungeonActor current,DungeonActor actor,bool canAct)
        {
            bool myTurn=current!=null && ((!current.monster && current.owner==Session.LocalId) || (Session.Master && current.monster && current.id==selected));
            GUI.Label(new Rect(20,610,230,25),s.phase=="combate" && myTurn?"✦ SUA VEZ":s.phase=="combate"?"Turno: "+(current?.name??"—"):"EXPLORAÇÃO");
            GUI.Label(new Rect(20,638,275,60),preview.Pending?("Prévia de "+ToolName(preview.Action)+" · "+(preview.Action=="move" && actor!=null && previewPath!=null?(previewPath.Count*(actor.prone?2:1))+" de movimento":PreviewCost(preview.Action))+". Clique novamente para confirmar; Esc cancela."):"Selecione uma peça, depois escolha uma ação. Roda: zoom · Shift + arrastar: câmera.");
            GUI.Label(new Rect(300,675,790,45),"+ Verde: movimento  ·  · Azul: alcance  ·  × Vermelho: impacto (atinge aliados)  ·  Clique duas vezes para confirmar");
            GUI.enabled=true;
            if(GUI.Button(new Rect(300,615,100,42),new GUIContent("Selecionar","Escolher peça"))) { tool="select"; preview.Cancel(); }
            GUI.enabled=canAct && (s.phase!="combate" || actor.movement>0);
            if(GUI.Button(new Rect(405,615,100,42),new GUIContent("    Mover","Custo: um passo por casa"))) { tool="move"; preview.Cancel(); }
            GUI.enabled=canAct && s.phase=="combate" && actor.action && actor.attacks>0;
            if(GUI.Button(new Rect(510,615,100,42),new GUIContent("    Atacar","Custo: ataque da ação"))) { tool="attack"; preview.Cancel(); }
            GUI.enabled=canAct;
            if(GUI.Button(new Rect(615,615,100,42),new GUIContent("    Porta","Abrir ou destrancar"))) { tool="door"; preview.Cancel(); }
            if(actor!=null && actor.kind=="mago") {
                GUI.enabled=canAct && s.phase=="combate" && actor.action && actor.shieldSlots>0; if(GUI.Button(new Rect(720,615,115,42),new GUIContent("    Mísseis","Ação e um espaço de magia · alcance 12 casas"))) {tool="missiles"; preview.Cancel();}
                GUI.enabled=canAct && s.phase=="combate" && actor.action && actor.fireballs>0; int buttonFont=GUI.skin.button.fontSize; GUI.skin.button.fontSize=12; if(GUI.Button(new Rect(840,615,120,42),new GUIContent("   Bola de Fogo","Ação e uma Bola de Fogo · área de raio 4 casas"))) {tool="fireball"; preview.Cancel();} GUI.skin.button.fontSize=buttonFont;
            }
            if(actor!=null && actor.kind=="ranger") {
                GUI.enabled=canAct && s.phase=="combate" && actor.bonus && actor.marks>0; if(GUI.Button(new Rect(720,615,115,42),new GUIContent("Marca","Ação bônus e uma marca"))) {tool="mark";preview.Cancel();}
                GUI.enabled=canAct && s.phase=="combate" && actor.action && actor.cureSlots>0; if(GUI.Button(new Rect(840,615,120,42),new GUIContent("    Curar","Ação e um espaço de cura"))) {tool="cure";preview.Cancel();}
            }
            GUI.enabled=canAct && s.phase=="combate";
            if(GUI.Button(new Rect(965,615,130,42),"Encerrar turno")) { preview.Cancel(); Session.SendDungeon("turn",actor:selected); }
            GUI.enabled=true;
            int selectedX=tool=="select"?300:tool=="move"?405:tool=="attack"?510:tool=="door"?615:(tool=="missiles" || tool=="mark")?720:(tool=="fireball" || tool=="cure")?840:0;
            if(selectedX>0) { var tint=GUI.color; GUI.color=new Color(1f,.79f,.35f); GUI.DrawTexture(new Rect(selectedX+6,619,88,3),Texture2D.whiteTexture); GUI.color=tint; }
            ActionIcon(new Rect(405,615,100,42),"flecha"); ActionIcon(new Rect(510,615,100,42),"espada"); ActionIcon(new Rect(615,615,100,42),"porta");
            if(actor!=null && actor.kind=="mago") { ActionIcon(new Rect(720,615,115,42),"misseis"); ActionIcon(new Rect(840,615,120,42),"fogo"); }
            if(actor!=null && actor.kind=="ranger") { ActionIcon(new Rect(720,615,115,42),"flecha"); ActionIcon(new Rect(840,615,120,42),"cura"); }
        }

        static string ToolName(string value)
        {
            switch(value)
            {
                case "area": return "piso por área"; case "erase": return "borracha"; case "spawn": return "entrada de jogador"; case "select": return "selecionar"; case "hero": return "colocar ficha"; case "tile": return "pintar mapa";
                case "monster": return "colocar monstro"; case "move": return "mover"; case "attack": return "atacar";
                case "door": return "porta"; case "fireball": return "Bola de Fogo"; case "missiles": return "Mísseis Mágicos";
                case "mark": return "Marca do Caçador"; case "cure": return "Curar Ferimentos"; case "shield": return "Escudo"; case "surge": return "Surto de Ação"; case "heal": return "Segundo Fôlego"; case "stand": return "levantar"; case "disengage": return "desengajar"; default: return value;
            }
        }
        void Click(DungeonState s,int x,int y,DungeonActor target)
        {
            if(tool=="select") { preview.Cancel(); if(target!=null) selected=target.id; return; }
            if(tool=="move") {
                var mover=s.actors.Find(a=>a.id==selected); if(!CanPreviewMove(s,mover)) { preview.Cancel(); previewPath=null; return; }
                var route=PathPreview.Path(s,mover,PreviewSteps(s,mover),x,y); if(route==null) { preview.Cancel(); previewPath=null; return; }
                if(!Confirm("move",x,y)) { previewPath=route; return; }
                Session.SendDungeon("path",actor:selected,x:x,y:y,choice:PathPreview.Encode(route,s.width)); previewPath=null; return;
            }
            if(tool=="door" || tool=="fireball" || tool=="attack" || tool=="missiles" || tool=="mark" || tool=="cure")
            {
                if(tool!="door") { var source=s.actors.Find(a=>a.id==selected); if(source==null || !PreviewSight(KnownMap(s),source,x,y)) { preview.Cancel(); return; } }
                if((tool=="attack" || tool=="missiles" || tool=="mark" || tool=="cure") && target==null) { preview.Cancel(); return; }
                if(!Confirm(tool,x,y,target?.id??0)) return;
            }
            switch(tool)
            {
                case "select": break;
                case "hero": Session.SendDungeon("hero",x:x,y:y,choice:hero,species:species); tool="select"; break;
                case "tile": Session.SendDungeon("tile",x:x,y:y,choice:terrain,stroke:strokeId); break;
                case "erase": Session.SendDungeon("erase",x:x,y:y,stroke:strokeId); break;
                case "spawn": Session.SendDungeon("spawn",x:x,y:y,value:spawnSlot); break;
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