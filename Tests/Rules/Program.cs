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
  var secure=new SecureDice(); for(int i=0;i<10000;i++) {int r=secure.Roll(6); if(r<1 || r>6) throw new Exception("dado fora do intervalo");}
  Check(true,"10 mil dados dentro do intervalo");
  Console.WriteLine($"{checks} verificações aprovadas.");
 }
}
