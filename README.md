# RPGzin pros crias

Mesa virtual 2D para um Mestre e até dois jogadores. A prévia 0.2.2 adiciona uma masmorra preparada pelo Mestre, fichas individuais e combate em um recorte adaptado do SRD 5.2.1. A prova online anterior e a demo original continuam disponíveis no menu. **Esta é uma prévia para testes, não uma versão final.**

## Jogar

1. Baixe o ZIP Windows ou Mac na [release privada 0.2.2-preview](https://github.com/Jota0404/RPGzin-Prototipo/releases/tag/v0.2.2-preview), conectado ao GitHub com acesso ao repositório. No Windows extraia tudo e execute `RPGzin.exe`; não é necessário instalar Unity. No Mac execute `RPGzin.app`; a build de teste não é notarizada pela Apple.
2. Todos selecionam **Masmorra**. O Mestre escolhe **Hospedar sala**, compartilha o código e mantém o jogo aberto. Jogadores usam **Entrar na sala**. Para testar sozinho, escolha **Jogar localmente**. Os botões de teste local conectam instâncias no mesmo computador.
3. Antes de iniciar, o Mestre pinta piso, parede e portas, posiciona goblins e lobos e escolhe para cada um o encontro 1, 2 ou 3. Deixe livre a área 3 × 3 no canto superior esquerdo para a entrada. É possível marcar surpresa e alternar o controle automático de um monstro.
4. Cada jogador escolhe classe e espécie e cria sua ficha. No modo local, o Mestre também pode colocar uma ficha clicando no tabuleiro. O Mestre inicia a aventura depois que as fichas estiverem prontas. O mapa não pode mais ser editado.
5. Selecione a peça e escolha **Mover**, **Atacar**, **Abrir / destrancar porta** ou uma habilidade; clique no destino ou alvo. O deslocamento é casa por casa. Na exploração, abrir porta comum é uma interação; a trancada exige teste de Destreza ou Força. Em combate, o teste usa uma ação, inclusive se falhar.
6. O Mestre inicia cada combate com **Rolar iniciativa**. Use **Encerrar meu turno** ao terminar. Monstros automáticos agem pelo host; o Mestre controla os demais e pode ajustar PV. O histórico lista rolagens e decisões visíveis a cada participante. O Mestre pode encerrar o combate e iniciar o próximo grupo.
7. A sessão termina quando o host fecha. Não há salvamento ou retomada nesta prévia.

[Regras, adaptações e licença](docs/REGRAS-MARCO2.md) · [Roteiro de testes](docs/TESTES.md) · [Teste com jogadores](docs/TESTE-FINAL.md)

## Limites e validação

O desafio dos encontros ainda não foi calibrado por playtest: a simulação automática mostrou que grupos com guerreiro ou ranger ainda sofrem pouco dano, e a Bola de Fogo pode atingir vários encontros. A implementação usa visão por distância presumindo iluminação para humanos, sem sistema completo de luz. Personagens em 0 PV ficam fora de combate, sem testes contra a morte. Não há descanso, recuperação de recursos, inventário, reforços ou edição de mapa durante a aventura. Efeitos visuais e sons sintéticos são simples e podem ser silenciados.

A prévia de masmorra passou por 104 verificações automatizadas de regras, 270 simulações reproduzíveis e cenários com três processos Mac via Relay, incluindo três encontros, portas, habilidades, visão e magia. Os quatro efeitos foram inspecionados na build Mac; sons sintéticos podem ser desligados na mesa e o início de sua reprodução foi verificado, com audição humana ainda pendente. A troca de modo, resolução, reversão automática e persistência foram verificadas neste Mac. Ainda requer validação em Windows, computadores em casas diferentes, sessão prolongada, acessibilidade e equilíbrio. Uma build gerada no Mac não comprova execução no Windows.

## Desenvolvimento

Unity 6.3 LTS `6000.3.28f1`, Universal 2D, C#, Input System, Multiplayer Services SDK 2.4.1 e Netcode for GameObjects 2.14.0. O host valida comandos e gera os dados com `RandomNumberGenerator.GetInt32`; clientes recebem visões individuais sem casas e criaturas ocultas. O estado não é persistente.

- `Assets/RPGzin/Core`: regras independentes de Unity, mapa, combate e planejamento de monstros.
- `Assets/RPGzin/Online`: sessão, interface, Relay e verificações optativas entre processos.
- `Assets/MoverHeroi.cs`: demo original preservada.
- `dotnet run --project Tests/Rules/Rules.csproj`: verificações das regras, permissões e filtragem.
- `dotnet run --project Tests/Playtest/Playtest.csproj`: simulações reprodutíveis de uma ou duas fichas.
- `RPGzin.Editor.BuildGame.Both`: gera builds em `Builds/Mac` e `Builds/Windows`; Windows usa Mono. Mantenha todos os arquivos de execução juntos no ZIP e exclua pastas `DoNotShip`.

As opções de vídeo permitem escolher resolução e janela/tela cheia, com confirmação em 15 segundos e persistência. Escala em tela cheia foi observada no Mac; mudança de resolução, reversão e persistência foram exercitadas neste Mac; ainda precisam de teste no Windows.

## Histórico

O marco 1 foi entregue nas releases privadas `v0.1.0-online` e `v0.1.1-display`. A prova usava um único mago compartilhado, um encontro e dano provisório de 2d6. Sua verificação incluiu 19 testes de regras e três processos Mac via Relay; Windows e redes externas continuavam pendentes. A demo original segue acessível pelo menu.
