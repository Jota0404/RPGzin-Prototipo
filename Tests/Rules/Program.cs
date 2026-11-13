using System;
using RPGzin.Core;
class FixedDice : IDice { public int Calls; public int Roll(int sides) { Calls++; return Calls%2==1?3:4; } }
class SequenceDice : IDice { readonly int[] values; int i; public SequenceDice(params int[] values) { this.values=values; } public int Roll(int sides) => values[i++]; }
class Program
{
 static int checks;
 static void Check(bool value,string name) { if(!value) throw new Exception(name); checks++; Console.WriteLine("PASS "+name); }
 static void Main()
 {
  var dice=new FixedDice(); var e=new Encounter(dice); int seq=0;
  bool Act(string action,bool master=true,bool control=true,int x=0,int y=0,int index=0,int delta=0) => e.Apply(0,master,control,new Command {sequence=++seq, revision=e.State.revision,action=action,x=x,y=y,index=index,delta=delta},out _);
  Check(!Act("start",false),"cliente não inicia encontro");
  Check(!Act("move",false,false,2,5),"observador não move");
  Check(!Act("move",x:-1),"recusa fora do mapa");
  Check(!Act("move",x:5,y:2),"recusa casa ocupada");
  Check(Act("move",x:4,y:4),"movimento exploração");
  Check(Act("start"),"Mestre inicia encontro");
  Check(!Act("move",x:0,y:0),"limite movimento");
  Check(Act("move",false,true,4,3) && e.State.steps==2,"controlador move e consome passos");
  Check(Act("cast",false,true,5,3),"controlador lança magia");
  Check(e.State.hp[0]==5 && e.State.hp[1]==5 && dice.Calls==2,"rolagem única compartilhada com dados independentes");
  Check(!Act("cast",x:5,y:3) && dice.Calls==2,"não lança duas vezes por turno");
  Check(!Act("hp",false,true,index:0,delta:1),"cliente não ajusta PV");
  Check(Act("hp",index:0,delta:1) && e.State.hp[0]==6,"Mestre ajusta PV e registra");
  Check(Act("turn",false,true) && !e.State.cast && e.State.steps==3 && e.State.turn==2,"novo turno restaura recursos");
  var c=new Command{sequence=++seq,revision=e.State.revision,action="cast",x=5,y=3};
  Check(e.Apply(0,true,true,c,out _),"primeiro pedido aceito");
  Check(!e.Apply(0,true,true,c,out _) && dice.Calls==4,"pedido repetido não rola novamente");
  Check(!e.Apply(0,true,true,new Command{sequence=++seq,revision=0,action="turn"},out _),"recusa revisão antiga");
  Check(Act("reset") && e.State.hp[0]==12 && e.State.turn==1,"reinício da demo");
  var map=new DungeonMap(12,5);
  map.Creatures.Add(new DungeonCreature{id=1,x=1,y=2,player=true,owner=7,species="humano",name="Herói"});
  map.Creatures.Add(new DungeonCreature{id=2,x=5,y=2,name="Segredo"});
  for (int y=0;y<5;y++) map.Set(3,y,Terrain.Wall);
  map.Set(3,2,Terrain.ClosedDoor);
  var hidden=map.ViewFor(7,false);
  Check(!hidden.creatures.Exists(c=>c.id==2) && !hidden.cells.Exists(c=>c.x==5 && c.y==2),"porta bloqueia conteúdo enviado");
  Check(map.ViewFor(0,true).creatures.Exists(c=>c.id==2),"Mestre recebe criatura oculta");
  Check(map.ViewFor(8,false).cells.Count==0,"jogador sem personagem não recebe mapa");
  map.Set(3,2,Terrain.OpenDoor);
  Check(map.ViewFor(7,false).creatures.Exists(c=>c.id==2),"porta aberta revela criatura");
  Check(!map.ViewFor(7,false).cells.Exists(c=>c.x==8 && c.y==2),"limite de visão humano");
  map.Creatures[0].species="elfo";
  Check(map.ViewFor(7,false).cells.Exists(c=>c.x==8 && c.y==2),"elfo tem visão maior");
  var corner=new DungeonMap(3,3); corner.Set(1,0,Terrain.Wall); corner.Set(0,1,Terrain.Wall);
  Check(!corner.HasLineOfSight(0,0,1,1),"duas paredes impedem visão pela esquina");
  var critical=CombatMath.Attack(new SequenceDice(20,3,4),5,99,1,6,2);
  Check(critical.hit && critical.critical && critical.damage.dice.Length==2 && critical.appliedDamage==9,"20 natural acerta e dobra apenas os dados");
  var fumble=CombatMath.Attack(new SequenceDice(1),100,1,1,6,2);
  Check(!fumble.hit && fumble.damage==null,"1 natural falha mesmo com bônus alto");
  var disadvantaged=CombatMath.D20(new SequenceDice(17,4),3,-1);
  Check(disadvantaged.total==7 && disadvantaged.dice.Length==2,"desvantagem registra dois dados e usa o menor");
  var save=CombatMath.Save(new SequenceDice(15),2,14,15,DamageAffinity.Resistant);
  Check(save.success && save.damage==3,"salvamento e resistência reduzem dano arredondando para baixo");
  Check(CombatMath.ApplyAffinity(7,DamageAffinity.Vulnerable)==14 && CombatMath.ApplyAffinity(7,DamageAffinity.Immune)==0,"vulnerabilidade e imunidade");
  var arena=new DungeonMap(7,5); var monster=new TacticalUnit{id=10,x=1,y=2,monster=true};
  var high=new TacticalUnit{id=1,x=4,y=1,hp=9}; var low=new TacticalUnit{id=2,x=4,y=3,hp=3};
  var units=new System.Collections.Generic.List<TacticalUnit>{monster,high,low};
  var plan=MonsterPlanning.FindMeleePlan(arena,units,monster,3);
  Check(plan!=null && plan.targetId==2,"IA escolhe alvo de menor PV entre caminhos equivalentes");
  var inaccessible=new DungeonMap(7,5); for(int y=0;y<5;y++) inaccessible.Set(3,y,Terrain.Wall);
  Check(MonsterPlanning.FindMeleePlan(inaccessible,units,monster,6)==null,"IA não escolhe alvo inalcançável");
  var dungeon=new DungeonGame(new FixedDice()); var seqs=new System.Collections.Generic.Dictionary<ulong,int>();
  bool Command(ulong who,bool master,string action,int actor=0,int x=0,int y=0,int target=0,int value=0,string choice="",string species="") {
    seqs.TryGetValue(who,out int n); seqs[who]=++n;
    return dungeon.Apply(who,master,new DungeonCommand {sequence=n,revision=dungeon.Revision,action=action,actor=actor,x=x,y=y,target=target,value=value,choice=choice,species=species},out _);
  }
  Check(Command(0,true,"tile",x:3,y:1,choice:"Wall") && Command(0,true,"tile",x:3,y:2,choice:"ClosedDoor"),"Mestre prepara parede e porta");
  Check(!Command(9,false,"monster",x:5,y:2,choice:"goblin"),"jogador não prepara monstros");
  Check(Command(9,false,"hero",x:1,y:2,choice:"mago",species:"humano") && Command(10,false,"hero",x:1,y:3,choice:"ranger",species:"elfo"),"fichas individuais para dois jogadores");
  Check(Command(0,true,"monster",x:7,y:2,choice:"goblin"),"Mestre prepara monstro");
  var all=dungeon.View(0,true); int wizard=all.actors.Find(a=>a.owner==9).id, ranger=all.actors.Find(a=>a.owner==10).id, gob=all.actors.Find(a=>a.monster).id;
  Check(!dungeon.View(9,false).actors.Exists(a=>a.id==gob),"snapshot omite monstro distante");
  Check(!Command(0,true,"hero",x:1,y:4,choice:"guerreiro",species:"anão"),"aventura não aceita terceira ficha");
  var projected=dungeon.View(9,false); string snapshot=System.Text.Json.JsonSerializer.Serialize(projected,new System.Text.Json.JsonSerializerOptions{IncludeFields=true});
  Check(!snapshot.Contains("goblin"),"snapshot serializado não contém identidade oculta");
  Check(Command(0,true,"begin") && !Command(0,true,"tile",x:2,y:2,choice:"Wall"),"mapa congelado após início");
  Check(!Command(10,false,"move",actor:wizard,x:2,y:2),"jogador não move ficha alheia");
  Check(Command(9,false,"move",actor:wizard,x:2,y:2) && Command(9,false,"door",actor:wizard,x:3,y:2),"movimento e porta comum");
  Check(dungeon.View(9,false).tiles.Exists(t=>t.x==3 && t.y==2 && t.kind=="OpenDoor"),"abertura atualiza snapshot");
  Check(Command(0,true,"combat") && !Command(9,false,"hp",actor:wizard,value:1),"iniciativa e ajuste restrito ao Mestre");
  Check(!dungeon.Apply(9,false,new DungeonCommand {sequence=seqs[9],revision=dungeon.Revision,action="turn",actor=wizard},out _),"comando duplicado recusado");
  var locked=new DungeonGame(new SequenceDice(1,20)); int lockSequence=0;
  bool Lock(string action,int actor=0,int x=0,int y=0,string choice="",string species="") => locked.Apply(0,true,new DungeonCommand {sequence=++lockSequence,revision=locked.Revision,action=action,actor=actor,x=x,y=y,choice=choice,species=species},out _);
  Check(Lock("hero",x:1,y:1,choice:"guerreiro",species:"humano") && Lock("tile",x:2,y:1,choice:"LockedDoor") && Lock("begin"),"porta trancada preparada");
  int lockHero=locked.View(0,true).actors[0].id;
  Check(Lock("door",actor:lockHero,x:2,y:1,choice:"força") && locked.View(0,true).tiles.Exists(t=>t.x==2 && t.y==1 && t.kind=="LockedDoor"),"falha mantém porta trancada");
  Check(Lock("door",actor:lockHero,x:2,y:1,choice:"força") && locked.View(0,true).tiles.Exists(t=>t.x==2 && t.y==1 && t.kind=="OpenDoor"),"sucesso abre porta trancada");
  var duel=new DungeonGame(new FixedDice()); int duelSeq=0;
  bool Duel(string action,int actor=0,int x=0,int y=0,int target=0,string choice="",string species="") => duel.Apply(0,true,new DungeonCommand {sequence=++duelSeq,revision=duel.Revision,action=action,actor=actor,x=x,y=y,target=target,choice=choice,species=species},out _);
  Check(Duel("hero",x:1,y:1,choice:"mago",species:"humano") && Duel("monster",x:4,y:1,choice:"goblin"),"prepara duelo");
  var wizard2=duel.View(0,true).actors.Find(z=>!z.monster).id; var gob2=duel.View(0,true).actors.Find(z=>z.monster).id;
  Check(Duel("surprise",actor:gob2) && Duel("begin") && Duel("combat"),"surpresa entra na iniciativa");
  Check(duel.View(0,true).turnId==wizard2,"desvantagem na iniciativa não elimina turno");
  Check(Duel("fireball",actor:wizard2,x:4,y:1) && duel.View(0,true).actors.Find(z=>z.id==gob2).hp==0,"bola de fogo resolve dano e resistência no host");
  Check(!Duel("fireball",actor:wizard2,x:4,y:1),"bola de fogo consome recurso e ação");
  Check(duel.View(0,true).history.Exists(z=>z.Contains("Bola de Fogo") && z.Contains("=")),"dados e total registrados");
  Check(Duel("hp",actor:gob2,choice:"")==false,"ajuste de zero não altera PV");
  var concealed=new DungeonGame(new FixedDice()); int hostSeq=0, clientSeq=0;
  bool Secret(ulong who,string act,int actor=0,int x=0,int y=0,int target=0,string choice="",string species="") => concealed.Apply(who,who==0,new DungeonCommand{sequence=who==0?++hostSeq:++clientSeq,revision=concealed.Revision,action=act,actor=actor,x=x,y=y,target=target,choice=choice,species=species},out _);
  Check(Secret(7,"hero",x:1,y:1,choice:"mago",species:"humano") && Secret(0,"monster",x:9,y:1,choice:"goblin"),"prepara combate com inimigo oculto");
  var secretMaster=concealed.View(0,true); int secretHero=secretMaster.actors.Find(z=>!z.monster).id, secretEnemy=secretMaster.actors.Find(z=>z.monster).id;
  Check(Secret(0,"surprise",actor:secretEnemy) && Secret(0,"begin") && Secret(0,"combat"),"combate oculto iniciado");
  Check(!Secret(7,"attack",actor:secretHero,target:secretEnemy) && !Secret(7,"fireball",actor:secretHero,x:9,y:1),"host rejeita ataques forjados contra conteúdo invisível");
  var secretJson=System.Text.Json.JsonSerializer.Serialize(concealed.View(7,false),new System.Text.Json.JsonSerializerOptions{IncludeFields=true});
  Check(!secretJson.Contains("goblin"),"iniciativa e histórico não vazam inimigo oculto");
  var reactionGame=new DungeonGame(new SequenceDice(15,1,2,20,6,6)); int rs=0;
  bool React(string action,int actor=0,int x=0,int y=0,string choice="",string species="") => reactionGame.Apply(0,true,new DungeonCommand{sequence=++rs,revision=reactionGame.Revision,action=action,actor=actor,x=x,y=y,choice=choice,species=species},out _);
  Check(React("hero",x:1,y:1,choice:"guerreiro",species:"humano") && React("monster",x:2,y:1,choice:"goblin"),"prepara reação");
  var rsnap=reactionGame.View(0,true); int rh=rsnap.actors.Find(z=>!z.monster).id, rm=rsnap.actors.Find(z=>z.monster).id;
  Check(React("surprise",actor:rm) && React("begin") && React("combat") && reactionGame.View(0,true).turnId==rh,"turno do guerreiro preparado");
  Check(React("move",actor:rh,x:1,y:2) && React("move",actor:rh,x:1,y:3),"sai do alcance inimigo");
  var afterReaction=reactionGame.View(0,true);
  Check(afterReaction.actors.Find(z=>z.id==rh).hp==31 && !afterReaction.actors.Find(z=>z.id==rm).reaction && afterReaction.history.Exists(z=>z.Contains("crítico")),"oportunidade aplica crítico com dados independentes e gasta reação");
  var abilities=new DungeonGame(new SequenceDice(15,1,2,2,2,4)); int abseq=0;
  bool Ability(string action,int actor=0,int x=0,int y=0,int target=0,int value=0,string choice="",string species="") => abilities.Apply(0,true,new DungeonCommand {sequence=++abseq,revision=abilities.Revision,action=action,actor=actor,x=x,y=y,target=target,value=value,choice=choice,species=species},out _);
  Check(Ability("hero",x:1,y:1,choice:"guerreiro",species:"anão") && Ability("monster",x:2,y:1,choice:"goblin"),"ficha anã e inimigo");
  var ab=abilities.View(0,true); int fighter=ab.actors.Find(z=>!z.monster).id, enemy=ab.actors.Find(z=>z.monster).id;
  Check(ab.actors.Find(z=>z.id==fighter).hp==49 && Ability("surprise",actor:enemy) && Ability("begin") && Ability("combat"),"anão recebe PV e inicia combate");
  Check(Ability("attack",actor:fighter,target:enemy) && Ability("attack",actor:fighter,target:enemy) && Ability("surge",actor:fighter),"ataque extra e surto de ação");
  Check(Ability("hp",actor:fighter,value:-5) && Ability("heal",actor:fighter) && abilities.View(0,true).actors.Find(z=>z.id==fighter).hp==49,"segundo fôlego restaura PV");
  var shieldGame=new DungeonGame(new SequenceDice(1,20,12)); int shseq=0;
  bool Shield(string action,int actor=0,int x=0,int y=0,string choice="",string species="") => shieldGame.Apply(0,true,new DungeonCommand{sequence=++shseq,revision=shieldGame.Revision,action=action,actor=actor,x=x,y=y,choice=choice,species=species},out _);
  Check(Shield("hero",x:1,y:1,choice:"mago",species:"humano") && Shield("monster",x:2,y:1,choice:"goblin"),"prepara escudo");
  var sh=shieldGame.View(0,true); int mage=sh.actors.Find(z=>!z.monster).id, foe=sh.actors.Find(z=>z.monster).id;
  Check(Shield("shield",actor:mage) && Shield("begin") && Shield("combat") && Shield("runauto",actor:foe),"monstro automático ataca mago");
  var shielded=shieldGame.View(0,true).actors.Find(z=>z.id==mage);
  Check(shielded.hp==32 && shielded.shieldSlots==3 && shieldGame.View(0,true).history.Exists(z=>z.Contains("usa Escudo")),"escudo usa reação e espaço para evitar acerto");
  var rangeGame=new DungeonGame(new FixedDice()); int rgseq=0;
  bool Range(string action,int actor=0,int x=0,int y=0,int target=0,int value=0,string choice="",string species="") => rangeGame.Apply(0,true,new DungeonCommand{sequence=++rgseq,revision=rangeGame.Revision,action=action,actor=actor,x=x,y=y,target=target,value=value,choice=choice,species=species},out _);
  Check(Range("hero",x:1,y:1,choice:"ranger",species:"elfo") && Range("monster",x:3,y:1,choice:"lobo"),"ranger e lobo preparados");
  var rg=rangeGame.View(0,true); int archer=rg.actors.Find(z=>!z.monster).id, wolf=rg.actors.Find(z=>z.monster).id;
  Check(Range("surprise",actor:wolf) && Range("begin") && Range("combat") && Range("hp",actor:archer,value:-10),"turno do ranger preparado");
  Check(Range("mark",actor:archer,target:wolf) && Range("cure",actor:archer,target:archer) && rangeGame.View(0,true).actors.Find(z=>z.id==archer).hp>34,"ranger marca e cura");
  var three=new DungeonGame(new FixedDice()); int ts=0;
  bool Three(string action,int actor=0,int x=0,int y=0,int value=0,string choice="",string species="") => three.Apply(0,true,new DungeonCommand{sequence=++ts,revision=three.Revision,action=action,actor=actor,x=x,y=y,value=value,choice=choice,species=species},out _);
  Check(Three("hero",x:1,y:1,choice:"ranger",species:"humano") && Three("monster",x:3,y:1,value:1,choice:"goblin") && Three("monster",x:4,y:1,value:2,choice:"lobo") && Three("monster",x:5,y:1,value:3,choice:"goblin"),"três encontros preparados");
  var prepared=three.View(0,true); int h3=prepared.actors.Find(z=>!z.monster).id;
  foreach(var unit in prepared.actors) if(unit.monster) Check(Three("surprise",actor:unit.id),"surpresa aplicada ao grupo "+unit.encounter);
  Check(Three("begin"),"aventura de três encontros iniciada");
  for(int group=1;group<=3;group++)
  {
      Check(Three("combat") && three.View(0,true).encounters==group,"inicia encontro "+group);
      var unit=three.View(0,true).actors.Find(z=>z.monster && z.encounter==group);
      Check(Three("hp",actor:unit.id,value:-100) && Three("turn",actor:h3) && three.View(0,true).phase=="exploração","encerra encontro "+group);
  }
  Check(!Three("combat"),"impede quarto encontro");
  var secure=new SecureDice(); for(int i=0;i<10000;i++) {int r=secure.Roll(6); if(r<1 || r>6) throw new Exception("dado fora do intervalo");}
  Check(true,"10 mil dados dentro do intervalo");
  Console.WriteLine($"{checks} verificações aprovadas.");
 }
}
