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

## MVP 2D · escopo proposto

A primeira versão será uma mesa virtual 2D para jogar uma dungeon curta com amigos. O M1 do documento de design começa aqui com um Mestre e um jogador online, sincronização do encontro e salvamento simples.

- [ ] Sala online. O Mestre hospeda, valida ações e sincroniza posições, turnos, rolagens e pontos de vida. Salvar e reabrir o encontro.
- [ ] Personagens. Guerreiro, mago e arqueiro, combináveis com humano, elfo e anão. Cores de cabelo, roupa e pele são opcionais.
- [ ] Combate. Movimento por casas, iniciativa, turnos, CA, ataques, dano e PV. Fechar o tratamento de surpresa e ataques de oportunidade com o grupo.
- [ ] Mestre. Criar salas com paredes e portas, posicionar monstros e controlar o encontro. Goblins e lobos têm ações próprias. O Mestre pode agir manualmente ou delegar as ações.
- [ ] Visão. Alcance por personagem, com elfos e anões enxergando mais longe. Paredes e portas fechadas bloqueiam a linha de visão. Definir como a visão se compartilha e o que fica registrado no mapa.
- [ ] Apresentação. Animações simples de espada, flecha, escudo e magia, com efeitos sonoros conforme a disponibilidade de assets.

## Decisões em aberto

- Quantos jogadores na primeira sessão e como entram na sala.
- Base de regras SRD 5.1 ou SRD 5.2.1, nível inicial e se arqueiro é uma classe própria ou um estilo de guerreiro.
- Visão individual ou compartilhada, mapa já explorado e ordem de prioridades dos monstros automáticos.
- Ferramentas necessárias ao Mestre durante a sessão e critérios de retomada.

## Como manter este registro

Ao fechar uma etapa, atualize o estado do projeto e marque o item correspondente. Registre a data, a mudança jogável, como ela foi testada e o próximo passo. Atualize as instruções de teste quando mudar o fluxo da demo.
