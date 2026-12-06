# RPGzin pros crias

RPG tático 2D em Unity. Esta cópia de trabalho acompanha o núcleo de regras e o laboratório local de E1. O protótipo anterior inclui a mesa isométrica, o editor de masmorra e o lobby por papel para um mestre e até dois jogadores.

## Documentação

- [Acompanhamento](docs/ACOMPANHAMENTO.md), [roadmap canônico](docs/blueprint/03-ROADMAP.md) e [origem da blueprint](docs/blueprint/ORIGEM.md).
- [Laboratório E1 e roteiro de teste](docs/LABORATORIO-E1.md) e [instruções de trabalho](AGENTS.md).
- Histórico do protótipo em [Situação](docs/SITUACAO.md), [Retomada](docs/RETOMADA.md), [Testes](TESTES.md), [Checklist visual](CHECKLIST-VISUAL.md), [Regras e atribuição](REGRAS-MARCO2.md) e [Simulações de combate](PLAYTEST-MARCO2.md).

## Jogar no protótipo anterior — editor e lobby

A versão corrigida está nas builds locais `Builds/Visual-Interna/Mac/RPGzin.app` e `Builds/Visual-Interna/Windows/RPGzin.exe`. A release 0.2.2 é anterior a esta interface. Use a mesma build em todos os computadores; o protocolo mudou para impedir conexão de versões incompatíveis. No Windows mantenha toda a pasta da build junto do executável.

1. Selecione **Masmorra**. No mesmo computador, escolha **Jogar como Mestre** ou **Jogar como jogador**. A barra superior permite alternar as duas visões para testar sozinho. Em rede, o Mestre usa **Hospedar sala** e os convidados usam **Entrar na sala**.
2. O jogador escolhe classe e raça no **lobby** e confirma sua ficha. Não recebe mapa, monstros, entradas ou histórico de preparação. Aguarda o Mestre iniciar.
3. O Mestre recebe uma área vazia de **32 × 24 casas**. Em **Estruturas**, escolha **Piso por área** e arraste um retângulo para criar uma sala; repita para salas e corredores de tamanhos diferentes. A área só preenche vazio, preservando estruturas existentes. Piso e parede também têm pincel por casa. Roda ajusta zoom; arraste com **Shift + clique** ou botão do meio move a câmera.
4. Portas fechadas, trancadas ou abertas só podem ser colocadas sobre uma parede existente. Elas mantêm a alvenaria e exibem a folha/abertura e batentes. Em **Entidades**, escolha goblin/lobo e o grupo de encontro. A prévia se encaixa na casa destacada; não aceita parede, vazio, entrada reservada ou outra peça.
5. **Borracha (E, Delete ou Backspace)** permanece ativa até trocar de pincel. Remove primeiro entidade/entrada, depois porta (retorna parede), parede (retorna piso) e piso (retorna vazio). Arraste para várias casas. **Desfazer** restaura a última edição, incluindo o arraste inteiro. Esc cancela área e volta à seleção.
6. Em **Sessão**, defina uma entrada livre e distinta por jogador. **Masmorra pronta · iniciar aventura** libera os jogadores nos pontos escolhidos. Não é mais necessário reservar o canto superior esquerdo. A criação não usa turnos/dados e não enche o histórico da aventura. A edição é bloqueada após iniciar.
7. Durante o jogo, a câmera do jogador acompanha sua peça. Arraste com **Shift + clique** ou com o botão do meio para explorar o terreno já visto e pressione **Espaço** ou **Seguir** para recentralizar. Durante a aventura, **Q** e **E** giram a câmera para a esquerda e a direita em oito direções de 45°, com rotação contínua da perspectiva; no editor, **E** continua ativando a borracha. O terreno fora da visão aparece escurecido; criaturas ocultas não permanecem no mapa. Selecione uma peça e uma ação. O primeiro clique mostra caminho/alvo/custo; o segundo no mesmo destino confirma; Esc ou botão direito cancela. O Mestre rola iniciativa e controla os monstros manuais. No teste local, os monstros automáticos continuam funcionando na visão do jogador.

Não há salvamento nem retomada ao fechar a sessão. Windows real, sessões prolongadas e redes domésticas diferentes continuam pendentes de validação.

## Limites e validação

O desafio dos encontros ainda não foi calibrado por playtest: a simulação automática mostrou que grupos com guerreiro ou ranger ainda sofrem pouco dano, e a Bola de Fogo pode atingir vários encontros. A implementação usa visão por distância presumindo iluminação para humanos, sem sistema completo de luz. Personagens em 0 PV ficam fora de combate, sem testes contra a morte. Não há descanso, recuperação de recursos, inventário, reforços ou edição de mapa durante a aventura. Efeitos visuais e sons sintéticos são simples e podem ser silenciados.

A prévia 0.2.2 passou por 104 verificações automatizadas de regras, 270 simulações reproduzíveis e cenários com três processos Mac via Relay, incluindo três encontros, portas, habilidades, visão e magia. Os quatro efeitos foram inspecionados na build Mac; sons sintéticos podem ser desligados na mesa e o início de sua reprodução foi verificado, com audição humana ainda pendente. A troca de modo, resolução, reversão automática e persistência foram verificadas neste Mac. Ainda requer validação em Windows, computadores em casas diferentes, sessão prolongada, acessibilidade e equilíbrio. Uma build gerada no Mac não comprova execução no Windows.

## Desenvolvimento

Unity 6.3 LTS `6000.3.28f1`, Universal 2D, C#, Input System, Multiplayer Services SDK 2.4.1 e Netcode for GameObjects 2.14.0. O host valida comandos e gera os dados com `RandomNumberGenerator.GetInt32`; clientes recebem visões individuais sem casas e criaturas ocultas. O estado não é persistente.

- `Assets/RPGzin/Core`: regras independentes de Unity, mapa, combate e planejamento de monstros.
- `Assets/RPGzin/Online`: sessão, interface, Relay e verificações optativas entre processos.
- `Assets/RPGzin/Legacy/`: demos acessíveis pela área de diagnóstico do grimório.
- `dotnet run --project Tests/Rules/Rules.csproj`: verificações das regras, permissões e filtragem.
- `dotnet run --project Tests/Playtest/Playtest.csproj`: simulações reprodutíveis de uma ou duas fichas.
- `RPGzin.Editor.VisualBuild.Both`: gera as builds internas em `Builds/Visual-Interna`.
- `RPGzin.Editor.BuildGame.Both`: gera builds em `Builds/Mac` e `Builds/Windows`; Windows usa Mono. Mantenha todos os arquivos de execução juntos no ZIP e exclua pastas `DoNotShip`.

As opções de vídeo permitem escolher resolução e janela/tela cheia, com confirmação em 15 segundos e persistência. Escala em tela cheia foi observada no Mac; mudança de resolução, reversão e persistência foram exercitadas neste Mac; ainda precisam de teste no Windows.

## Histórico

O marco 1 foi entregue nas releases privadas `v0.1.0-online` e `v0.1.1-display`. A prova usava um único mago compartilhado, um encontro e dano provisório de 2d6. Sua verificação incluiu 19 testes de regras e três processos Mac via Relay; Windows e redes externas continuavam pendentes. A demo original segue acessível pelo menu.
