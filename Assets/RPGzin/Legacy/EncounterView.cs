using RPGzin.Core;
using RPGzin.Legacy;
using UnityEngine;
using UnityEngine.InputSystem;

public class EncounterView : MonoBehaviour
{
    private const int Tamanho = 8;
    private const int Casa = 56;
    private const int Alcance = 4;
    private const int Raio = 1;
    private const int VidaMaxima = 12;
    private const int PassosPorTurno = 3;
    private const float DuracaoMagia = 0.48f;
    private static readonly Vector2 Origem = new Vector2(84, 126);
    private static readonly Vector2Int Fora = new Vector2Int(-1, -1);
    private static readonly Vector2Int[] Goblins = { new Vector2Int(5, 2), new Vector2Int(6, 3) };
    private static readonly Vector2Int[] Direcoes = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    private readonly int[] vida = new int[2];
    private readonly int[,] distancias = new int[Tamanho, Tamanho];
    private readonly Vector2Int[] fila = new Vector2Int[Tamanho * Tamanho];
    private Vector2Int heroi;
    private Vector2Int cursor = Fora;
    private Vector2Int alvo = Fora;
    private Vector2Int origemMagia;
    private bool selecionado;
    private bool combate;
    private bool mirando;
    private bool lancou;
    private float animacao;
    private int passos;
    private int turno;
    private int dadoA;
    private int dadoB;
    private string resultado;
    private string ajuste;
    private SpriteRenderer spriteOriginal;
    private bool spriteEstavaVisivel;
    private Texture2D mago;
    private Texture2D goblin;
    private Texture2D tocha;

    private static readonly Color Fundo = Tom(16, 19, 24);
    private static readonly Color Painel = Tom(28, 33, 41);
    private static readonly Color Texto = Tom(242, 234, 215);
    private static readonly Color Suave = Tom(184, 190, 198);
    private static readonly Color Ouro = Tom(245, 192, 104);
    private static readonly Color Azul = Tom(82, 162, 228);
    private static readonly Color Fogo = Tom(250, 135, 58);

    private IEncounterDemoSession Session { get; set; }

    public static EncounterView Attach(GameObject owner, IEncounterDemoSession session)
    {
        var view = owner.AddComponent<EncounterView>();
        view.Session = session;
        view.SubscribeToSession();
        return view;
    }
    private int observedSpell;
    private void Confirmed(EncounterState state)
    {
        if (state == null) return;
        heroi = new Vector2Int(state.x, state.y);
        combate = state.combat; lancou = state.cast; turno = state.turn; passos = state.steps;
        vida[0] = state.hp[0]; vida[1] = state.hp[1];
        dadoA = state.dieA; dadoB = state.dieB; resultado = state.result; ajuste = state.adjustment;
        if (state.spell > observedSpell)
        {
            origemMagia = new Vector2Int(state.fromX, state.fromY);
            alvo = new Vector2Int(state.targetX, state.targetY);
            animacao = DuracaoMagia; mirando = false;
        }
        observedSpell = state.spell;
        if (!Session.ControlsHero || state.cast) mirando = false;
        MedirCaminhos();
    }
    private void OnEnable()
    {
        spriteOriginal = GetComponent<SpriteRenderer>();
        if (spriteOriginal != null)
        {
            spriteEstavaVisivel = spriteOriginal.enabled;
            spriteOriginal.enabled = false;
        }

        mago = CriarSprite(new[] {
            "....bb.....", "...bbbb....", "..bbbbbb...", ".bbbbbbbb..",
            "..bsssb....", "..bsksb..o.", "...sss...w.", "..bbobb..w.",
            ".bbbbbbb.w.", ".bbbbbbb.w.", "..b...b..w."
        });
        goblin = CriarSprite(new[] {
            "...........", "...gggg....", "g.gggggg.g.", ".ggkgkggg..",
            "..gggggg...", "...gssg....", "..rwwwwr...", ".grwwwwrg..",
            ".g.wwww.g..", "...w..w....", "..ww..ww..."
        });
        tocha = CriarSprite(new[] {
            ".....o.....", "....oo.....", "...oooo....", "...oyoo....",
            "..oyyyo....", "...oyo.....", "....w......", "....w......",
            "....w......", "...www.....", "..........."
        });
        SubscribeToSession();
    }

    private void SubscribeToSession()
    {
        if (Session == null) return;
        if (Session.State != null) observedSpell = Session.State.spell;
        Session.Changed += Confirmed;
        Confirmed(Session.State);
    }

    private void OnDisable()
    {
        if (Session != null) Session.Changed -= Confirmed;
        if (spriteOriginal != null) spriteOriginal.enabled = spriteEstavaVisivel;
        Destroy(mago);
        Destroy(goblin);
        Destroy(tocha);
    }

    private void Reiniciar() { Session.Send("reset"); }

    private static int Distancia(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private static bool Dentro(Vector2Int casa)
    {
        return casa.x >= 0 && casa.x < Tamanho && casa.y >= 0 && casa.y < Tamanho;
    }

    private bool Ocupada(Vector2Int casa)
    {
        return (vida[0] > 0 && Goblins[0] == casa) || (vida[1] > 0 && Goblins[1] == casa);
    }

    private void MedirCaminhos()
    {
        for (int y = 0; y < Tamanho; y++)
        for (int x = 0; x < Tamanho; x++)
            distancias[x, y] = int.MaxValue;

        int fim = 1;
        fila[0] = heroi;
        distancias[heroi.x, heroi.y] = 0;
        for (int inicio = 0; inicio < fim; inicio++)
        {
            Vector2Int atual = fila[inicio];
            foreach (Vector2Int direcao in Direcoes)
            {
                Vector2Int vizinha = atual + direcao;
                if (!Dentro(vizinha) || Ocupada(vizinha) || distancias[vizinha.x, vizinha.y] != int.MaxValue) continue;
                distancias[vizinha.x, vizinha.y] = distancias[atual.x, atual.y] + 1;
                fila[fim++] = vizinha;
            }
        }
    }

    private bool PodeAndar(Vector2Int casa)
    {
        int distancia = distancias[casa.x, casa.y];
        return distancia != int.MaxValue && (!combate || distancia <= passos);
    }

    private bool PodeMirar(Vector2Int casa)
    {
        return Dentro(casa) && Distancia(heroi, casa) <= Alcance;
    }

    private static bool NaExplosao(Vector2Int casa, Vector2Int centro)
    {
        return Mathf.Abs(casa.x - centro.x) <= Raio && Mathf.Abs(casa.y - centro.y) <= Raio;
    }

    private float Escala => Mathf.Min(Screen.width / 1080f, (Screen.height - 70 * Session.LayoutScale) / 650f);
    private Vector2 Margem => new Vector2((Screen.width - 1080 * Escala) / 2, 70 * Session.LayoutScale + (Screen.height - 70 * Session.LayoutScale - 650 * Escala) / 2);

    private void Update()
    {
        if (animacao > 0)
        {
            animacao -= Time.deltaTime;

            return;
        }

        if (!Session.ControlsHero || Session.BlocksBoard) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) mirando = false;
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 ponto = mouse.position.ReadValue();
        ponto.y = Screen.height - ponto.y;
        ponto = (ponto - Margem) / Escala - Origem;
        cursor = new Vector2Int(Mathf.FloorToInt(ponto.x / Casa), Mathf.FloorToInt(ponto.y / Casa));
        if (!Dentro(cursor) || !mouse.leftButton.wasPressedThisFrame) return;

        if (mirando)
        {
            if (!PodeMirar(cursor)) return;
            Session.Send("cast", cursor.x, cursor.y);
            mirando = false;
            return;
        }

        if (cursor == heroi)
        {
            selecionado = true;
            return;
        }

        if (!selecionado || !PodeAndar(cursor)) return;
        Session.Send("move", cursor.x, cursor.y);
    }

    private void AjustarVida(int i, int delta) { Session.Send("hp", index:i, delta:delta); }

    private static string NomeGoblin(int i) => i == 0 ? "Goblin A" : "Goblin B";

    private void OnGUI()
    {
        GUI.depth = 0;
        Matrix4x4 anterior = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(Margem.x, Margem.y, 0), Quaternion.identity, new Vector3(Escala, Escala, 1));
        Pintar(new Rect(0, 0, 1080, 650), Fundo);
        Rotulo(new Rect(53, 31, 450, 40), "RPGzin pros crias", 31, Texto, true);
        Rotulo(new Rect(54, 75, 500, 24), "ENCONTRO NA MASMORRA", 13, Ouro, true);
        DesenharTabuleiro();
        DesenharPainel();
        GUI.matrix = anterior;
    }

    private void DesenharTabuleiro()
    {
        Pintar(new Rect(54, 104, 508, 485), Painel);
        Vector2Int centro = mirando && PodeMirar(cursor) ? cursor : Fora;
        for (int y = 0; y < Tamanho; y++)
        for (int x = 0; x < Tamanho; x++)
        {
            Vector2Int casa = new Vector2Int(x, y);
            Rect quadrado = Retangulo(casa);
            Color cor = (x + y) % 2 == 0 ? Tom(58, 62, 68) : Tom(49, 53, 60);
            if (mirando && PodeMirar(casa)) cor = Tom(36, 80, 117);
            else if (!mirando && combate && selecionado && PodeAndar(casa)) cor = Tom(39, 83, 76);
            if (centro != Fora && NaExplosao(casa, centro)) cor = Tom(155, 69, 36);
            Pintar(quadrado, cor);
            if (casa == cursor && (centro != Fora || (!mirando && selecionado && PodeAndar(casa))))
                Borda(quadrado, 2, centro != Fora ? Fogo : Azul);
        }

        GUI.DrawTexture(new Rect(56, 110, 30, 30), tocha);
        GUI.DrawTexture(new Rect(529, 110, 30, 30), tocha);
        for (int i = 0; i < Goblins.Length; i++)
        {
            Rect casa = Retangulo(Goblins[i]);
            if (vida[i] == 0) continue;
            bool marcado = centro != Fora && NaExplosao(Goblins[i], centro);
            if (marcado) Borda(casa, 3, Ouro);
            GUI.DrawTexture(new Rect(casa.x + 7, casa.y + 3, 42, 42), goblin);
            Barra(new Rect(casa.x + 6, casa.y + 47, 42, 4), vida[i]);
        }

        Rect jogador = Retangulo(heroi);
        if (selecionado) Borda(jogador, 2, Azul);
        GUI.DrawTexture(new Rect(jogador.x + 6, jogador.y + 5, 44, 44), mago);
        if (animacao > 0) DesenharMagia();

        string dica = animacao > 0 ? "Lançando Bola de Fogo…" :
            mirando ? "Clique numa casa azul para lançar. Esc cancela." :
            selecionado ? "Clique numa casa livre para mover o mago." : "Clique no mago para selecioná-lo.";
        Rotulo(new Rect(54, 598, 510, 24), dica, 15, Suave);
    }

    private void DesenharMagia()
    {
        float progresso = 1 - animacao / DuracaoMagia;
        Vector2 impacto = Retangulo(alvo).center;
        if (progresso < 0.65f)
        {
            Vector2 posicao = Vector2.Lerp(Retangulo(origemMagia).center, impacto, progresso / 0.65f);
            Pintar(new Rect(posicao.x - 12, posicao.y - 12, 24, 24), Fogo);
            Pintar(new Rect(posicao.x - 6, posicao.y - 6, 12, 12), Ouro);
            return;
        }
        for (int y = 0; y < Tamanho; y++)
        for (int x = 0; x < Tamanho; x++)
        {
            Vector2Int casa = new Vector2Int(x, y);
            if (NaExplosao(casa, alvo)) Pintar(Retangulo(casa), new Color(1, 0.42f, 0.12f, animacao / 0.19f));
        }
    }

    private void DesenharPainel()
    {
        Pintar(new Rect(583, 104, 443, 485), Painel);
        Rotulo(new Rect(607, 124, 395, 33), combate ? $"Turno do herói · {turno}" : "Exploração", 24, Texto, true);
        Rotulo(new Rect(607, 162, 395, 24), combate ? $"Movimento restante: {passos} de {PassosPorTurno} casas" : "Mova o mago ou inicie o encontro.", 15, Suave);
        if (!combate)
        {
            if (Botao(new Rect(607, 198, 395, 40), "Iniciar encontro", Session.Master))
            {
                Session.Send("start");
                selecionado = true;
            }
        }
        else
        {
            if (Botao(new Rect(607, 198, 242, 40), mirando ? "Cancelar mira" : "Bola de Fogo", Session.ControlsHero && !lancou && animacao <= 0))
                mirando = !mirando;
            if (Botao(new Rect(858, 198, 144, 40), "Próximo turno", Session.ControlsHero && animacao <= 0))
            {
                Session.Send("turn");
                mirando = false;
            }
        }
        Rotulo(new Rect(607, 246, 395, 24), "Alcance 4 casas   ·   Área 3 × 3   ·   Dano 2d6", 14, Ouro);
        Rotulo(new Rect(607, 281, 395, 23), "INIMIGOS  /  AJUSTE DO MESTRE", 13, Suave, true);
        for (int i = 0; i < Goblins.Length; i++)
        {
            int y = 310 + 40 * i;
            Rotulo(new Rect(607, y, 95, 29), NomeGoblin(i), 15, Texto, true);
            Barra(new Rect(700, y + 11, 104, 7), vida[i]);
            Rotulo(new Rect(816, y, 80, 29), $"{vida[i]}/{VidaMaxima} PV", 14, Suave);
            if (Botao(new Rect(915, y, 39, 29), "−", Session.Master && animacao <= 0 && vida[i] > 0)) AjustarVida(i, -1);
            if (Botao(new Rect(963, y, 39, 29), "+", Session.Master && animacao <= 0 && vida[i] < VidaMaxima && heroi != Goblins[i])) AjustarVida(i, 1);
        }
        Pintar(new Rect(607, 400, 395, 1), Tom(66, 71, 80));
        Rotulo(new Rect(607, 416, 395, 23), "HISTÓRICO DO ENCONTRO", 13, Suave, true);
        Rotulo(new Rect(607, 448, 395, 48), resultado, 17, Texto, true);
        Rotulo(new Rect(607, 506, 395, 28), ajuste, 14, Ouro);
        if (Botao(new Rect(842, 597, 184, 32), "Reiniciar demo", Session.Master && animacao <= 0)) Reiniciar();
    }

    private static Rect Retangulo(Vector2Int casa) => new Rect(Origem.x + casa.x * Casa, Origem.y + casa.y * Casa, Casa - 2, Casa - 2);

    private static void Barra(Rect area, int pontos)
    {
        Pintar(area, Tom(56, 47, 52));
        area.width *= pontos / (float)VidaMaxima;
        Pintar(area, Tom(224, 107, 101));
    }

    private static void Borda(Rect area, float largura, Color cor)
    {
        Pintar(new Rect(area.x, area.y, area.width, largura), cor);
        Pintar(new Rect(area.x, area.yMax - largura, area.width, largura), cor);
        Pintar(new Rect(area.x, area.y, largura, area.height), cor);
        Pintar(new Rect(area.xMax - largura, area.y, largura, area.height), cor);
    }

    private static void Pintar(Rect area, Color cor)
    {
        Color anterior = GUI.color;
        GUI.color = cor;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = anterior;
    }

    private static void Rotulo(Rect area, string texto, int tamanho, Color cor, bool negrito = false)
    {
        GUIStyle estilo = new GUIStyle(GUI.skin.label);
        estilo.fontSize = tamanho;
        estilo.fontStyle = negrito ? FontStyle.Bold : FontStyle.Normal;
        estilo.alignment = TextAnchor.MiddleLeft;
        estilo.normal.textColor = cor;
        GUI.Label(area, texto, estilo);
    }

    private bool Botao(Rect area, string texto, bool habilitado)
    {
        GUIStyle estilo = new GUIStyle(GUI.skin.button);
        estilo.fontSize = 15;
        estilo.fontStyle = FontStyle.Bold;
        GUI.enabled = habilitado && !Session.BlocksBoard;
        bool clicou = GUI.Button(area, texto, estilo);
        GUI.enabled = true;
        return clicou;
    }

    private static Color Tom(byte r, byte g, byte b) => new Color32(r, g, b, 255);

    private static Texture2D CriarSprite(string[] linhas)
    {
        Texture2D sprite = new Texture2D(linhas[0].Length, linhas.Length, TextureFormat.RGBA32, false);
        sprite.filterMode = FilterMode.Point;
        for (int y = 0; y < linhas.Length; y++)
        for (int x = 0; x < linhas[y].Length; x++)
        {
            Color cor = linhas[y][x] switch
            {
                'b' => Azul, 's' => Tom(238, 194, 147), 'k' => Fundo, 'o' => Fogo,
                'g' => Tom(141, 194, 104), 'r' => Tom(187, 81, 70), 'w' => Tom(139, 98, 68),
                'y' => Ouro, _ => Color.clear
            };
            sprite.SetPixel(x, linhas.Length - 1 - y, cor);
        }
        sprite.Apply();
        return sprite;
    }
}
