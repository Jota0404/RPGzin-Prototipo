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
        readonly Texture2D wood, parchment, selectedParchment, portraitAtlas;
        readonly Font bodyFont, boldFont, italicFont, logoFont;
        readonly FontStyle boldStyle, italicStyle;
        readonly GUIStyle heading, logoHeading, cardTitle, cardBody;
        readonly GUIStyle lobbyHeading, lobbySubtitle, lobbyCardTitle, lobbyStory, lobbyStats, lobbyHint, lobbyButton;
        readonly GUIStyle lobbyCardNormal, lobbyCardSelected, lobbyPanel;
        public GUISkin Skin { get; }

        static Font LoadFont(string path)
        {
            var font = Resources.Load<Font>(path);
            if (font == null)
                Debug.LogWarning("[RPGzin] Fonte não encontrada: Assets/RPGzin/Resources/" + path + ".ttf. Usando a fonte padrão.");
            return font;
        }

        public AdventureSkin(GUISkin source)
        {
            Skin = UnityEngine.Object.Instantiate(source);

            // Fontes: Alegreya (OFL) nos textos; Press Start 2P (Titulo.ttf) só no logotipo.
            // Se uma fonte faltar, cai na fonte padrão e usa negrito/itálico sintéticos.
            var regular = LoadFont("UI/static/Alegreya-Regular");
            var bold = LoadFont("UI/static/Alegreya-Bold");
            var italic = LoadFont("UI/static/Alegreya-Italic");
            var logo = LoadFont("Visual/interface/Titulo");
            bodyFont = regular != null ? regular : source.label.font;
            boldFont = bold != null ? bold : bodyFont;
            italicFont = italic != null ? italic : bodyFont;
            logoFont = logo != null ? logo : boldFont;
            boldStyle = bold != null ? FontStyle.Normal : FontStyle.Bold;
            italicStyle = italic != null ? FontStyle.Normal : FontStyle.Italic;

            // Atlas 3x3 com os retratos em alta resolução (linhas: mago, guerreiro, arqueiro; colunas: humano, elfo, anão).
            portraitAtlas = Resources.Load<Texture2D>("Visual/elenco-origem");
            if (portraitAtlas == null)
                Debug.LogError("[RPGzin] Atlas Visual/elenco-origem não encontrado em Resources. Os cartões usarão o sprite pequeno.");
            else
                Debug.Log("[RPGzin] Atlas de retratos: " + portraitAtlas.width + "x" + portraitAtlas.height
                    + " | Célula: " + (portraitAtlas.width / 3f).ToString("F2") + "x" + (portraitAtlas.height / 3f).ToString("F2")
                    + " | Proporção: " + ((portraitAtlas.width / 3f) / (portraitAtlas.height / 3f)).ToString("F4") + ":1");

            wood = MakeTexture(192, 112, (x, y) => Wood(x, y, new Color32(75, 36, 24, 255)));
            var frame = Frame(new Color32(89, 43, 28, 255), new Color32(177, 117, 55, 255), true);
            var button = Frame(new Color32(115, 55, 29, 255), new Color32(203, 147, 75, 255), true);
            var hover = Frame(new Color32(147, 75, 38, 255), Gold, true);
            var active = Frame(new Color32(100, 49, 23, 255), new Color32(255, 225, 144, 255), true);
            parchment = Frame(new Color32(225, 172, 106, 255), new Color32(170, 98, 49, 255), false);
            selectedParchment = Frame(new Color32(249, 199, 126, 255), Gold, false);
            Apply(Skin.box, frame, frame, frame, Ivory);
            Apply(Skin.button, button, hover, active, Ivory);
            Skin.button.font = boldFont;
            Skin.button.fontStyle = boldStyle;
            Skin.button.fontSize = 14;
            Skin.button.padding = new RectOffset(10, 10, 5, 5);
            Apply(Skin.textField, parchment, selectedParchment, selectedParchment, Ink);
            Skin.textField.font = bodyFont;
            Skin.textField.fontSize = 16;
            Skin.textField.padding = new RectOffset(10, 10, 8, 8);
            Skin.settings.cursorColor = Ink;
            Skin.label.font = bodyFont;
            Skin.label.fontSize = 15;
            Skin.label.normal.textColor = Ivory;
            Skin.label.wordWrap = true;
            Skin.toggle.normal.textColor = Ivory;
            Skin.toggle.hover.textColor = Gold;

            // Títulos gerais (Alegreya Bold) e logotipo (Press Start 2P).
            heading = new GUIStyle(Skin.label) {
                font = boldFont, fontSize = 22, fontStyle = boldStyle,
                alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Gold }
            };
            logoHeading = new GUIStyle(Skin.label) {
                font = logoFont, fontSize = 22, fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Gold }
            };
            cardTitle = new GUIStyle(Skin.label) { font = boldFont, fontSize = 22, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, normal = { textColor = Ink } };
            cardBody = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 16, normal = { textColor = Ink } };

            // Estilos exclusivos do lobby (tela de seleção de raça e classe).
            lobbyHeading = new GUIStyle(Skin.label) { font = boldFont, fontSize = 36, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ivory } };
            lobbySubtitle = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 25, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ivory } };
            lobbyCardTitle = new GUIStyle(Skin.label) { font = boldFont, fontSize = 25, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ink } };
            lobbyStory = new GUIStyle(Skin.label) { font = italicFont, fontSize = 21, fontStyle = italicStyle, wordWrap = true, normal = { textColor = Ink } };
            lobbyStats = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 20, wordWrap = true, alignment = TextAnchor.MiddleLeft, normal = { textColor = Ink } };
            lobbyHint = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 20, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ivory } };
            lobbyButton = new GUIStyle(Skin.button) { fontSize = 24 };

            // Molduras do lobby: borda de 8 px (Apply) para o 9-slice não esticar os cantos.
            lobbyCardNormal = new GUIStyle(Skin.box);
            Apply(lobbyCardNormal, parchment, selectedParchment, selectedParchment, Ink);
            lobbyCardSelected = new GUIStyle(Skin.box);
            Apply(lobbyCardSelected, selectedParchment, selectedParchment, selectedParchment, Ink);
            lobbyPanel = new GUIStyle(Skin.box);
            Apply(lobbyPanel, parchment, parchment, parchment, Ink);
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

        // Títulos gerais da interface (Alegreya Bold).
        public void Title(Rect rect, string value) => DrawRaisedTitle(rect, value, heading);

        // Somente o logotipo do menu principal (Press Start 2P).
        public void LogoTitle(Rect rect, string value) => DrawRaisedTitle(rect, value, logoHeading);

        static void DrawRaisedTitle(Rect rect, string value, GUIStyle style)
        {
            var tint = GUI.color;
            GUI.color = new Color(.18f, .055f, .026f);
            GUI.Label(new Rect(rect.x, rect.y + 3, rect.width, rect.height), value, style);
            GUI.color = tint;
            GUI.Label(rect, value, style);
        }

        public void LobbyTitle(Rect rect, string value) => GUI.Label(rect, value, lobbyHeading);

        public void LobbySubtitle(Rect rect, string value) => GUI.Label(rect, value, lobbySubtitle);

        public void LobbyHint(Rect rect, string value) => GUI.Label(rect, value, lobbyHint);

        public bool LobbyButton(Rect rect, string label) => GUI.Button(rect, label, lobbyButton);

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

        // classIndex: 0 = Guerreiro, 1 = Mago, 2 = Arqueiro.
        // raceIndex (coluna do atlas): 0 = Humano, 1 = Elfo, 2 = Anão.
        // fallbackArt: sprite pequeno usado se o atlas não carregar.
        public bool LobbyCard(Rect rect, string title, int classIndex, int raceIndex, bool selected, Texture2D fallbackArt = null)
        {
            bool pressed = GUI.Button(rect, new GUIContent("", title), GUIStyle.none);
            if (Event.current.type != EventType.Repaint) return pressed;

            // Moldura via GUIStyle com border: os cantos não esticam.
            GUI.Box(rect, GUIContent.none, selected ? lobbyCardSelected : lobbyCardNormal);

            var portraitBounds = new Rect(rect.x + 25, rect.y + 20, rect.width - 50, 225);
            if (portraitAtlas != null)
            {
                int row = PortraitRow(classIndex);
                int column = Mathf.Clamp(raceIndex, 0, 2);
                float aspect = (portraitAtlas.width / 3f) / (portraitAtlas.height / 3f);
                var portraitRect = FitAspect(portraitBounds, aspect);

                // Recuo de meio texel em cada borda para não puxar pixels da célula vizinha.
                float halfX = 0.5f / portraitAtlas.width, halfY = 0.5f / portraitAtlas.height;
                int rowFromBottom = 2 - row; // UV do Unity começa embaixo
                var uv = new Rect(column / 3f + halfX, rowFromBottom / 3f + halfY, 1f / 3f - 2f * halfX, 1f / 3f - 2f * halfY);
                GUI.DrawTextureWithTexCoords(portraitRect, portraitAtlas, uv, true);
            }
            else if (fallbackArt != null)
            {
                GUI.DrawTexture(portraitBounds, fallbackArt, ScaleMode.ScaleToFit);
            }

            GUI.Label(new Rect(rect.x + 8, rect.y + 258, rect.width - 16, 42), title, lobbyCardTitle);
            return pressed;
        }

        // Linhas do atlas: 0 = mago, 1 = guerreiro, 2 = arqueiro.
        static int PortraitRow(int classIndex)
        {
            switch (classIndex)
            {
                case 0: return 1; // Guerreiro
                case 1: return 0; // Mago
                case 2: return 2; // Arqueiro
                default: return 1;
            }
        }

        static Rect FitAspect(Rect bounds, float aspect)
        {
            if (aspect <= 0f) return bounds;
            float width, height;
            if (bounds.width / bounds.height > aspect) { height = bounds.height; width = height * aspect; }
            else { width = bounds.width; height = width / aspect; }
            return new Rect(bounds.center.x - width / 2f, bounds.center.y - height / 2f, width, height);
        }

        public void LobbyDescription(Rect rect, string title, string story, string[] stats)
        {
            GUI.Box(rect, GUIContent.none, lobbyPanel);

            // Coluna da narrativa.
            GUI.Label(new Rect(rect.x + 32, rect.y + 16, 370, 38), title, cardTitle);
            var storyRect = new Rect(rect.x + 32, rect.y + 57, 370, rect.height - 72);
            var storyStyle = new GUIStyle(lobbyStory);
            while (storyStyle.CalcHeight(new GUIContent(story), storyRect.width) > storyRect.height && storyStyle.fontSize > 15)
                storyStyle.fontSize--;
            GUI.Label(storyRect, story, storyStyle);

            // Separador marrom entre as colunas.
            var tint = GUI.color;
            GUI.color = new Color32(54, 30, 22, 235);
            GUI.DrawTexture(new Rect(rect.x + 425, rect.y + 22, 2, rect.height - 44), Texture2D.whiteTexture);
            GUI.color = tint;

            if (stats == null || stats.Length == 0) return;

            // Coluna das características: altura real de cada linha (sem altura fixa).
            float x = rect.x + 460, width = rect.width - 488;
            float top = rect.y + 15, available = rect.height - 30;
            const float gap = 3f;
            var statsStyle = new GUIStyle(lobbyStats);
            var heights = new float[stats.Length];
            float total;
            while (true)
            {
                total = 0f;
                for (int i = 0; i < stats.Length; i++)
                {
                    heights[i] = statsStyle.CalcHeight(new GUIContent(stats[i]), width);
                    total += heights[i] + (i < stats.Length - 1 ? gap : 0f);
                }
                if (total <= available || statsStyle.fontSize <= 12) break;
                statsStyle.fontSize--;
            }
            float y = top + Mathf.Max(0f, (available - total) / 2f);
            for (int i = 0; i < stats.Length; i++)
            {
                GUI.Label(new Rect(x, y, width, heights[i]), stats[i], statsStyle);
                y += heights[i] + gap;
            }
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