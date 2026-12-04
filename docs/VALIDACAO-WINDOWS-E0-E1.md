# Validação Windows x64 de E0 e E1

03/12/2026, horário de Brasília. Evidências para aceite do idealizador. [Logs, capturas e fixtures](evidence/windows-e0-e1/)

## Retomada no mesmo Windows

E0 permaneceu em `2aec6ffebc3089dcd9b69ff632de11039dfe6fd3` e a compilação da linha de base usa a exportação de `295a8704d2a0977b9325581c5540864639668485`. E1 usa a exportação de `603d3d12bb530915d499fbc28b748e69db09e334`, sob o relatório local `b4074c2a94510d0b1f95182110a79b149d4f9fba`. As worktrees estavam limpas ao retomar. Os resultados de 396 e 578 verificações e os hashes ARQ-06/08 foram reaproveitados. Os hashes dos arquivos locais foram conferidos novamente.

O Hub 4.0.2 instalou o Editor 6000.6.12f1 em `C:/Program Files/Unity/Hub/Editor/6000.6.12f1/Editor/Unity.exe`. O projeto permaneceu em **6000.3.28f1 (8f082d2fe476)**. O instalador oficial dessa versão para Windows x64 passou na assinatura Authenticode. A tentativa para `Program Files` registrou a versão e encerrou com código 0, mas o executável não apareceu nesse caminho. A instalação com a conta sem privilégios de administrador funcionou no caminho `unity-retomada/Unity-6000.3.28f1/Editor/Unity.exe`, relativo à pasta que contém as duas worktrees. A presença de `WindowsStandaloneSupport/Variations/win64_player_nondevelopment_mono/UnityPlayer.dll` confirmou os componentes Windows Mono. [Distribuição oficial do Editor](https://unity.com/releases/editor/whats-new/6000.3.28f1)

Em 03/12/2026, os dois processos batch registraram direitos de licença e conexão com o Package Manager e iniciaram a compilação de scripts. A sessão foi interrompida antes de gerar os jogadores. Em 04/12/2026, os dois retestes batch saíram com código **198**, após o cliente retornar zero direitos de uso correspondentes e o Editor registrar ausência de licença válida. Os arquivos de versão e dependências permaneceram iguais. A alternativa gráfica foi executada separadamente. [Diagnóstico batch de E0](evidence/windows-unity-retomada/e0-licenca-04dez.txt) · [Diagnóstico batch de E1](evidence/windows-unity-retomada/e1-licenca-04dez.txt)

O Editor gráfico de 04/12 obteve direitos de licença e iniciou a importação para as duas revisões. A compilação encontrou `CS0246` para `MaterialReferenceChanger` no conversor do URP 17.3.0. O arquivo fonte e seu `.meta` estavam ausentes tanto no pacote integrado do Editor quanto no cache dos projetos. O caminho absoluto do fonte no Editor instalado no workspace tinha 276 caracteres. O diagnóstico coincide com a falha de instalação com caminho longo investigada pela Unity. Foram preservados os logs e iniciada uma reinstalação da mesma versão em pasta temporária curta, com exportações limpas das mesmas revisões. [Diagnóstico gráfico de E0](evidence/windows-unity-retomada/E0-editor-gui-full-diagnostico.txt) · [Diagnóstico gráfico de E1](evidence/windows-unity-retomada/E1-playmode-full-diagnostico.txt) · [Diagnóstico da Unity](https://discussions.unity.com/t/errors-when-creating-a-new-unity-6-3-urp-project-the-type-or-namespace-name-materialreferencechanger-could-not-be-found/1701487/31)

A reinstalação em `%TEMP%/RZUnity6328/Editor/Unity.exe` terminou com código 0 e conservou **6000.3.28f1 (8f082d2fe476)**. O fonte e o `.meta` passaram a existir e o módulo Mono x64 foi confirmado de novo. Os projetos curtos foram extraídos dos mesmos arquivos `git archive` em `%TEMP%/RZWindows/e0` e `%TEMP%/RZWindows/e1`. A única adição de código à exportação foi o [roteiro de Editor de E1](evidence/windows-unity-retomada/WindowsValidation.cs), que registra a cena, gera o jogador e abre Play Mode.

### E0 · Reteste gráfico de ARQ-04

**PASSOU** no roteiro de reteste com entrada enviada pelo Windows à janela do jogador publicado. A sequência mista anterior foi repetida, incluindo Tab e Enter em **Repor ficha**, prontidão na ficha, F3/F4, retorno à preparação por teclado e um clique em **Voltar ao menu**. Esse último clique preservou **Pronta**. O foco no primeiro botão foi confirmado com Enter, que abriu a preparação. Houve confirmação de foco, navegação e estado compartilhado nos dois sistemas, a 100% de escala. [Sequência exata, coordenadas e espera](evidence/windows-unity-retomada/arq04-reproducao.txt) · [Preparação antes do clique](evidence/windows-unity-retomada/arq04-uitk-volta-preparacao.png) · [Menu após o clique](evidence/windows-unity-retomada/arq04-uitk-volta-menu.png)

**Controle de alteração legítima.** A 640 × 480, um clique no segundo botão retornou ao menu e preservou **Pronta**. Um clique adicional no mesmo ponto acionou o novo segundo botão, agora rotulado **Repor ficha**, produzindo **Pendente** com foco nesse controle. O código da prova reutiliza o segundo botão e aplica a ação conforme a tela atual. Essa segunda ativação explica como obter o estado original, mas a evidência anterior não registra quantos eventos o jogador recebeu. Um defeito com clique único não foi reproduzido. As tentativas com perda de primeiro plano e captura durante a transição de resolução ficaram fora da avaliação. [Clique único](evidence/windows-unity-retomada/arq04-controle-uitk-clique-unico-640.png) · [Clique adicional](evidence/windows-unity-retomada/arq04-controle-uitk-repor-640.png) · [Estado lido no uGUI](evidence/windows-unity-retomada/arq04-ugui-compartilhado.png)

**Conclusão técnica.** Ambos os sistemas cumprem o fluxo da prova isolada. UI Toolkit oferece Tab e Shift+Tab no protótipo publicado e é o candidato para a próxima iteração de menu e ficha. uGUI atendeu o mesmo fluxo com setas e Enter. A decisão de ADR-0005 aguarda aceite. Caso a divergência reapareça com um clique físico, a proposta é capturar os eventos de pressionar e soltar e o acionamento de cada botão com a tela anterior e a nova. Havendo duplicação confirmada, separar a ação de reposição da ação de retorno e testar que cada gesto ativa um único comando.

Teste curto com dispositivos físicos: iniciar a prova em 960 × 680, pressionar F2 e abrir preparação e ficha com Enter. Marcar **Pronta**, usar F3 e F4, voltar à preparação com Tab e Enter e clicar uma única vez em **Voltar ao menu**. O estado deve permanecer **Pronta**, com foco no primeiro botão. Pressionar F1 deve exibir **Pronta** também. A captura automatizada usa eventos do Windows e não comprova o comportamento do dispositivo físico.

### CI hospedado

`gh api` voltou a retornar zero execuções para `2aec6ffebc3089dcd9b69ff632de11039dfe6fd3` e `603d3d12bb530915d499fbc28b748e69db09e334`. O workflow filtra pushes e PRs por destino `main` e aceita disparo manual. A ausência é compatível com a validação nas branches de feature sem disparo manual para esses SHAs. O resultado histórico em `85a5c65` segue atribuído àquela revisão.

### E0 · Build e abertura da linha de base

**PASSOU** em 04/12. No Editor gráfico 6000.3.28f1, o método canônico `RPGzin.Editor.BuildGame.Windows` compilou a `SampleScene.unity` da linha de base `295a870` para Windows x64/Mono. BuildReport registrou sucesso e 281.094 ms de geração do jogador. O processo do Editor encerrou com código 0 em 932.725 ms, incluindo importação inicial. O primeiro lançamento automatizado começou antes do fim do empacotamento e saiu com código 1. Ao abrir o pacote concluído, o jogador carregou Unity e D3D11, exibiu o menu e aceitou os cliques **Jogar → Jogo local → Jogar como Mestre → Sair da mesa**. A mesa mostrou a preparação de 32 × 24 casas e retornou ao submenu de jogo local. [Editor](evidence/windows-unity-retomada/e0-editor-extrato.txt) · [Player](evidence/windows-unity-retomada/e0-player.log) · [Mesa](evidence/windows-unity-retomada/e0-player-mesa.png) · [Retorno](evidence/windows-unity-retomada/e0-player-retorno.png)

### E1 · Editor, Play Mode e jogador Windows

| Verificação | Resultado em `603d3d1` | Evidência |
| --- | --- | --- |
| Compilação e abertura no Editor | **PASSOU.** Compilação de scripts concluída. A cena aberta e incluída explicitamente foi `Assets/Scenes/E1Laboratorio.unity`. | [Editor](evidence/windows-unity-retomada/e1-editor-extrato.txt) |
| Play Mode | **PASSOU.** O Editor registrou `EnteredPlayMode` para `E1Laboratorio.unity`. A Game View exibiu o encontro, recusou o aceite por J2 e aceitou o de J1. A Console da prova exibiu um registro de entrada em Play Mode, zero avisos e zero erros. | [Game View](evidence/windows-unity-retomada/e1-play-mode-inicio.png) · [Rejeição](evidence/windows-unity-retomada/e1-play-mode-rejeicao.png) · [Aceite](evidence/windows-unity-retomada/e1-play-mode-aceite.png) · [Console](evidence/windows-unity-retomada/e1-editor-console.png) |
| Build e abertura do jogador | **PASSOU.** Windows x64/Mono, 280.148 ms, zero erros e dois avisos no BuildReport. Abriu no laboratório em vez da cena padrão de E0 e exibiu o perfil e semente esperados. | [Editor](evidence/windows-unity-retomada/e1-editor-extrato.txt) · [Player](evidence/windows-unity-retomada/e1-player.log) · [Tela inicial](evidence/windows-unity-retomada/e1-player-inicio.png) |
| Roteiro renderizado, rodada | **PASSOU.** J2 indicou J1, foi recusado ao aceitar, e J1 assumiu uma única vez. Quina e ocupação foram recusadas, a rota atravessou J2 e sobraram quatro movimentos. A linha de visão e o alcance do básico foram respeitados. | [Aceite](evidence/windows-unity-retomada/e1-03-aceite-dono.png) · [Rota](evidence/windows-unity-retomada/e1-06-travessia-aliado.png) · [Visão](evidence/windows-unity-retomada/e1-07-linha-de-visao.png) · [Alcance](evidence/windows-unity-retomada/e1-10-alcance.png) |
| Roteiro renderizado, preparo e cura | **PASSOU.** Básico seguido de preparo consumiu três de mana e a principal. O periódico pulsou na abertura de I1. A magia concluiu na rodada 2, deixando a nova principal disponível. J3 curou J1 de 14 para 20 PV. | [Preparo](evidence/windows-unity-retomada/e1-08-basico-e-preparo.png) · [Pulso](evidence/windows-unity-retomada/e1-11-pulso-na-abertura.png) · [Conclusão](evidence/windows-unity-retomada/e1-13-conclusao-e-principal.png) · [Cura](evidence/windows-unity-retomada/e1-15-cura-inspecao.png) |
| Roteiro renderizado, situações controladas | **PASSOU.** O aviso do preparo informou rodada 2, o totem em (2,4) gastou dois de mana e uma bônus, seus detalhes ficaram restritos às identidades autorizadas e I1 destruiu a peça pelo básico. O movimento cancelou o preparo sem reembolso. A ação letal levou J1 a zero PV. Reiniciar repôs a rodada, os candidatos, o mapa e os recursos. | [Aviso](evidence/windows-unity-retomada/e1-16-aviso-preparo.png) · [Totem](evidence/windows-unity-retomada/e1-19-totem-destruido.png) · [Interrupção](evidence/windows-unity-retomada/e1-21-interrupcao-evento.png) · [Morte](evidence/windows-unity-retomada/e1-22-morte.png) · [Reinício](evidence/windows-unity-retomada/e1-23-reinicio.png) |
| Prazos e reinício | **PASSOU.** Os botões manuais avançaram a escolha para J3 e encerraram a decisão por prazo. Com Tempo real ligado, a captura após 31.331 ms mostrou J3 ativo, primeiro candidato, e a de 90.487 ms mostrou `encerramento · prazo`. Reiniciar voltou à escolha inicial com Tempo real desligado e sem eventos de combate da rodada anterior. | [Manual](evidence/windows-unity-retomada/e1-25-prazo-decisao-manual.png) · [Escolha automática](evidence/windows-unity-retomada/e1-26-prazo-escolha-automatico.png) · [Decisão automática](evidence/windows-unity-retomada/e1-27-prazo-decisao-automatico.png) · [Tempos](evidence/windows-unity-retomada/e1-prazos-automaticos.txt) |

Os cliques foram enviados pelo Windows aos controles renderizados. A sequência alternou as três identidades e Mestre, preservando a distinção entre identidade selecionada e turno ativo. A primeira leitura por OCR cortou rótulos de alguns botões. O roteiro passou a identificar a geometria na imagem e voltou a confirmar o estado visual depois de cada ação. Nenhum comando de combate foi chamado diretamente por esse roteiro.

Os avisos C# observados foram `CS0108` e `CS0414` em `DungeonView.cs`, além de avisos de variantes de shader removidas na importação. Os jogadores abriram com D3D11 na Radeon. Os logs de execução coletados não contêm exceções impeditivas. O jogador E1 encerrou com código 0. `ProjectVersion.txt`, `Packages/manifest.json` e `Packages/packages-lock.json` mantiveram o conteúdo das revisões exportadas.

### Reprodução dos builds recuperados

Usar as duas exportações limpas da tabela de revisões e o Editor 6000.3.28f1 com Windows Build Support Mono. Na exportação E1, colocar a [orquestração de Editor](evidence/windows-unity-retomada/WindowsValidation.cs) em `Assets/RPGzin/Editor/WindowsValidation.cs`. No PowerShell, apontar `$unity` para o executável e `$e0` e `$e1` para as exportações. A execução gráfica abaixo usou a licença da conta normal.

```powershell
& $unity -quit -projectPath $e0 -executeMethod RPGzin.Editor.BuildGame.Windows -logFile E0-editor.log
& $unity -projectPath $e1 -executeMethod RPGzin.Editor.WindowsValidation.BuildAndPlayLaboratory -logFile E1-editor.log
```

Conferir o marco de sucesso do build e o pacote completo antes de executar `Builds/Windows/RPGzin.exe` ou `Builds/WindowsLab/RPGzinE1.exe`. Os dois executáveis têm cabeçalho PE32+ x64 (máquina `0x8664`). A Unity gera o mesmo launcher; os arquivos de cena têm hashes diferentes. [Hashes e comandos](evidence/windows-unity-retomada/builds-windows-x64.txt)

### Pendências para aceite

- **E0.** A linha de base no Windows e o reteste isolado de ARQ-04 passaram. A escolha de UI em ADR-0005 aguarda decisão explícita. O roteiro físico acima permite conferir a divergência original caso volte a ocorrer. As medições de PARAM-08/09 que dependem de cena representativa, escala ampliada ou tecnologia assistiva seguem no recorte próprio.
- **E1.** CLI, restauração autoritativa, Editor, Play Mode, build e roteiro gráfico Windows passaram no recorte do laboratório. A validação de REG-04 numa candidata representativa continua distinta do encontro sintético. O fechamento de E0 e E1 depende do aceite explícito.

A matriz da primeira rodada aparece abaixo como histórico. A retomada de 04/12 substitui seus bloqueios de Editor, Play Mode e jogador Windows. Rede real e reconexão continuam fora desta validação.

## Ambiente e revisões

- Windows 26H2 x64, build 26300.9974. Ryzen 5 3600, 6 núcleos e 12 processadores lógicos, 15,93 GiB de RAM, Radeon RX590 GME, 1360 × 768 e escala de 100% (96 DPI). Havia 67,29 GiB livres em C: antes dos downloads.
- SDK oficial .NET 11.0.100 x64, extraído em pasta portátil e conferido pelo SHA-512 publicado pela Microsoft. Unity exigido pelas duas revisões: 6000.3.28f1 (8f082d2fe476). Editor e Hub ausentes nos caminhos e registros consultados. Módulo Windows Build Support e licença utilizável indisponíveis para verificação. [SDK](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) · [Unity](https://unity.com/releases/editor/whats-new/6000.3.28f1)
- Clone original limpo na branch `ui-lobby-selecao`, HEAD `b0583b23f9064fe33eeac30040d4dc9a3aae2071`, dois commits atrás do upstream. `git fetch origin` terminou com código 0. Criadas worktrees separadas, E0 em HEAD destacado e E1 em `codex/validacao-windows-e0-e1`. O clone original conservou branch, HEAD e estado. [Remoto](https://github.com/Jota0404/RPGzin-Prototipo)

| Referência | SHA completo | Uso |
| --- | --- | --- |
| E0, `origin/feature/e0-validacao` | `2aec6ffebc3089dcd9b69ff632de11039dfe6fd3` | Pilotos, suíte e critérios do marco |
| Linha de base E0 | `295a8704d2a0977b9325581c5540864639668485` | Suíte executada de exportação limpa. As fontes da suíte são iguais às da ponta E0. |
| E1, `origin/feature/e1-a` | `603d3d12bb530915d499fbc28b748e69db09e334` | Suíte, fixtures e inspeção do laboratório |
| Tag `teste-windows-e0-e1-20261203` | `d40bbea824f977dc101cfc266126c15fb94e2b8d` | Reprodução histórica do código E1 em exportação limpa |
| Registro de empacotamento ARQ-04 | `a32bfedc70a652db93ad98d13a6d8038414ee9d1` | Prova isolada compilada no macOS para Windows x64. A árvore `Tests/UiProbe` é igual neste commit, em E0 e na tag. |

Após `d40bbea`, E1 ganhou restauração por eventos resolvidos e checkpoint (`56c879c`), novos controles e provas do laboratório (`ed1f8e8`), versionamento de ameaça e continuidade do agendador (`ca288d3`), limpeza de seleção e retorno privado na troca de identidade (`a98a196`), auditoria (`1b82f6a`), teste de continuidade de pulsos e controle (`02e37f6`) e atualização documental (`603d3d1`). O diff de `02e37f6` para `603d3d1` contém apenas dois documentos e conserva o código das fixtures. As 23 verificações adicionais refletem essas extensões.

## E0

| Critério | Revisão | Procedimento | Esperado | Evidência | Estado |
| --- | --- | --- | --- | --- | --- |
| E0-01, CON-06, E0-03 | E0 | Conferir roteiro, parâmetros, decisões e inventário | Referências e pendências explícitas | [Acompanhamento](ACOMPANHAMENTO.md), [referência de conteúdo](REFERENCIA-CAVERNAS-IGNEAS.md) | AGUARDA ACEITE |
| E0-02, ARQ-14 | Base e E0 | Exportar a base e executar a suíte, comparar as fontes, conferir isolamento e metadados do editor | 396 verificações por revisão e Unity 6000.3.28f1 | [Base](evidence/windows-e0-e1/e0-baseline.log), [E0](evidence/windows-e0-e1/e0-regras.log) | PASSOU |
| E0-02, build e inicialização do jogo base | Base | Gerar Windows x64 com `BuildGame.Windows`; abrir `RPGzin.exe` e testar menu, mesa local e retorno | Build válido e execução do jogo de referência | Método usa `Assets/Scenes/SampleScene.unity`. O ZIP disponível contém o comparativo ARQ-04. | BLOQUEADO |
| ARQ-04, integridade e inicialização | Artefato da release | Conferir SHA-256, cabeçalho e dados do jogador; abrir o comparativo | ZIP íntegro, PE32+ x64, menu visível e encerramento com Esc | [Log do jogador](evidence/windows-e0-e1/arq04-player.log), [release](https://github.com/Jota0404/RPGzin-Prototipo/releases/tag/teste-windows-e0-e1-20261203) | PASSOU |
| ARQ-04, navegação, foco e estado | Artefato da release | Percorrer menu, preparação e ficha com eventos de teclado e mouse enviados ao jogador Windows, inspecionar capturas | Estado compartilhado, foco visível e ações acessíveis nos dois sistemas | Comparativo abaixo | PASSOU |
| ARQ-04, decisão de interface | E0 | Rever o comparativo e a integração prevista | Deliberação explícita de ADR-0005 | [ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md) | AGUARDA ACEITE |
| PARAM-01–04, pilotos de bancada | E0 | Executar planejador e piloto pareado | Alvos validados e resultados conforme tabelas | [Planejador](evidence/windows-e0-e1/e0-planejador.log), [piloto](evidence/windows-e0-e1/e0-piloto.log) | PASSOU |
| PARAM-08/09, escala da prova | Artefato da release | F3/F4, capturar cliente e DPI | 640 × 480 e 960 × 680 legíveis, DPI 96 | Capturas vinculadas abaixo | PASSOU |
| PARAM-08/09, encontro representativo e acessibilidade ampliada | E0 | Medir quadros em cena representativa, texto a 200%, avisos sem cor e leitor de tela | Amostras de execução e critérios do roteiro | [Método e dependências](PARAM-08-09.md) | NÃO EXECUTADO |
| CI-01, CI hospedado | E0 e E1 | Consultar Actions por SHA | Execução atribuível ao SHA | Zero execuções nas duas pontas. Execução histórica bem-sucedida em `85a5c654ad4c11795bf219147ea96b5cb24e983c`. [CI histórico](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47026032533) | NÃO EXECUTADO |

O ZIP ARQ-04 conferiu em `Get-FileHash -Algorithm SHA256` e no manifesto da release: `f1deab27723de690cc212adb06e28a142d923f0aa378c8b5bf33aa430ac88426`. São 33.948.948 bytes comprimidos e 92.072.414 bytes extraídos em 145 arquivos. O executável publicou cabeçalho `PE 0x4550, machine 0x8664, magic 0x20B` e SHA-256 `fbd073ca59c4918edbc6704f5393cf59021173af11714c00db4212c50117492b`. A origem de código vem do registro de empacotamento e da identidade das fontes; o jogador não informou um SHA Git embutido. O log confirma Unity 6000.3.28f1, carga de assemblies, inicialização do Input System e D3D11 na Radeon. O filtro do jogador selecionou D3D11 após descartar D3D12 por feature level. Esc encerrou com código 0.

Planejador, p50/p95 em ms: arena 7×5 **0,0753/0,1318**, aberto 32×24 **48,6943/59,3755**, isolado 32×24 **23,6158/27,4101**. São 200 chamadas por caso após 20 de aquecimento. Sem orçamento de aceite de hardware derivado dessas medidas. O piloto com semente 32 reproduziu dano 20→14 PV, cura 14→20 PV com sobrecura 3 e absorção 5, com as linhas de controle previstas.

### Comparativo ARQ-04

A entrada foi enviada pelo Windows ao jogador em primeiro plano por eventos de teclado e mouse. As ações percorreram a interface e as capturas mostram a área cliente. A repetição com dispositivos físicos fica no roteiro de aceite.

| Verificação | uGUI | UI Toolkit |
| --- | --- | --- |
| Menu, preparação, ficha e retorno | Enter abriu preparação; clique abriu ficha; Enter alterou prontidão. ↓ moveu o foco para voltar, Enter retornou à preparação e clique voltou ao menu. [Ficha e foco](evidence/windows-e0-e1/arq04-ugui-foco-voltar.png) | Tab e Enter repuseram a ficha no menu; Shift+Tab voltou ao primeiro controle. Enter abriu preparação, clique abriu ficha e Enter alternou prontidão. Tab e Enter voltaram à preparação; clique voltou ao menu. [Shift+Tab](evidence/windows-e0-e1/arq04-uitk-foco-shift-tab.png) · [Retorno à preparação](evidence/windows-e0-e1/arq04-uitk-volta-preparacao.png) |
| Foco e estado compartilhado | Indicador `>` seguiu a seta e voltou ao primeiro botão ao navegar por teclado. Prontidão sobreviveu ao retorno, e F1 exibiu a alteração feita em UI Toolkit. [Menu com prontidão](evidence/windows-e0-e1/arq04-ugui-volta-menu.png) · [Retorno por F1](evidence/windows-e0-e1/arq04-ugui-teclado-estado-compartilhado.png) | F2 abriu o menu com a prontidão deixada por uGUI. O marcador `>` e a borda do botão mostraram o foco. O reteste passou da ficha ao menu por Tab e Enter, e da preparação ao menu por clique, conservando Pronta e mostrando o foco no primeiro botão. [Troca por F2](evidence/windows-e0-e1/arq04-uitk-menu-pronto.png) · [Teclado](evidence/windows-e0-e1/arq04-uitk-teclado-menu.png) · [Clique](evidence/windows-e0-e1/arq04-uitk-depois-clique-voltar.png) |
| Dimensões e escala do Windows | Mudou de 960 × 680 para 640 × 480, com rótulos, estado e foco visíveis. [960 × 680](evidence/windows-e0-e1/arq04-menu-ugui.png) · [640 × 480](evidence/windows-e0-e1/arq04-ugui-640-menu.png) | F3 alterou para 640 × 480 e F4 restaurou 960 × 680, com o mesmo estado e os mesmos controles. [640 × 480](evidence/windows-e0-e1/arq04-uitk-ficha-640.png) · [960 × 680](evidence/windows-e0-e1/arq04-uitk-restaurado-960.png) |

As primeiras tentativas perderam o primeiro plano ou usaram coordenadas de 960 × 680 após o jogador memorizar 640 × 480. O reteste fixou a resolução inicial e conferiu o estado de foco da janela. A seta para baixo foi repetida com o sinalizador de tecla estendida do Windows, e o foco mudou para o segundo botão.

Uma sequência mista de redimensionamento, teclado e clique exibiu Pendente no menu de UI Toolkit após mostrar Pronta na preparação. O passo esperado era conservar Pronta. O reteste mínimo isolou a volta ao menu a 960 × 680, primeiro com Tab e Enter e depois com um clique em Voltar ao menu, mantendo Pronta nos dois casos. A causa da divergência na sequência mista ficou indeterminada e será conferida no aceite com dispositivos físicos. [Antes da divergência](evidence/windows-e0-e1/arq04-uitk-volta-preparacao.png) · [Divergência observada](evidence/windows-e0-e1/arq04-uitk-volta-menu.png) · [Antes do clique isolado](evidence/windows-e0-e1/arq04-uitk-antes-clique-voltar.png) · [Depois do clique isolado](evidence/windows-e0-e1/arq04-uitk-depois-clique-voltar.png)

## E1

| Critério | Revisão | Procedimento | Esperado | Evidência | Estado |
| --- | --- | --- | --- | --- | --- |
| REG-01–03, REG-05, ARQ-03/15 | E1 | Suite CLI e inspeção das asserções | Ficha elegível e congelada, validação de pacote, executor e resolução numérica conforme contrato | [Log completo](evidence/windows-e0-e1/e1-regras.log) | PASSOU |
| REG-04, encontro controlado | E1 | Quatro variantes pareadas da suíte | Encerrar com mesma base e medir contribuição de proteção, cura e dano | `EncounterOutcomeTests`, log E1 | PASSOU |
| REG-04, cenário representativo | E1 | Repetir pares no conteúdo jogável acordado | Faixas e cenário aprovados | Banco experimental atual | AGUARDA ACEITE |
| REG-06/07 | E1 | Simular relógio e iniciativa; exercitar efeitos, habilidades e recursos | Ordem e controles D1–D4, sem ativação ou débito indevido | `SchedulerTests`, `TimingTests`, `OpeningTests`, `EffectsTests` no log E1 | PASSOU |
| REG-08 e OBS-01 | E1 | Derrota, checkpoints, recompensas, diagnóstico e replay | Retomar estado correto, recompensa única e informação rastreável | `RecoveryTests`, `DiagnosticsTests` no log E1 | PASSOU |
| ARQ-06/07 | E1 e tag histórica | Compilar e executar CLI e gerar fixture ARQ-06 por revisão | 578 na ponta, 555 na tag, assinatura conforme referências | [E1](evidence/windows-e0-e1/e1-regras.log), [tag](evidence/windows-e0-e1/e1-tag-regras.log), [manifesto](evidence/e1-fixtures.sha256) | PASSOU |
| ARQ-08 | E1 | Reconstituir desde a origem e checkpoint com sufixo, continuar os turnos | Mesmo hash e campos, rejeições de integridade, continuidade sem ressorteio ou gasto duplicado | [Asserções e hash](evidence/windows-e0-e1/arq-08.log), [contrato](blueprint/ARQ-08-ESTADO-AUTORITATIVO.md) | PASSOU |
| Laboratório, sessão via CLI | E1 | Executar `E1LabTests` no núcleo | e1-num-0, semente 32, cinco atores, comandos e permissões conforme roteiro | Asserções “laboratório” no log E1 | PASSOU |
| Laboratório, compilação e abertura do Unity | E1 | Abrir explicitamente `Assets/Scenes/E1Laboratorio.unity` | Importação e compilação com editor exigido | Cena presente. Editor e licença não localizados. | BLOQUEADO |
| Laboratório, Play Mode | E1 | Reproduzir roteiro em Game View com teclado e mouse | Resultado gráfico de cada situação e identidade | [Roteiro canônico](LABORATORIO-E1.md) | BLOQUEADO |
| Laboratório, player Windows x64 | E1 | Build com a cena E1, abertura e roteiro interativo | Laboratório como cena inicial e logs do jogador | Método padrão usa SampleScene. A release histórica contém apenas a suíte CLI de E1. | BLOQUEADO |
| Rede real e reconexão | E0/E1 | Ensaio com participantes e ambientes de rede | Evidência própria de transporte, sessão e identidade | Fora da execução local desta rodada | NÃO EXECUTADO |

A suíte cobre elegibilidade e congelamento em `Program` e `NumericStatsTests`; arquivos de conteúdo em `AbilityPackageTests`; custos, rejeição sem mutação e reenvios em `AbilityTests` e `AutomaticAbilityTests`; acerto, defesa, crítico, mitigação, absorção, cura e sobrecura em `NumericCombatTests` e `NumericCommandTests`; quinas, ocupação e aliados em `MovementCommandTests`. `ThreatTests`, `MartialTests` e `TotemBoardTests` verificam ameaça, provocação autorizada, raiva, posturas e totens. Nenhuma alteração foi feita no kit Vanilla do paladino.

ARQ-08 está implementado na ponta. `RestoreResolved` compara a autoridade ao vivo com os dois caminhos de restauração. As asserções usam `ForbiddenDice` durante a reconstrução e conferem deduplicação, recursos, prazos, preparo, efeitos, recompensas e continuidade de pulsos após restaurar. Estado final canônico `7c3906d9e66299b92c1c49e5229acfdb65b8cf6068eaf16781c4e38dbfd9ef05`, 16 eventos e checkpoint na sequência 14.

| Arquivo | SHA-256 Windows | Comparação |
| --- | --- | --- |
| ARQ-06 JSON, E1 | `ebcea47720a91c551cd2bf9ff0e6e93082e0e5582c1ec9b23ce68939d5dd20c4` | Igual ao manifesto de `02e37f6`, mesmas fontes em E1 |
| ARQ-08 binário, E1 | `bbc3e778a9e945f58ddd74cd94b862cc8b8fa992453f3e8fc6c9b5ea62f15cf3` | Igual ao manifesto de `02e37f6` |
| ARQ-06 JSON, tag | `ebcea47720a91c551cd2bf9ff0e6e93082e0e5582c1ec9b23ce68939d5dd20c4` | Igual à referência da própria tag |

## Reproduzir os comandos

Os logs incluem comando, código de saída, duração e saída completa, com caminhos pessoais substituídos. Use o SDK 11.0.100 x64. Execute cada linha na raiz da revisão correspondente e registre `$LASTEXITCODE` imediatamente. A linha de base usou `git archive` dos caminhos `Assets/RPGzin/Core`, `Assets/RPGzin/Lab/E1LabSession.cs` e `Tests/Rules`. A exportação da tag incluiu também `Assets/RPGzin/Resources/E1`.

| Raiz | Comando | Saída do processo / duração |
| --- | --- | --- |
| Base | `dotnet run --project Tests/Rules/Rules.csproj` | 0 / 12.300 ms |
| E0 | `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers` | 0 / 13.438 ms |
| E0 | `dotnet run --project Tests/Benchmarks/Planner/Planner.csproj --configuration Release --disable-build-servers` | 0 / 24.203 ms |
| E0 | `dotnet run --project Tests/Benchmarks/LabPair/LabPair.csproj --configuration Release --disable-build-servers` | 0 / 8.100 ms |
| E1 | `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers` | 0 / 17.898 ms |
| E1 | `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --arq-06 docs/evidence/windows-e0-e1/arq-06.json` | 0 / 4.904 ms |
| E1 | `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-08 docs/evidence/windows-e0-e1/arq-08.bin` | 0 / 2.185 ms |
| Tag | Mesmo comando da suíte E1 | 0 / 12.386 ms |
| Tag | `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --arq-06 arq-06-windows.json` | 0 / 4.347 ms |

Para cada fixture use `Get-FileHash -LiteralPath <arquivo> -Algorithm SHA256` e compare com a referência do mesmo SHA. Para reproduzir a consulta hospedada use `gh api 'repos/Jota0404/RPGzin-Prototipo/actions/runs?head_sha=<SHA-completo>' --jq '.total_count'`. Para baixar ARQ-04 use `gh release download teste-windows-e0-e1-20261203 --repo Jota0404/RPGzin-Prototipo --pattern ARQ-04-Windows-x64.zip`. Verifique a assinatura, use `Expand-Archive` e abra `UiProbe/E0UiProbe.exe` mantendo todas as dependências juntas.

## Roteiro mínimo de aceite e proposta para o acompanhamento

**E0.** No ZIP autenticado, repetir o [roteiro ARQ-04](../Tests/UiProbe/README.md) nos dois sistemas, incluindo o fluxo por teclado, mouse, troca de tecnologia e ambos os tamanhos. Conferir o log e registrar eventuais diferenças com teclado físico. Com Unity 6000.3.28f1 licenciado e Windows Build Support, gerar ou recuperar o jogador da linha de base, abrir menu → jogo local → mesa → menu e registrar o log e a origem do binário. Validar separadamente os limites de PARAM-08/09 quando houver a cena representativa. Proposta para o acompanhamento: registrar a reprodução Windows do núcleo e pilotos e anexar o comparativo à decisão pendente de ADR-0005.

**E1.** No editor indicado, abrir `E1Laboratorio.unity`, entrar em Play Mode e executar a rodada e as situações controladas do [roteiro](LABORATORIO-E1.md). Confirmar indicação por J2, rejeição como J2, aceite como J1, quina/ocupação/travessia e alcance/visão. Fazer básico/preparação, pulso na abertura inimiga, conclusão na rodada seguinte com a principal preservada e cura por J3. Repetir aviso de preparo, totem, interrupção, morte, reinício e alternância de identidades. Conferir tempo real desligado na abertura e após reinício, vencer prazos manualmente e depois esperar os prazos automáticos com tempo real ligado (30/60 s no laboratório). Selecionar explicitamente a cena no perfil de build Windows x64, abrir o executável e repetir o roteiro. Proposta para o acompanhamento: registrar 578 aprovações e paridade ARQ-06/08 em Windows, manter o laboratório gráfico e o recorte representativo de REG-04 pendentes e submeter as etapas a aceite explícito.
