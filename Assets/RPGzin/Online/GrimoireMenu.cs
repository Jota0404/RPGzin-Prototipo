using UnityEngine;

namespace RPGzin.Online
{
    // Navegação independente da sessão; a moldura provisória será substituída pela arte original.
    sealed class GrimoireMenu
    {
        enum Page { Home, Play, Host, Join, Local, Options, Audio, Controls, Tutorial, Rules, Bestiary, Information, Notes, Diagnostics }
        Page page;
        string code = "";
        bool dungeonMode = true;
        Vector2 scroll;

        void Go(Page next) { page = next; scroll = Vector2.zero; GUI.FocusControl(null); }
        void Button(string label, Page next) { if (GUILayout.Button(label, GUILayout.Height(43))) Go(next); }

        public void Draw(AdventureSkin theme, TableSession session, DisplayOptions display, ref bool options, ref bool legacyMode, MoverHeroi legacy)
        {
            theme.Backdrop(new Rect(0, 0, ScreenLayout.Width, ScreenLayout.Height));
            float x = (ScreenLayout.Width - 1000) / 2, y = (ScreenLayout.Height - 650) / 2;
            GUI.Box(new Rect(x, y, 1000, 650), GUIContent.none);
            GUI.Box(new Rect(x + 20, y + 20, 470, 610), GUIContent.none);
            GUI.Box(new Rect(x + 510, y + 20, 470, 610), GUIContent.none);
            theme.LogoTitle(new Rect(x + 30, y + 40, 450, 60), "RPGzin pros crias");
            GUILayout.BeginArea(new Rect(x + 52, y + 125, 405, 470));
            if (page == Page.Home)
            {
                GUILayout.Space(50);
                Button("Jogar", Page.Play);
                GUILayout.Space(18);
                Button("Opções", Page.Options);
            }
            else
            {
                if (GUILayout.Button("‹ Voltar", GUILayout.Height(38))) Back();
                GUILayout.Space(24);
                GUILayout.Label(Title(page), new GUIStyle(GUI.skin.label) { fontSize = 25, alignment = TextAnchor.MiddleCenter });
                GUILayout.Space(12);
                GUILayout.Label("Escolha uma opção na página ao lado.");
            }
            GUILayout.EndArea();
            GUILayout.BeginArea(new Rect(x + 542, y + 55, 405, 535));
            scroll = GUILayout.BeginScrollView(scroll);
            switch (page)
            {
                case Page.Home:
                    Button("Tutorial", Page.Tutorial); Button("Guia de regras", Page.Rules); Button("Bestiário", Page.Bestiary);
                    Button("Informações do jogo", Page.Information); Button("Notas de atualização", Page.Notes); break;
                case Page.Play:
                    Button("Hospedar jogo", Page.Host); Button("Entrar em sala", Page.Join); Button("Jogo local", Page.Local); break;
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
