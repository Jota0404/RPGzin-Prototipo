using System;
using System.Collections.Generic;
using RPGzin.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGzin.Online
{
    sealed class DungeonScenery : IDisposable
    {
        readonly List<Texture2D> textures = new List<Texture2D>();
        readonly Texture2D[] floors = new Texture2D[4];
        readonly Texture2D masonry, cap, closedDoor, openDoor, lockedDoor, jamb, lintel;
        static readonly Color Mortar = new Color32(45, 34, 57, 255);
        const float JambWidth = 5.2f / 32f;
        const float WallHeight = 33f;

        public DungeonScenery()
        {
            for (int i = 0; i < floors.Length; i++) {
                int variation = i;
                floors[i] = Texture((x, y) => FloorPixel(x, y, variation));
            }
            masonry = Texture(StonePixel);
            cap = Texture((x, y) => {
                var stone = StonePixel(x, y);
                return Color.Lerp(stone, new Color32(160, 135, 176, 255), .28f);
            });
            closedDoor = Texture((x, y) => DoorPixel(x, y, false, false));
            openDoor = Texture((x, y) => DoorPixel(x, y, false, true));
            lockedDoor = Texture((x, y) => DoorPixel(x, y, true, false));
            jamb = Texture((x, y) => Color.Lerp(StonePixel(x, y), Mortar, .52f));
            lintel = Texture((x, y) => Color.Lerp(StonePixel(x, y), Mortar, .67f));
        }

        public void Floor(int x, int y, Func<float, float, Vector2> project)
        {
            if (Event.current.type != EventType.Repaint) return;
            Quad(floors[(x * 11 + y * 7 + x * y) & 3], project(x - .5f, y - .5f),
                project(x + .5f, y - .5f), project(x - .5f, y + .5f), Color.white);
        }

        public Rect WallBounds(Vector2 center, float zoom)
        {
            return new Rect(center.x - 38 * zoom, center.y - (WallHeight + 19) * zoom, 76 * zoom, (WallHeight + 38) * zoom);
        }

        public void Wall(DungeonTile[,] cells, int x, int y, float zoom, Color tint, Func<float, float, Vector2> project)
        {
            if (Event.current.type != EventType.Repaint) return;
            string kind = cells[x, y].kind;
            bool door = kind != "Wall";
            bool open = kind == "OpenDoor";
            var facade = open ? openDoor : kind == "LockedDoor" ? lockedDoor : closedDoor;
            bool runsAlongX = CountSupports(cells, x - 1, y, x + 1, y) >= CountSupports(cells, x, y - 1, x, y + 1);
            var north = project(x - .5f, y - .5f);
            var east = project(x + .5f, y - .5f);
            var south = project(x + .5f, y + .5f);
            var west = project(x - .5f, y + .5f);
            var center = project(x, y);
            var up = new Vector2(0, -WallHeight * zoom);

            if (open) {
                // Draw the inside of the opening before the near facade. The upper stone masks the jambs.
                var start = north;
                var across = runsAlongX ? east - north : west - north;
                var through = runsAlongX ? west - north : east - north;
                var left = start + across * JambWidth;
                var right = start + across * (1 - JambWidth);
                bool leftFacesCamera = across.y > 0;
                var inner = leftFacesCamera ? left : right;
                Quad(jamb, inner + up * .77f, inner + through + up * .77f, inner, Shade(tint, .80f));
                var archLeft = start + across * .30f + up * .77f;
                var archRight = start + across * .70f + up * .77f;
                Quad(lintel, archLeft, archRight, archLeft + through, Shade(tint, .70f));
            }

            Face(north, east, center, up, !Solid(cells, x, y - 1) || (door && runsAlongX), door && runsAlongX ? facade : masonry, Shade(tint, .91f));
            Face(west, south, center, up, !Solid(cells, x, y + 1) || (door && runsAlongX), door && runsAlongX ? facade : masonry, Shade(tint, .91f));
            Face(north, west, center, up, !Solid(cells, x - 1, y) || (door && !runsAlongX), door && !runsAlongX ? facade : masonry, Shade(tint, .69f));
            Face(east, south, center, up, !Solid(cells, x + 1, y) || (door && !runsAlongX), door && !runsAlongX ? facade : masonry, Shade(tint, .69f));
            Quad(cap, north + up, east + up, west + up, tint);
        }

        static int CountSupports(DungeonTile[,] cells, int ax, int ay, int bx, int by)
        {
            return (Solid(cells, ax, ay) ? 1 : 0) + (Solid(cells, bx, by) ? 1 : 0);
        }

        static bool Solid(DungeonTile[,] cells, int x, int y)
        {
            if (x < 0 || y < 0 || x >= cells.GetLength(0) || y >= cells.GetLength(1)) return false;
            var tile = cells[x, y];
            return tile != null && tile.kind != "Empty" && tile.kind != "Floor";
        }

        static void Face(Vector2 a, Vector2 b, Vector2 center, Vector2 up, bool exposed, Texture2D texture, Color tint)
        {
            if (!exposed || (a.y + b.y) * .5f <= center.y + .001f) return;
            if (a.x > b.x) (a, b) = (b, a);
            Quad(texture, a + up, b + up, a, tint);
        }

        static void Quad(Texture2D texture, Vector2 corner, Vector2 right, Vector2 bottom, Color tint)
        {
            var matrix = GUI.matrix;
            var color = GUI.color;
            var transform = Matrix4x4.identity;
            var u = right - corner;
            var v = bottom - corner;
            transform.m00 = u.x;
            transform.m10 = u.y;
            transform.m01 = v.x;
            transform.m11 = v.y;
            transform.m03 = corner.x;
            transform.m13 = corner.y;
            GUI.matrix = matrix * transform;
            GUI.color = tint;
            GUI.DrawTexture(new Rect(0, 0, 1, 1), texture, ScaleMode.StretchToFill, true);
            GUI.color = color;
            GUI.matrix = matrix;
        }

        static Color FloorPixel(int x, int y, int variation)
        {
            int h = (x * 113 + y * 179 + x * y * 43 + variation * 59) & 255;
            bool seam = y == 0 || y == 15 || ((x + (y < 15 ? 0 : 8)) % 16 == 0);
            var color = seam ? new Color32(49, 43, 71, 255) :
                (y == 14 || y == 31 ? new Color32(117, 104, 145, 255) : new Color32(87, 76, 110, 255));
            return Shade(color, .88f + h / 950f);
        }

        static Color StonePixel(int x, int y)
        {
            int course = y / 8;
            int column = (x + (course % 2) * 5) % 11;
            if (y % 8 == 0 || column == 0) return Mortar;
            var color = y % 8 == 7 ? new Color32(148, 123, 168, 255) : new Color32(111, 86, 133, 255);
            int noise = (x * 41 + y * 67 + x * y * 17) & 63;
            return Shade(color, .84f + noise / 215f);
        }

        static Color DoorPixel(int x, int y, bool locked, bool open)
        {
            float dx = Mathf.Abs(x - 15.5f);
            float dy = Mathf.Max(0, y - 15f);
            float radius = Mathf.Sqrt(dx * dx + dy * dy);
            if (radius > 14f || y > 29) return StonePixel(x, y);
            if (radius > 10.8f) {
                bool wedge = y >= 15 ? Mathf.FloorToInt(Mathf.Atan2(dy, x - 15.5f) * 9 / Mathf.PI * 3) % 3 == 0 : y % 6 == 0;
                if (wedge) return Mortar;
                return radius < 11.8f ? new Color32(95, 73, 109, 255) : new Color32(158, 133, 172, 255);
            }
            if (open) return Color.clear;
            if (locked && x >= 12 && x <= 18 && y >= 10 && y <= 16) {
                if (y >= 15 && (x <= 13 || x >= 17)) return new Color32(245, 202, 107, 255);
                if (y <= 14) return x == 15 && y <= 12 ? Mortar : new Color32(224, 171, 74, 255);
            }
            if ((y == 5 || y == 6 || y == 16) && dx <= 9) return new Color32(75, 51, 63, 255);
            if (!locked && x >= 21 && x <= 22 && y >= 10 && y <= 12) return new Color32(210, 165, 84, 255);
            int plank = (x + 2) % 5;
            return Shade(new Color32(145, 72, 37, 255), plank == 0 ? .53f : .87f + ((x * 23 + y * 7) & 31) / 120f);
        }

        static Color Shade(Color value, float light) => new Color(value.r * light, value.g * light, value.b * light, value.a);

        Texture2D Texture(Func<int, int, Color> paint)
        {
            var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                    texture.SetPixel(x, y, paint(x, y));
            texture.Apply();
            textures.Add(texture);
            return texture;
        }

        public void Dispose()
        {
            foreach (var texture in textures) Object.Destroy(texture);
        }
    }
}
