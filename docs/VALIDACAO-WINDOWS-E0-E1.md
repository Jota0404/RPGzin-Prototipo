# Validação Windows x64 de E0 e E1

03/12/2026, horário de Brasília. Evidências para aceite do idealizador. [Logs, capturas e fixtures](evidence/windows-e0-e1/)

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
