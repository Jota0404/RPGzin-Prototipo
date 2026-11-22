using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGzin.Online
{
    sealed class AdventureSkin : IDisposable
    {
        static readonly Color Ink = new Color32(54, 30, 22, 255);
        static readonly Color Ivory = new Color32(255, 239, 207, 255);
        static readonly Color Cream = new Color32(246, 231, 193, 255);
        static readonly Color Gold = new Color32(255, 205, 111, 255);

        // Corpo sólido (em pixels da textura) de cada recorte do kit, usado para encaixar o desenho no retângulo pedido.
        static readonly Rect BodyCard = new Rect(4, 2, 304, 515);
        static readonly Rect BodyCardSelected = new Rect(32, 33, 321, 531);
        static readonly Rect BodyButton = new Rect(4, 2, 853, 241);
        static readonly Rect BodyButtonGlow = new Rect(19, 15, 853, 256);
        static readonly Rect BodyButtonDark = new Rect(4, 15, 854, 240);

        readonly List<Texture2D> textures = new List<Texture2D>();
        readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();
        readonly Dictionary<string, Texture2D> portraits = new Dictionary<string, Texture2D>();
        readonly Texture2D wood, parchment, selectedParchment;
        readonly Texture2D kitWood, kitFrame, kitBanner, kitCard, kitCardSelected, kitRibbon, kitPanel, kitButton, kitButtonGlow, kitButtonDark;
        readonly Font bodyFont, boldFont, italicFont, logoFont;
        readonly FontStyle boldStyle, italicStyle;
        readonly GUIStyle heading, logoHeading, cardTitle, cardBody;
        readonly GUIStyle lobbyHeading, lobbySubtitle, lobbyCardTitle, lobbyStory, lobbyStats, lobbyHint, lobbyButton;
        readonly GUIStyle lobbyBannerText, lobbyPanelTitle, lobbyButtonText;
        readonly GUIStyle lobbyCardNormal, lobbyCardSelected, lobbyPanel;
        public GUISkin Skin { get; }

        static Font LoadFont(string path)
        {
            var font = Resources.Load<Font>(path);
            if (font == null)
                Debug.LogWarning("[RPGzin] Fonte não encontrada: Assets/RPGzin/Resources/" + path + ".ttf. Usando a fonte padrão.");
            return font;
        }

        // Textura do kit de UI (Assets/RPGzin/Resources/UI/kit/<nome>.png). Null se faltar: o lobby cai no desenho procedural.
        static Texture2D Kit(string name)
        {
            var texture = Resources.Load<Texture2D>("UI/kit/" + name);
            if (texture == null)
                Debug.LogWarning("[RPGzin] Kit de UI: faltou Assets/RPGzin/Resources/UI/kit/" + name + ".png");
            return texture;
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

            // Kit de UI do lobby.
            kitWood = Kit("fundo-madeira");
            kitFrame = Kit("moldura-lobby");
            kitBanner = Kit("placa-lobby");
            kitCard = Kit("cartao");
            kitCardSelected = Kit("cartao-selecionado");
            kitRibbon = Kit("fita-nome");
            kitPanel = Kit("painel-descricao");
            kitButton = Kit("botao-normal");
            kitButtonGlow = Kit("botao-hover");
            kitButtonDark = Kit("botao-pressionado");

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

            // Estilos do lobby (referência de 1920x1080, como no mockup).
            lobbyHeading = new GUIStyle(Skin.label) { font = boldFont, fontSize = 36, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ivory } };
            lobbySubtitle = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 28, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Cream } };
            lobbyBannerText = new GUIStyle(Skin.label) { font = boldFont, fontSize = 48, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Cream } };
            lobbyCardTitle = new GUIStyle(Skin.label) { font = boldFont, fontSize = 28, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ink } };
            lobbyPanelTitle = new GUIStyle(Skin.label) { font = boldFont, fontSize = 32, fontStyle = boldStyle, alignment = TextAnchor.MiddleLeft, wordWrap = false, normal = { textColor = Ink } };
            lobbyStory = new GUIStyle(Skin.label) { font = italicFont, fontSize = 23, fontStyle = italicStyle, wordWrap = true, normal = { textColor = Ink } };
            lobbyStats = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 24, wordWrap = false, alignment = TextAnchor.MiddleLeft, normal = { textColor = Ink } };
            lobbyHint = new GUIStyle(Skin.label) { font = bodyFont, fontSize = 20, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ivory } };
            lobbyButton = new GUIStyle(Skin.button) { fontSize = 28 };
            lobbyButtonText = new GUIStyle(Skin.label) { font = boldFont, fontSize = 28, fontStyle = boldStyle, alignment = TextAnchor.MiddleCenter, wordWrap = false, normal = { textColor = Ivory } };

            Tint(Skin.label, Ivory);
            Tint(heading, Gold);
            Tint(logoHeading, Gold);
            Tint(cardTitle, Ink);
            Tint(cardBody, Ink);
            Tint(lobbyHeading, Ivory);
            Tint(lobbySubtitle, Cream);
            Tint(lobbyBannerText, Cream);
            Tint(lobbyCardTitle, Ink);
            Tint(lobbyPanelTitle, Ink);
            Tint(lobbyStory, Ink);
            Tint(lobbyStats, Ink);
            Tint(lobbyHint, Ivory);
            Tint(lobbyButtonText, Ivory);

            // Molduras procedurais do lobby (usadas só se o kit não estiver no projeto).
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

        // O IMGUI usa o estado "hover" quando o mouse passa sobre um label; sem isto o texto herda a cor clara do skin original.
        static void Tint(GUIStyle style, Color color)
        {
            style.normal.textColor = color;
            style.hover.textColor = color;
            style.active.textColor = color;
            style.focused.textColor = color;
            style.onNormal.textColor = color;
            style.onHover.textColor = color;
            style.onActive.textColor = color;
            style.onFocused.textColor = color;
        }

        static void Set(GUIStyleState state, Texture2D texture, Color text)
        {
            state.background = texture;
            state.textColor = text;
        }

        public void Backdrop(Rect rect)
        {
            // Tábuas do kit; o recorte lateral deixa de fora os pregos das pontas. Sem o kit, usa a madeira procedural.
            if (kitWood != null)
            {
                var tint = GUI.color;
                GUI.color = new Color(.78f, .68f, .66f, 1f);
                GUI.DrawTextureWithTexCoords(rect, kitWood, new Rect(0.05f, 0f, 0.9f, 1f), false);
                GUI.color = tint;
            }
            else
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

        static void ShadowLabel(Rect rect, string value, GUIStyle style, float offset)
        {
            var tint = GUI.color;
            GUI.color = new Color(.1f, .04f, .02f, .8f);
            GUI.Label(new Rect(rect.x + offset * .6f, rect.y + offset, rect.width, rect.height), value, style);
            GUI.color = tint;
            GUI.Label(rect, value, style);
        }

        // Encaixa o corpo sólido de uma textura do kit (body, em pixels) no retângulo target; brilho e sombra ficam para fora.
        static void DrawBody(Texture2D texture, Rect body, Rect target)
        {
            float kx = target.width / body.width, ky = target.height / body.height;
            GUI.DrawTexture(new Rect(target.x - body.x * kx, target.y - body.y * ky, texture.width * kx, texture.height * ky), texture, ScaleMode.StretchToFill, true);
        }

        Texture2D Icon(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            Texture2D texture;
            if (!icons.TryGetValue(name, out texture))
            {
                texture = Resources.Load<Texture2D>("UI/kit/icone-" + name);
                icons[name] = texture;
            }
            return texture;
        }

        public void LobbyTitle(Rect rect, string value) => GUI.Label(rect, value, lobbyHeading);

        public void LobbySubtitle(Rect rect, string value) => GUI.Label(rect, value, lobbySubtitle);

        public void LobbyHint(Rect rect, string value) => GUI.Label(rect, value, lobbyHint);

        public void LobbyFrame(Rect rect)
        {
            if (kitFrame != null) GUI.DrawTexture(rect, kitFrame, ScaleMode.StretchToFill, true);
            else GUI.Box(rect, GUIContent.none);
        }

        // Placa azul do título, sobre a borda de cima da moldura.
        public void LobbyBanner(Rect rect, string value)
        {
            if (kitBanner == null) { GUI.Label(rect, value, lobbyHeading); return; }
            GUI.DrawTexture(rect, kitBanner, ScaleMode.StretchToFill, true);
            ShadowLabel(new Rect(rect.x + 70, rect.y + 4, rect.width - 140, rect.height - 10), value, lobbyBannerText, 3f);
        }

        public bool LobbyButton(Rect rect, string label, string iconName = null, bool primary = false)
        {
            if (kitButton == null || kitButtonGlow == null || kitButtonDark == null)
                return GUI.Button(rect, label, lobbyButton);

            bool pressed = GUI.Button(rect, GUIContent.none, GUIStyle.none);
            if (Event.current.type != EventType.Repaint) return pressed;

            bool hover = rect.Contains(Event.current.mousePosition);
            if (primary) DrawBody(kitButtonGlow, BodyButtonGlow, rect);          // botão principal: brilho dourado
            else if (hover) DrawBody(kitButton, BodyButton, rect);
            else DrawBody(kitButtonDark, BodyButtonDark, rect);

            float textLeft = rect.x + 18;
            var icon = Icon(iconName);
            if (icon != null)
            {
                float size = rect.height * 0.56f;
                GUI.DrawTexture(new Rect(rect.x + 26, rect.center.y - size / 2f, size, size), icon, ScaleMode.ScaleToFit, true);
                textLeft = rect.x + 26 + size + 6;
            }
            var labelRect = new Rect(textLeft, rect.y + 2, rect.xMax - 22 - textLeft, rect.height - 6);
            var labelStyle = new GUIStyle(lobbyButtonText);
            labelStyle.fontSize = Mathf.RoundToInt(labelStyle.fontSize * Mathf.Max(1f, rect.height / 67f));
            while (labelStyle.CalcSize(new GUIContent(label)).x > labelRect.width && labelStyle.fontSize > 16)
                labelStyle.fontSize--;
            ShadowLabel(labelRect, label, labelStyle, 2f);
            return pressed;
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

        // Retratos em alta resolução (256x344, fundo transparente, pés na mesma linha):
        // Assets/RPGzin/Resources/UI/retratos/retrato_<classe>_<raça>.png (classe: guerreiro, mago, ranger; raça: humano, elfo, anao).
        Texture2D Portrait(string classKey, string raceKey)
        {
            string key = "retrato_" + classKey + "_" + raceKey.Replace('ã', 'a');
            Texture2D texture;
            if (!portraits.TryGetValue(key, out texture))
            {
                texture = Resources.Load<Texture2D>("UI/retratos/" + key);
                if (texture == null)
                    Debug.LogWarning("[RPGzin] Retrato não encontrado: Assets/RPGzin/Resources/UI/retratos/" + key + ".png");
                portraits[key] = texture;
            }
            return texture;
        }

        // classKey: guerreiro, mago ou ranger. raceKey: humano, elfo ou anão.
        // fallbackArt: sprite pequeno usado se o retrato não carregar.
        public bool LobbyCard(Rect rect, string title, string classKey, string raceKey, bool selected, Texture2D fallbackArt = null)
        {
            bool pressed = GUI.Button(rect, new GUIContent("", title), GUIStyle.none);
            if (Event.current.type != EventType.Repaint) return pressed;

            bool kit = kitCard != null && kitCardSelected != null;
            if (kit)
            {
                if (selected) DrawBody(kitCardSelected, BodyCardSelected, rect);   // moldura com brilho dourado
                else DrawBody(kitCard, BodyCard, rect);
            }
            else GUI.Box(rect, GUIContent.none, selected ? lobbyCardSelected : lobbyCardNormal);

            // Retrato: mesma escala para todos (anões ficam mais baixos que elfos) e base apoiada na fita do nome.
            float unit = rect.height / 368f;
            var portrait = Portrait(classKey, raceKey);
            if (portrait != null)
            {
                float k = 0.8f * unit, w = portrait.width * k, h = portrait.height * k;
                GUI.DrawTexture(new Rect(rect.center.x - w / 2f, rect.y + 300f * unit - h, w, h), portrait, ScaleMode.StretchToFill, true);
            }
            else if (fallbackArt != null)
            {
                GUI.DrawTexture(new Rect(rect.x + 24, rect.y + 22, rect.width - 48, 270f * unit), fallbackArt, ScaleMode.ScaleToFit);
            }

            // Fita de pergaminho com o nome.
            var ribbon = new Rect(rect.center.x - 115f, rect.y + 290f, 230f, 64f);
            if (kitRibbon != null) GUI.DrawTexture(ribbon, kitRibbon, ScaleMode.StretchToFill, true);
            GUI.Label(new Rect(ribbon.x + 24, ribbon.y + 6, ribbon.width - 48, ribbon.height - 14), title, lobbyCardTitle);
            return pressed;
        }

        // rect: painel de 1078x245 (vigas + pergaminho). Coordenadas internas relativas a ele, como no mockup.
        public void LobbyDescription(Rect rect, string title, string story, string[] stats, string[] iconNames = null)
        {
            if (kitPanel != null) GUI.DrawTexture(rect, kitPanel, ScaleMode.StretchToFill, true);
            else GUI.Box(rect, GUIContent.none, lobbyPanel);

            GUI.Label(new Rect(rect.x + 86, rect.y + 52, 440, 46), title, lobbyPanelTitle);

            // Narrativa em itálico: reduz a fonte só se não couber.
            var storyRect = new Rect(rect.x + 86, rect.y + 100, 436, 100);
            var storyStyle = new GUIStyle(lobbyStory);
            while (storyStyle.CalcHeight(new GUIContent(story), storyRect.width) > storyRect.height && storyStyle.fontSize > 15)
                storyStyle.fontSize--;
            GUI.Label(storyRect, story, storyStyle);

            // Divisor marrom entre as colunas.
            var tint = GUI.color;
            GUI.color = new Color32(54, 30, 22, 200);
            GUI.DrawTexture(new Rect(rect.x + 541, rect.y + 60, 2, 122), Texture2D.whiteTexture);
            GUI.color = tint;

            if (stats == null) return;

            // Características: uma linha por item, com ícone; a fonte diminui para o texto caber em uma linha.
            const float iconSize = 36f, rowHeight = 44f, textX = 632f, textWidth = 372f;
            float firstRowCenter = rect.y + 73f + (stats.Length < 3 ? (3 - stats.Length) * rowHeight / 2f : 0f);
            for (int i = 0; i < stats.Length; i++)
            {
                float centerY = firstRowCenter + i * rowHeight;
                var icon = iconNames != null && i < iconNames.Length ? Icon(iconNames[i]) : null;
                if (icon != null)
                    GUI.DrawTexture(new Rect(rect.x + 582, centerY - iconSize / 2f, iconSize, iconSize), icon, ScaleMode.ScaleToFit, true);

                var statsStyle = new GUIStyle(lobbyStats);
                var statsContent = new GUIContent(stats[i]);
                while (statsStyle.CalcSize(statsContent).x > textWidth && statsStyle.fontSize > 20)
                    statsStyle.fontSize--;
                bool wrap = statsStyle.CalcSize(statsContent).x > textWidth;   // ainda não cabe: quebra em duas linhas
                statsStyle.wordWrap = wrap;
                float labelHeight = wrap ? Mathf.Max(rowHeight, statsStyle.CalcHeight(statsContent, textWidth)) : rowHeight;
                GUI.Label(new Rect(rect.x + textX, centerY - labelHeight / 2f, textWidth, labelHeight), stats[i], statsStyle);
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