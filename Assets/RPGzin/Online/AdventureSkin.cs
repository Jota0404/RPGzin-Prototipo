using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGzin.Online
{
    sealed class AdventureSkin : IDisposable
    {
        static readonly Color Ink = new Color32(54, 30, 22, 255);
        static readonly Color Ivory = new Color32(255, 239, 207, 255);
        static readonly Color Gold = new Color32(255, 205, 111, 255);
        readonly List<Texture2D> textures = new List<Texture2D>();
        readonly Texture2D wood, parchment, selectedParchment;
        readonly GUIStyle heading, cardTitle, cardBody;
        public GUISkin Skin { get; }

        public AdventureSkin(GUISkin source)
        {
            Skin = UnityEngine.Object.Instantiate(source);
            wood = MakeTexture(192, 112, (x, y) => Wood(x, y, new Color32(75, 36, 24, 255)));
            var frame = Frame(new Color32(89, 43, 28, 255), new Color32(177, 117, 55, 255), true);
            var button = Frame(new Color32(115, 55, 29, 255), new Color32(203, 147, 75, 255), true);
            var hover = Frame(new Color32(147, 75, 38, 255), Gold, true);
            var active = Frame(new Color32(100, 49, 23, 255), new Color32(255, 225, 144, 255), true);
            parchment = Frame(new Color32(225, 172, 106, 255), new Color32(170, 98, 49, 255), false);
            selectedParchment = Frame(new Color32(249, 199, 126, 255), Gold, false);
            Apply(Skin.box, frame, frame, frame, Ivory);
            Apply(Skin.button, button, hover, active, Ivory);
            Skin.button.fontStyle = FontStyle.Bold;
            Skin.button.fontSize = 14;
            Skin.button.padding = new RectOffset(10, 10, 5, 5);
            Apply(Skin.textField, parchment, selectedParchment, selectedParchment, Ink);
            Skin.textField.fontSize = 16;
            Skin.textField.padding = new RectOffset(10, 10, 8, 8);
            Skin.settings.cursorColor = Ink;
            Skin.label.fontSize = 15;
            Skin.label.normal.textColor = Ivory;
            Skin.label.wordWrap = true;
            Skin.toggle.normal.textColor = Ivory;
            Skin.toggle.hover.textColor = Gold;
            heading = new GUIStyle(Skin.label) {
                font = Resources.Load<Font>("Visual/interface/Titulo"),
                fontSize = 22, fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Gold }
            };
            cardTitle = new GUIStyle(Skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Ink } };
            cardBody = new GUIStyle(Skin.label) { fontSize = 16, normal = { textColor = Ink } };
        }

        static void Apply(GUIStyle style, Texture2D normal, Texture2D hover, Texture2D active, Color text)
        {
            style.border = new RectOffset(8, 8, 8, 8);
            Set(style.normal, normal, text);
            Set(style.hover, hover, text);
            Set(style.focused, hover, text);
            Set(style.active, active, text);
            Set(style.onNormal, active, text);
            Set(style.onHover, active, text);
            Set(style.onFocused, active, text);
            Set(style.onActive, active, text);
        }

        static void Set(GUIStyleState state, Texture2D texture, Color text)
        {
            state.background = texture;
            state.textColor = text;
        }

        public void Backdrop(Rect rect)
        {
            GUI.DrawTexture(rect, wood, ScaleMode.StretchToFill);
        }

        public void Title(Rect rect, string value)
        {
            var tint = GUI.color;
            GUI.color = new Color(.18f, .055f, .026f);
            GUI.Label(new Rect(rect.x, rect.y + 3, rect.width, rect.height), value, heading);
            GUI.color = tint;
            GUI.Label(rect, value, heading);
        }

        public bool Card(Rect rect, string title, Texture2D art, string story, string role, bool selected)
        {
            bool pressed = GUI.Button(rect, new GUIContent("", title), GUIStyle.none);
            if (Event.current.type != EventType.Repaint) return pressed;
            GUI.DrawTexture(rect, selected || rect.Contains(Event.current.mousePosition) ? selectedParchment : parchment);
            if (art != null) GUI.DrawTexture(new Rect(rect.center.x - 58, rect.y + 12, 116, 116), art, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(rect.x + 10, rect.y + 128, rect.width - 20, 32), (selected ? "✓  " : "") + title, cardTitle);
            GUI.Label(new Rect(rect.x + 22, rect.y + 170, rect.width - 44, 57), story, cardBody);
            GUI.Label(new Rect(rect.x + 22, rect.y + 238, rect.width - 44, rect.height - 245), role, cardBody);
            return pressed;
        }

        Texture2D Frame(Color fill, Color trim, bool grain)
        {
            return MakeTexture(40, 28, (x, y) => {
                int horizontal = Mathf.Min(x, 39 - x), vertical = Mathf.Min(y, 27 - y);
                int edge = Mathf.Min(horizontal, vertical);
                if (horizontal + vertical < 3) return Color.clear;
                if (edge == 0) return Ink;
                if (edge == 1 || (horizontal == 5 && vertical == 5)) return trim;
                if (edge == 2) return Color.Lerp(trim, Ink, y < 14 ? .62f : .28f);
                if (edge == 3) return Ink;
                return grain ? Wood(x, y, fill) : Shade(fill, 0.95f + Noise(x, y) * 0.09f);
            });
        }

        static Color Wood(int x, int y, Color color)
        {
            int line = y % 18;
            if (line == 0) return Shade(color, .47f);
            if (line == 1) return Shade(color, 1.2f);
            float streak = Noise(x / 13, (y + x / 20) % 18);
            return Shade(color, .82f + streak * .32f + Noise(x, y) * .1f);
        }

        static Color Shade(Color color, float light) => new Color(color.r * light, color.g * light, color.b * light, color.a);

        static float Noise(int x, int y) => ((x * 47 + y * 149 + x * y * 31) & 255) / 255f;

        Texture2D MakeTexture(int width, int height, Func<int, int, Color> paint)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    texture.SetPixel(x, y, paint(x, y));
            texture.Apply();
            textures.Add(texture);
            return texture;
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(Skin);
            foreach (var texture in textures) UnityEngine.Object.Destroy(texture);
        }
    }
}
