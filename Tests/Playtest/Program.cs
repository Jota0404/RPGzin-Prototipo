using System;
using System.Linq;
using RPGzin.Core;
class SeedDice : IDice { readonly Random rng; public SeedDice(int seed){rng=new Random(seed);} public int Roll(int sides)=>rng.Next(1,sides+1); }
class Playtest
{
 static int Distance(DungeonActor a,DungeonActor b)=>Math.Max(Math.Abs(a.x-b.x),Math.Abs(a.y-b.y));
 static (bool win,bool intact,int rounds,int hp) Run(string[] classes,int seed)
 {
  var g=new DungeonGame(new SeedDice(seed)); int seq=0;
  bool Go(string act,int actor=0,int x=0,int y=0,int target=0,int value=0,string choice="") => g.Apply(0,true,new DungeonCommand{sequence=++seq,revision=g.Revision,action=act,actor=actor,x=x,y=y,target=target,value=value,choice=choice},out _);
  for(int i=0;i<classes.Length;i++) if(!g.Apply((ulong)(i+1),false,new DungeonCommand{sequence=1,revision=g.Revision,action="hero",choice=classes[i],species="humano"},out _)) throw new Exception("hero");
  for(int n=1;n<=3;n++) for(int j=0;j<(n==2 && classes.Contains("mago")?1:classes.Length);j++) if(!Go("monster",x:2+n*2,y:2+j*2,value:n,choice:n==2?"lobo":"goblin")) throw new Exception("monster");
  if(!classes.Contains("mago") && !Go("monster",x:9,y:6,value:3,choice:"lobo")) throw new Exception("boss extra");
  Go("begin"); int totalRounds=0;
  for(int room=1;room<=3;room++)
  {
   if(!g.View(0,true).actors.Any(v=>v.monster && v.hp>0)) break;
   if(!Go("combat")) return (false,false,totalRounds,0);
   room=g.View(0,true).encounters;
   for(int turn=0;turn<90;turn++)
   {
    var s=g.View(0,true); if(s.phase!="combate") { totalRounds+=s.round; break; }
    if (s.eligible.Count > 0)
    {
     int first = s.eligible[0];
     var owner = s.actors.Single(v => v.id == first).owner;
     foreach (string command in new[] { "nominate", "accept" })
      if (!g.Apply(owner,false,new DungeonCommand { actor=first, action=command, sequence=++seq + 1, revision=g.Revision },out var error))
       throw new Exception(error);
     s=g.View(0,true);
    }
    var a=s.actors.Find(v=>v.id==s.turnId); if(a==null) throw new Exception("turn");
    if(a.monster) { if(!Go("runauto",actor:a.id)) throw new Exception("auto"); continue; }
    if(a.prone) Go("stand",actor:a.id);
    s=g.View(0,true); a=s.actors.Find(v=>v.id==a.id);
    if(a.kind=="guerreiro" && a.healing>0 && a.hp<=a.maxHp-10) Go("heal",actor:a.id);
    if(a.kind=="mago" && !a.shieldReady) Go("shield",actor:a.id);
    if(a.kind=="ranger" && a.hp<=a.maxHp-12 && a.cureSlots>0) Go("cure",actor:a.id,target:a.id);
    for(int steps=0;steps<12;steps++)
    {
     s=g.View(0,true); a=s.actors.Find(v=>v.id==a.id); if(s.phase!="combate" || a.hp<=0 || s.turnId!=a.id) break;
     var enemy=s.actors.Where(v=>v.monster && v.encounter==room && v.hp>0).OrderBy(v=>Distance(a,v)).FirstOrDefault(); if(enemy==null) break;
     int d=Distance(a,enemy);
     if(a.kind=="ranger" && a.bonus && a.marks>0 && (a.markTarget==0 || !s.actors.Any(v=>v.id==a.markTarget && v.hp>0))) Go("mark",actor:a.id,target:enemy.id);
     if(a.kind=="mago" && a.action && a.fireballs>0 && d>=5 && !s.actors.Any(v=>!v.monster && v.hp>0 && (v.x-enemy.x)*(v.x-enemy.x)+(v.y-enemy.y)*(v.y-enemy.y)<=16) && Go("fireball",actor:a.id,x:enemy.x,y:enemy.y)) continue;
     if(a.kind=="mago" && a.action && a.shieldSlots>0 && Go("missiles",actor:a.id,target:enemy.id)) continue;
     if(a.attacks>0 && Go("attack",actor:a.id,target:enemy.id)) continue;
     if(a.kind=="guerreiro" && !a.action && a.surge>0 && Go("surge",actor:a.id)) continue;
     if(a.movement<=0) break;
     bool moved=false; for(int y=-1;y<=1 && !moved;y++) for(int x=-1;x<=1 && !moved;x++)
      if((x!=0 || y!=0) && Math.Max(Math.Abs(a.x+x-enemy.x),Math.Abs(a.y+y-enemy.y))<d) moved=Go("move",actor:a.id,x:a.x+x,y:a.y+y);
     if(!moved) break;
    }
    s=g.View(0,true); a=s.actors.Find(v=>v.id==a.id); if(s.phase=="combate" && s.turnId==a.id && a.hp>0) Go("turn",actor:a.id);
   }
   var after=g.View(0,true); if(after.phase=="combate" || !after.actors.Any(v=>!v.monster && v.hp>0)) return (false,false,totalRounds,0);
  }
  var end=g.View(0,true); return (true,end.actors.Where(v=>!v.monster).All(v=>v.hp>0),totalRounds,end.actors.Where(v=>!v.monster).Sum(v=>v.hp));
 }
 static void Main()
 {
  string[][] teams={new[]{"guerreiro"},new[]{"mago"},new[]{"ranger"},new[]{"guerreiro","mago"},new[]{"guerreiro","ranger"},new[]{"mago","ranger"},new[]{"guerreiro","guerreiro"},new[]{"mago","mago"},new[]{"ranger","ranger"}};
  foreach(var team in teams) { int wins=0, intact=0, rounds=0,hp=0; for(int i=1;i<=30;i++){ var r=Run(team,1000+i); if(r.win){wins++; if(r.intact) intact++; rounds+=r.rounds; hp+=r.hp;} } Console.WriteLine($"{string.Join('+',team)}: {wins}/30 vitórias; {intact}/30 equipe inteira; média rodadas {(wins>0?(double)rounds/wins:0):F1}; PV finais {(wins>0?(double)hp/wins:0):F1}"); }
 }
}
