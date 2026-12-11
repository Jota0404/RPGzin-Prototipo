using System;
using RPGzin.Core;
class FixedDice : IDice { public int Calls; public int Roll(int sides) { Calls++; return Math.Min(sides, Calls%2==1?3:4); } }
class SequenceDice : IDice { readonly int[] values; int i; public SequenceDice(params int[] values) { this.values=values; } public int Roll(int sides) => values[i++]; }
class Program
{
 static int checks;
 static void Check(bool value,string name) { if(!value) throw new Exception(name); checks++; Console.WriteLine("PASS "+name); }
 static void Main(string[] args)
 {
  if (args is ["--arq-06", string path])
  {
   AutomaticAbilityTests.WritePlatformTrace(path);
   return;
  }
  if (args is ["--arq-08", string binary])
  {
   ResolvedJournalTests.Run(Check, binary);
   return;
  }
  if (args is ["--verify-arq-08-v2", string previous])
  {
   ResolvedJournalTests.VerifyVersion2(previous, Check);
   return;
  }
  if (args is ["--e2-profile-id", string profileDirectory])
  {
   ProfileTests.WriteIdentity(profileDirectory);
   return;
  }
  if (args is ["--e2-reward-crash", string rewardDirectory])
  {
   E2RewardTests.InterruptReward(rewardDirectory);
   return;
  }
  if (args is ["--e4-matrix", string replay, string timing])
  {
   E4Matrix.Run(replay, timing);
   return;
  }
  if (args is ["--e4-director"])
  {
   DirectorTests.Run(Check);
   Console.WriteLine($"{checks} verificações do diretor aprovadas.");
   return;
  }
  if (args is ["--e4-boss"])
  {
   BossEncounterTests.Run(Check);
   Console.WriteLine($"{checks} verificações do chefe sintético aprovadas.");
   return;
  }
  if (args is ["--e2"])
  {
   ProfileTests.Run(Check);
   PreparationTests.Run(Check);
   E2RewardTests.Run(Check);
   Console.WriteLine($"{checks} verificações de E2 aprovadas.");
   return;
  }
  if (args.Length != 0) throw new ArgumentException("Uso: Rules [--e4-matrix replay.json tempos.csv | --e2 | --e4-director | --e4-boss | --arq-06 arquivo.json | --arq-08 arquivo.bin | --verify-arq-08-v2 arquivo.bin]");
  AbilityTests.Run(Check);
  SchedulerTests.Run(Check);
  EnemyCoordinationTests.Run(Check);
  BossEncounterTests.Run(Check);
  DirectorTests.Run(Check);
  OpeningTests.Run(Check);
  EffectsTests.Run(Check);
  TimingTests.Run(Check);
  NumericStatsTests.Run(Check);
  NumericCombatTests.Run(Check);
  NumericCommandTests.Run(Check);
  AutomaticAbilityTests.Run(Check);
  AbilityPackageTests.Run(Check);
  ThreatTests.Run(Check);
  RecoveryTests.Run(Check);
  ResolvedJournalTests.Run(Check);
  EncounterOutcomeTests.Run(Check);
  DiagnosticsTests.Run(Check);
  MartialTests.Run(Check);
  TotemBoardTests.Run(Check);
  MovementCommandTests.Run(Check);
  E1LabTests.Run(Check);
  VisibilityCombatTests.Run(Check);
  PerceptionTests.Run(Check);
  ProfileTests.Run(Check);
  PreparationTests.Run(Check);
  E2RewardTests.Run(Check);
  for(int rotation=0;rotation<8;rotation++) {
   float angle=(float)(rotation*Math.PI/4); CameraGrid.Rotate(3,7,angle,out float x,out float y); CameraGrid.Unrotate(x,y,angle,out float xx,out float yy);
   Check(Math.Abs(xx-3)<.0001f && Math.Abs(yy-7)<.0001f,"rotação e seleção inversa da grade "+rotation);
  }
  CameraGrid.Rotate(1,0,(float)(Math.PI/4),out float rightX,out float rightY); CameraGrid.Rotate(1,0,(float)(-Math.PI/4),out float leftX,out float leftY);
  Check(rightX>0 && rightY>0 && leftX>0 && leftY<0,"atalhos giram 45 graus em sentidos opostos");
  CameraGrid.Rotate(3,7,(float)(2*Math.PI),out float fullX,out float fullY); Check(Math.Abs(fullX-3)<.0001f && Math.Abs(fullY-7)<.0001f,"oito giros retornam à orientação inicial");
  CameraGrid.Rotate(3,7,(float)(Math.PI/8),out float midX,out float midY); CameraGrid.Unrotate(midX,midY,(float)(Math.PI/8),out float midGridX,out float midGridY);
  Check(Math.Abs(midGridX-3)<.0001f && Math.Abs(midGridY-7)<.0001f,"projeção intermediária mantém inversa coerente");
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
  var equalArena=new DungeonMap(7,7); var lead=new TacticalUnit{id=10,x=1,y=3,monster=true};
  var left=new TacticalUnit{id=1,x=4,y=2,hp=8}; var right=new TacticalUnit{id=2,x=4,y=4,hp=8}; var ally=new TacticalUnit{id=11,x=5,y=4,monster=true};
  var equalPlan=MonsterPlanning.FindMeleePlan(equalArena,new System.Collections.Generic.List<TacticalUnit>{lead,left,right,ally},lead,5);
  Check(equalPlan!=null && equalPlan.targetId==2,"IA desempata pelo número de aliados adjacentes");
  ally.active=false;
  var inactivePlan=MonsterPlanning.FindMeleePlan(equalArena,new System.Collections.Generic.List<TacticalUnit>{lead,left,right,ally},lead,5);
  Check(inactivePlan!=null && inactivePlan.targetId==1,"grupo futuro não desempata alvo como aliado ativo");
  var riskArena = new DungeonMap(8, 6);
  var mover = new TacticalUnit { id = 10, x = 1, y = 1, monster = true };
  var guard = new TacticalUnit { id = 1, x = 3, y = 1, targetable = false };
  var victim = new TacticalUnit { id = 2, x = 6, y = 1, reaction = false };
  var riskyUnits = new[] { mover, guard, victim };
  var direct = MonsterPlanning.FindMeleePlan(riskArena, riskyUnits, mover, 4);
  var detour = MonsterPlanning.FindMeleePlan(riskArena, riskyUnits, mover, 6);
  Check(direct != null && direct.targetId == victim.id && direct.opportunityRisk == 1 && direct.path.Count == 4 &&
      detour != null && detour.targetId == victim.id && detour.opportunityRisk == 0 && detour.path.Count > direct.path.Count,
      "IA considera um caminho mais longo quando ele elimina o risco de reação");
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
  Check(Ability("attack",actor:fighter,target:enemy) && !Ability("attack",actor:fighter,target:enemy) && Ability("disengage",actor:fighter) && Ability("surge",actor:fighter) && !Ability("attack",actor:fighter,target:enemy),"surto repõe principal sem renovar o básico");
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
      Check(Three("hp",actor:unit.id,value:-100) && !Three("turn",actor:h3) && (group==3?three.View(0,true).phase=="concluída":three.View(0,true).phase=="exploração"),"encerra encontro "+group);
  }
  Check(!Three("combat"),"impede quarto encontro");
  var actions=new DungeonGame(new SequenceDice(20,1,2,1,1)); int acseq=0;
  bool Action(string act,int actor=0,int x=0,int y=0,int target=0,int value=0,string choice="",string species="") => actions.Apply(0,true,new DungeonCommand{sequence=++acseq,revision=actions.Revision,action=act,actor=actor,x=x,y=y,target=target,value=value,choice=choice,species=species},out _);
  Check(Action("hero",x:1,y:1,choice:"ranger",species:"humano") && Action("tile",x:2,y:1,choice:"LockedDoor") && Action("monster",x:2,y:2,choice:"goblin"),"prepara porta em combate");
  var ac=actions.View(0,true); int ar=ac.actors.Find(z=>!z.monster).id, am=ac.actors.Find(z=>z.monster).id;
  Check(Action("surprise",actor:am) && Action("begin") && Action("combat") && Action("door",actor:ar,x:2,y:1,choice:"destreza"),"falha ao destrancar gasta ação");
  Check(Action("attack",actor:ar,target:am),"ação na porta preserva o básico disponível");
  var partial=new DungeonGame(new SequenceDice(20,1,2,2,2)); int partseq=0;
  bool Part(string act,int actor=0,int x=0,int y=0,int target=0,string choice="",string species="") => partial.Apply(0,true,new DungeonCommand{sequence=++partseq,revision=partial.Revision,action=act,actor=actor,x=x,y=y,target=target,choice=choice,species=species},out _);
  Check(Part("hero",x:1,y:1,choice:"guerreiro",species:"humano") && Part("monster",x:2,y:1,choice:"goblin"),"prepara ataque extra");
  var pt=partial.View(0,true); int ph=pt.actors.Find(z=>!z.monster).id, pm=pt.actors.Find(z=>z.monster).id;
  Check(Part("surprise",actor:pm) && Part("begin") && Part("combat") && Part("attack",actor:ph,target:pm),"básico possui oportunidade própria");
  Check(Part("disengage",actor:ph) && !Part("attack",actor:ph,target:pm),"básico preserva principal e só pode ser usado uma vez");
  var skip=new DungeonGame(new FixedDice()); int skseq=0;
  bool Skip(string act,int actor=0,int x=0,int y=0,int value=0,string choice="",string species="") => skip.Apply(0,true,new DungeonCommand{sequence=++skseq,revision=skip.Revision,action=act,actor=actor,x=x,y=y,value=value,choice=choice,species=species},out _);
  Check(Skip("hero",x:1,y:1,choice:"ranger",species:"humano") && Skip("monster",x:3,y:1,value:1,choice:"goblin") && Skip("monster",x:6,y:1,value:3,choice:"lobo"),"prepara grupos com segundo vazio");
  var sp=skip.View(0,true); int sph=sp.actors.Find(z=>!z.monster).id, spm=sp.actors.Find(z=>z.monster && z.encounter==1).id;
  Check(Skip("surprise",actor:spm) && Skip("begin") && Skip("combat") && Skip("hp",actor:spm,value:-100) && !Skip("turn",actor:sph),"primeiro encontro concluído");
  Check(Skip("combat") && skip.View(0,true).encounters==3,"grupo vazio não bloqueia o terceiro encontro");
  var secrecy=new DungeonGame(new FixedDice()); var secSeq=new System.Collections.Generic.Dictionary<ulong,int>();
  bool Sec(ulong id,string action,int actor=0,int x=0,int y=0,int target=0,string choice="",string species="") { secSeq.TryGetValue(id,out int n); secSeq[id]=++n; return secrecy.Apply(id,id==0,new DungeonCommand{sequence=n,revision=secrecy.Revision,action=action,actor=actor,x=x,y=y,target=target,choice=choice,species=species},out _); }
  Check(Sec(7,"hero",choice:"guerreiro",species:"humano") && Sec(8,"hero",choice:"ranger",species:"humano") && Sec(0,"monster",x:9,y:1,choice:"goblin"),"prepara evento oculto");
  var secretState=secrecy.View(0,true); int viewer=secretState.actors.Find(z=>z.owner==7 && !z.monster).id, shooter=secretState.actors.Find(z=>z.owner==8 && !z.monster).id, hiddenMob=secretState.actors.Find(z=>z.monster).id;
  Check(Sec(8,"move",actor:shooter,x:3,y:1) && Sec(8,"move",actor:shooter,x:4,y:1) && Sec(8,"move",actor:shooter,x:5,y:1) && Sec(0,"begin") && Sec(0,"combat"),"posiciona arqueiro fora da visão do alvo pelo observador");
  while(secrecy.View(0,true).turnId!=shooter) Check(Sec(0,"turn",actor:secrecy.View(0,true).turnId),"avança para arqueiro");
  Check(Sec(8,"attack",actor:shooter,target:hiddenMob) && secrecy.View(7,false).animation==0,"evento oculto não é enviado");
  while(secrecy.View(0,true).turnId!=viewer) Check(Sec(0,"turn",actor:secrecy.View(0,true).turnId),"avança para observador");
  Check(Sec(7,"move",actor:viewer,x:2,y:1) && Sec(7,"move",actor:viewer,x:3,y:1) && Sec(7,"move",actor:viewer,x:4,y:1),"observador aproxima-se depois do evento");
  Check(secrecy.View(7,false).actors.Exists(z=>z.id==hiddenMob) && secrecy.View(7,false).animation==0,"aproximação não revela nem reproduz evento secreto antigo");
  var pathDice=new FixedDice(); var pathGame=new DungeonGame(pathDice); int pathHost=0,pathPlayer=0;
  bool PathAct(ulong sender,string action,int actor=0,int x=0,int y=0,string choice="",string species="") => pathGame.Apply(sender,sender==0,new DungeonCommand{sequence=sender==0?++pathHost:++pathPlayer,revision=pathGame.Revision,action=action,actor=actor,x=x,y=y,choice=choice,species=species},out _);
  Check(PathAct(7,"hero",choice:"mago",species:"humano") && PathAct(0,"tile",x:4,y:1,choice:"Wall") && PathAct(0,"begin"),"prepara caminho conhecido");
  var playerPathView=pathGame.View(7,false); var pathHero=playerPathView.actors.Find(z=>!z.monster); int beforePath=pathGame.Revision;
  var planned=PathPreview.Path(playerPathView,pathHero,6,3,1); var canReach=PathPreview.Reachable(playerPathView,pathHero,6);
  Check(planned!=null && planned.Count==2 && !canReach.ContainsKey(7+DungeonGame.Width) && pathGame.Revision==beforePath && pathDice.Calls==0,"prévia calcula apenas casas conhecidas sem alterar regras ou dados");
  var routeGrid=new DungeonState{width=7,height=7};
  for(int yy=0;yy<7;yy++) for(int xx=0;xx<7;xx++) routeGrid.tiles.Add(new DungeonTile{x=xx,y=yy,kind="Floor"});
  var routeHero=new DungeonActor{x=1,y=3,hp=1}; routeGrid.actors.Add(routeHero);
  var straight=PathPreview.Path(routeGrid,routeHero,6,5,3);
  Check(straight!=null && PathPreview.Encode(straight,7)=="2,3;3,3;4,3;5,3","rota reta vence zigue-zague de mesmo custo");
  routeGrid.tiles.Find(t=>t.x==3 && t.y==3).kind="Wall";
  var around=PathPreview.Path(routeGrid,routeHero,6,5,3);
  Check(around!=null && around.Count==4 && !around.Contains(3+3*7),"rota mínima contorna parede sem cortar cantos");
  routeGrid.tiles.RemoveAll(t=>t.x==2 && t.y==3);
  Check(PathPreview.Path(routeGrid,routeHero,1,2,2)==null,"diagonal não atravessa canto desconhecido");
  var pathIntent=new ActionPreview(); Check(!pathIntent.Confirm("move",pathHero.id,3,1,0,beforePath) && pathGame.View(0,true).actors.Find(z=>z.id==pathHero.id).x==1,"primeiro clique não move");
  Check(pathIntent.Confirm("move",pathHero.id,3,1,0,beforePath) && PathAct(7,"path",actor:pathHero.id,x:3,y:1,choice:PathPreview.Encode(planned)) && pathGame.View(0,true).actors.Find(z=>z.id==pathHero.id).x==3,"host valida e executa caminho confirmado");
  int pathRevision=pathGame.Revision; Check(!PathAct(7,"path",actor:pathHero.id,x:5,y:1,choice:"4,1;5,1") && pathGame.Revision==pathRevision && pathGame.View(0,true).actors.Find(z=>z.id==pathHero.id).x==3,"caminho forjado através de parede não move nem gasta");
  var blindGame=new DungeonGame(new FixedDice()); int bh=0,bp=0;
  bool Blind(ulong sender,string action,int actor=0,int x=0,int y=0,string choice="",string species="") => blindGame.Apply(sender,sender==0,new DungeonCommand{sequence=sender==0?++bh:++bp,revision=blindGame.Revision,action=action,actor=actor,x=x,y=y,choice=choice,species=species},out _);
  Check(Blind(7,"hero",choice:"mago",species:"humano") && Blind(0,"begin"),"prepara tentativa de rota oculta");
  var blindHero=blindGame.View(7,false).actors.Find(z=>!z.monster); int blindRevision=blindGame.Revision;
  Check(!Blind(7,"path",actor:blindHero.id,x:7,y:1,choice:"2,1;3,1;4,1;5,1;6,1;7,1") && blindGame.Revision==blindRevision,"host recusa caminho até casa não revelada");
  var reactionPathGame=new DungeonGame(new SequenceDice(20,1,1)); int rpHost=0,rpPlayer=0;
  bool RP(ulong sender,string action,int actor=0,int x=0,int y=0,string choice="",string species="") => reactionPathGame.Apply(sender,sender==0,new DungeonCommand{sequence=sender==0?++rpHost:++rpPlayer,revision=reactionPathGame.Revision,action=action,actor=actor,x=x,y=y,choice=choice,species=species},out _);
  Check(RP(7,"hero",choice:"mago",species:"humano") && RP(0,"monster",x:2,y:1,choice:"goblin") && RP(0,"begin") && RP(0,"combat"),"prepara caminho em combate");
  var reactionPathState=reactionPathGame.View(0,true); int rph=reactionPathState.actors.Find(z=>!z.monster).id, rpm=reactionPathState.actors.Find(z=>z.monster).id;
  Check(RP(7,"path",actor:rph,x:1,y:3,choice:"1,2;1,3") && reactionPathGame.View(0,true).actors.Find(z=>z.id==rph).movement==4 && !reactionPathGame.View(0,true).actors.Find(z=>z.id==rpm).reaction,"caminho gasta passos e aplica oportunidade");
  var stroke=GridStroke.Cells(3,3,5,3); Check(stroke.Count==3 && stroke[1]==(4,3),"arraste preenche casa intermediária");
  var reverseStroke=GridStroke.Cells(5,5,2,2); Check(reverseStroke.Count==4 && reverseStroke[1]==(4,4) && reverseStroke[2]==(3,3),"arraste diagonal inverso não deixa lacunas");
  var editGame=new DungeonGame(new FixedDice()); int es=0;
  bool Edit(string action,int x=0,int y=0,string choice="") => editGame.Apply(0,true,new DungeonCommand{sequence=++es,revision=editGame.Revision,action=action,x=x,y=y,choice=choice},out _);
  Check(Edit("tile",2,2,"Wall") && Edit("tile",2,2,"LockedDoor") && Edit("undo") && editGame.View(0,true).tiles.Find(z=>z.x==2 && z.y==2).kind=="Wall", "desfazer restaura pintura anterior");
  Check(Edit("undo") && editGame.View(0,true).tiles.Find(z=>z.x==2 && z.y==2).kind=="Floor" && !Edit("undo"),"histórico de pintura respeita limite");
  Check(Edit("hero",1,1,"mago")==false,"ficha exige espécie válida");
  var intent=new ActionPreview();
  Check(!intent.Confirm("move",1,2,3,0,5) && intent.Pending,"primeiro clique apenas cria prévia");
  Check(!intent.Confirm("move",1,3,3,0,5) && intent.X==3,"outro destino substitui prévia");
  Check(intent.Confirm("move",1,3,3,0,5) && !intent.Pending,"segundo clique confirma mesmo destino");
  Check(!intent.Confirm("heal",1,0,0,0,6) && intent.Confirm("heal",1,0,0,0,6),"ação sem alvo exige confirmação");
  intent.Confirm("attack",1,2,2,9,7); intent.Invalidate(8); Check(!intent.Pending && !intent.Confirm("attack",1,2,2,9,8),"revisão nova invalida prévia antiga");
  intent.Cancel(); Check(!intent.Pending,"cancelamento descarta intenção");
  var healthGame=new DungeonGame(new FixedDice()); int hs=0, cs=0;
  bool H(ulong sender,string action,int actor=0,int x=0,int y=0,int value=0,string choice="",string species="") => healthGame.Apply(sender,sender==0,new DungeonCommand{sequence=sender==0?++hs:++cs,revision=healthGame.Revision,action=action,actor=actor,x=x,y=y,value=value,choice=choice,species=species},out _);
  Check(H(7,"hero",choice:"mago",species:"elfo") && H(0,"monster",x:3,y:1,choice:"goblin"),"prepara saúde visível");
  int hm=healthGame.View(0,true).actors.Find(z=>z.monster).id;
  var hv=healthGame.View(7,false).actors.Find(z=>z.id==hm);
  Check(hv.health=="saudável" && hv.hp==1 && hv.maxHp==0 && hv.armor==0,"host envia somente estado aproximado do inimigo");
  Check(H(0,"hp",actor:hm,value:-7) && healthGame.View(7,false).actors.Find(z=>z.id==hm).health=="ferido","host classifica inimigo ferido");
  Check(H(0,"hp",actor:hm,value:-6) && healthGame.View(7,false).actors.Find(z=>z.id==hm).health=="muito ferido","host classifica inimigo muito ferido");
  Check(!healthGame.View(7,false).history.Exists(z=>z.Contains("ajustou PV")),"histórico de jogador não expõe ajuste de PV do monstro");
  var damageGame=new DungeonGame(new SequenceDice(20,1,10,4)); int dsHost=0, dsPlayer=0;
  bool D(ulong sender,string action,int actor=0,int x=0,int y=0,int target=0,string choice="",string species="") => damageGame.Apply(sender,sender==0,new DungeonCommand{sequence=sender==0?++dsHost:++dsPlayer,revision=damageGame.Revision,action=action,actor=actor,x=x,y=y,target=target,choice=choice,species=species},out _);
  Check(D(7,"hero",choice:"mago",species:"humano") && D(0,"monster",x:2,y:1,choice:"goblin") && D(0,"begin") && D(0,"combat"),"prepara dano flutuante visível");
  var damageState=damageGame.View(0,true); int dh=damageState.actors.Find(z=>!z.monster).id, dm=damageState.actors.Find(z=>z.monster).id;
  Check(D(7,"attack",actor:dh,target:dm) && damageGame.View(7,false).damageEvents.Exists(e=>e.amount==7 && e.x==2 && e.y==1),"host envia dano causado para observador autorizado");
  Check(damageGame.View(99,false).damageEvents.Count==0,"host não envia dano de área oculta");
  var builderDice=new FixedDice(); var builder=new DungeonGame(builderDice,editorSession:true); int bs=0;
  bool Build(string action,ulong owner=0,int x=0,int y=0,int endX=0,int endY=0,int value=0,string choice="",string species="",int stroke=0) => builder.Apply(owner,owner==0,new DungeonCommand{sequence=++bs,revision=builder.Revision,action=action,x=x,y=y,endX=endX,endY=endY,value=value,choice=choice,species=species,stroke=stroke},out _);
  Check(builder.View(0,true).width==32 && builder.View(0,true).height==24 && builder.View(0,true).tiles.TrueForAll(t=>t.kind=="Empty"),"editor abre 32 por 24 casas vazias");
  Check(Build("hero",owner:1,choice:"ranger",species:"elfo") && Build("hero",owner:2,choice:"mago",species:"anão"),"jogadores escolhem ficha no lobby");
  Check(!Build("hero",choice:"guerreiro",species:"humano"),"Mestre não cria personagem no editor");
  var lobby=builder.View(1,false);
  Check(lobby.tiles.Count==0 && lobby.spawns.Count==0 && lobby.actors.Count==1 && lobby.actors[0].x==-1 && lobby.history.Count==0,"lobby não recebe mapa, entrada ou ficha alheia");
  Check(!Build("floorarea",owner:1,x:4,y:4,endX:8,endY:8) && !Build("begin",owner:1),"jogador não edita nem libera aventura");
  Check(Build("floorarea",x:20,y:18,endX:14,endY:12) && builder.View(0,true).tiles.Find(t=>t.x==20 && t.y==18).kind=="Floor","área invertida cria sala além dos limites antigos");
  Check(!Build("tile",x:16,y:14,choice:"ClosedDoor"),"porta não pode ser colocada em piso sem parede");
  Check(Build("tile",x:16,y:14,choice:"Wall") && Build("tile",x:16,y:14,choice:"ClosedDoor"),"porta substitui parede existente");
  Check(Build("floorarea",x:14,y:12,endX:20,endY:18) && builder.View(0,true).tiles.Find(t=>t.x==16 && t.y==14).kind=="ClosedDoor","pintura por área preserva porta e parede");
  Check(Build("erase",x:16,y:14) && builder.View(0,true).tiles.Find(t=>t.x==16 && t.y==14).kind=="Wall","borracha remove porta e preserva parede");
  Check(Build("undo") && builder.View(0,true).tiles.Find(t=>t.x==16 && t.y==14).kind=="ClosedDoor","desfazer restaura porta");
  Check(Build("monster",x:18,y:17,choice:"goblin") && !Build("monster",x:18,y:17,choice:"lobo") && !Build("monster",x:2,y:2,choice:"lobo"),"entidades exigem piso livre e não sobrepõem");
  Check(Build("erase",x:18,y:17) && builder.View(0,true).tiles.Find(t=>t.x==18 && t.y==17).kind=="Floor" && !builder.View(0,true).actors.Exists(a=>a.monster),"borracha apaga entidade sem remover piso");
  Check(Build("undo") && builder.View(0,true).actors.Exists(a=>a.monster),"desfazer restaura entidade");
  Check(Build("tile",x:19,y:12,choice:"Wall",stroke:777) && Build("tile",x:20,y:12,choice:"Wall",stroke:777) && Build("undo") && builder.View(0,true).tiles.Find(t=>t.x==19 && t.y==12).kind=="Floor" && builder.View(0,true).tiles.Find(t=>t.x==20 && t.y==12).kind=="Floor","desfazer restaura todo o arraste");
  Check(!Build("begin"),"aventura espera entradas suficientes");
  Check(Build("spawn",x:15,y:13,value:0) && !Build("spawn",x:15,y:13,value:1) && Build("spawn",x:15,y:14,value:1),"Mestre define entradas distintas");
  Check(!Build("tile",x:15,y:13,choice:"Wall") && !Build("monster",x:15,y:13,choice:"lobo"),"entrada não pode ser bloqueada por parede ou entidade");
  Check(builder.View(0,true).history.Count==0 && builder.View(0,true).round==0 && builder.View(0,true).turnId==0 && builderDice.Calls==0,"preparação não produz histórico, turnos ou rolagens");
  Check(Build("begin"),"Mestre libera aventura preparada");
  var released=builder.View(1,false); var releasedHero=released.actors.Find(a=>a.owner==1 && !a.monster);
  Check(released.phase=="exploração" && released.tiles.Count>0 && releasedHero.x==15 && releasedHero.y==13,"jogador entra no spawn somente após liberação");
  var extendedPath=PathPreview.Path(released,releasedHero,6,17,13);
  Check(extendedPath!=null && PathPreview.Encode(extendedPath,released.width).EndsWith("17,13"),"caminho usa largura real do mapa ampliado");
  Check(!Build("floorarea",x:0,y:0,endX:2,endY:2) && !Build("erase",x:18,y:17) && !Build("spawn",x:19,y:17),"edição bloqueada após início");
  var secure=new SecureDice(); for(int i=0;i<10000;i++) {int r=secure.Roll(6); if(r<1 || r>6) throw new Exception("dado fora do intervalo");}
  Check(true,"10 mil dados dentro do intervalo");
  Console.WriteLine($"{checks} verificações aprovadas.");
 }
}
