using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace RPGzin.Core
{
    [Serializable] public sealed class EncounterState
    {
        public int revision, x = 1, y = 5, turn = 1, steps = 3, spell;
        public bool combat, cast;
        public int[] hp = {12, 12};
        public int targetX = -1, targetY = -1, fromX, fromY, dieA, dieB;
        public string result = "Aguardando o primeiro lançamento.", adjustment = "";
        public List<string> history = new List<string>();
    }
    [Serializable] public sealed class Command
    {
        public int sequence, revision, x, y, index, delta;
        public string action;
    }
    public interface IDice { int Roll(int sides); }
    public sealed class SecureDice : IDice
    {
        public int Roll(int sides) => RandomNumberGenerator.GetInt32(1, sides + 1);
    }
    public sealed class Encounter
    {
        public EncounterState State { get; private set; } = new EncounterState();
        readonly IDice dice;
        readonly Dictionary<ulong, int> sequences = new Dictionary<ulong, int>();
        public Encounter(IDice dice = null) { this.dice = dice ?? new SecureDice(); }
        public static bool Inside(int x, int y) => x >= 0 && y >= 0 && x < 8 && y < 8;
        public static int GoblinX(int i) => i == 0 ? 5 : 6;
        public static int GoblinY(int i) => i == 0 ? 2 : 3;
        public static bool Occupied(EncounterState s, int x, int y) =>
            (s.hp[0] > 0 && x == 5 && y == 2) || (s.hp[1] > 0 && x == 6 && y == 3);
        public static int Distance(EncounterState s, int x, int y)
        {
            if (!Inside(x,y) || Occupied(s,x,y)) return -1;
            var distance = new int[64]; Array.Fill(distance,-1);
            var queue = new Queue<int>(); int start=s.x+s.y*8; queue.Enqueue(start); distance[start]=0;
            int[] dx={1,-1,0,0}, dy={0,0,1,-1};
            while(queue.Count>0)
            {
                int a=queue.Dequeue(); if(a==x+y*8) return distance[a];
                for(int i=0;i<4;i++)
                {
                    int nx=a%8+dx[i], ny=a/8+dy[i], n=nx+ny*8;
                    if(!Inside(nx,ny) || Occupied(s,nx,ny) || distance[n]>=0) continue;
                    distance[n]=distance[a]+1; queue.Enqueue(n);
                }
            }
            return -1;
        }
        public bool Apply(ulong sender, bool master, bool controlsHero, Command c, out string error)
        {
            error="";
            if(c==null || c.sequence<=0) { error="Pedido inválido."; return false; }
            if(sequences.TryGetValue(sender,out int previous) && c.sequence<=previous) { error="Pedido já processado."; return false; }
            sequences[sender]=c.sequence;
            var s=State;
            if(c.revision!=s.revision) { error="A mesa mudou; tente novamente."; return false; }
            bool masterAction=c.action=="start" || c.action=="reset" || c.action=="hp";
            if(masterAction ? !master : !master && !controlsHero) { error="Você não controla esta ação."; return false; }
            switch(c.action)
            {
                case "start": if(s.combat) return Reject(out error); s.combat=true; Log("Mestre iniciou o encontro."); break;
                case "move":
                    int d=Distance(s,c.x,c.y);
                    if(d<=0 || (s.combat && d>s.steps)) return Reject(out error);
                    s.x=c.x; s.y=c.y; if(s.combat) s.steps-=d;
                    Log($"Mago moveu para ({c.x+1}, {c.y+1})."); break;
                case "cast":
                    if(!s.combat || s.cast || !Inside(c.x,c.y) || Math.Abs(s.x-c.x)+Math.Abs(s.y-c.y)>4) return Reject(out error);
                    s.cast=true; s.fromX=s.x; s.fromY=s.y; s.targetX=c.x; s.targetY=c.y;
                    s.dieA=dice.Roll(6); s.dieB=dice.Roll(6); s.spell++;
                    string targets="";
                    for(int i=0;i<2;i++) if(s.hp[i]>0 && Math.Abs(GoblinX(i)-c.x)<=1 && Math.Abs(GoblinY(i)-c.y)<=1)
                    { s.hp[i]=Math.Max(0,s.hp[i]-s.dieA-s.dieB); targets+=(targets.Length==0?"":" e ")+(i==0?"Goblin A":"Goblin B"); }
                    s.result=$"Bola de Fogo · {s.dieA} + {s.dieB} = {s.dieA+s.dieB} de dano\n"+(targets.Length==0?"Nenhum goblin atingido.":targets);
                    s.adjustment=""; Log(s.result); break;
                case "turn": if(!s.combat) return Reject(out error); s.turn++; s.steps=3; s.cast=false; Log($"Turno {s.turn}."); break;
                case "hp":
                    if(c.index<0 || c.index>1 || (c.delta!=1 && c.delta!=-1)) return Reject(out error);
                    int hp=Math.Clamp(s.hp[c.index]+c.delta,0,12);
                    if(hp==s.hp[c.index] || (hp>0 && s.x==GoblinX(c.index) && s.y==GoblinY(c.index))) return Reject(out error);
                    s.adjustment=$"Mestre · Goblin {(c.index==0?"A":"B")}: {s.hp[c.index]} → {hp} PV";
                    s.hp[c.index]=hp; Log(s.adjustment); break;
                case "reset": State=new EncounterState {revision=s.revision}; Log("Mestre reiniciou a demo."); break;
                default: return Reject(out error);
            }
            State.revision++; return true;
        }
        public void Record(string message) { Log(message); State.revision++; }
        void Log(string message) { State.history.Add(message); if(State.history.Count>40) State.history.RemoveAt(0); }
        static bool Reject(out string error) { error="Ação fora das regras do encontro."; return false; }
    }
}
