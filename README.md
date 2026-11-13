# RPGzin pros crias

Tabuleiro virtual de RPG para jogar com amigos. O Mestre conduz o encontro e pode ajustar os resultados. O jogo ajuda a medir movimento e alcance, mostrar áreas de efeito e aplicar as rolagens.

## Estado do projeto

**13 de novembro de 2026 — primeira demo local jogável.** O protótipo usa um tabuleiro 2D para validar as regras do encontro. A visão do jogo é um tabuleiro 3D com ferramentas para o Mestre montar cenas e jogar online com o grupo.

- Tabuleiro de 8 × 8 casas com um mago, dois goblins e arte provisória em pixels.
- Movimento por clique. Em combate, o herói tem até três casas por turno.
- Bola de Fogo com alcance de quatro casas, prévia de área de 3 × 3, animação e uma rolagem de 2d6 compartilhada pelos alvos atingidos. Os valores são provisórios para a demo.
- Barras de vida e botões para o Mestre ajustar os pontos de vida. A interface mostra a última rolagem e o ajuste mais recente.
- Testado no Unity com os dois goblins atingidos pela mesma rolagem e ajuste de vida de um deles.

## Como testar

1. Abra a pasta `RPGzin-Prototipo` pelo Unity Hub com o Unity 6.3 LTS (`6000.3.28f1`).
2. Abra `Assets/Scenes/SampleScene.unity`, aperte **Play** e use a aba **Game**.
3. Selecione o mago, aproxime-o dos goblins e clique em **Iniciar encontro**.
4. Escolha **Bola de Fogo**. Passe o cursor por uma casa azul próxima aos goblins até ver os dois destacados. Clique para lançar e confira a rolagem e as barras de vida.
5. Ajuste a vida com **−** ou **+** e use **Reiniciar demo** para repetir.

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
