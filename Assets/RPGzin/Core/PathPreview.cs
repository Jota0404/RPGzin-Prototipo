using System;
using System.Collections.Generic;
namespace RPGzin.Core
{
    // Só usa o estado já filtrado entregue ao participante.
    public static class PathPreview
    {
        static bool Open(DungeonState s,int x,int y)
        {
            var t=s.tiles.Find(z=>z.x==x && z.y==y);
            return t!=null && (t.kind=="Floor" || t.kind=="OpenDoor") && !s.actors.Exists(a=>a.x==x && a.y==y && a.hp>0);
        }
        public static Dictionary<int,int> Reachable(DungeonState s,DungeonActor actor,int steps)
        {
            var result=new Dictionary<int,int>(); if(s==null || actor==null || steps<1) return result;
            int start=actor.y*s.width+actor.x; result[start]=-1;
            var queue=new Queue<int>(); queue.Enqueue(start); var distance=new Dictionary<int,int>{{start,0}};
            while(queue.Count>0)
            {
                int current=queue.Dequeue(), x=current%s.width, y=current/s.width;
                if(distance[current]>=steps) continue;
                for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++)
                {
                    if(dx==0 && dy==0) continue; int nx=x+dx,ny=y+dy;
                    if(nx<0 || ny<0 || nx>=s.width || ny>=s.height || !Open(s,nx,ny)) continue;
                    if(dx!=0 && dy!=0 && (!OpenTerrain(s,x+dx,y) || !OpenTerrain(s,x,y+dy))) continue;
                    int next=ny*s.width+nx; if(result.ContainsKey(next)) continue;
                    result[next]=current; distance[next]=distance[current]+1; queue.Enqueue(next);
                }
            }
            result.Remove(start); return result;
        }
        static bool OpenTerrain(DungeonState s,int x,int y) { var t=s.tiles.Find(z=>z.x==x && z.y==y); return t!=null && (t.kind=="Floor" || t.kind=="OpenDoor"); }
        // A direção faz parte do estado: escolher apenas um pai por casa pode
        // descartar uma rota de mesmo custo que termina com menos curvas.
        public static List<int> Path(DungeonState s,DungeonActor actor,int steps,int x,int y)
        {
            if(s==null || actor==null || steps<1 || x<0 || y<0 || x>=s.width || y>=s.height) return null;
            int size=s.width*s.height, start=actor.y*s.width+actor.x, end=y*s.width+x;
            if(start<0 || start>=size || end==start) return null;
            int states=size*9; var distance=new int[states]; var turns=new int[states]; var diagonals=new int[states]; var previous=new int[states];
            for(int i=0;i<states;i++) { distance[i]=int.MaxValue; turns[i]=int.MaxValue; diagonals[i]=int.MaxValue; previous[i]=-1; }
            int initial=start*9+8; distance[initial]=turns[initial]=diagonals[initial]=0;
            var queue=new Queue<int>(); queue.Enqueue(initial);
            while(queue.Count>0)
            {
                int state=queue.Dequeue(), cell=state/9, direction=state%9, cx=cell%s.width, cy=cell/s.width;
                if(distance[state]>=steps) continue;
                int nextDirection=0;
                for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++)
                {
                    if(dx==0 && dy==0) continue;
                    int d=nextDirection++, nx=cx+dx, ny=cy+dy;
                    if(nx<0 || ny<0 || nx>=s.width || ny>=s.height || !Open(s,nx,ny)) continue;
                    if(dx!=0 && dy!=0 && (!OpenTerrain(s,cx+dx,cy) || !OpenTerrain(s,cx,cy+dy))) continue;
                    int next=(ny*s.width+nx)*9+d, cost=distance[state]+1;
                    int bends=turns[state]+(direction!=8 && direction!=d?1:0), diagonal=diagonals[state]+(dx!=0 && dy!=0?1:0);
                    if(cost>distance[next] || (cost==distance[next] && (bends>turns[next] || (bends==turns[next] && diagonal>=diagonals[next])))) continue;
                    distance[next]=cost; turns[next]=bends; diagonals[next]=diagonal; previous[next]=state; queue.Enqueue(next);
                }
            }
            int best=-1;
            for(int d=0;d<8;d++) { int state=end*9+d; if(distance[state]==int.MaxValue) continue;
                if(best<0 || distance[state]<distance[best] || (distance[state]==distance[best] && (turns[state]<turns[best] || (turns[state]==turns[best] && diagonals[state]<diagonals[best])))) best=state; }
            if(best<0) return null;
            var path=new List<int>(); while(best!=initial) { path.Add(best/9); best=previous[best]; } path.Reverse(); return path;
        }
        public static string Encode(List<int> path,int width=DungeonGame.Width) => string.Join(";",path.ConvertAll(z=>(z%width)+","+(z/width)));
    }
}
