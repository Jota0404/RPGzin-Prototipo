using System;
using System.Collections.Generic;
namespace RPGzin.Core
{
    public static class GridStroke
    {
        // Inclui a casa inicial; pontos consecutivos não saltam casas.
        public static List<(int x,int y)> Cells(int x0,int y0,int x1,int y1)
        {
            var cells=new List<(int x,int y)>(); int steps=Math.Max(Math.Abs(x1-x0),Math.Abs(y1-y0));
            if(steps==0) { cells.Add((x0,y0)); return cells; }
            for(int i=0;i<=steps;i++) { int x=x0+(int)Math.Round((x1-x0)*i/(double)steps),y=y0+(int)Math.Round((y1-y0)*i/(double)steps); if(cells.Count==0 || cells[cells.Count-1]!=(x,y)) cells.Add((x,y)); }
            return cells;
        }
    }
}
