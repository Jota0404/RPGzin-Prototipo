using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    [Serializable] public sealed class DungeonActor
    {
        public int id, x, y, hp, maxHp, armor, dex, strength, initiative, movement, attacks, fireballs=2, healing=3, surge=1, marks=2, markTarget, shieldSlots=4, cureSlots=4, encounter=1;
        public int movementStepCost = 1;
        public bool rooted;
        public ulong owner;
        public string name, kind, species, health;
        public bool monster, automatic, surprised, reaction=true, action, bonus, shieldReady, shieldActive, disengaged, prone, attackCommitted;
    }
    [Serializable] public sealed class DungeonTile { public int x,y; public string kind; }
    [Serializable] public sealed class DungeonDamage { public int x,y,amount; }
    [Serializable] public sealed class DungeonCastNotice
    {
        public int actor, readyRound;
        public string ability;
    }
    [Serializable] public sealed class DungeonTotemNotice
    {
        public int id, owner, x, y, hp, pulses;
        public TotemElement element;
    }
    [Serializable] public sealed class DungeonState
    {
        public int revision, round, turnId, animation, fromX, fromY, toX, toY, encounters;
        public int width=12, height=10; public bool editorSession;
        public List<DungeonTile> spawns=new List<DungeonTile>();
        public string phase="preparação", effect="";
        public List<int> eligible = new List<int>();
        public int nominated;
        public List<DungeonTile> tiles=new List<DungeonTile>();
        public List<DungeonActor> actors=new List<DungeonActor>();
        public List<string> history=new List<string>();
        public List<DungeonDamage> damageEvents=new List<DungeonDamage>();
        public List<DungeonCastNotice> casting = new List<DungeonCastNotice>();
        public List<DungeonTotemNotice> totems = new List<DungeonTotemNotice>();
    }
    [Serializable] public sealed class DungeonCommand
    {
        public int sequence, revision, actor, x, y, target, value, endX, endY, stroke;
        public string action, choice, species, commandId;
        internal DungeonCommand Snapshot() => (DungeonCommand)MemberwiseClone();
    }
    public sealed partial class DungeonGame
    {
        public const int Width=12, Height=10;
        readonly DungeonMap map;
        readonly bool editorSession;
        readonly List<DungeonTile> spawns=new List<DungeonTile>();
        readonly List<DungeonActor> actors=new List<DungeonActor>();
        readonly List<string> history=new List<string>();
        readonly Dictionary<ulong,List<string>> playerHistory=new Dictionary<ulong,List<string>>();
        readonly HashSet<ulong> animationViewers=new HashSet<ulong>();
        readonly List<(DungeonDamage damage,HashSet<ulong> viewers)> damageEvents=new List<(DungeonDamage,HashSet<ulong>)>();
        readonly Dictionary<ulong,int> sequences=new Dictionary<ulong,int>();
        readonly IDice dice;
        sealed class EditSnapshot { public Terrain[,] tiles; public List<DungeonActor> monsters; public List<DungeonTile> spawns; }
        readonly List<EditSnapshot> edits=new List<EditSnapshot>();
        int lastStroke;
        void SaveEdit(int stroke=0)
        {
            if(stroke>0 && stroke==lastStroke) return;
            lastStroke=stroke;
            var snapshot=new EditSnapshot {tiles=new Terrain[map.Width,map.Height], monsters=new List<DungeonActor>(), spawns=new List<DungeonTile>()};
            for(int y=0;y<map.Height;y++) for(int x=0;x<map.Width;x++) snapshot.tiles[x,y]=map.Get(x,y);
            foreach(var a in actors) if(a.monster) snapshot.monsters.Add(Copy(a));
            foreach(var p in spawns) snapshot.spawns.Add(new DungeonTile{x=p.x,y=p.y});
            edits.Add(snapshot); if(edits.Count>50) edits.RemoveAt(0);
        }
        static bool IsDoor(Terrain t) => t==Terrain.ClosedDoor || t==Terrain.LockedDoor || t==Terrain.OpenDoor;
        bool IsSpawn(int x,int y) => spawns.Exists(p=>p.x==x && p.y==y);
        int revision, nextId=1, round, turnId, animation, fromX, fromY, toX, toY, encounters;
        string phase="preparação", effect="";
        readonly int heroLimit;
        public int Revision => revision;
        public DungeonGame(IDice dice=null,bool editorSession=false, SchedulerTiming timing=null, E1NumericProfile numericProfile=null)
            : this(dice, editorSession, timing, numericProfile, 2) { }

        internal DungeonGame(IDice dice, bool editorSession, SchedulerTiming timing, E1NumericProfile numericProfile, int heroLimit)
        {
            this.heroLimit = heroLimit;
            this.timing = timing ?? new SchedulerTiming();
            this.numericProfile = numericProfile ?? E1NumericProfile.Experimental;
            IDice source = dice ?? new SecureDice();
            if (this.timing.RecordReplay) source = new JournalDice(source, rolls);
            this.dice = new AuthorityDice(this, source);
            this.editorSession = editorSession;
            map=new DungeonMap(editorSession?32:Width,editorSession?24:Height);
            for(int y=0;y<map.Height;y++) for(int x=0;x<map.Width;x++)
                if(editorSession) map.Set(x,y,Terrain.Empty);
                else if(x==0 || y==0 || x==map.Width-1 || y==map.Height-1) map.Set(x,y,Terrain.Wall);
        }
        DungeonActor Find(int id) => actors.Find(a=>a.id==id);
        bool Open(int x,int y) => map.Inside(x,y) && (map.Get(x,y)==Terrain.Floor || map.Get(x,y)==Terrain.OpenDoor);
        bool Occupied(int x,int y) => actors.Exists(a=>a.hp>0 && a.x==x && a.y==y);
        static int Distance(int x,int y,int xx,int yy) => Math.Max(Math.Abs(x-xx),Math.Abs(y-yy));
        void Log(string s) { if(phase=="preparação") return; history.Add(s); if(history.Count>60) history.RemoveAt(0); }
        void LogVisible(string text,params DungeonActor[] involved)
        {
            Log(text); UpdateVision();
            foreach(var viewer in actors)
            {
                if(viewer.monster) continue;
                var view=map.ViewFor(viewer.owner,false); bool visible=true;
                foreach(var unit in involved) if(unit!=null && unit.id!=viewer.id && !view.cells.Exists(c=>c.x==unit.x && c.y==unit.y)) { visible=false; break; }
                if(!visible) continue;
                if(!playerHistory.TryGetValue(viewer.owner,out var log)) { log=new List<string>(); playerHistory[viewer.owner]=log; }
                log.Add(text); if(log.Count>60) log.RemoveAt(0);
            }
        }
        static string TerrainLabel(Terrain value)
        {
            switch(value) { case Terrain.Floor:return "piso"; case Terrain.Wall:return "parede"; case Terrain.ClosedDoor:return "porta fechada"; case Terrain.LockedDoor:return "porta trancada"; case Terrain.OpenDoor:return "porta aberta"; default:return "casa"; }
        }
        bool Reject(out string error,string message="Ação indisponível.") { error=message; return false; }
        void Animate(string kind,int x,int y,int xx,int yy)
        {
            effect=kind; fromX=x; fromY=y; toX=xx; toY=yy; animation++; animationViewers.Clear(); damageEvents.Clear(); UpdateVision();
            foreach(var viewer in actors)
            {
                if(viewer.monster || viewer.hp<=0) continue;
                var visible=map.ViewFor(viewer.owner,false);
                if(visible.cells.Exists(c=>c.x==x && c.y==y) && visible.cells.Exists(c=>c.x==xx && c.y==yy)) animationViewers.Add(viewer.owner);
            }
        }
        void UpdateVision()
        {
            map.Creatures.Clear();
            foreach(var a in actors) map.Creatures.Add(new DungeonCreature{id=a.id,x=a.x,y=a.y,owner=a.owner,name=a.name,species=a.species,player=!a.monster,alive=a.hp>0});
        }
        public DungeonState View(ulong viewer,bool master)
        {
            lock (commandLock) return SnapshotFor(viewer, master);
        }

        DungeonState SnapshotFor(ulong viewer, bool master)
        {
            UpdateVision(); var visibility=map.ViewFor(viewer,master);
            var state=new DungeonState{revision=revision,phase=phase,round=round,turnId=turnId,encounters=encounters,width=map.Width,height=map.Height,editorSession=editorSession};
            if(master) foreach(var p in spawns) state.spawns.Add(new DungeonTile{x=p.x,y=p.y});
            if(editorSession && phase=="preparação" && !master) {
                foreach(var own in actors) if(!own.monster && own.owner==viewer) { var draft=Copy(own); draft.x=draft.y=-1; state.actors.Add(draft); }
                return state;
            }
            foreach(var c in visibility.cells) state.tiles.Add(new DungeonTile{x=c.x,y=c.y,kind=c.terrain});
            foreach(var a in actors)
            {
                if(!master && !(a.owner==viewer && !a.monster) && !visibility.cells.Exists(c=>c.x==a.x && c.y==a.y)) continue;
                // Enemy statistics and ownership remain on the host.
                bool own = !a.monster && a.owner == viewer;
                if ((master || own || a.monster) && loadouts.TryGetValue(a.id, out var loadout) && loadout.Pending != null)
                    state.casting.Add(new DungeonCastNotice { actor = a.id, ability = loadout.Pending.Ability.Id,
                        readyRound = round + (used.Contains(a.id) ? 1 : 0) });
                if(master || own)
                {
                    var visible = Copy(a);
                    visible.movementStepCost = MovementCost(a);
                    visible.rooted = Rooted(a.id);
                    state.actors.Add(visible);
                }
                else state.actors.Add(new DungeonActor{id=a.id,x=a.x,y=a.y,name=a.name,kind=a.kind,species=a.species,monster=a.monster,hp=a.hp>0?1:0,health=a.monster?HealthLabel(a):null});
            }
            foreach (var totem in fieldTotems.Values.OrderBy(t => t.Id))
            {
                if (!master && !visibility.cells.Exists(c => c.x == totem.X && c.y == totem.Y)) continue;
                bool inspect = master || Find(totem.Owner).owner == viewer;
                state.totems.Add(new DungeonTotemNotice { id = totem.Id, x = totem.X, y = totem.Y,
                    element = totem.Definition.Element, owner = inspect ? totem.Owner : 0,
                    hp = inspect ? totem.Health : -1, pulses = inspect ? totem.Remaining : -1 });
            }
            if(master) { foreach(var e in damageEvents) state.damageEvents.Add(e.damage); state.history.AddRange(history); state.animation=animation; state.effect=effect; state.fromX=fromX; state.fromY=fromY; state.toX=toX; state.toY=toY; }
            else
            {
                if(playerHistory.TryGetValue(viewer,out var log)) state.history.AddRange(log);
                if(animationViewers.Contains(viewer) && visibility.cells.Exists(c=>c.x==fromX && c.y==fromY) && visibility.cells.Exists(c=>c.x==toX && c.y==toY))
                { state.animation=animation; state.effect=effect; state.fromX=fromX; state.fromY=fromY; state.toX=toX; state.toY=toY; foreach(var e in damageEvents) if(e.viewers.Contains(viewer) && visibility.cells.Exists(c=>c.x==e.damage.x && c.y==e.damage.y)) state.damageEvents.Add(e.damage); }
                if(!state.actors.Exists(a=>a.id==turnId)) state.turnId=0;
            }
            if (phase == "combate" && turnId == 0)
            {
                foreach (var unit in Eligible())
                    if (state.actors.Exists(visible => visible.id == unit.id)) state.eligible.Add(unit.id);
                if (state.eligible.Contains(nominated)) state.nominated = nominated;
            }
            return state;
        }
        static string HealthLabel(DungeonActor a) => a.hp<=0?"caído":a.hp*3L<=a.maxHp?"muito ferido":a.hp*3L<=a.maxHp*2L?"ferido":"saudável";
        static DungeonActor Copy(DungeonActor a) => new DungeonActor{id=a.id,x=a.x,y=a.y,hp=a.hp,maxHp=a.maxHp,armor=a.armor,dex=a.dex,strength=a.strength,initiative=a.initiative,movement=a.movement,attacks=a.attacks,fireballs=a.fireballs,healing=a.healing,surge=a.surge,marks=a.marks,markTarget=a.markTarget,shieldSlots=a.shieldSlots,cureSlots=a.cureSlots,encounter=a.encounter,shieldReady=a.shieldReady,attackCommitted=a.attackCommitted,shieldActive=a.shieldActive,disengaged=a.disengaged,prone=a.prone,owner=a.owner,name=a.name,kind=a.kind,species=a.species,monster=a.monster,automatic=a.automatic,surprised=a.surprised,reaction=a.reaction,action=a.action,bonus=a.bonus};
        readonly HashSet<(ulong sender, string id)> acceptedIds = new HashSet<(ulong, string)>();
        readonly object commandLock = new object();
        public bool Apply(ulong sender,bool master,DungeonCommand c,out string error)
        {
            return Receive(new Input { Command = c?.Snapshot(), Sender = sender, Master = master }, out error);
        }
        bool ApplyCommand(ulong sender,bool master,DungeonCommand c,long receivedAt,out string error)
        {
            error="";
            if(c==null || c.sequence<=0) return Reject(out error);
            if(sequences.TryGetValue(sender,out int last) && c.sequence<=last) return Reject(out error,"Pedido repetido.");
            if (c.commandId != null && (c.commandId.Length > 128 || acceptedIds.Contains((sender, c.commandId))))
                return Reject(out error, "Identificador inválido ou repetido.");
            if(c.revision!=revision) return Reject(out error,"A mesa mudou; tente novamente.");
            var a=Find(c.actor);
            bool preparation=phase=="preparação", combat=phase=="combate";
            if(editorSession && preparation && !master && c.action!="hero") return Reject(out error,"Aguarde no lobby até o Mestre iniciar a aventura.");
            switch(c.action)
            {
                case "tile":
                    if(!master || !preparation || !map.Inside(c.x,c.y) || Occupied(c.x,c.y) || !Enum.TryParse(c.choice,out Terrain t) || !Enum.IsDefined(typeof(Terrain),t)) return Reject(out error);
                    if(IsSpawn(c.x,c.y) && t!=Terrain.Floor) return Reject(out error,"Mova ou apague a entrada antes de alterar o piso.");
                    if(editorSession && IsDoor(t) && map.Get(c.x,c.y)!=Terrain.Wall && !IsDoor(map.Get(c.x,c.y))) return Reject(out error,"Coloque a porta sobre uma parede existente.");
                    if(map.Get(c.x,c.y)==t) return Reject(out error,"Essa casa já tem esse terreno.");
                    SaveEdit(c.stroke); map.Set(c.x,c.y,t); break;
                case "floorarea":
                    if(!master || !preparation || !map.Inside(c.x,c.y) || !map.Inside(c.endX,c.endY)) return Reject(out error);
                    int left=Math.Min(c.x,c.endX), right=Math.Max(c.x,c.endX), top=Math.Min(c.y,c.endY), bottom=Math.Max(c.y,c.endY);
                    SaveEdit();
                    for(int yy=top;yy<=bottom;yy++) for(int xx=left;xx<=right;xx++)
                        if(map.Get(xx,yy)==Terrain.Empty) map.Set(xx,yy,Terrain.Floor);
                    break;
                case "erase":
                    if(!master || !preparation || !map.Inside(c.x,c.y)) return Reject(out error);
                    var erased=actors.Find(z=>z.x==c.x && z.y==c.y);
                    if(erased!=null && !erased.monster) return Reject(out error,"Não é possível apagar a ficha de um jogador.");
                    SaveEdit(c.stroke);
                    if(erased!=null) actors.Remove(erased);
                    else if(IsSpawn(c.x,c.y)) spawns.RemoveAll(p=>p.x==c.x && p.y==c.y);
                    else if(IsDoor(map.Get(c.x,c.y))) map.Set(c.x,c.y,Terrain.Wall);
                    else if(map.Get(c.x,c.y)==Terrain.Wall) map.Set(c.x,c.y,Terrain.Floor);
                    else map.Set(c.x,c.y,Terrain.Empty);
                    break;
                case "spawn":
                    if(!master || !preparation || c.value<0 || c.value>1 || !Open(c.x,c.y) || Occupied(c.x,c.y)) return Reject(out error,"Escolha um piso livre para a entrada.");
                    if(spawns.Exists(p=>p.x==c.x && p.y==c.y)) return Reject(out error,"As entradas devem ocupar casas diferentes.");
                    if(c.value>spawns.Count) return Reject(out error,"Defina a entrada 1 primeiro.");
                    SaveEdit(); var spawn=new DungeonTile{x=c.x,y=c.y};
                    if(c.value==spawns.Count) spawns.Add(spawn); else spawns[c.value]=spawn;
                    break;
                case "undo":
                    if(!master || !preparation || edits.Count==0) return Reject(out error,"Nada para desfazer.");
                    var edit=edits[edits.Count-1];
                    foreach(var player in actors) if(!player.monster && map.Inside(player.x,player.y) && (edit.tiles[player.x,player.y]!=Terrain.Floor || edit.monsters.Exists(m=>m.x==player.x && m.y==player.y))) return Reject(out error,"Essa alteração afetaria um jogador.");
                    edits.RemoveAt(edits.Count-1); lastStroke=0;
                    for(int yy=0;yy<map.Height;yy++) for(int xx=0;xx<map.Width;xx++) map.Set(xx,yy,edit.tiles[xx,yy]);
                    actors.RemoveAll(z=>z.monster); actors.AddRange(edit.monsters); spawns.Clear(); spawns.AddRange(edit.spawns); break;
                case "hero":
                    if(!preparation || (c.choice!="guerreiro" && c.choice!="mago" && c.choice!="ranger") || (c.species!="humano" && c.species!="elfo" && c.species!="anão") || actors.Exists(z=>!z.monster && z.owner==sender) || actors.FindAll(z=>!z.monster).Count>=heroLimit) return Reject(out error);
                    if(editorSession && master) return Reject(out error,"Crie a ficha na visão de jogador.");
                    int hx=c.x, hy=c.y;
                    if(editorSession) { hx=hy=-1; }
                    else if(!master)
                    {
                        hx=-1; hy=-1;
                        for(int yy=1;yy<=3 && hx<0;yy++) for(int xx=1;xx<=3;xx++) if(Open(xx,yy) && !Occupied(xx,yy)) { hx=xx; hy=yy; break; }
                    }
                    if(!editorSession && (!Open(hx,hy) || Occupied(hx,hy))) return Reject(out error,"Sem espaço de entrada livre; o Mestre deve liberar uma casa no canto superior esquerdo.");
                    a=new DungeonActor{id=nextId++,x=hx,y=hy,owner=sender,name=c.choice+" "+c.species,kind=c.choice,species=c.species,maxHp=c.choice=="mago"?32:44,armor=c.choice=="guerreiro"?19:c.choice=="mago"?12:15,dex=c.choice=="guerreiro"?1:c.choice=="mago"?2:3,strength=c.choice=="guerreiro"?3:c.choice=="ranger"?0:-1};
                    if(c.species=="anão") a.maxHp+=5; a.hp=a.maxHp; actors.Add(a); Log(a.name+" chegou."); break;
                case "monster":
                    if(!master || !preparation || (c.choice!="goblin" && c.choice!="lobo") || !Open(c.x,c.y) || Occupied(c.x,c.y) || IsSpawn(c.x,c.y)) return Reject(out error);
                    SaveEdit();
                    a=new DungeonActor{id=nextId++,x=c.x,y=c.y,name=c.choice+" "+nextId,kind=c.choice,monster=true,automatic=true,encounter=Math.Max(1,Math.Min(3,c.value)),maxHp=c.choice=="goblin"?18:20,armor=c.choice=="goblin"?13:12,dex=2,strength=1}; a.hp=a.maxHp; actors.Add(a); Log("Mestre preparou "+a.name+"."); break;
                case "remove": if(!master || !preparation || a==null) return Reject(out error); SaveEdit(); actors.Remove(a); Log("Mestre removeu "+a.name+"."); break;
                case "auto":
                    if (!master || a == null || !a.monster) return Reject(out error);
                    a.automatic = !a.automatic;
                    Log(a.name + (a.automatic ? " automático." : " manual."));
                    if (combat && a.id == turnId) ChangeDecisionController(a.automatic, receivedAt);
                    break;
                case "surprise": if(!master || !preparation || a==null) return Reject(out error); a.surprised=!a.surprised; Log("Mestre ajustou surpresa de "+a.name+"."); break;
                case "begin":
                    if(!master || !preparation || !actors.Exists(z=>!z.monster)) return Reject(out error,"Aguarde pelo menos um jogador escolher sua ficha no lobby.");
                    try { ValidateNumericEncounter(); }
                    catch (OverflowException) { return Reject(out error,"A configuração numérica excede os limites."); }
                    catch (ArgumentException ex) { return Reject(out error,ex.Message); }
                    if(editorSession) {
                        var heroes=actors.FindAll(z=>!z.monster);
                        if(spawns.Count<heroes.Count) return Reject(out error,"Defina uma entrada livre para cada jogador.");
                        for(int i=0;i<heroes.Count;i++) if(!Open(spawns[i].x,spawns[i].y) || Occupied(spawns[i].x,spawns[i].y)) return Reject(out error,"A entrada precisa estar livre.");
                        for(int i=0;i<heroes.Count;i++) { heroes[i].x=spawns[i].x; heroes[i].y=spawns[i].y; }
                    }
                    history.Clear(); playerHistory.Clear(); edits.Clear(); phase="exploração"; Log("Mestre iniciou a aventura.");
                    SaveRecoveryCheckpoint();
                    break;
                case "detect":
                    if (!master || phase != "exploração" || a == null || !a.monster || a.hp <= 0 ||
                        a.encounter != NextEncounterNumber() || !ValidDetection(a, Find(c.target))) return Reject(out error);
                    BeginEncounter();
                    break;
                case "combat":
                    if (!master || phase != "exploração" || encounters >= 3) return Reject(out error);
                    BeginEncounter();
                    break;
                case "nominate":
                case "accept":
                case "choose":
                    if (!ChooseActor(sender, master, c.action, a)) return Reject(out error);
                    break;
                case "joincombat":
                    if (!master || !combat || a == null || !a.monster || a.hp <= 0 || a.encounter <= encounters)
                        return Reject(out error);
                    a.encounter = encounters;
                    break;
                case "endcombat":
                    if (!master || !combat || experimentalRecovery) return Reject(out error);
                    FinishEncounter("exploração", "mestre");
                    break;
                case "recover":
                    if (!master || !RecoverFromWipe()) return Reject(out error);
                    break;
                case "revive":
                    if (!Revive(sender, master, a, c)) return Reject(out error);
                    break;
                case "flee":
                    if (!master || !Flee(c)) return Reject(out error);
                    break;
                case "hp":
                    if(!master || a==null || c.value==0 || (c.value < -100 || c.value > 100)) return Reject(out error);
                    if (experimentalRecovery && !preparation && a.hp == 0 && c.value > 0)
                        return Reject(out error, "Ajuste de PV não ressuscita um participante.");
                    int before=a.hp; a.hp=(int)Math.Max(0L,Math.Min(a.maxHp,(long)a.hp+c.value));
                    if (a.hp == 0) { ResolvePreparation(a); ForgetDeadEffectTarget(a.id); }
                    if(a.monster) Log($"Mestre ajustou PV de {a.name}: {before} → {a.hp}."); else LogVisible($"Mestre ajustou PV de {a.name}: {before} → {a.hp}.",a); break;
                case "move":
                case "path":
                    if (!CanAct(sender, master, a, combat) || !ReadRoute(c, out var route) ||
                        !Walk(a, route, combat, sender, master)) return Reject(out error);
                    break;
                case "door":
                    if(!CanAct(sender,master,a,combat) || Distance(a.x,a.y,c.x,c.y)!=1 || !map.Inside(c.x,c.y)) return Reject(out error);
                    var door=map.Get(c.x,c.y);
                    if(door==Terrain.ClosedDoor) { map.Set(c.x,c.y,Terrain.OpenDoor); LogVisible(a.name+" abriu uma porta.",a); }
                    else if(door==Terrain.LockedDoor && (c.choice=="destreza" || c.choice=="força") && (!combat || a.action))
                    {
                        int bonus=c.choice=="destreza"?a.dex:a.strength, dc=c.choice=="destreza"?12:15;
                        var roll=CombatMath.D20(dice,bonus); if(combat) { a.action=false; }
                        LogVisible($"{a.name} tenta {c.choice}: {roll}, CD {dc}.",a); if(roll.total>=dc) map.Set(c.x,c.y,Terrain.OpenDoor);
                    } else return Reject(out error); break;
                case "ability":
                    if (!StartAbility(sender, master, a, c, out error)) return false;
                    break;
                case "attack":
                    var target=Find(c.target);
                    if(!CanAct(sender,master,a,true) || !combat || target==null || target.hp<=0 || target.monster==a.monster || (target.monster && target.encounter!=encounters) || !CanUseBasic(a) || !ThreatAllows(a,target) || !CanSee(a,target) || Distance(a.x,a.y,target.x,target.y)>BasicRange(a) ||
                        !TryPrepareBasic(a,target,out var basic)) return Reject(out error);
                    ConsumeBasic(a); ExecuteBasic(a,target,basic); break;
                case "attacktotem":
                    if (!combat || !CanAct(sender, master, a, true) || !AttackTotem(a, c.target)) return Reject(out error);
                    break;
                case "fireball":
                    if(HasNumericSheet(a) || !CanAct(sender,master,a,true) || !combat || a.kind!="mago" || !a.action || a.fireballs<1 || !map.Inside(c.x,c.y) || Distance(a.x,a.y,c.x,c.y)>30 || !CanSeeCell(a,c.x,c.y)) return Reject(out error);
                    var damage=CombatMath.Roll(dice,8,6); a.fireballs--; a.action=false; Animate("fogo",a.x,a.y,c.x,c.y); LogVisible(a.name+" Bola de Fogo: "+damage,a);
                    foreach(var victim in actors) if(!HasNumericSheet(victim) && victim.hp>0 && (c.x-victim.x)*(c.x-victim.x)+(c.y-victim.y)*(c.y-victim.y)<=16 && map.HasLineOfSight(c.x,c.y,victim.x,victim.y)) { var save=CombatMath.Save(dice,victim.dex,14,damage.total); Damage(victim,save.damage); LogVisible(victim.name+" resistência "+save.roll+", dano "+save.damage+".",a,victim); } break;
                case "missiles":
                    var missileTarget=Find(c.target);
                    if(HasNumericSheet(a) || !CanAct(sender,master,a,true) || !combat || a.kind!="mago" || !a.action || a.shieldSlots<1 || HasNumericSheet(missileTarget) || missileTarget==null || missileTarget.hp<=0 || missileTarget.monster==a.monster || !CanSee(a,missileTarget) || Distance(a.x,a.y,missileTarget.x,missileTarget.y)>12) return Reject(out error);
                    var missiles=CombatMath.Roll(dice,3,4,3); a.shieldSlots--; a.action=false; Animate("misseis",a.x,a.y,missileTarget.x,missileTarget.y); Damage(missileTarget,missiles.total); LogVisible(a.name+" Mísseis Mágicos: "+missiles,a,missileTarget); break;
                case "shield":
                    if(HasNumericSheet(a) || a==null || a.hp<=0 || a.kind!="mago" || (!master && a.owner!=sender)) return Reject(out error);
                    a.shieldReady=!a.shieldReady; LogVisible(a.name+(a.shieldReady?" prepara Escudo.":" deixa de preparar Escudo."),a); break;
                case "surge":
                    if(!CanAct(sender,master,a,true) || !combat || a.kind!="guerreiro" || a.surge<=0 || a.action) return Reject(out error);
                    a.surge--; a.action=true; LogVisible(a.name+" usa Surto de Ação.",a); break;
                case "mark":
                    var marked=Find(c.target);
                    if(HasNumericSheet(a) || !CanAct(sender,master,a,true) || !combat || a.kind!="ranger" || !a.bonus || a.marks<=0 || HasNumericSheet(marked) || marked==null || marked.hp<=0 || !marked.monster || !CanSee(a,marked)) return Reject(out error);
                    a.markTarget=marked.id; a.marks--; a.bonus=false; LogVisible(a.name+" marca "+marked.name+".",a,marked); break;
                case "cure":
                    var patient=Find(c.target);
                    if(HasNumericSheet(a) || !CanAct(sender,master,a,true) || !combat || a.kind!="ranger" || !a.action || a.cureSlots<=0 || HasNumericSheet(patient) || patient==null || patient.hp<=0 || patient.monster || patient.hp>=patient.maxHp || Distance(a.x,a.y,patient.x,patient.y)>1 || !CanSee(a,patient)) return Reject(out error);
                    var cure=CombatMath.Roll(dice,2,8,3); a.cureSlots--; a.action=false; patient.hp=(int)Math.Min(patient.maxHp,(long)patient.hp+cure.total); Animate("cura",a.x,a.y,patient.x,patient.y); LogVisible(a.name+" cura "+patient.name+": "+cure,a,patient); break;
                case "disengage":
                    if(!CanAct(sender,master,a,true) || !combat || !a.action) return Reject(out error);
                    a.action=false; a.disengaged=true; LogVisible(a.name+" desengaja.",a); break;
                case "stand":
                    if(!CanAct(sender,master,a,combat) || !a.prone || (combat && a.movement<3)) return Reject(out error);
                    a.prone=false; if(combat) a.movement-=3; LogVisible(a.name+" levantou.",a); break;
                case "heal":
                    if(HasNumericSheet(a) || !CanAct(sender,master,a,true) || !combat || a.kind!="guerreiro" || !a.bonus || a.healing<=0 || a.hp>=a.maxHp) return Reject(out error);
                    var heal=CombatMath.Roll(dice,1,10,5); a.healing--; a.bonus=false; a.hp=(int)Math.Min(a.maxHp,(long)a.hp+heal.total); Animate("cura",a.x,a.y,a.x,a.y); LogVisible(a.name+" Segundo Fôlego: "+heal,a); break;
                case "runauto":
                    if(!master || !combat || a==null || a.id!=turnId || !a.monster || !a.automatic || a.hp<=0) return Reject(out error);
                    if (automaticAbilities.TryGetValue(a.id, out var selected))
                    {
                        var abilityCommand = c.Snapshot();
                        abilityCommand.action = "ability";
                        abilityCommand.choice = selected.ability;
                        abilityCommand.target = selected.target;
                        if (!StartAbility(sender, master, a, abilityCommand, out error)) return false;
                        NextTurn("máquina");
                        break;
                    }
                    var units=new List<TacticalUnit>(); TacticalUnit active=null;
                    bool usesLegacyReactions = !a.disengaged && !HasNumericSheet(a);
                    var focus = ThreatFocus(a);
                    foreach (var unit in actors)
                    {
                        var u = new TacticalUnit { id = unit.id, x = unit.x, y = unit.y, hp = unit.hp,
                            alive = unit.hp > 0, monster = unit.monster, active = !unit.monster || unit.encounter == encounters,
                            targetable = threatRules == null || !unit.monster && CanSee(a, unit) && (focus == null || unit == focus),
                            reaction = usesLegacyReactions && unit.reaction && !HasNumericSheet(unit) };
                        units.Add(u);
                        if (unit.id == a.id) active = u;
                    }
                    var plan=MonsterPlanning.FindMeleePlan(map,units,active,Math.Min(768,map.Width*map.Height));
                    if(plan!=null)
                    {
                        WalkMachine(a, plan.path);
                        var prey=Find(plan.targetId); if(a.hp>0 && prey!=null && prey.hp>0 && CanUseBasic(a) && ThreatAllows(a,prey) && Distance(a.x,a.y,prey.x,prey.y)<=BasicRange(a) && CanSee(a,prey) &&
                            TryPrepareBasic(a,prey,out var automaticBasic))
                        {
                            ConsumeBasic(a);
                            ExecuteBasic(a,prey,automaticBasic);
                        }
                    }
                    NextTurn("máquina"); break;
                case "turn": if(!combat || !CanAct(sender,master,a,true)) return Reject(out error); NextTurn("passagem"); break;
                default: return Reject(out error);
            }
            if (phase == "combate") ReconcileCombat();
            sequences[sender] = c.sequence;
            if (!string.IsNullOrEmpty(c.commandId)) acceptedIds.Add((sender, c.commandId));
            revision++; return true;
        }
        bool CanAct(ulong sender,bool master,DungeonActor a,bool combat) => (!editorSession || phase!="preparação") && a!=null && a.hp>0 && (master || (!a.monster && a.owner==sender)) && (!combat || (phase=="combate" && turnId==a.id));
        bool CanSee(DungeonActor a,DungeonActor b) => CanSeeCell(a,b.x,b.y);
        bool CanSeeCell(DungeonActor a,int x,int y)
        {
            int radius=a.monster?12:a.species=="anão"?24:a.species=="elfo"?12:5;
            return Distance(a.x,a.y,x,y)<=radius && map.HasLineOfSight(a.x,a.y,x,y);
        }
        void ExecuteBasic(DungeonActor actor, DungeonActor target, E1PreparedImpact impact)
        {
            if (impact == null) LegacyStrike(actor, target);
            else
            {
                Animate(impact.Component.Kind == E1ImpactKind.RangedWeapon ? "flecha" : "espada",
                    actor.x, actor.y, target.x, target.y);
                if (ResolveNumeric(impact).HealthLost > 0) GainRage(actor.id, 2);
            }
        }

        void LegacyStrike(DungeonActor a,DungeonActor b,bool opportunity=false)
        {
            int bonus=a.monster?4:6, mod=a.monster?1:3, sides=a.monster?6:8, advantage=0;
            bool disadvantage=a.prone || (b.prone && a.kind=="ranger" && !opportunity);
            bool adv=(b.prone && (a.kind!="ranger" || opportunity)) || (a.kind=="lobo" && actors.Exists(z=>z!=a && z.monster && z.hp>0 && z.encounter==encounters && Distance(z.x,z.y,b.x,b.y)==1));
            advantage=adv==disadvantage?0:adv?1:-1;
            var attack=CombatMath.D20(dice,bonus,advantage); int natural=attack.total-bonus;
            bool critical=natural==20, hit=natural!=1 && (critical || attack.total>=b.armor+(b.shieldActive?5:0));
            bool blocked=false;
            if(hit && b.kind=="mago" && b.shieldReady && b.reaction && b.shieldSlots>0 && !critical && attack.total<b.armor+5)
            { b.reaction=false; b.shieldSlots--; b.shieldActive=true; hit=false; blocked=true; Animate("escudo",b.x,b.y,b.x,b.y); LogVisible(b.name+" usa Escudo (+5 CA).",b); }
            if(!blocked) Animate(a.kind=="ranger" && !opportunity?"flecha":"espada",a.x,a.y,b.x,b.y);
            string result=a.name+" ataca "+b.name+": "+attack;
            if(hit)
            {
                var damage=CombatMath.Roll(dice,critical?2:1,sides,mod); int total=damage.total; result+=", dano "+damage;
                if(a.kind=="ranger" && a.markTarget==b.id) { var mark=CombatMath.Roll(dice,critical?2:1,6); total+=mark.total; result+=", marca "+mark; }
                Damage(b,total);
                if(a.kind=="lobo" && b.hp>0) { var save=CombatMath.D20(dice,b.strength); if(save.total<12) b.prone=true; result+=", FOR "+save+" CD 12"; }
            }
            else result+=", errou";
            if(critical) result+=" crítico";
            LogVisible(result,a,b);
        }
        void Damage(DungeonActor target,int amount)
        {
            if(amount>0) {
                UpdateVision(); var viewers=new HashSet<ulong>();
                foreach(ulong viewer in animationViewers) if(map.ViewFor(viewer,false).cells.Exists(c=>c.x==target.x && c.y==target.y)) viewers.Add(viewer);
                damageEvents.Add((new DungeonDamage{x=target.x,y=target.y,amount=amount},viewers));
            }
            if (amount > 0 && target.hp > 0) TestPreparationDamage(target, amount);
            target.hp=Math.Max(0,target.hp-amount);
            if(target.hp==0) { ResolvePreparation(target); ForgetDeadEffectTarget(target.id); }
            if(amount>0 && target.markTarget!=0)
            {
                var save=CombatMath.D20(dice,2); int dc=Math.Max(10,amount/2);
                LogVisible(target.name+" concentração: "+save+", CD "+dc+".",target);
                if(target.hp==0 || save.total<dc) target.markTarget=0;
            }
        }
        void MoveActor(DungeonActor actor, int x, int y)
        {
            ResolvePreparation(actor);
            actor.x = x;
            actor.y = y;
        }
        void Opportunity(DungeonActor mover, int x, int y, int nx, int ny)
        {
            if (mover.disengaged || HasNumericSheet(mover)) return;
            foreach (var enemy in actors)
            {
                if (HasNumericSheet(enemy) || enemy.hp <= 0 || (enemy.monster && enemy.encounter != encounters) ||
                    enemy.monster == mover.monster || !enemy.reaction || Distance(enemy.x, enemy.y, x, y) != 1 ||
                    Distance(enemy.x, enemy.y, nx, ny) <= 1 || !CanSeeCell(enemy, x, y)) continue;
                enemy.reaction = false;
                LegacyStrike(enemy, mover, true);
                if (mover.hp <= 0) break;
            }
        }
    }
}
