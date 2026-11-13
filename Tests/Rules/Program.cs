using System;
using RPGzin.Core;
class FixedDice : IDice { public int Calls; public int Roll(int sides) { Calls++; return Calls%2==1?3:4; } }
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
  var secure=new SecureDice(); for(int i=0;i<10000;i++) {int r=secure.Roll(6); if(r<1 || r>6) throw new Exception("dado fora do intervalo");}
  Check(true,"10 mil dados dentro do intervalo");
  Console.WriteLine($"{checks} verificações aprovadas.");
 }
}
