using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    // Wire types deliberately contain no hidden cells, creatures, or private history.
    [Serializable] public sealed class VisibleCell
    {
        public int x, y;
        public string terrain;
    }
    [Serializable] public sealed class VisibleCreature
    {
        public int id, x, y;
        public string name;
        public bool ally;
    }
    [Serializable] public sealed class DungeonView
    {
        public int revision;
        public List<VisibleCell> cells = new List<VisibleCell>();
        public List<VisibleCreature> creatures = new List<VisibleCreature>();
    }
    public enum Terrain { Floor, Wall, ClosedDoor, LockedDoor, OpenDoor, Empty }
    public sealed class DungeonCreature
    {
        public int id, x, y;
        public ulong owner;
        public string name, species;
        public bool player, alive = true;
    }
    public sealed class DungeonMap
    {
        readonly Terrain[,] cells;
        public int Width { get; }
        public int Height { get; }
        public int Revision { get; private set; }
        public List<DungeonCreature> Creatures { get; } = new List<DungeonCreature>();
        public DungeonMap(int width, int height)
        {
            if (width < 1 || height < 1 || width > 128 || height > 128) throw new ArgumentOutOfRangeException();
            Width = width; Height = height; cells = new Terrain[width, height];
        }
        public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
        public Terrain Get(int x, int y) { if (!Inside(x,y)) throw new ArgumentOutOfRangeException(); return cells[x,y]; }
        public void Set(int x, int y, Terrain terrain) { if (!Inside(x,y)) throw new ArgumentOutOfRangeException(); cells[x,y] = terrain; Revision++; }
        internal Terrain[,] AuthorityTerrain() => (Terrain[,])cells.Clone();
        internal void InstallAuthorityTerrain(Terrain[,] saved, int revision)
        {
            if (saved == null || saved.GetLength(0) != Width || saved.GetLength(1) != Height || revision < 0)
                throw new System.IO.InvalidDataException("Grade autoritativa inválida.");
            Array.Copy(saved, cells, cells.Length);
            Revision = revision;
        }

        bool Blocks(int x, int y) => !Inside(x,y) || cells[x,y] == Terrain.Empty || cells[x,y] == Terrain.Wall || cells[x,y] == Terrain.ClosedDoor || cells[x,y] == Terrain.LockedDoor;

        // Supercover traversal: a ray touching a corner cannot slip between two opaque cells.
        public bool HasLineOfSight(int x0, int y0, int x1, int y1)
        {
            if (!Inside(x0,y0) || !Inside(x1,y1)) return false;
            int dx = x1-x0, dy = y1-y0, nx = Math.Abs(dx), ny = Math.Abs(dy);
            int sx = Math.Sign(dx), sy = Math.Sign(dy), x=x0, y=y0, ix=0, iy=0;
            while (ix<nx || iy<ny)
            {
                long a=(1L+2L*ix)*ny, b=(1L+2L*iy)*nx;
                if (a==b)
                {
                    if (Blocks(x+sx,y) && Blocks(x,y+sy)) return false;
                    x+=sx; y+=sy; ix++; iy++;
                }
                else if (a<b) { x+=sx; ix++; }
                else { y+=sy; iy++; }
                if (x==x1 && y==y1) return true;
                if (Blocks(x,y)) return false;
            }
            return true;
        }
        public DungeonView ViewFor(ulong owner, bool master)
        {
            var visible = new bool[Width,Height];
            if (master)
            {
                for (int y=0; y<Height; y++) for (int x=0; x<Width; x++) visible[x,y]=true;
            }
            else
            {
                foreach (var creature in Creatures)
                {
                    if (!creature.player || !creature.alive || creature.owner!=owner || !Inside(creature.x,creature.y)) continue;
                    int radius = creature.species=="anão" ? 24 : creature.species=="elfo" ? 12 : 5;
                    for (int y=0; y<Height; y++) for (int x=0; x<Width; x++)
                        if (Math.Max(Math.Abs(x-creature.x),Math.Abs(y-creature.y))<=radius && HasLineOfSight(creature.x,creature.y,x,y)) visible[x,y]=true;
                }
            }
            var view = new DungeonView { revision=Revision };
            for (int y=0; y<Height; y++) for (int x=0; x<Width; x++)
                if (visible[x,y]) view.cells.Add(new VisibleCell { x=x, y=y, terrain=cells[x,y].ToString() });
            foreach (var c in Creatures)
                if (c.alive && Inside(c.x,c.y) && visible[c.x,c.y])
                    view.creatures.Add(new VisibleCreature { id=c.id, x=c.x, y=c.y, name=c.name, ally=c.player });
            return view;
        }
    }
}
