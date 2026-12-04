using UnityEngine;

namespace RPGzin.Online
{
    sealed class GrimoireMenu
    {
        enum Page { Home, Play, Host, Join, Local, Options, Audio, Controls, Tutorial, Rules, Bestiary, Information, Notes, Diagnostics }
        Page page;
        string code = "";
        bool dungeonMode = true;
        Vector2 scroll;

        static Texture2D Art(string name) => Resources.Load<Texture2D>("Visual/Grimorio/" + name);
        readonly Texture2D book = Art("livro"), library = Art("biblioteca"), crest = Art("brasao"), strip = Art("pergaminho"), swords = Art("espadas"), gear = Art("engrenagem");
        readonly Texture2D[] frames = { Art("botao0"), Art("botao1"), Art("botao2") };
        readonly Texture2D[] seals = { Art("tutorial"), Art("regras"), Art("bestiario"), Art("info"), Art("notas") };
        static readonly string[] entries = { "Tutorial", "Guia de regras", "Bestiário", "Informações do jogo", "Notas de atualização" };
        static readonly Page[] destinations = { Page.Tutorial, Page.Rules, Page.Bestiary, Page.Information, Page.Notes };
        GUIStyle ink, gold, indexLabel;

        void HomeLink(Rect bounds, string label, Page next, Texture2D seal = null)
        {
            bool pressed = GUI.Button(bounds, new GUIContent("", label), GUIStyle.none);
            bool hover = bounds.Contains(Event.current.mousePosition);
            if (seal == null)
            {
                GUI.DrawTexture(bounds, frames[hover ? (GUIUtility.hotControl != 0 ? 2 : 1) : 0], ScaleMode.ScaleToFit);
                GUI.DrawTexture(new Rect(bounds.x + bounds.width*.12f, bounds.y + bounds.height*.20f, bounds.height*.6f, bounds.height*.6f), next == Page.Play ? swords : gear, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(bounds.x+bounds.width*.20f,bounds.y,bounds.width*.70f,bounds.height), label, gold);
            }
            else
            {
                GUI.DrawTexture(new Rect(bounds.x+bounds.height*.48f,bounds.y-bounds.height*.03f,bounds.width-bounds.height*.48f,bounds.height*1.06f), strip);
                GUI.DrawTexture(new Rect(bounds.x, bounds.y, bounds.height, bounds.height), seal, ScaleMode.ScaleToFit);
                float left = bounds.x + bounds.height * 1.12f;
                float right = bounds.xMax - bounds.height * .56f;
                var caption = new Rect(left, bounds.y, right - left, bounds.height);
                var content = new GUIContent(label);
                indexLabel.fontSize = 34;
                while (indexLabel.fontSize > 18 && indexLabel.CalcSize(content).x > caption.width)
                    indexLabel.fontSize--;
                indexLabel.normal.textColor = hover ? new Color32(101, 44, 8, 255) : new Color32(47, 20, 9, 255);
                indexLabel.hover.textColor = indexLabel.normal.textColor;
                GUI.Label(caption, content, indexLabel);
            }
            if (pressed) Go(next);
        }

        void Go(Page next) { page = next; scroll = Vector2.zero; GUI.FocusControl(null); }
        void Button(string label, Page next) { if (GUILayout.Button(label, GUILayout.Height(43))) Go(next); }

        public void Draw(AdventureSkin theme, TableSession session, DisplayOptions display, ref bool options, ref bool legacyMode, MoverHeroi legacy,
            string preparationLabel, System.Action openPreparation, ref bool restorePreparationFocus)
        {
            var screen = new Rect(0, 0, ScreenLayout.Width, ScreenLayout.Height);
            GUI.DrawTexture(screen, library, ScaleMode.ScaleAndCrop);
            float width = Mathf.Min(screen.width - 32, (screen.height - 16) * book.width / book.height);
            float height = width * book.height / book.width;
            var spread = new Rect((screen.width-width)/2, (screen.height-height)/2, width, height);
            GUI.DrawTexture(spread, book, ScaleMode.ScaleToFit);
            Rect OnBook(float x, float y, float w, float h) => new Rect(spread.x+x*width, spread.y+y*height, w*width, h*height);
            if (ink == null)
            {
                ink = new GUIStyle(GUI.skin.label) { font = GUI.skin.button.font, fontSize = 24, alignment = TextAnchor.MiddleLeft };
                ink.normal.textColor = new Color32(65, 34, 20, 255);
                ink.hover.textColor = ink.normal.textColor;
                indexLabel = new GUIStyle(ink) { alignment = TextAnchor.MiddleCenter, wordWrap = false, padding = new RectOffset() };
                gold = new GUIStyle(GUI.skin.label) { font = GUI.skin.button.font, fontSize = 39, alignment = TextAnchor.MiddleCenter };
                gold.normal.textColor = new Color32(255, 245, 211, 255);
            }
            GUI.DrawTexture(OnBook(.086f,.095f,.385f,.273f), crest, ScaleMode.ScaleToFit);
            if (page == Page.Home)
            {
                HomeLink(OnBook(.083f,.392f,.39f,.164f), "Jogar", Page.Play);
                HomeLink(OnBook(.083f,.582f,.39f,.164f), "Opções", Page.Options);
                for (int i = 0; i < entries.Length; i++)
                    HomeLink(OnBook(.536f,.103f+i*.145f,.393f,.14f), entries[i], destinations[i], seals[i]);
                return;
            }
            GUI.Label(OnBook(.14f,.36f,.30f,.09f), Title(page), ink);
            if (GUI.Button(OnBook(.16f,.56f,.22f,.07f), "‹ Voltar")) { Back(); return; }
            GUILayout.BeginArea(OnBook(.55f,.16f,.365f,.60f));
            scroll = GUILayout.BeginScrollView(scroll);
            var previousInk = GUI.skin.label.normal.textColor;
            GUI.skin.label.normal.textColor = ink.normal.textColor;
            switch (page)
            {
                case Page.Play:
                    Button("Hospedar jogo", Page.Host); Button("Entrar em sala", Page.Join); Button("Jogo local", Page.Local);
                    GUI.SetNextControlName("e2-prepare");
                    if (GUILayout.Button(preparationLabel, GUILayout.Height(43))) openPreparation();
                    if (restorePreparationFocus && Event.current.type == EventType.Repaint)
                    {
                        GUI.FocusControl("e2-prepare");
                        restorePreparationFocus = false;
                    }
                    break;
                case Page.Host:
                    GUILayout.Label("Hospede uma sessão para até dois jogadores. No fluxo atual, o anfitrião é o Mestre.");
                    GUI.enabled = !session.Busy && session.Network == null;
                    if (GUILayout.Button("Criar sala", GUILayout.Height(43))) session.Connect(true, "", false, true);
                    GUI.enabled = true; Status(session); break;
                case Page.Join:
                    GUILayout.Label("Código da sala"); code = GUILayout.TextField(code, 12);
                    GUI.enabled = !session.Busy && session.Network == null && !string.IsNullOrWhiteSpace(code);
                    if (GUILayout.Button("Entrar", GUILayout.Height(43))) session.Connect(false, code, false, true);
                    GUI.enabled = true; Status(session); break;
                case Page.Local:
                    GUILayout.Label("Teste a masmorra em um computador. A visão pode ser alternada durante a sessão.");
                    if (GUILayout.Button("Jogar como Mestre", GUILayout.Height(43))) session.StartLocal(true);
                    if (GUILayout.Button("Jogar como jogador", GUILayout.Height(43))) session.StartLocal(true, true); break;
                case Page.Options:
                    if (GUILayout.Button("Vídeo", GUILayout.Height(43))) { display.Sync(); options = true; }
                    Button("Áudio", Page.Audio); Button("Comandos", Page.Controls); break;
                case Page.Audio:
                    GUILayout.Label("Os efeitos sintéticos podem ser silenciados nos controles da mesa. Música e volumes separados ainda não estão disponíveis."); break;
                case Page.Controls:
                    GUILayout.Label("Editor: roda do mouse ajusta o zoom; Shift + arrastar ou botão do meio move a câmera. E, Delete ou Backspace selecionam a borracha. Esc cancela.\n\nAventura: Q e E giram a câmera; Espaço recentraliza. Clique em um destino para prévia e novamente para confirmar; Esc ou botão direito cancela."); break;
                case Page.Tutorial:
                    GUILayout.Label("Hospede uma sala e compartilhe o código, ou entre com o código recebido. No fluxo atual, o anfitrião prepara a masmorra e os jogadores escolhem raça e classe.\n\nNo editor, crie pisos, paredes, portas e entradas. Após a preparação e as fichas, o Mestre inicia a aventura. Use os controles da mesa para mover, agir e acompanhar os turnos."); break;
                case Page.Rules:
                    GUILayout.Label("O RPGzin implementa uma seleção própria de regras táticas: movimentação em grade, turnos, iniciativa, ataques e habilidades. Personagens com 0 PV ficam fora de combate. Descanso, inventário e testes contra a morte ainda não estão implementados."); break;
                case Page.Bestiary:
                    GUILayout.Label("Goblin e lobo estão disponíveis no editor de masmorras. Encontros ativos e informações ocultas permanecem privados."); break;
                case Page.Information:
                    GUILayout.Label("RPGzin pros crias\nMesa virtual tática de fantasia para um Mestre e até dois jogadores.\n\nVersão: " + Application.version);
                    Button("Área de diagnóstico", Page.Diagnostics); break;
                case Page.Notes:
                    GUILayout.Label("Interface de seleção de raça e classe com retratos e fontes Alegreya. Editor de masmorras, visão individual e opções de vídeo estão disponíveis na versão de desenvolvimento."); break;
                case Page.Diagnostics:
                    dungeonMode = GUILayout.Toolbar(dungeonMode ? 0 : 1, new[] { "Masmorra", "Demo do mago" }) == 0;
                    if (GUILayout.Button("Jogar demo do mago localmente")) session.StartLocal();
                    if (legacy != null && GUILayout.Button("Abrir demo original")) { legacyMode = true; legacy.enabled = true; }
                    GUI.enabled = !session.Busy && session.Network == null;
                    if (GUILayout.Button("Hospedar sala (modo selecionado)")) session.Connect(true, "", false, dungeonMode);
                    GUILayout.Label("Código da sala"); code = GUILayout.TextField(code, 12);
                    GUI.enabled = !session.Busy && session.Network == null && !string.IsNullOrWhiteSpace(code);
                    if (GUILayout.Button("Entrar em sala (modo selecionado)")) session.Connect(false, code, false, dungeonMode);
                    GUI.enabled = !session.Busy && session.Network == null;
                    if (GUILayout.Button("Hospedar teste local")) session.Connect(true, "", true, dungeonMode);
                    if (GUILayout.Button("Entrar no teste local")) session.Connect(false, "", true, dungeonMode);
                    GUI.enabled = true; Status(session); break;
            }
            GUI.skin.label.normal.textColor = previousInk;
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
        void Status(TableSession session)
        {
            GUILayout.Space(12); GUILayout.Label(session.Status);
            if (!session.Busy && session.Network != null && GUILayout.Button("Voltar e tentar novamente")) session.Leave();
        }
        void Back()
        {
            switch (page)
            {
                case Page.Host: case Page.Join: case Page.Local: Go(Page.Play); break;
                case Page.Audio: case Page.Controls: Go(Page.Options); break;
                case Page.Diagnostics: Go(Page.Information); break;
                default: Go(Page.Home); break;
            }
        }
        static string Title(Page p)
        {
            switch (p)
            {
                case Page.Play: return "Jogar"; case Page.Host: return "Hospedar jogo"; case Page.Join: return "Entrar em sala";
                case Page.Local: return "Jogo local"; case Page.Options: return "Opções"; case Page.Audio: return "Áudio";
                case Page.Controls: return "Comandos"; case Page.Tutorial: return "Tutorial"; case Page.Rules: return "Guia de regras";
                case Page.Bestiary: return "Bestiário"; case Page.Information: return "Informações"; case Page.Notes: return "Notas de atualização";
                default: return "Diagnóstico";
            }
        }
    }
}
