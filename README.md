# RPGzin pros crias

Tabuleiro virtual de RPG para jogar com amigos. O Mestre conduz o encontro e pode ajustar os resultados. O jogo ajuda a medir movimento e alcance, mostrar áreas de efeito e aplicar as rolagens.

## Estado do projeto

**13 de novembro de 2026 — primeira demo local jogável.** O protótipo usa um tabuleiro 2D para validar as regras do encontro. A visão do jogo é um tabuleiro 3D com ferramentas para o Mestre montar cenas e jogar online com o grupo.

- Tabuleiro de 8 × 8 casas com um mago, dois goblins e arte provisória em pixels.
- Movimento por clique. Em combate, o herói tem até três casas por turno.
- Bola de Fogo com alcance de quatro casas, prévia de área de 3 × 3, animação e uma rolagem de 2d6 compartilhada pelos alvos atingidos. Os valores são provisórios para a demo.
- Barras de vida e botões para o Mestre ajustar os pontos de vida. A interface mostra a última rolagem e o ajuste mais recente.
- Testado no Unity com os dois goblins atingidos pela mesma rolagem e ajuste de vida de um deles.

## Como testar a demo no Unity

1. Abra a pasta `RPGzin-Prototipo` pelo Unity Hub com o Unity 6.3 LTS (`6000.3.28f1`).
2. Abra `Assets/Scenes/SampleScene.unity`, aperte **Play** e use a aba **Game**.
3. Selecione o mago, aproxime-o dos goblins e clique em **Iniciar encontro**.
4. Escolha **Bola de Fogo**. Passe o cursor por uma casa azul próxima aos goblins até ver os dois destacados. Clique para lançar e confira a rolagem e as barras de vida.
5. Ajuste a vida com **−** ou **+** e use **Reiniciar demo** para repetir.

## Baixar e jogar no Windows

**Disponibilidade atual.** A demo roda no Unity. O pacote jogável para Windows e a conexão por código ainda estão planejados. Os passos abaixo valem quando o pacote for publicado.

1. No computador Windows, abra a [página de Releases do RPGzin](https://github.com/Jota0404/RPGzin-Prototipo/releases).
2. Entre no GitHub com uma conta que tenha acesso ao repositório privado. Se aparecer **404**, confira se entrou com a conta certa. Um amigo precisa aceitar o convite para o repositório antes de baixar por esse link.
3. Abra a release de teste indicada pelo Mestre. Expanda **Assets** e baixe o arquivo do jogo para Windows, previsto como `RPGzin-Windows.zip`. Os arquivos **Source code** contêm o projeto para desenvolvimento. Se só eles aparecerem, o pacote jogável ainda não está disponível naquela release.
4. No Explorador de Arquivos, abra **Downloads**, clique com o botão direito no ZIP e escolha **Extrair Tudo**. Escolha uma pasta, como `Documentos/RPGzin`, e clique em **Extrair**.
5. Abra a pasta extraída e dê dois cliques em `RPGzin.exe`. Mantenha o executável e as pastas que vieram com ele juntos. A versão jogável dispensa Unity e VS Code.

### Testar sozinho no Windows

1. Abra `RPGzin.exe` e escolha **Jogar localmente** no menu planejado.
2. Use os controles do Mestre para iniciar o encontro, mover a peça, lançar Bola de Fogo e conferir a rolagem e os pontos de vida.
3. Para testar os dois papéis no mesmo Windows quando o modo online estiver disponível, abra duas instâncias do jogo. Hospede em uma e entre com o código na outra. Esse teste confere os dois papéis. Para validar redes diferentes, repita com outro computador fora da sua rede.

### Conectar pela internet · fluxo previsto

1. O Mestre e os jogadores abrem a **mesma versão do jogo**. O Mestre pode hospedar no Windows ou no Mac. Para hospedar no Mac, use o editor Unity ou uma versão para macOS que tenha a mesma implementação de rede.
2. O Mestre escolhe **Hospedar sala** e compartilha o código exibido com até dois jogadores. Mantenha a janela do Mestre aberta durante a partida.
3. Cada jogador escolhe **Entrar na sala**, digita o código atual e aguarda a confirmação. O código identifica a sala do jogo. A conta do GitHub serve para baixar o pacote.
4. O serviço de conexão planejado, **Unity Relay**, encaminha os dados entre os computadores pela internet. Com esse fluxo, os participantes precisam de internet e podem jogar de casas diferentes sem configurar o roteador.
5. O computador do Mestre valida as ações, gera os resultados dos dados e envia as atualizações. Para conferir a sincronização, movam uma peça e lancem Bola de Fogo. Comparem a posição, o turno, a rolagem e os PV nas duas telas.
6. Se alguém não conseguir entrar, confira primeiro a versão do jogo, o código e se a sala continua aberta. Se o Mestre fechar a sala, será preciso hospedar outra e usar o novo código. O primeiro teste está planejado sem retomada da partida anterior.

[Como os códigos de entrada funcionam no Unity Relay](https://docs.unity.com/en-us/mps-sdk/advanced-config/connection-flow)

## MVP 2D · primeiro teste

Dungeon curta com até três encontros. O Mestre joga no Mac e recebe um ou dois jogadores no Windows, de casas diferentes. O primeiro marco é testar o encontro existente entre dois computadores, com posição, turno, rolagem e PV sincronizados. O salvamento fica para depois desse primeiro teste.

- [ ] **Sessão online.** O Mestre hospeda, valida as ações e distribui os resultados. Testar a entrada pela internet com um jogador antes de incluir o segundo.
- [ ] **Personagens.** Fichas prontas de guerreiro, mago e ranger com arco, combináveis com humano, elfo e anão. Cada personagem tem duas ou três opções de habilidades. O mago começa com Bola de Fogo. Cores de cabelo, roupa e pele ficam para depois do primeiro teste.
- [ ] **Combate.** Subconjunto de D&D 2024, com SRD 5.2.1 como referência. Movimento por casas, iniciativa, turnos, CA, ataques, críticos, testes de resistência, surpresa, ataques de oportunidade e PV. Registrar os dados individuais, modificadores e total da rolagem.
- [ ] **Dungeon.** O Mestre prepara paredes, portas e monstros antes da sessão. Os jogadores podem abrir portas comuns e, diante de uma porta trancada, tentar destrancar com Destreza ou arrombar com Força. A porta continua fechada se o teste falhar. A edição do mapa e os reforços durante a sessão ficam para uma etapa posterior.
- [ ] **Visão.** Cada jogador vê a partir do próprio personagem. Elfos e anões enxergam mais longe. Paredes e portas fechadas bloqueiam a visão. Abrir uma porta atualiza a linha de visão. O Mestre enxerga o mapa inteiro.
- [ ] **Monstros.** Goblins e lobos têm ações próprias. O Mestre pode controlá-los ou delegar as ações por monstro. No automático, considerar alvos alcançáveis e evitar ataques de oportunidade quando houver alternativa. Entre opções equivalentes, priorizar menor PV atual e, em caso de empate, o maior número de aliados do monstro adjacentes ao alvo.
- [ ] **Apresentação.** Animações simples de espada, flecha, escudo e magia, com sons conforme os recursos disponíveis.

## Como manter este registro

Ao fechar uma etapa, atualize o estado do projeto e marque o item correspondente. Registre a data, a mudança jogável, como ela foi testada e o próximo passo. Atualize as instruções de teste quando mudar o fluxo da demo.
