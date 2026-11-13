# RPGzin pros crias

Mesa virtual 2D para mestrar e jogar com amigos. **Todo o MVP é 2D.** Uma migração futura ao 3D não faz parte desta entrega.

## Estado real · 13 de novembro de 2026

**Marco 1 — prova online 0.1.1 implementada.** Tabuleiro 8×8, um mago e dois goblins, com modo local, hospedagem e entrada por código usando Unity Relay. O Mestre hospeda no Mac ou Windows; até dois convidados podem entrar. Neste encontro há um único mago: o primeiro convidado recebe seu controle, o segundo acompanha, e o Mestre pode transferir o controle pela barra superior. Fichas individuais fazem parte do marco 2.

- Regras e estado em C# independente do Unity; interface e rede em camadas separadas.
- Host valida permissão, revisão do estado, sequência do pedido, movimento, turno, magia e ajuste de PV. Clientes enviam pedidos; não sorteiam dados nem confirmam dano.
- Dados independentes com `RandomNumberGenerator.GetInt32`, uma única soma de 2d6 para os alvos da magia, histórico dos últimos 40 eventos e animação baseada no resultado confirmado.
- Números da demo preservados: alcance 4, área 3×3, três casas por turno, goblins com 12 PV. **Ainda não são as regras SRD do marco 2.**
- A demo original permanece no menu **Abrir demo original (local)**, com seu código preservado.
- Sem salvamento ou retomada depois que o host fecha.

**Verificado:** 19 verificações automatizadas das regras; dois processos Mac conectados localmente; dois processos Mac conectados pelo Relay real e depois um host pela interface com dois convidados simultâneos, com estados finais idênticos após movimento, magia, dano, ajuste de PV e turno. Evidências em `docs/evidence`. Build Windows x64 gerada no Mac com o módulo oficial Mono.

**Ainda precisa de teste humano:** execução no Windows, conexão entre casas distintas e sessão prolongada. O teste Relay no mesmo Mac não comprova esses cenários. O roteiro está em [docs/TESTES.md](docs/TESTES.md).

## Baixar e jogar no Windows

1. Abra a [release 0.1.1 — prova online](https://github.com/Jota0404/RPGzin-Prototipo/releases/tag/v0.1.1-display), conectado ao GitHub com uma conta que tenha acesso ao repositório privado. Se aparecer 404, confira a conta e o convite ao repositório.
2. Em **Assets**, baixe **RPGzin-Windows.zip**. Os arquivos **Source code** não são o jogo pronto.
3. Clique com o botão direito no ZIP → **Extrair Tudo**. Abra a pasta extraída e execute **RPGzin.exe**. Mantenha todas as pastas e DLLs juntas. Unity e VS Code não são necessários no PC do jogador.
4. Para jogar sozinho como Mestre, escolha **Jogar localmente**.
5. Selecione o mago, mova-o para perto dos goblins e use **Iniciar encontro**. Escolha **Bola de Fogo**, veja a prévia e clique numa casa ao alcance. Confira os dados e os PV. Use **Próximo turno** para recuperar movimento e ação.

## Hospedar e entrar pela internet

1. Todos usam a mesma versão. O Mestre escolhe **Hospedar sala** e compartilha o código com os convidados.
2. Cada convidado digita o código e escolhe **Entrar na sala**. Não é necessário redirecionar portas do roteador. A autenticação Unity é anônima; não pede conta Unity ao jogador.
3. O Mestre inicia o encontro e pode ajustar PV, reiniciar a demo ou passar o controle do mago. O convidado controlador pode mover, lançar magia e passar o turno.
4. Compare nas duas telas posição, turno, dados, histórico e PV. Para testar sozinho no Windows, abra duas instâncias do executável: hospede numa e entre na outra.
5. Mantenha o host aberto. Se ele fechar, a sessão acaba; hospede novamente para obter outro código. **Sair da mesa** volta ao menu.

Para hospedar no Mac, use **RPGzin-Mac.zip** da mesma release ou o Unity 6.3 LTS (`6000.3.28f1`) com `Assets/Scenes/SampleScene.unity` em Play. O pacote Mac é uma build de teste local sem notarização Apple.

Se houver erro, confira internet, versão, código e se a sala continua aberta. O menu mostra o motivo disponível. Para isolar problemas de internet, há um teste opcional exclusivamente no mesmo computador, usando **Hospedar teste local** e **Entrar no teste local**.

## Desenvolvimento e builds

Unity 6.3 LTS `6000.3.28f1`, Universal 2D, Input System, Multiplayer Services SDK `2.4.1`, Netcode for GameObjects `2.14.0`, Unity Transport resolvido pelo pacote. O projeto já está vinculado ao Unity Cloud existente; nenhum token ou credencial deve entrar no Git.

- `Assets/MoverHeroi.cs`: demo original preservada.
- `Assets/RPGzin/Core/Encounter.cs`: regras, comandos, estado, dados e permissões.
- `Assets/RPGzin/Online`: menu, apresentação, Relay, transporte e verificação optativa entre processos.
- `Assets/RPGzin/Editor/BuildGame.cs`: menus **RPGzin → Gerar Windows x64 / Gerar Mac**. `RPGzin.Editor.BuildGame.Both` gera ambos em execução de linha de comando.
- `Tests/Rules`: verificações sem dependências externas; comando `dotnet run --project Tests/Rules/Rules.csproj` com SDK .NET 11.

Instale o módulo **Windows Build Support (Mono)** da mesma versão no Unity Hub. A build usa Mono para gerar Windows no Mac. Resultado: `Builds/Windows/RPGzin.exe` e arquivos de apoio. `Builds` fica fora do Git. O ZIP deve conter todos os arquivos de execução e excluir pastas `DoNotShip`.

[Integração oficial Relay + Netcode usando Multiplayer Services SDK](https://docs.unity.com/en-us/mps-sdk/tutorials/relay-and-ngo).

## Marco 2 · dungeon 2D (a implementar)

Dungeon curta com até três encontros. O Mestre joga no Mac e recebe um ou dois jogadores no Windows, de casas diferentes. O primeiro marco é testar o encontro existente entre dois computadores, com posição, turno, rolagem e PV sincronizados. O salvamento fica para depois desse primeiro teste.

- [x] **Base da sessão online.** Implementada e testada em dois processos Mac via Relay. Teste Windows entre casas ainda pendente.
- [ ] **Personagens.** Fichas prontas de guerreiro, mago e ranger com arco, combináveis com humano, elfo e anão. Cada personagem tem duas ou três opções de habilidades. O mago começa com Bola de Fogo. Cores de cabelo, roupa e pele ficam para depois do primeiro teste.
- [ ] **Combate.** Subconjunto de D&D 2024, com SRD 5.2.1 como referência. Movimento por casas, iniciativa, turnos, CA, ataques, críticos, testes de resistência, surpresa, ataques de oportunidade e PV. Registrar os dados individuais, modificadores e total da rolagem.
- [ ] **Dungeon.** O Mestre prepara paredes, portas e monstros antes da sessão. Os jogadores podem abrir portas comuns e, diante de uma porta trancada, tentar destrancar com Destreza ou arrombar com Força. A porta continua fechada se o teste falhar. A edição do mapa e os reforços durante a sessão ficam para uma etapa posterior.
- [ ] **Visão.** Cada jogador vê a partir do próprio personagem. Elfos e anões enxergam mais longe. Paredes e portas fechadas bloqueiam a visão. Abrir uma porta atualiza a linha de visão. O Mestre enxerga o mapa inteiro.
- [ ] **Monstros.** Goblins e lobos têm ações próprias. O Mestre pode controlá-los ou delegar as ações por monstro. No automático, considerar alvos alcançáveis e evitar ataques de oportunidade quando houver alternativa. Entre opções equivalentes, priorizar menor PV atual e, em caso de empate, o maior número de aliados do monstro adjacentes ao alvo.
- [ ] **Apresentação.** Animações simples de espada, flecha, escudo e magia, com sons conforme os recursos disponíveis.

## Como manter este registro

Ao fechar uma etapa, atualize o estado do projeto e marque o item correspondente. Registre a data, a mudança jogável, como ela foi testada e o próximo passo. Atualize as instruções de teste quando mudar o fluxo da demo.

## Opções de vídeo · 0.1.1

Menu e barra da sala proporcionais à tela. Abra **Opções de vídeo** no menu ou **Opções** durante a partida. Escolha resolução e Janela/Tela cheia, clique Aplicar e Manter. Sem confirmação em 15 segundos, a configuração anterior retorna. A escolha confirmada fica salva. Builds Mac e Windows compiladas; escala em tela cheia observada no Mac. Troca de resolução, retorno automático e persistência ainda requerem teste manual completo, especialmente no Windows.
