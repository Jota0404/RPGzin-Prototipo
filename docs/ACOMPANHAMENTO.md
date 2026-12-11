# RPGzin | Acompanhamento

**Atualizado em 11/12/2026 para registrar o aceite do recorte de E4-F no Mac e no Linux.** Base integrada `4037284692a088d5e321e6b3b0b14067d6f22f30` ([PR #32](https://github.com/Jota0404/RPGzin-Prototipo/pull/32)). Referência técnica inicial `295a870`, confirmada pelo idealizador e fixada pela tag local anotada `baseline-e0-20261202`. Este registro vivo segue o [roadmap canônico](blueprint/03-ROADMAP.md), o [guia de contribuição](blueprint/06-GUIA-DE-CONTRIBUICAO.md) e o [modelo v2.5](blueprint/TRACKER-MODELO.md).

## Etapas e aceite do usuário

| Etapa | Estado | Dependência e condição de passagem | Aceite explícito do usuário |
| --- | --- | --- | --- |
| E0 | concluído com teste de polimento pendente | Sete critérios de saída conferidos. Revisão por pares da consolidação na rodada de polimento, com o [roteiro documental de E0](FECHAMENTO-E0.md#condição-para-encerrar-e0). | João confirmou o encerramento em 04/12/2026 no chat Gestor Geral. |
| E1 | concluído por confirmação do idealizador | A auditoria abaixo conserva as ressalvas técnicas, de evidência e de produto por critério na revisão em que foram observadas. | João confirmou o encerramento em 04/12/2026 no chat Gestor Geral. Os aceites anteriores de E1-A.01–05 e E1-A.06 seguem registrados. |
| E2 | concluído com teste de polimento pendente | Entrega funcional aceita no recorte experimental. Polimento visual e execução em Windows real pendentes. | João aceitou E2 em 04/12/2026 após confirmar a gravação e a reabertura da ficha no Unity. |
| E3 | aceito para a passagem à VS em loopback | Rodada Relay em duas redes ainda aberta na [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22). | João autorizou começar no Mac em 05/12/2026 com essa ressalva. |
| VS | aceito em loopback no Mac | Integrado na `main` pelo PR #28 antes de E4-B. Rede real, Windows, teste de polimento e decisões de conteúdo propostas seguem pendentes. | João aceitou o recorte local no chat Gestor Geral em 10/12/2026. |
| E4-A | concluído no recorte de laboratório | IA-05 exercitada em laboratório com percepção, perseguição e espera. Integração à partida exercitada em E4-B. | João aceitou o recorte de laboratório em 05/12/2026 no chat Gestor Geral. |
| E4-B | aceito no recorte validado no Mac | IA-02 e recortes de IA-03/04/05 na partida automática. Integrado na `main` pelo PR #29. | João aceitou e fez o merge em 10/12/2026. |
| E4-C | recorte técnico aceito no Mac | Coordenação de turnos e detecção na fatia. Alertas, patrulhas e reforços automáticos aguardam definição do encontro. | João aceitou e fez o merge em 10/12/2026. |
| E4-D | recorte sintético aceito no Mac | IA-06 e recorte de ARQ-16, com duas fases, sinais, respostas e encerramentos exercitados. | João aceitou e fez o merge em 10/12/2026. |
| E4-E | recorte do diretor aceito no Mac | Ciclo sintético sem mestre, fuga, derrota e retomada por checkpoint. Fatia no Mac em loopback. | João aceitou e fez o merge em 10/12/2026. |
| E4-F | piloto técnico aceito no Mac e no Linux | Matriz de laboratório, paridade Mac/Linux e medição de desempenho. Prova em Windows real e limites de desempenho pendentes. | João aceitou em 11/12/2026. O merge fica com João. |

Em 03/12/2026, João autorizou avançar em desenvolvimento independente do roteiro gráfico de ARQ-04, começando pela simulação de REG-06. Em 04/12 confirmou a passagem de E0, E1 e E2. Em cada fechamento de bloco, registrar responsável e estimativa quando definidos, ID do critério pai, revisão, evidência, impeditivo e aceite aplicável. Ao atender os critérios técnicos da etapa, registrar **em validação**, apresentar um roteiro e aguardar aceite explícito. Se houver defeito, corrigir e reapresentar a mesma etapa.

## E0 · Prontidão e referência

| Bloco | Critérios | Estado | Evidência e referência | Falta para validação |
| --- | --- | --- | --- | --- |
| Recorte de produto | [E0-01](blueprint/03-ROADMAP.md#e0-01-proposta) | concluído | DEC-03, DEC-09/24 e DEC-51–53 registram os dois modos, combate por blocos, trio, classes e facções. Em 03/12/2026, João aprovou três personagens, controle múltiplo autorizado pelo grupo e pausa quando faltar mestre em sessão com mestre ([DEC-56 e ADR-0017](blueprint/adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md)). | A implementação e os testes da política de ausência seguem pelos critérios de sessão. |
| Referência de conteúdo | [CON-06](blueprint/03-ROADMAP.md#con-06-proposta) | concluído (referência aprovada) | Cavernas Ígneas Vanilla 1.12 (DEC-57) e RD02/vMaNGOS para posições e patrulhas. [Inventário histórico](REFERENCIA-CAVERNAS-IGNEAS.md) e [conferência de cobertura e alcance](FECHAMENTO-E0.md#con-06--alcance-da-referência). | Geometria caminhável, adaptações e confirmação por item seguem em E5 (CON-07/08). |
| Linha de base | [E0-02](blueprint/03-ROADMAP.md#e0-02-proposta) | concluído | João aprovou a referência e o roteiro em 03/12/2026. A tag anotada aponta para `295a870`. O [roteiro técnico](LINHA-DE-BASE-E0.md) registra CLI e builds. A abertura local foi conferida no macOS e [no Windows x64](VALIDACAO-WINDOWS-E0-E1.md#e0--build-e-abertura-da-linha-de-base). | Rede real segue pelo seu critério de sessão. |
| Higiene e avisos | [ARQ-14](blueprint/03-ROADMAP.md#arq-14-proposta) | concluído | João aprovou a inspeção da tag, histórico, recuperação e ignore e o [inventário atual](../THIRD_PARTY_NOTICES.md) em 03/12/2026. A [política de integração](LINHA-DE-BASE-E0.md#histórico-e-higiene) registra a preservação do trabalho. | Conferir avisos e proveniência da candidata selecionada. Se usar o grimório anterior, confirmar origem de `biblioteca.jpg` e transformação de `brasao.png`. |
| CI e ambientes de build | [CI-01](blueprint/03-ROADMAP.md#ci-01-proposta) | concluído (configuração inicial) | Em 03/12/2026, João aprovou núcleo hospedado e builds Unity locais em E0. O [workflow hospedado](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47026032533) passou no merge do PR #15 em `85a5c65`. A [linha de base](LINHA-DE-BASE-E0.md#entrada-para-ci-01) registra os builds Mac/Windows e a conferência do ambiente. | A futura automação hospedada do Unity aguarda runner macOS licenciado, responsável nominal e política de artefatos. |
| Parâmetros e responsáveis | [E0-03](blueprint/03-ROADMAP.md#e0-03-proposta) | concluído (registro documental) | João aprovou em 03/12/2026 os métodos, o equipamento observado, as evidências e os bloqueios de [PARAM-01–10](PARAM-E0.md#revisão-do-bloco-e0-03). Planejador medido em `9b6c9b2` e piloto pareado em `c5f0d9f`, com saída idêntica em macOS e Linux arm64. Ambos também foram executados no [Windows x64](FECHAMENTO-E0.md#evidências-windows-reaproveitadas). | Atribuições [consolidadas por área](FECHAMENTO-E0.md#responsáveis). Os nomes ainda pendentes e os limites de produto seguem nos blocos consumidores. |
| Comparativo funcional de UI | [ARQ-04](blueprint/03-ROADMAP.md#arq-04-proposta) | concluído (comparativo e decisão) | A prova isolada passou no macOS e no Windows x64, com foco, navegação, tamanhos e prontidão compartilhada. A indisponibilidade de 03/12 foi superada no [reteste de 04/12](VALIDACAO-WINDOWS-E0-E1.md#e0--reteste-gráfico-de-arq-04). | João aceitou [UI Toolkit](blueprint/adr/ADR-0005-interface-do-produto.md) para o primeiro fluxo funcional de menu e ficha em 04/12. O foco com a mesa terá prova na integração de E2. O polimento visual vem depois do aceite funcional. |

**Direção do idealizador para a interface.** O grimório e o menu legados ficam como referência histórica. A interface futura será redesenhada com identidade própria e inspiração no estilo de WoW. Em ARQ-04, a referência ao grimório orienta os testes de navegação, foco, escala e atualização de estado no protótipo do novo menu. A apresentação visual fica para depois do aceite funcional do escopo da versão.

**E0-03 · Reprodução pelo idealizador em 03/12/2026.** João executou o piloto do commit `c5f0d9f` no terminal do VS Code em macOS, apontando explicitamente para o projeto em `RPGzin-E1-A`. A saída relatada coincide com as [tabelas de dano, cura e proteção](PARAM-E0.md#piloto-pareado-no-perfil-numérico).

## WP-02 · Isolamento do legado

João autorizou o bloco antes do aprofundamento de E4. Branch `wp-02` sobre a `main` em `f93a74d35fba4a9438998a2c53cb07667acf0070`. Revisão de implementação `51a4d1e7aed5c5169760b2b2e2c0137ac6657bb3`. O aceite e o merge ficam com João.

| Uso | Inventário e fronteira |
| --- | --- |
| Demos em execução | `MoverHeroi` e `EncounterView` estão em `Assets/RPGzin/Legacy`, no assembly `RPGzin.Legacy`. A entrada fica em **Informações do jogo → Área de diagnóstico**. `SessionMenu` é a fronteira em código. Ele abre a demo original e passa os comandos, o estado confirmado e o bloqueio de entrada da demo do mago pela interface `IEncounterDemoSession`. Os `.meta` dos dois scripts ficaram intactos. As duas instâncias serializadas de `MoverHeroi` em `SampleScene` mantêm o GUID e apontam para o novo assembly. |
| Produto em uso | `GrimoireMenu` ainda abre partidas, preparação de E2 e opções. Ficam os recursos carregados por ele, as fontes com seus textos OFL, o atlas de retratos e os sprites da masmorra. A busca cobriu código, GUIDs em cenas e demais assets serializados, referências de assemblies e projetos CLI, além de caminhos montados em `Resources.Load`. |
| Referência histórica | `AmostraVisual` não tinha cena nem chamada de inicialização na base. Ela e sua folha dinâmica, as imagens de cenário, os recursos de interface sem uso e a captura do grimório estão fora de `Assets`, com os arquivos, `.meta` e registros de origem preservados. [Inventário e restauração](../archive/wp-02/README.md). |

`Encounter.cs` fica no núcleo. O modo 8×8 ainda usa seus comandos e instantâneos em `TableSession`, a suíte CLI exercita o mesmo motor, e `IDice` e `SecureDice` do mesmo arquivo servem à masmorra. Isolar o motor em outro assembly exigiria separar o transporte antigo da sessão compartilhada e realocar os tipos de sorteio. Depois da VS e com aprovação, as duas demos e as respectivas entradas de diagnóstico podem sair da distribuição. O motor 8×8 é candidato depois dessa separação e de uma decisão sobre sua cobertura CLI. A substituição do grimório depende de outro ponto de entrada para os fluxos atuais.

### Bancada de integração

A bancada aplicou uma cópia binária de `git diff --binary --full-index HEAD` da VS sobre a revisão de implementação, em worktree temporária. O patch aplicou sem conflitos e a cópia original da VS continuou com o mesmo diff. SHA-256 do patch completo `8a35565ba309b7f88858354aef30ac40fecb32afc18475e35234f0e4cc2c236b`. A pasta local `.wp-02-provas`, ao lado das worktrees, contém o patch, a revisão de origem, os logs e o roteiro de abertura da cena. A pasta histórica local de E1-A foi preservada.

Na raiz do WP-02, reproduza a combinação com a revisão de implementação acima e o patch verificado. Execute o roteiro da cópia combinada, pois `smoke-mac.sh` resolve a raiz do projeto a partir do próprio caminho e carrega o `E3Probe.cs` dessa raiz.

```sh
PROVAS="$(cd ../.wp-02-provas && pwd)"
(cd "$PROVAS" && shasum -a 256 -c vs-local.patch.sha256)
COMBINACAO="$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-wp02-vs.XXXXXX")"
git worktree add --detach "$COMBINACAO" 51a4d1e7aed5c5169760b2b2e2c0137ac6657bb3
git -C "$COMBINACAO" apply --check "$PROVAS/vs-local.patch"
git -C "$COMBINACAO" apply "$PROVAS/vs-local.patch"
cd "$COMBINACAO"
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
RPGZIN_E3_PORT=17843 bash Tests/Network/smoke-mac.sh vs
```

### Resultados por plataforma

- **macOS 27.2.1 arm64, .NET SDK 11.0.100.** `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers` aprovou 693 verificações com o WP-02 isolado e outras 693 com o patch da VS. As assinaturas ARQ-06 e ARQ-08 coincidiram com o [manifesto integrado](evidence/e1-fixtures.sha256). O executável do Marco 2 também completou a simulação das nove composições com `dotnet run --project Tests/Playtest/Playtest.csproj --configuration Release --disable-build-servers`.
- **Unity 6000.3.28f1, macOS arm64.** Na cópia compilada da combinação, a abertura de `SampleScene` em Play Mode aprovou 31 verificações. Incluiu os dois scripts serializados, a montagem e a saída da demo do mago, o acionamento da demo original pelo callback, as dependências de arte e o fluxo de preparação E2. Para reproduzir, copie `Wp02SceneSmoke.cs` da pasta local de provas para `Assets/Editor/` no projeto de bancada e abra com `Unity -batchmode -nographics -projectPath "$PROJETO" -executeMethod Wp02SceneSmoke.Run -logFile "$PROVAS/scene.log"`. O editor registrou uma exceção na indexação interna do Quick Search e encerrou com código zero após as verificações. O acionamento das demos foi programático.
- **VS-01 e VS-02, jogador macOS Mono.** `RPGZIN_E3_PORT=17843 bash Tests/Network/smoke-mac.sh vs` passou em UDP loopback nas portas 17843–17844. VS-02 gravou e reabriu a ficha de Proteção em processos distintos e confirmou sua admissão em exploração. VS-01 venceu o mesmo encontro com três personagens nos dois modos, com turno manual do goblin em Mestre × Jogadores e execução automática em Máquina × Jogadores. Os dez processos das três rodadas saíram com código zero. O SHA-256 do roteiro C# foi `011992a3bff60e6c6c89d7165f9929fd12ff763a7057317523f0b2c501428404`.

- **Build Windows x64 no Mac.** O Unity 6000.3.28f1 compilou a mesma combinação pelo comando `Unity -batchmode -nographics -quit -projectPath "$PROJETO" -executeMethod RPGzin.Editor.BuildGame.Windows -logFile "$PROVAS/unity-windows.log"`. `bash Tests/CI/unity-build.sh verify "$PROJETO" "$PROJETO/build.log" "$PROVAS/unity-windows.log"` confirmou os dois pacotes, macOS e Windows x64, e gravou os hashes dos executáveis no comprovante local.
- **Linux arm64.** O workflow **Regras do núcleo** do PR executa a suíte CLI e gera as duas fixtures. As provas Unity são da bancada local.

A navegação manual do diagnóstico e a execução em um Windows real seguem pendentes. A rodada em duas redes continua na [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22).

## E1 · Blocos funcionais

Responsáveis nominais, estimativas e aceite por critério aguardam registro. As linhas abaixo ligam a implementação observada aos critérios do roadmap.

| Bloco | Critérios | Estado | Commits e evidência | Falta para validação |
| --- | --- | --- | --- | --- |
| E1-A · Início atômico e preparação | REG-02, REG-07, ARQ-08 | concluído (E1-A.01–05) | `52d8d8a`, `cb2f2e7`, `968d055`. [AbilityTests](../Tests/Rules/AbilityTests.cs) cobre gasto, rejeição sem mutação, alcance/visão, reenvio concorrente, cancelamento sem reembolso e ação extra sem adiantar preparação. | Aceite técnico registrado pela gestão em 01/12 para .01–05. A extensão .06 tem validação própria na linha seguinte. |
| E1-A.06 · Executor comum a jogador e máquina | [REG-02](blueprint/03-ROADMAP.md#reg-02-proposta), [ARQ-08](blueprint/03-ROADMAP.md#arq-08-proposta) | concluído (bancada) | Implementação em `1410895`, sobre `ab97810`. [Prova CLI](../Tests/Rules/AutomaticAbilityTests.cs) com `lab-direta` em `e1-num-0`. `ability` e `runauto` usam `StartAbility`. A máquina recebe habilidade e alvo fixos da autoridade durante a preparação. | João aceitou o recorte em 03/12/2026 após reproduzir 493 verificações no macOS, incluindo 29 de E1-A.06. Responsáveis nominais por critério e estimativa seguem sem definição. |
| Agendador, efeitos e prazos | REG-06, REG-07, REG-02 | em desenvolvimento | D1–D4 em `9679e58`, implementação `6d566c0`, `a98d3cb`, `000bc20`, `a12f1ee`. [Testes de agendador](../Tests/Rules/SchedulerTests.cs), [abertura](../Tests/Rules/OpeningTests.cs), [efeitos](../Tests/Rules/EffectsTests.cs) e [prazos](../Tests/Rules/TimingTests.cs) cobrem escolha/aceite, abertura excepcional, periódicos, preparação, Vigor, mana, recargas, fontes e borda do prazo em fixtures. | Fechar PEND-03/04 conforme REG-07. Validar casos restantes de exploração e participantes de PEND-05. Pausas sobrepostas e reconexão real pertencem a E3/SES-07. |
| Simulação de iniciativa no perfil numérico | [REG-06](blueprint/03-ROADMAP.md#reg-06-proposta) | em validação (bancada) | O [teste de agendador](../Tests/Rules/SchedulerTests.cs) percorreu 32 sementes e 12 rodadas completas por semente no perfil experimental. Conferiu 1.504 ativações regulares, com zero ativações extras ou omitidas, 111 escolhas explícitas e 111 vencimentos da janela de escolha. As 32 reaplicações reproduziram a sequência e a iniciativa. Um caso adicional confirmou morte entre blocos e entrada tardia. | Aceite do recorte de bancada. A seleção da matriz representativa de PARAM-01 segue pendente. |
| Resolução numérica e grade | REG-02, REG-03, REG-04 | em desenvolvimento | N1–N4 em `2abc00e`, `f54d1f0`, `55f4e12`, `d9fcccc`. [Testes numéricos](../Tests/Rules/NumericCommandTests.cs) e [movimento](../Tests/Rules/MovementCommandTests.cs) exercitam básico, dano, cura, periódico e grade no perfil novo. `runauto` usa movimento e básico comuns. | PEND-02 tem perfil experimental aprovado. João aceitou a paridade de uma habilidade na bancada E1-A.06. Dados e calibração do recorte jogável e aceite integral da IA seguem nos critérios próprios. |
| Catálogo e elegibilidade | REG-01 | em validação (bancada) | [Ficha experimental](../Assets/RPGzin/Core/E1PlayableProfile.cs) valida as oito raças do documento 11, cinco combinações de classe e papel, equipamento e habilidades do pacote. A bancada inclui guerreiro tanque e dano. | Validação do recorte jogável e dos demais requisitos de habilidades. |
| Ficha ativa e conteúdo por dados | REG-05, ARQ-03, ARQ-15 | em validação (bancada) | [Suíte CLI](../Tests/Rules/AbilityPackageTests.cs) instala dois pacotes XML pelo mesmo contrato. A autoridade copia a seleção e os efeitos na preparação. O pacote mantém versão e proveniência. | O aceite da bancada cobre instalação por dados e imutabilidade da seleção de habilidades. A ficha de bancada do núcleo também está coberta em REG-01. A persistência e a interface de preparação pertencem a E2. |
| Ameaça e provocação | REG-03 | em validação (bancada) | [Suíte de ameaça](../Tests/Rules/ThreatTests.cs) mede dano e cura efetivos, divisão, imunidade, alvo obrigatório para mestre e máquina, expiração e diário. A fórmula de ameaça lê pesos do perfil `e1-ameaca-0` no pacote original. | Calibrar pesos e ampliar cenários de controle e imunidade. |
| Retomada da derrota | REG-08 | em validação (bancada) | [Suíte de retomada](../Tests/Rules/RecoveryTests.cs) conclui o primeiro encontro, perde o segundo, restaura o checkpoint e vence o segundo sem duplicação de recompensa. | A bancada cobre a política experimental de derrota. Persistência e uso integrado da recompensa seguem nos critérios próprios. |
| Encontro controlado | REG-04 | em validação (bancada) | [Suíte pareada](../Tests/Rules/EncounterOutcomeTests.cs) conclui quatro variantes com o mesmo grupo, mapa, fita e política comum de básicos. Mede conclusão, dano, absorção, cura e mana. | Selecionar e validar cenário representativo para a versão jogável. |
| Recursos e efeitos | REG-02, REG-07 | em validação (bancada) | [Testes marciais](../Tests/Rules/MartialTests.cs) e [totens no tabuleiro](../Tests/Rules/TotemBoardTests.cs), além dos testes de preparação, Vigor, recarga e controle. | Aceite do recorte experimental de PEND-03/04 e cenários representativos. A projeção de visão da peça e a destruição pelo básico estão cobertas no laboratório. |
| Replay e verificação de plataforma | ARQ-06, ARQ-07 | em desenvolvimento | `a98d3cb`, `2abc00e`, `f54d1f0`, `d9fcccc`. O [replay em memória](../Assets/RPGzin/Core/DungeonTiming.cs) reaplica comandos, recepções e rolagens gravadas desde o início. A suíte CLI recompila e exercita o núcleo fora do editor no Mac. | Confirmar paridade Mac/Windows da fixture da revisão aplicável. A barreira de dependências passou por CLI. Falta confirmar a execução hospedada do workflow desta revisão. |
| Reconstrução autoritativa | ARQ-08 | em validação | [Formato v2](blueprint/ARQ-08-ESTADO-AUTORITATIVO.md) e [prova CLI](../Tests/Rules/ResolvedJournalTests.cs) comparam estado ao vivo, eventos desde a origem e sufixo a partir de checkpoint. A suíte verifica continuidade, prazos, campo a campo e integridade. | Revisar a evidência e o contrato do recorte E1. Persistência resiliente segue em ARQ-11. |
| Diagnóstico da autoridade | OBS-01 | em validação (bancada) | [Suíte](../Tests/Rules/DiagnosticsTests.cs) testa JSON Lines versionado, já com recepção aceita, rejeitada e prazo vencido. Retenção em memória limitada, exportação explícita pelo host e dados separados do diário. | Validar a política de retenção e exportação para a versão jogável em PARAM-10. |
| Demonstração no Unity | REG-02, REG-04, REG-06, REG-07, REG-08 | em desenvolvimento | `47f5095`, `7b271bf`, `295a870`. [Cena e roteiro](LABORATORIO-E1.md) para três personagens, dois inimigos, quadrados e controles mínimos. Asserções CLI exercitam a sessão de laboratório, com reinício, prazos, cura e morte. | O player macOS executou o recorte gráfico de escolha, preparo, prazos e totens. A validação completa pelo idealizador e a repetição no Windows continuam pendentes. O laboratório usa 30 s de escolha para inspeção local. O contrato 09 e o default do núcleo usam 10 s; o limite individual é 60 s. A comparação funcional de REG-04 ainda requer a matriz de cenários acordada. |

### Roteiro CLI de E1-A.06

Execute na raiz de `RPGzin-E1-A` com .NET 11. O roteiro foi executado no macOS com SDK 11.0.100. A suíte terminou com **493 verificações aprovadas**, incluindo **29** linhas `PASS E1-A.06`.

```sh
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
```

1. Confira as linhas de jogador e máquina e a linha de paridade. Os dois usos começam com principal disponível, mana 10 e 20 PV por ator. A fita entrega d20 20 e 1 na iniciativa, acerto 1 em 10.000 e variação 3 em 5. A habilidade usa a principal, deixa mana 8, gera `Started` e `Completed` com o mesmo ID e aplica uma única perda de 6 PV. O alvo fica com 14 PV.
2. Confira rejeição por visão obstruída, alcance, lado do alvo e saldo insuficiente nos dois caminhos. Na máquina, confira também a principal já gasta com mana suficiente. A bancada testa ainda o reenvio com o mesmo ID, sequência nova e revisão atual. As rejeições preservam saldo, PV, ação, turno, eventos e contagem de sorteios.
3. Confira o prazo controlado de 100 ms. Em 99 ms a recepção é aceita. Em 100 ms vence o prazo, com passagem de turno e zero execução da habilidade. O diário em memória reproduz recepções, rolagens gravadas, eventos e estado dos cenários aceito, inválido e expirado de ambos os lados.

A escolha fixa e o prazo curto pertencem à bancada. A evidência cobre REG-02 e o diário de comandos de ARQ-08 no recorte descrito. O catálogo, o balanceamento, o comportamento geral da IA e a reconstrução por eventos resolvidos ou checkpoint seguem nos respectivos critérios.

### Arquitetura do núcleo e reprodução multiplataforma

Em 03/12/2026, João autorizou definir regras experimentais versionadas para o catálogo mínimo, ameaça, provocação, totens e retomada da derrota de E1, sujeitas ao aceite final do recorte. Os critérios do roadmap continuam valendo para a saída de E1.

- ARQ-07. A biblioteca [CLI](../Tests/Rules/Core/Core.csproj) compila as fontes de [RPGzin.Core](../Assets/RPGzin/Core/RPGzin.Core.asmdef) em C# 9 sem referências ao Unity. A suíte consome a biblioteca. No macOS, 493 verificações passaram. Em uma cópia temporária, a compilação recusou separadamente `using UnityEngine;` e `using UnityEditor;` com CS0246. O workflow Linux da revisão inclui o resultado no resumo. Sua execução hospedada ainda precisa ser verificada.
- ARQ-06. A opção `--arq-06` grava em JSON versionado (UTF-8) os eventos, resultados, rolagens e saldos dos dois caminhos determinísticos de E1-A.06, incluindo a conferência com o diário. A revisão `db6dc1a` produziu a mesma assinatura em macOS arm64 e Linux arm64 local sem rede. SHA-256 observado: `ebcea47720a91c551cd2bf9ff0e6e93082e0e5582c1ec9b23ce68939d5dd20c4`. Falta comparar com a mesma revisão executada no Windows x64.

```sh
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --arq-06 arq-06.json
shasum -a 256 arq-06.json
```

No PowerShell, use o mesmo comando `dotnet` e leia a assinatura com `Get-FileHash arq-06.json -Algorithm SHA256`.

### Validação dos pacotes de habilidade

A suíte CLI passou no macOS com **501 verificações**, incluindo oito novas para ARQ-03, ARQ-15 e REG-05. Execute o mesmo comando CLI da seção anterior sem os argumentos `--arq-06`. A prova lê o [pacote original](../Assets/RPGzin/Resources/E1/brasas-da-vigia.xml) e o [pacote sintético](../Tests/Rules/Content/brasa-de-bancada.xml), cria uma habilidade por edição de arquivo e usa o comando autoritativo `ability`. A versão instalada resolve dano, raiz e recarga. Alterar o arquivo em disco depois do início só afeta uma nova partida. O diário da partida anterior restaura os dados originais. Falha de importação conserva a configuração anterior.

### Ficha experimental de E1

A suíte CLI passou com **514 verificações**. A validação de REG-01 compara todas as combinações de raça, classe, papel e equipamento declaradas. Neste recorte, tanque usa arma e escudo, guerreiro de dano usa arma de duas mãos e mago/xamã usam foco. Cada função tem uma habilidade original inicial em `brasas-da-vigia`. A autoridade rejeita seleções incompatíveis integralmente, incluindo habilidade de dano no guerreiro tanque. Depois de iniciar, a configuração fica congelada e o diário a reproduz. Esses requisitos de equipamento e habilidades pertencem ao pacote experimental autorizado em 03/12/2026.

### Ameaça, provocação e retomada após derrota

A suíte CLI passou com **528 verificações**. Foram sete verificações adicionais para ameaça e provocação e sete para retomada. Os perfis experimentais são instalados durante a preparação. O comando `recover` é autorizado ao mestre após derrota total.

- Em REG-03, cada PV perdido pelo inimigo sobrevivente vale um ponto de ameaça. A cura dá metade dos PV restaurados, arredondada para baixo e dividida entre os inimigos ativos que veem o alvo curado. Sobras vão em ordem crescente de ID. A maior ameaça visível prevalece, com empate em favor do menor ID. A provocação eleva ao topo, força o alvo por uma ativação regular do inimigo e respeita imunidade. Fora de alcance ou visão, não permite trocar o alvo forçado. A bancada exercita ataque rejeitado do mestre, escolha automática, expiração e replay.
- Em REG-08, o início da aventura e cada vitória salvam posições e terreno. Após derrota total, o mestre restaura o último checkpoint. Os personagens voltam com PV e mana máximos, raiva zero e recargas limpas. Inimigos inacabados voltam ao estado do checkpoint. A recompensa da bancada registra uma concessão por encontro vencido e é preservada na retomada e no diário. A derrota limpa preparações e efeitos ativos. Ressurreição individual, fuga e integração com inventário seguem em seus próprios recortes.
- O Unity 6000.3.28f1 compilou o assembly separado e gerou o aplicativo macOS em uma cópia descartável com catálogo, pacotes e ameaça. O build local usa a cena `SampleScene`. O roteiro interativo da cena E1 no Unity ainda precisa de execução.

### Encontro pareado e diagnóstico

A suíte CLI passou com **539 verificações**. Em REG-04, as quatro variantes vencem dentro do limite experimental de cinco rodadas. Os valores abaixo foram obtidos com os mesmos atores, mapa e fita, variando o uso de uma função por vez.

| Variante | Rodadas | PV perdidos | PV curados | PV absorvidos | Mana gasta | Mana final do grupo |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Controle | 3 | 12 | 0 | 0 | 0 | 30 |
| Proteção | 3 | 6 | 0 | 6 | 6 | 26 |
| Cura | 3 | 12 | 12 | 0 | 4 | 27 |
| Dano | 2 | 4 | 0 | 0 | 4 | 27 |

Em OBS-01, a sessão de diagnóstico usa um identificador próprio. O log guarda a versão, o hash de conteúdo, o nível, a sequência, a instância de encontro, o ator e o código fixo de decisão. A capacidade padrão é de 256 linhas em memória, com exportação JSON Lines por chamada do host. Os testes confirmam que conta, token, texto do comando e perfil ficam fora da exportação.

### Raiva, posturas e totens

A suíte CLI passou com **555 verificações**. O combate experimental do guerreiro começa com raiva zero e postura de batalha. Básico com dano efetivo credita dois pontos, dano efetivo sofrido enquanto vivo credita um. A habilidade de geração explícita credita três. A troca entre batalha e defesa usa a bônus compartilhada e preserva o saldo. As técnicas podem exigir postura por dado. O fim do combate descarta o saldo e a postura. O diário reproduz os dois.

No tabuleiro, colocar um totem usa bônus e mana. O totem nasce na casa do xamã, fica fixo, não bloqueia movimento e substitui o do mesmo elemento. Os exemplos de fogo e água têm dois PV, alcance de duas casas e dois pulsos, com primeiro pulso na próxima abertura regular do xamã. Cada pulso usa a posição e a visão da peça. O básico contra um totem hostil passa pelo resolvedor numérico. Destruição, morte do invocador e fim do encontro removem a peça. Os testes cobrem coexistência entre elementos, substituição, ataque à peça, expiração, pulso de cura e ausência de dano fora de alcance. Os valores pertencem à bancada experimental.

### Evidência técnica desta revisão

- Em 03/12/2026, na revisão `ab97810` e no macOS, `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers` passou com 464 verificações, incluindo a simulação de REG-06 e a reaplicação das 32 sequências.

- Em 02/12/2026, no macOS com SDK .NET 11.0.100, `dotnet run --project Tests/Rules/Rules.csproj` passou com 396 verificações sobre uma exportação limpa de `295a870`. Exemplos conferidos na saída: escolha pelo dono, quina e visão por parede, movimento e básico numérico da máquina, pulso e preparo concluído com nova principal, replay de recepções e dados gravados. A suíte compila `E1LabSession`; a cena e os controles renderizados exigem execução no Unity.
- Evidências em [docs/evidence](evidence), simulações em [PLAYTEST-MARCO2.md](PLAYTEST-MARCO2.md) e os resultados de rede e prévia do protótipo atestam as respectivas versões históricas. Para `e1-num-0`, use as fixtures e revisões acima. Esta revisão não executou roteiro manual no Unity, Windows, CI ou rede.

### Auditoria dos critérios de E1

| Critério | Implementação e evidência na revisão local | Pendência e tipo |
| --- | --- | --- |
| REG-01 | A matriz de oito raças, cinco combinações de papel, requisitos de equipamento e seleção autoritativa do pacote experimental tem testes de aceitação e rejeição. | Decisão e aceite do recorte jogável de catálogo, itens/consumíveis e requisitos finais (PEND-01). |
| REG-02 | Testes de ação, recursos, recarga, pulsos, distância, rota, visão e executor comum. | Validação das faixas representativas e aceite das regras experimentais. |
| REG-03 | Dano e cura efetivos, pesos de ameaça versionados, provocação, imunidade, controle e expiração exercitados. | Aceite da matriz de ameaça e controle e dos pesos, exceções e imunidades de cada conteúdo representativo. |
| REG-04 | Quatro variantes vencem o mesmo encontro. Proteção muda 12 PV perdidos para 6, cura restaura 12 PV e dano reduz três rodadas a duas. | Decisão sobre cenário e faixas representativas de PARAM-04 e validação nesse recorte. |
| REG-05 | A ficha instalada resiste a mudança na seleção enviada e no arquivo local. A nova partida lê o arquivo revisado. | Aceite da ficha ativa. Persistência e tela de preparação pertencem a E2. |
| REG-06 | 32 sementes e 1.504 ativações no perfil numérico. A restauração preserva morte entre blocos, lista elegível e entrada tardia. Aviso de preparo e candidatos passam pelo filtro. | Aceite da matriz de PARAM-01 e das bordas testadas. Ausências e retorno real pertencem a E3. |
| REG-07 | Início atômico, Vigor, cancelamentos, nova principal, mana/recarga e relógios; totens de fogo e água com alcance, substituição, dano à peça e replay. | Aceite de PEND-03/04 e decisão sobre dados dos demais elementos e composição final. |
| REG-08 | Wipe restaura o encontro inacabado, preserva o concluído e deduplica a recompensa. Cura comum respeita zero PV. | Aceite da retomada experimental. Ressurreição individual e fuga ainda precisam de decisão de produto e implementação no recorte prometido. Persistência resiliente e inventário pertencem a outros critérios. |
| ARQ-03 | A suíte adiciona uma habilidade com primitivas existentes apenas por XML e a executa pelo núcleo. | Aceite da prova de extensão. |
| ARQ-06 | Fixtures idênticas em macOS arm64 e Linux arm64 na mesma revisão. | Validação técnica Windows x64, indisponível neste ambiente. [Roteiro e arquivos](LABORATORIO-E1.md#evidência-cli-e-windows-x64). |
| ARQ-07 | Núcleo isolado do Unity, suíte CLI e workflow com as duas assinaturas. | Validação hospedada da revisão. Consultas de push e PR não encontraram execução aplicável. |
| ARQ-08 | Formato v2, redução de mudanças resolvidas, checkpoint, integridade e continuidade. Asserções independentes verificam relógios, iniciativa, preparo, efeitos, ameaça, raiva, postura, totens, derrota e recompensas. | Aceite técnico do contrato e da prova. Persistência resiliente pertence a ARQ-11. |
| ARQ-15 | Pacote original e fixture pelo mesmo carregador e executor, com proveniência. | Aceite dos dois pacotes mínimos. Escolha de conteúdo original do MVP é decisão posterior. |
| OBS-01 | Diagnóstico estruturado, limitado e separado do diário. A suíte verifica ausência de conta, token e perfil. | Aceite da política PARAM-10 de retenção e exportação por papel. |

Na revisão da auditoria, E1 dependia do encerramento de E0, incluindo ARQ-04 em Windows x64 e a validação de CON-06. A confirmação de passagem de João em 04/12 está registrada na tabela de etapas. As ressalvas da auditoria conservam o contexto e a revisão de suas evidências.

### Evidência local da revisão de E1

Em `02e37f6`, a exportação limpa passou com **578 verificações** no macOS arm64 e em Linux arm64 sem rede. A prova adicional restaura dois pulsos comuns pendentes e confirma dano, Vigor, preparo e perda do turno na ordem D1–D3. [Manifesto SHA-256](evidence/e1-fixtures.sha256). O hash de estado v2 é `7c3906d9e66299b92c1c49e5229acfdb65b8cf6068eaf16781c4e38dbfd9ef05`. A fixture inclui 16 eventos e checkpoint na sequência 14. A consulta ao GitHub também encontrou o commit de referência `d40bbea`, sem checks ou execuções de push, PR ou disparo manual na consulta.

No Unity 6000.3.28f1, a cena `E1Laboratorio.unity` foi compilada e executada num player macOS temporário. O teste sem gráficos confirmou perfil, cinco atores, aceite autorizado, totem filtrado e reconstrução sem sorteio. Na janela do player de `ca288d3`, foram exercitados aceite e rejeição por identidade, rota pelo aliado, preparo e cancelamento com mana mantida, aviso de conjuração inimiga, abertura e fechamento por prazo, totem fixo, filtragem de detalhes e destruição pelo básico. O teste revelou que a seleção e o retorno da última ação atravessavam a troca de identidade. A correção em `a98a196` foi conferida na janela. A indicação pública continuou visível e o dono conseguiu aceitá-la. A validação de rede pertence a outro recorte.

Na revisão `db6dc1a`, uma exportação limpa expôs a ausência do arquivo de teste no diretório de execução. A suíte agora copia explicitamente os dois pacotes. Na nova exportação passaram **555 verificações**, e a assinatura da fixture permaneceu igual à da prova de ARQ-06. A revisão `db6dc1a` passou com essas mesmas 555 verificações em Linux arm64 local e SDK .NET 11.0.100, com a mesma assinatura do macOS. O Unity 6000.3.28f1 compilou o núcleo atualizado e produziu o aplicativo macOS da `SampleScene`. Uma segunda compilação executou `E1Laboratorio.unity` sem gráficos. A prova confirmou `e1-num-0`, cinco atores, indicação de turno, rejeição do aceite por outro jogador e aceite pelo dono. Esse resultado antecede o recorte interativo mais recente descrito abaixo.

### Próximas verificações

Em E1, revisar a simulação de iniciativa de REG-06.

Em E0, revisar as [decisões para aceite](FECHAMENTO-E0.md#decisões-e-aceite). As medições de quadros de PARAM-08 exigem um encontro representativo.

## E2 · Perfil e preparação

Levantamento de 03/12/2026 atualizado em 04/12/2026 em `RPGzin-E2`, branch `feature/e2-perfil-preparacao`. João atribuiu o levantamento e a implementação ao Codex e mantém o aceite. O roadmap registra tamanho inicial G.

A base de implementação é `3fcf3f44bc2cb67565a5e83aa9f07169e16abdab`, merge do PR #19 na `main` em 04/12/2026. O [fechamento de E1](FECHAMENTO-E1.md#atualização-para-publicação) registra a autorização de publicação com teste de polimento pendente e mantém explícitas as lacunas do catálogo e do cenário representativo. O levantamento inicial usou `d40bbea` e reproduziu 555 verificações no macOS. A worktree de E2 está isolada das alterações locais de E1 e do inventário de Cavernas Ígneas.

UI Toolkit é a tecnologia aprovada para menu e ficha ([ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md)). O comparativo isolado rodou em macOS e Windows x64. O fluxo integrado e os casos de [PARAM-09](PARAM-08-09.md#param-09--texto-foco-e-avisos) têm verificação própria em E2.

| Bloco | Critérios | Trabalho | Evidência esperada |
| --- | --- | --- | --- |
| A · Contratos de dados e persistência | PER-01, ARQ-11/12 | Separar `profileId` e `characterId` persistentes de conexão, sessão, ator e estado de combate. Versionar e validar identidade, preferências, aparência, raça/classe, evolução, inventário e configurações. Usar armazenamento local e recuperação explícita. | Comparar os campos e GUIDs em processos separados. Exercitar gravação repetida, personagens distintos, troca de conexão simulada, arquivo truncado, checksum inválido, versão futura, falha de I/O e recuperação de backup com preservação do original. |
| B · Configurações e troca de função | PER-02/04, REG-01 como dependência | Guardar especialização, função, habilidades, talentos quando representáveis, equipamentos e ordem da barra por configuração. Consultar a elegibilidade de E1 e distinguir conteúdo ausente, possuído e incompatível. | O mesmo guerreiro salva e carrega Armas/DPS e Proteção/tanque com o mesmo GUID, aparência, evolução e inventário. A barra mantém a ordem. A troca de função concede zero itens ou habilidades. |
| C · Preparação e interface mínima | PER-02/03/04, LOC-01/02, ACC-01/02 | Selecionar personagem, função e configuração com texto, quadrados e controles simples após a decisão de ARQ-04. Confirmar uma revisão da ficha e iniciar com a cópia confirmada. Qualquer alteração invalida a confirmação. Manter a sinalização de prontidão da exploração independente, com combate disparado pelas regras de hostilidade ou detecção. | Editar cada campo e simular alteração concorrente ou troca de personagem entre confirmação e início. Conferir rejeição de ficha inválida ou revisão antiga e igualdade da ficha iniciada. Exercitar PT-BR, fallback, pseudolocalização, foco por teclado, fonte ajustável e sinais de alcance, ameaça e perigo sem cor. |
| D · Recompensas e recuperação | ARQ-09, integração com REG-08 e ARQ-08 | Usar identidade de aventura/encontro preservada na retomada e associar a recompensa ao jogador persistente e à definição de recompensa. Tornar duráveis a deduplicação e a concessão com uma transação única ou journal recuperável. | Repetir evento, desconectar e reabrir. Interromper em cada etapa de gravação antes e depois da troca do arquivo, inclusive após persistir e antes de confirmar a entrega. Vencer um encontro, perder e recuperar o próximo mais de uma vez e verificar um crédito para cada encontro vencido. |
| E · Validação e entrega | Critérios de E2 | Rodar testes pertinentes em Mac e Windows quando disponíveis. Registrar revisão, conteúdo, plataforma e resultados. Apresentar E2 em validação quando a evidência técnica estiver reunida e aguardar o aceite de João. | Roteiro manual de criação, reinício, troca de função, recuperação de arquivo e repetição de recompensa, com resultados e verificações pendentes explícitos. |

**Bloco A.** Armazenamento local versionado com GUIDs separados, revisão por gravação, checksum, troca do arquivo e restauração explícita que preserva os bytes rejeitados e o backup. No macOS arm64, a base integrada passou com 591 verificações e a suíte com persistência passou com 612, incluindo reabertura em outro processo, falhas injetadas antes e depois da troca e arquivos truncados, corrompidos e incompatíveis. A execução desse bloco em Windows continua pendente.

**Bloco B.** Configurações salvas por personagem e papel, com barra ordenada e confirmação por revisão. Reutiliza a seleção de habilidades e a compatibilidade de E1. A instalação da fixture é uma ação explícita e idempotente. O macOS arm64 aprovou 628 verificações, incluindo o mesmo personagem nas duas funções, conteúdo ausente, troca sem concessão e início recusado após gravação concorrente.

**Bloco C.** Fluxo funcional em Jogar → Preparar personagem, com UI Toolkit, PT-BR, pseudolocalização, escala e foco visível. A ficha confirmada é instalada no núcleo da bancada. A aventura abre em exploração, onde sinalizar prontidão não dispara nem bloqueia combate. No Mac, 634 verificações CLI, incluindo as duas fichas instaladas e a abertura em exploração. Evidência do jogador Unity e roteiro gráfico permanecem na validação de plataforma.

**Bloco D.** O checkpoint de ARQ-08 conserva a instância local e os encontros vencidos. Antes de expor o crédito, a bancada grava a vitória, registra uma intenção durável e aplica a concessão com o recibo em uma única troca do perfil. Reprocessamento e restauração aplicam somente créditos pendentes. A bancada usa 1 XP técnico por vitória. A suíte exercita também a transação do inventário com dados de teste. Conteúdo e quantidades de recompensa do produto seguem os seus contratos de conteúdo.

### Pontos de integração

- Na revisão observada, [`ConfigurePlayableProfile`](../Assets/RPGzin/Core/E1PlayableProfile.cs) aplica a ficha na autoridade durante a preparação e verifica o pacote instalado. A preparação usa as mesmas verificações de compatibilidade e seleção do núcleo e informa as pendências de posse separadamente. O recorte experimental autorizado usa arma de duas mãos para guerreiro de dano e arma com escudo para tanque. Os IDs e a proveniência vêm do pacote original [Brasas da Vigia](../Assets/RPGzin/Resources/E1/brasas-da-vigia.xml). A matriz e os requisitos continuam pertencendo a REG-01.
- Na revisão observada, [`RewardedEncounters`](../Assets/RPGzin/Core/DungeonRecovery.cs) expõe números de encontro em memória. A integração local associa a vitória do checkpoint ao GUID persistido da aventura, ao ordinal de encontro estável no núcleo e à definição de recompensa da bancada. O `playerId` da chave de deduplicação deve corresponder ao jogador persistente. O personagem destinatário fica associado à concessão original para que uma troca de personagem não transforme a repetição em nova entrega.
- Na proposta de [ARQ-11](blueprint/adr/ADR-0012-persistencia-versionada-e-recuperavel.md), o adaptador Unity resolve `Application.persistentDataPath`. Validar a gravação temporária no mesmo volume antes da troca, com versão e checksum. Distinguir ausência inicial de falha de leitura. Preservar o original ao oferecer recuperação e conservar o backup durante a restauração. Medir as primitivas de troca e flush em cada plataforma. A restauração do perfil aplica as intenções duráveis ausentes antes de publicar o perfil restaurado. E2 estreia em schema 1. A suíte verifica a recusa de versões diferentes com conservação do arquivo.

### Bloco E · Evidência e plataformas

- **macOS arm64, .NET 11.0.100.** 663 verificações na suíte completa e 72 no recorte E2. A suíte cobre reabertura em outro processo, revisão concorrente, duas configurações na mesma função, seleção exata no núcleo, corrupção e recuperação, interrupção nos pontos de gravação e encerramento de outro processo entre vitória e concessão. Os binários de prova ARQ-06 e ARQ-08 coincidiram byte a byte com os publicados em E1.
- **Unity 6000.3.28f1, macOS arm64.** 20 verificações de Play Mode em perfil descartável. O roteiro automatizado aciona os controles por evento de ativação do UI Toolkit e exercita foco da preparação e da mesa, bloqueio de entrada ao fundo, mudança de função, sinalização de exploração, alcance e ameaça em texto, fonte, recuperação de backup e recompensa real no Mono. [Roteiro reproduzível](../Tests/Preparation/smoke-mac.sh).
- **Builds locais em `aa98bda`.** macOS universal e Windows x64, produzidos no Mac. O executável macOS iniciou a cena em modo sem gráficos. Os builds ficam em `Builds/Validacao-E2/aa98bda`, fora do histórico. A execução em Windows real, a inspeção manual de foco com Tab/Shift+Tab, o roteiro gráfico sem cor (alcance, ameaça e aviso de conjuração), a expansão visual do texto e a captura de contraste PARAM-09 permanecem pendentes. A validação de falhas reproduz interrupções de processo e I/O. Queda de energia e durabilidade física por filesystem seguem sem medição. [Extrato de evidências](evidence/e2-macos.txt).
- **Recorte.** Menu e mesa experimentais de E1, com um guerreiro humano persistente e dois aliados sintéticos. A concessão na mesa é 1 XP por vitória da bancada. A suíte prova também a atualização atômica do inventário com dados de teste. A campanha, os níveis e o catálogo final de recompensas permanecem com os critérios de conteúdo.

Na raiz da worktree, a suíte focal pode ser executada com:

```sh
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --e2
bash Tests/Preparation/smoke-mac.sh
```

### Roteiro de aceite

1. Abra **Jogar → Preparar personagem**, digite um nome e escolha **Criar e salvar personagem**. Use **Adicionar equipamento e habilidades da bancada**. Em **Armas / DPS**, selecione a arma de duas mãos e **Corte do Braseiro**. Salve a configuração e anote o GUID.
2. Feche o jogo por completo, reabra a preparação e confira o mesmo nome, GUID e configuração Armas. Em **Proteção / tanque**, selecione arma e escudo, **Desafiar da Vigia** e **Defesa da Vigia**. Reordene a barra, salve e confirme. Altere a ordem depois da confirmação e confira que o botão de início volta a ficar indisponível. Confirme de novo e inicie para verificar a barra instalada, o mesmo GUID e o inventário.
3. Em um perfil descartável, feche o jogo depois de duas gravações. Na pasta `E2` de `Application.persistentDataPath`, trunque **apenas a cópia de teste** de `profile.xml`. Preserve `profile.xml.bak`. Reabra, aceite a restauração e confira o GUID recuperado e a existência de `profile.xml.rejected-…`. Os casos de versão futura, checksum e falha de escrita estão na suíte focal.
4. Na mesa, sinalize prontidão e confirme que o grupo continua em exploração. Comece um combate na visão de Mestre, vença o primeiro encontro e anote a XP exibida na preparação. Depois de reabrir o jogo, use **Retomar aventura** e **Reprocessar recompensas da bancada** duas vezes. Confira que a experiência continua igual. O roteiro automatizado de ARQ-09 também exercita dois ciclos de derrota e retomada no encontro seguinte, seguidos por uma única vitória premiada.

### Reteste após a primeira rodada no Unity

Em 04/12/2026, o teste de João encontrou texto claro sobre controles claros, rolagem voltando ao início e reabertura na função padrão Armas. O perfil local v1 estava íntegro e conservava Proteção, arma e escudo, cinco habilidades e a ordem da barra. O leitor v2 recupera a configuração de arquivos v1 pela ordem gravada, mantém o original durante a leitura e grava a referência explícita à ficha ativa no próximo salvamento. O backup conserva o arquivo anterior.

Os controles agora têm fundo escuro e texto claro. A preparação mantém a posição de rolagem ao refazer os controles. A suíte passou com 667 verificações, 76 no recorte E2. O Play Mode no macOS passou com 23 verificações, incluindo rolagem em área reduzida e restauração da função, equipamento e barra. Na abertura gráfica do Unity, a ficha de Proteção de João reapareceu com suas cinco habilidades. Os builds anteriores continuam associados a `aa98bda`. A correção foi retestada no editor macOS.

### Aceite funcional de E2

Em 04/12/2026, João confirmou no Unity que a ficha salvou e reabriu corretamente após a correção `717ec01` e deu aceite explícito a E2. A etapa está **concluída com teste de polimento pendente**. O aceite cobre o fluxo funcional do recorte experimental. João manteve o polimento visual da preparação como ressalva explícita.

A execução em Windows real segue como pendência de plataforma. A verificação manual de foco, ampliação do texto, contraste e sinais sem cor integra a rodada de polimento descrita no bloco E.

## E3 · Sessão, papéis e grupo

### E3-A · Adaptador mínimo de sessão em rede

| Campo | Registro |
| --- | --- |
| Estado | Concluído tecnicamente no recorte de loopback, com teste de polimento pendente. Apresentado ao Gestor Geral para revisão. |
| Responsável e aceite | Codex da branch `feature/e3-a` executa. Gestor Geral revisa a entrega. João decide o aceite da etapa e as decisões de produto. |
| Estimativa registrada | G para E3 no roadmap. Estimativa própria de E3-A ainda sem registro. |
| Revisão testada e base | `779b9904d51c5c5cf34587dbafeb1d8f0f5c9d63` sobre `99d918c6528da9bd86e24a8cd6e2eb256c2883ee` (PR #20). |
| Escopo | Abrir mesa local com processos Unity independentes, admitir uma ficha confirmada de E2 revalidada pelo catálogo de E1, executar comandos no `DungeonGame` e publicar os resultados na mesa UI Toolkit. A bancada usa um guerreiro persistente e dois personagens sintéticos de E1. |
| Configuração verificada | macOS 27.2.1 arm64, Unity 6000.3.28f1, Mono, Netcode for GameObjects 2.14.0 e Unity Transport 2.7.4. O manifesto referencia Multiplayer Services 2.4.1, cuja dependência fixa o Transport resolvido no lockfile. A prova usa UDP em loopback nas portas 17783 e 17784. |
| Decisões pendentes | Faixa final de conexões, limites de serviço e carga pelo PARAM-07, janela técnica e prova de identidade de retorno pelo PARAM-06. Os ADRs 0002/0003/0009/0011/0013/0014 seguem como propostas. O trio, o controle múltiplo autorizado pelo grupo e a pausa se faltar o Mestre seguem o ADR-0017 aceito. |

A autoridade reserva a conexão no callback de aprovação, atribui o papel de jogo e concede o controle de atores. Em sessão hospedada por Jogador, o Mestre entra por convite configurado pelo anfitrião antes da abertura. Identidade persistente (`profileId`, `characterId`) é transportada com a ficha confirmada. O controle decorre do vínculo com a conexão efetiva, e os GUIDs não servem como credencial de retorno. A autoridade revalida raça, classe, papel da ficha, equipamento e seleção da barra no pacote E1. A confirmação E2 verifica a seleção e a propriedade local. A prova de procedência do inventário e a validação completa do envelope pertencem a ARQ-10.

### Matriz de permissões e informação · SES-01/03 e ARQ-01

| Caso | Esperado | Observado |
| --- | --- | --- |
| Host com papel Jogador, comando reservado e ator alheio | Recusar `begin` e o movimento do guerreiro remoto pelo handler. | Duas recusas com revisão 17 → 17 e hash canônico do estado idêntico antes e depois. |
| Jogador remoto, comando reservado e ator alheio | Recusar `begin` e o movimento do mago do host pelo handler. | Duas recusas com revisão 17 → 17 e hash canônico do estado idêntico antes e depois. |
| Jogador remoto, ator próprio | Aceitar movimento de #2 confirmado em E2 e aplicar no núcleo. | E1 moveu #2 para (3,2), revisão 18 → 19. A posição e a revisão chegaram à grade UI Toolkit do cliente. |
| Host-Jogador, ator próprio | Aceitar movimento de #1. Publicar aos destinatários autorizados. | E1 moveu #1 para (1,3), revisão 19 → 20. A posição chegou à grade do host, do Jogador remoto e do Mestre. |
| Mestre remoto, controle positivo | Iniciar a aventura e abrir o combate com os comandos reservados. | `begin` aceito na revisão 17 → 18, `combat` aceito na revisão 20 → 21. |
| Preparação por destinatário | Jogadores recebem atores próprios sem coordenadas e sem mapa, entradas ou ferramentas do Mestre. O controlador da ficha recebe seus próprios dados persistentes. O Mestre recebe mapa, entradas e atores preparados. | Conferidos os JSONs efetivamente entregues à UI e os controles da tela. A ficha com seus GUIDs e a barra apareceu somente na projeção do Jogador que a confirmou. |
| Aventura por destinatário | Jogadores recebem casas e atores conhecidos pelo filtro de E1, sem dados privados de inimigos ou ferramentas reservadas. O Mestre vê o mapa completo, entrada, cinco atores e controles reservados. | Host-Jogador e Jogador remoto usaram a mesma projeção e a mesma etapa de desserialização. O lobo atrás da parede ficou ausente das duas projeções de Jogador em exploração e combate. |
| Controle múltiplo | Conservar três vagas de personagem. Atribuir o terceiro personagem ao Jogador indicado somente com aprovação do grupo. | O voto isolado manteve o host com #1. A concordância dos dois Jogadores atribuiu #3 ao mesmo controlador. O Mestre continuou sem ocupar uma vaga. |

O extrato também registra a execução com dois participantes, na qual o host-Mestre abriu a aventura após a admissão de E2 e ambos os processos observaram #2 em (3,2), revisão 19. Com um único Jogador nessa prova, os dois personagens sintéticos ficaram sem controlador. O teste verifica o estado publicado pela aplicação e a UI. A suíte de regressão passou com 667 verificações em .NET 11.0.100 e com 23 verificações de preparação de E2 em Play Mode. [Logs e inspeção das mensagens](evidence/e3-a-macos.txt).

### Capacidade · SES-02 e ARQ-02

| Limite de bancada | Entrada no limite | Excedente |
| --- | --- | --- |
| 2 conexões | Host-Mestre e Jogador remoto, 2/2. | A 3ª conexão foi recusada na aprovação do Netcode e recebeu o motivo, sem snapshot. |
| 3 conexões | Host-Jogador, Jogador remoto e Mestre remoto, 3/3. | A 4ª conexão foi recusada da mesma forma. |

A capacidade é configurada uma vez no adaptador, inclui a conexão local da autoridade e é aplicada na aprovação. O papel de Mestre tem teto de uma conexão e as vagas de personagem permanecem três. O intervalo de 2–4 oferecido pela interface é de bancada. A evidência de SES-02/ARQ-02 é parcial até a prova com Relay real.

### Reprodução e polimento

1. Na raiz da cópia de E3-A, execute `bash Tests/Network/smoke-mac.sh all`. O roteiro exporta a revisão, compila o player macOS e executa os processos com perfis descartáveis. A pasta impressa contém o SHA, os logs por processo e os JSONs recebidos. Confirme a matriz, as revisões, os dois limites e as recusas no extrato.
2. Para o teste manual de polimento, abra dois players em janela. Em **Jogar → Preparar personagem → Sessão em rede**, use a conexão local, hospede como Mestre com limite 2 e conecte o segundo player à mesma porta. No cliente, crie uma ficha de teste, adicione o equipamento da bancada, selecione arma de duas mãos e **Corte do Braseiro**, salve, confirme e envie. Inicie a aventura no Mestre e mova o guerreiro um quadrado no cliente. Confira a mesma revisão e posição nas duas janelas.
3. Repita com três players. Antes de hospedar como Jogador, gere um convite de Mestre. Conecte o Jogador sem convite para confirmar a ficha e entre como Mestre no terceiro processo com o convite. Confira as duas visões de Jogador e os controles do Mestre. Revise Tab/Shift+Tab, ativação por teclado, foco ao abrir e fechar a mesa, contraste, escala e leitura dos quadrados e das posições.

### Relay · Capacidade do adaptador (SES-02 e ARQ-02)

| Campo | Registro |
| --- | --- |
| Estado | Implementação concluída com verificação local e teste de polimento pendente. A verificação técnica do serviço real continua aberta em SES-02/ARQ-02. |
| Escopo | Adicionar Relay ao mesmo adaptador de E3-A, preservar loopback e conferir localmente a propagação da capacidade. Os dois transportes usam as mesmas regras de aprovação, papel, atribuição de atores e projeção. |
| Responsáveis e estimativa | Codex da branch `feature/e3-relay` executa. Gestor Geral revisa. João decide sobre aceite e parâmetros de produto. O roadmap estima E3 em G, com estimativa própria do bloco ainda sem registro. |
| Base e revisão testada | `e5d79667b2aea0c4c35b1a31fee89492148715f9` sobre o merge do PR #21 em `03429e6a7bfe732d5cb6d2663582622a1bf9d3ad`. |
| Versões | Unity 6000.3.28f1, Netcode for GameObjects 2.14.0 e Multiplayer Services 2.4.1 no manifesto. Unity Transport 2.7.4 e Unity Authentication 3.8.1 resolvidos no lockfile. |
| Parâmetros experimentais | 2–4 conexões totais contando o host, padrão 3. Uma conexão pode assumir o papel de Mestre. São três vagas de personagem, sujeitas à atribuição de controle da sessão. Faixa de produto, carga efetiva, custos e limites do projeto seguem pendentes. O ADR-0003 permanece como proposta. |

Uma configuração de capacidade alimenta a autoridade, a restrição de entrada do Netcode, o limite exibido na interface e a alocação do Relay. `CreateAllocationAsync` recebe o total menos a conexão do host. A API de Multiplayer Services 2.4.1 encaminha esse número para `AllocationRequest`, e a documentação reserva o host além dos convidados pedidos. O serviço documenta um teto de 150 convidados, fora da faixa de bancada. [Alocação e entrada](https://docs.unity.com/en-us/mps-sdk/advanced-config/allocating-binding-joining) · [Limites do Relay](https://docs.unity.com/en-us/mps-sdk/relay-limitations)

O caminho Relay usa DTLS por Unity Transport e o fluxo de código de entrada do Relay. O convite de Mestre permanece na aprovação de jogo da sessão. Unity Authentication é usada de forma anônima para acessar a alocação, sem cadastro no RPGzin. O save `E2/profile.xml` continua no computador do jogador. A mesa recebe os dados da ficha confirmada, incluindo os GUIDs, pelo fluxo de E3-A. [Relay com Netcode](https://docs.unity.com/en-us/mps-sdk/tutorials/relay-and-ngo) · [Autenticação anônima](https://docs.unity.com/en-us/authentication/use-anon-sign-in)

Para reproduzir a verificação local, execute `bash Tests/Network/smoke-mac.sh all`. O roteiro compila o player, executa a alocação e a entrada contra um substituto de `IRelayService` com os modelos do SDK e depois roda a matriz de E3-A por UDP loopback. A verificação do serviço real, inclusive recusa de excedentes em duas redes, fica na [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22) no fechamento de E3, junto das medições PARAM-07.

| Verificação local | Resultado observado |
| --- | --- |
| Alocação isolada nos limites configurados 2, 3 e 4 | O SDK recebeu 1, 2 e 3 convidados, respectivamente, no substituto de serviço. O host conservou a mesma configuração e recebeu dados DTLS. O cliente normalizou o código e usou a operação de entrada. |
| Cancelamento e UI Toolkit | A alocação simulada cancelada não solicitou código. Os novos controles passaram pelo pseudolocale, que também exibiu o erro de código vazio antes da autenticação. |
| Aprovação e regressão de E3-A em loopback | 2/2 e 3/3 aceitos. O primeiro excedente foi recusado sem snapshot nos dois casos. Ficha de E2, papéis, propriedade, quatro recusas sem alterar hash ou revisão e projeções por destinatário passaram. |
| Regressões de núcleo e preparação | 667 verificações CLI e 23 de E2 em Play Mode passaram. |

O extrato registra a execução em macOS 27.2.1 arm64 com Unity 6000.3.28f1 e distingue os cenários isolados dos ensaios entre processos. [Evidência local do bloco Relay](evidence/e3-relay-macos.txt).

Os controles de escolha e abertura da conexão, código Relay e mensagens novas usam as chaves de localização da preparação. A rodada de polimento confere estados e rótulos no pseudolocale, navegação por teclado e foco ao alternar o transporte e cancelar. A pendência LOC-01 apontada no PR #21 continua para os textos de mesa e mensagens legadas de E3-A fora deste diff.

### Robustez de sessão · ARQ-10, SES-04/05/07, ARQ-13 e OBS-02

Codex executa na linhagem `feature/e3-relay`, com revisão do Gestor Geral e aceite de João para E3. A estimativa registrada é G para E3. A etapa está em desenvolvimento enquanto a rodada em redes distintas e as decisões de produto estiverem pendentes.

Revisão da bancada local `caa20f20ea6685d44c3ada4dc5c31c280885e127`, sobre E3-A integrado e o bloco Relay local. A configuração usa macOS 27.2.1 arm64, Unity 6000.3.28f1 Mono, NGO 2.14.0, UTP 2.7.4 e MPS 2.4.1. Portas UDP de loopback 17783–17785. O pacote Newtonsoft JSON 3.2.2 já presente no lockfile passou a ser dependência direta do codec v2.

| Bloco | Implementação e limite local | Decisão ou verificação pendente |
| --- | --- | --- |
| ARQ-10 | O envelope de comando v2 exige campos exatos por ação, tipos e versão. Checa 8 KiB de UTF-8, nome até 80 caracteres, IDs de habilidade até 128, barra de 1 a 32 IDs distintos e coordenadas da grade 12 × 10. GUIDs da ficha seguem o formato canônico. A autoridade revalida a elegibilidade E1, propriedade e revisão antes de executar ações. A conexão usa esquema próprio para ingresso e retorno. | Tamanho e orçamento de tráfego do produto seguem PARAM-07. A validação da ficha cobre elegibilidade e preserva a confirmação de E2. A procedência do inventário depende de evidência própria. |
| SES-04/ARQ-13 | A autoridade emite 32 bytes aleatórios por participante. O retorno à alocação viva reserva o mesmo papel e propriedade para uma nova conexão, inclusive depois de esgotar o saldo de pausa. O segredo é entregue individualmente e fica em memória. | A reserva por toda a vida da mesa é proposta de bancada. Medir a janela técnica em Relay e decidir política de expiração e liberação de vaga. [ADR-0023](blueprint/adr/ADR-0023-retorno-na-alocacao-relay.md) |
| SES-05 | Queda de Jogador suspende o combate dentro do saldo. Queda de Mestre mantém a mesa pausada até o retorno autenticado. O cliente interrompido volta à preparação e pode retentar enquanto o host estiver ativo. Na derrota com autoridade viva, o Mestre pode restaurar o checkpoint de E1. | Recuperação usa o checkpoint em memória da autoridade viva. A perda do processo do host fecha a mesa, e os clientes preservam seus saves E2 locais. A bancada não persiste checkpoint E3 nem transfere autoridade ou recompensas para outra instância. Validar perdas em Relay e a apresentação manual das mensagens. |
| SES-07 | Negociação de escolha, indicação, aceite exclusivo, expiração e ações usam o agendador de E1. A autoridade recebe parâmetros de escolha e execução, com padrões de 10 e 60 s. O saldo de 60 s por Jogador por combate permanece fixo e não renova. O relógio da mesa preserva saldos enquanto falta Mestre e consome em paralelo os saldos dos Jogadores ausentes nas demais pausas. | A política de sobreposição segue proposta no [ADR-0023](blueprint/adr/ADR-0023-retorno-na-alocacao-relay.md). PEND-05/07 ainda incluem regras finais de ingresso durante combate e amarração com animações. A bancada instantânea não introduz animações que bloqueiem decisão. |
| OBS-02 | O Mestre recebe contadores agregados de comandos, saídas, retornos e bytes de aplicação. Jogadores recebem sua projeção de jogo e o estado público da pausa. `--e3-metrics` ativa amostras locais de região, RTT de transporte e de aplicação, variação suavizada do RTT, sondas sem eco, bytes por direção e tempo entre comando e aplicação da confirmação à UI. | Percentis, orçamentos, retenção e medições em duas redes seguem PARAM-07/PARAM-10. A sonda sem eco mede perda de ida e volta da amostra e os bytes cobrem o payload da aplicação. |

O corpus isolado rejeitou 22 envelopes sem mudar o hash ou revisão da autoridade. A bancada em processos separados também recusou coordenada fora da grade e uma entrada de retorno por credencial inválida. A matriz observou retorno do Jogador ao mesmo ator e revisão, pausa seguida de retorno do Mestre, recusa de comandos indevidos sem mutação, projeções por papel e entrada no limite com recusa do excedente em 2/2 e 3/3 conexões. A prova de relógio exercitou 10/60 s, configuração alternativa, indicação e aceite pelo dono, passagem idempotente, expiração, duas quedas sem renovação, saldos sobrepostos e suspensão durante a falta do Mestre. O checkpoint vivo recuperou uma derrota e o registro de recompensa sobreviveu ao retorno. [Extrato da bancada de robustez](evidence/e3-robustez-macos.txt)

### Rodada de encerramento de E3 · issue #22

Para verificar a mesma revisão, execute `bash Tests/Network/smoke-mac.sh all` na raiz de `RPGzin-E3-Relay`. O roteiro compila o player macOS, executa os contratos isolados e inicia processos descartáveis por loopback, inclusive para interromper o host e observar o timeout do cliente. O perfil de teste fica na pasta de evidência. A regressão de E2 permanece disponível em `Tests/Preparation/smoke-mac.sh`.

A [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22) continua tecnicamente aberta. A máquina de teste tem uma única interface física ativa. A rodada exige a mesma revisão em pelo menos dois dispositivos com saídas de Internet distintas e acesso ao projeto Unity Cloud vinculado, com Authentication anônima e Relay habilitados. Para encher a mesa e provocar excesso, usar processos adicionais com identidades distintas de Unity Authentication. Na abertura, selecionar **Sessão em rede → Usar Unity Relay**, usar o código Relay nos convidados e fornecer o convite de Mestre apenas ao participante designado. Executar o checklist da issue incluindo perda do host e retentativa pelo botão **Tentar retornar à mesa**. Capturar os logs locais com `--e3-metrics`, a configuração, região e tempos do serviço. Manter convites e credenciais fora da evidência. Os resultados atuais cobrem somente as provas isoladas e em loopback.

Na preparação da rodada, foi confirmada uma única rota padrão disponível no Mac (Wi-Fi), com o editor Unity 6000.3.28f1 e módulos de build macOS e Windows instalados. O projeto local está vinculado a `RPGzin-Prototipo` no Unity Cloud. A habilitação dos serviços precisa ser verificada no projeto ou por uma alocação real. Os limites de 2–4 conexões da bancada isolada e 2–3 da bancada em loopback continuam sendo referências locais para montar a rodada.

Na revisão manual de polimento, conferir teclado e contraste ao saber que a mesa pausou, reabrir a mesma sessão pelo controle de retorno, conferir a indicação e o prazo nas duas visões e verificar a projeção dos diagnósticos. LOC-01 dos textos legados é uma pendência separada. João aceitou E3 para iniciar a VS no Mac em loopback em 05/12/2026. A rodada em duas redes permanece na issue #22 como verificação técnica distinta. Reservar a vaga enquanto a mesa estiver viva e suspender os saldos dos jogadores enquanto faltar Mestre seguem propostas do [ADR-0023](blueprint/adr/ADR-0023-retorno-na-alocacao-relay.md). O saldo aprovado de reconexão continua de 60 s por Jogador por combate, sem renovação.

Windows real de E2 (inclusive ARQ-11) continua sendo uma verificação técnica pendente. Foco, ampliação, contraste e sinais sem cor continuam na rodada manual de polimento de E2. A evidência de E3-A vale para o macOS e para os limites locais testados. A evidência desta seção será reaproveitada no bloco da fatia vertical.

## VS · Fatia vertical no Mac

Em 05/12/2026, João autorizou começar por [VS-02](blueprint/03-ROADMAP.md#vs-02-proposta) e avançar no recorte técnico independente de [VS-01](blueprint/03-ROADMAP.md#vs-01-proposta). Execução de bancada pelo Codex na worktree `RPGzin-VS`, branch `feature/vs-fatia-vertical`. Revisão pelo Gestor Geral e aceite de etapa por João. A base integrada inclui E3 e o E4-A aceito em laboratório. A estimativa deste bloco ainda está sem registro.

Em 06/12/2026, após o merge do [PR #27](https://github.com/Jota0404/RPGzin-Prototipo/pull/27), a continuação foi isolada em `RPGzin-VS-Integrada`, branch `feature/vs-pos-wp02`, sobre `main` em `5ad0fc4`. O patch da primeira prova foi reaplicado sem conflitos. A cópia original `RPGzin-VS` conserva o diff verificado no WP-02.

### Revisão e reprodução

Base `f93a74d35fba4a9438998a2c53cb07667acf0070` e alterações locais na branch `feature/vs-fatia-vertical`. Ambiente macOS 27.2.1 arm64, Unity 6000.3.28f1 Mono, Netcode for GameObjects 2.14.0 e Unity Transport 2.7.4. O roteiro compila uma cópia isolada e exercita controles UI Toolkit em processos sem gráficos por UDP em 127.0.0.1. As portas padrão são 17783 e 17784. `RPGZIN_E3_PORT` permite escolher a primeira porta.

```sh
bash Tests/Network/smoke-mac.sh vs
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
```

A suíte de regras passou com **693 verificações** no .NET SDK 11.0.100. O roteiro de sessão executa VS-02 primeiro e depois os dois modos de VS-01. Os logs brutos e o XML da prova ficam no diretório temporário criado pelo roteiro. O XML descartável usa a mesma implementação da ficha do jogo e dispensa conta RPGzin.

Na revisão local, o SHA-256 do diff de projeto e roteiro sobre a base integrada foi `de50c454d8f579295be226d54b4d912878f34d70649c80c15dfb7d3e512f23f7`. O SHA-256 do roteiro C# incluído no player foi `011992a3bff60e6c6c89d7165f9929fd12ff763a7057317523f0b2c501428404`. As execuções focadas nesta compilação usaram a mesma pasta temporária, indicada abaixo por `$BANCADA_VS`.

```sh
RPGZIN_E3_PORT=17823 bash Tests/Network/smoke-mac.sh vs-01 "$BANCADA_VS"
RPGZIN_E3_PORT=17820 bash Tests/Network/smoke-mac.sh vs-02-run "$BANCADA_VS"
```

### VS-02 · Reabertura da ficha e entrada na sessão

A prova usa o menu de preparação de E2 e o adaptador de E3. A pasta descartável contém o XML local. Um processo cria, equipa e salva um guerreiro de Proteção com arma e escudo e reordena a barra para **Defesa da Vigia**, **Desafiar da Vigia**. O roteiro aguarda esse processo encerrar antes de abrir o host e um novo Jogador. O Jogador recupera a configuração na interface, confirma novamente, envia à mesa e entra em exploração. A verificação compara internamente nome, raça, classe, função, equipamento, os três IDs e a barra em ordem. A evidência de revisão registra resultados de igualdade e omite os identificadores de perfil, os códigos e os convites.

**Resultado.** O processo que gravou o XML encerrou. O novo processo recuperou a ficha e precisou confirmá-la antes de enviá-la. A autoridade atribuiu o guerreiro ao Jogador, devolveu os mesmos IDs de perfil, personagem e configuração e a mesma barra e iniciou a exploração. A visão do Mestre exibiu o personagem admitido e preservou os campos privados da ficha.

Na primeira tentativa sobre a base integrada, o player sem gráficos encerrou com SIGSEGV depois de salvar, antes da abertura da mesa. A repetição no mesmo build completou o roteiro com saída zero nos três processos. O SHA-256 do roteiro C# daquele build foi `11d954a22f10756b9abc08526d6501ea27fd68f74687f5704c5e0fc8be617415`.

### VS-01 · Encontro sintético nos dois modos

A bancada reaproveita a grade, as fichas e o primeiro encontro de E1/E3. Mago, guerreiro e xamã ocupam as três vagas e enfrentam o goblin. Em Mestre × Jogadores, um quarto processo conduz o inimigo pela interface. Em Máquina × Jogadores, o anfitrião é Jogador e abre o encontro quando as três vagas estiverem controladas. A autoridade executa os turnos do goblin pelo `runauto` de E1. Cada Jogador tem sua própria visão e a interface mostra o resultado registrado pelo núcleo.

**Resultado.** As duas mesas venceram o mesmo encontro. Os três Jogadores em cada modo controlaram seus atores e viram a vitória registrada na interface. Em Mestre × Jogadores, o Mestre passou dois turnos do goblin e também recebeu o resultado. Em Máquina × Jogadores, o roteiro verificou ação automática do goblin e ausência de participante, pausa, diagnósticos e controles reservados ao Mestre nas três visões. Os quatro processos do primeiro modo e os três do segundo encerraram com saída zero.

### VS-01 · Derrota e retomada em bancada

No modo Máquina × Jogadores, o anfitrião Jogador pode acionar **Tentar novamente** após uma derrota com as três vagas controladas e conectadas. A autoridade reaproveita o checkpoint existente. A bancada induziu a derrota na autoridade, comprovou que a mesa aguarda a decisão do anfitrião e verificou que o comando de um convidado é recusado sem alterar revisão ou hash. A retomada restaurou o trio, preservou a ficha e o controle dos personagens, manteve a recompensa em zero e reabriu o encontro uma vez.

O protocolo da sessão passou de 2 para 3. Em UDP loopback no Mac, o host v3 recusou a entrada do cliente v2 na aprovação com aviso de versão incompatível. O player antigo não chegou ao marcador de sessão pronta. Na compilação v3, passaram VS-02, os dois modos do encontro de VS-01 e a regressão de E3, incluindo os 22 envelopes inválidos. A suíte CLI passou com 693 verificações.

Reprodução no Mac com `bash Tests/Network/smoke-mac.sh vs` para VS-01/02 e `bash Tests/Network/smoke-mac.sh run "$BANCADA_VS"` para a regressão de E3 na mesma compilação. O SHA-256 do diff de projeto e roteiro sobre `5ad0fc4` é `6d771680bfe0da615a6567743efcf103fbbbda915ce4dcec8aedb5ca3c8b9ef3`. O SHA-256 do roteiro C# incluído no player é `4c29311c6b85f58db2662964ac28e911ff1d1c4842888c94f8fec7c7953a200e`.

### VS-01 · Derrota, retomada e recompensa em processos separados

Continuação em 06/12/2026 na worktree `RPGzin-VS-Integrada`, branch `feature/vs-pos-wp02`. Base integrada `5ad0fc454dae4595b76edf03412eedee8edc480d` do [PR #27](https://github.com/Jota0404/RPGzin-Prototipo/pull/27). A prova controlada da autoridade e a rejeição do cliente v2 continuam registradas na seção anterior. O roteiro novo usa os controles do jogo com a mesma grade, três vagas e primeiro encontro.

- **Sequência.** Na primeira tentativa os Jogadores passam seus turnos. Em Mestre × Jogadores o Mestre usa a ação da bancada `lab-letal` do goblin. Em Máquina × Jogadores o goblin age pelo `runauto`. Após a derrota, o roteiro confere zero XP e zero recibos, espera todas as projeções de derrota e usa **Retomar do checkpoint da mesa** pelo Mestre ou **Tentar o encontro novamente** pelo anfitrião Jogador. O checkpoint recupera os PV do grupo e reabre o encontro. Na segunda tentativa os Jogadores se aproximam quando preciso e usam ataques básicos até a vitória.
- **Concessão.** A autoridade confirma o primeiro encontro vencido e envia o identificador da instância somente ao controlador do guerreiro admitido. O cliente confere a identidade com a que enviou na preparação e reaproveita a recompensa experimental de E2, de 1 XP. Mago e xamã são fichas sintéticas nesta bancada. O Mestre e os demais Jogadores recebem o resultado do encontro. O XML local do guerreiro guarda o XP e o recibo deduplicado pelo mecanismo ARQ-09. A interface só exibe a gravação após a transação do perfil. Nenhuma conta RPGzin é necessária.
- **Retentativa da gravação.** No modo Máquina o roteiro bloqueia a pasta do journal do perfil descartável antes da vitória, confere que a confirmação fica pendente, libera a pasta e usa **Reprocessar recompensas da bancada**. Uma repetição adicional preserva a revisão do perfil. O roteiro encerra os processos e abre a ficha em outro player para verificar XP, recibo e barra.
- **Limite de recuperação.** A confirmação de rede permanece com a autoridade viva. Se houver saída antes da intenção local e a autoridade também encerrar, esta bancada não reconstrói a entrega em uma nova mesa. Depois de gravar a intenção, vale a recuperação do journal local de E2. O recorte usa somente a primeira vitória em loopback.

**Resultado entre processos.** Passaram os dois modos e o reteste de VS-02. No modo com Mestre, o XML registrou 1 XP na primeira confirmação de vitória. No modo Máquina, houve confirmação autoritativa enquanto a gravação estava bloqueada, com 0 XP e 0 recibos até o reprocessamento. Após liberar a pasta, o perfil registrou 1 XP e 1 recibo. Uma repetição em cada modo preservou a revisão do XML. Cada modo terminou com a reabertura da ficha em outro processo e 1 XP visível na preparação. Os três processos de VS-02, os cinco do modo com Mestre e os quatro do modo Máquina saíram com código zero.

**Revisão e comandos.** macOS 27.2.1 arm64, Unity 6000.3.28f1 Mono, NGO 2.14.0 e UTP 2.7.4. SHA-256 do diff de `Assets Packages ProjectSettings Tests/Network` sobre `5ad0fc4`: `b0cf4f1ab8f5c9ba459b29ba49d7f91c24bd2d8d3d2554ac87cc22924335dc9f`. SHA-256 do C# do roteiro compilado: `ef21b8f40b9d63ea5d8c460c6208e958c863889d5d5ae778c0f755b8a9acc59b`.

```sh
RPGZIN_E3_PORT=17913 bash Tests/Network/smoke-mac.sh vs "$BANCADA_VS"
RPGZIN_E3_PORT=17923 bash Tests/Network/smoke-mac.sh run "$BANCADA_VS"
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
```

`$BANCADA_VS` aponta para uma pasta temporária de compilação. A suíte CLI passou com 693 verificações em .NET 11.0.100, incluindo 26 de ARQ-09. Os testes do save cobrem interrupções entre pontos de gravação, encerramento após o flush da intenção, restauração do backup e repetição com destinatário ou quantidade divergente. A regressão E3 passou no mesmo player, incluindo os contratos isolados e Relay simulado, os limites de 2 e 3 conexões por UDP, as recusas de comandos e de retorno indevidos, o retorno válido e a perda do host. A prova no Unity usa controles da interface sem renderização. Os resultados registram igualdade e contagens, sem divulgar IDs privados ou dados de acesso à mesa.

### VS-01 · Saída segura e recompensa durável em loopback

Em 06/12/2026, João autorizou o diário de concessões do anfitrião e a saída segura no recorte Mac. Implementação na `RPGzin-VS-Integrada`, branch `feature/vs-pos-wp02`, base `5ad0fc454dae4595b76edf03412eedee8edc480d`. O diário segue o mecanismo recuperável de ARQ-09 e substitui, neste recorte, a limitação anterior em que a confirmação só existia na mesa viva. O recorte usa o 1 XP experimental de E2 pelo primeiro encontro. Não inclui estado de mesa ou combate no disco nem autosave periódico.

- **Registro e confirmação.** O anfitrião grava a intenção pendente no próprio armazenamento antes de publicar a recompensa. O jogador grava no XML local e confirma a concessão depois de o mecanismo de E2 retornar com a transação gravada ou com o mesmo recibo já aplicado. O anfitrião registra o ACK por troca atômica e conserva a conclusão, inclusive quando a resposta ao ACK se perde. Um reinício em preparação pode reenviar a concessão pendente. Ganhos de jogo que ainda não chegaram a um registro durável no anfitrião não são anunciados como prêmio confirmado.
- **Propriedade.** A ficha precisa ser admitida por uma conexão Jogador. Antes de enviá-la, o cliente guarda uma chave derivada da credencial secreta de retorno que E3 atribuiu à conexão. A chave fica vinculada ao anfitrião local, ao perfil e ao personagem. Outra sessão que use o mesmo diretório de dados do anfitrião pode exigir HMAC de um desafio novo por conexão. Apenas o destinatário que prova posse recebe a mesma concessão e pode confirmá-la. Os GUIDs identificam o destinatário e não abrem a concessão. O retorno à mesa viva continua separado da recuperação de prêmios. A proteção vale para o laboratório em loopback e pressupõe os arquivos locais sob controle de seus titulares. Cópia ou perda do arquivo da chave equivale a cópia ou perda da credencial. Não há conta, sincronização entre dispositivos ou recuperação de segredo em nuvem.
- **Saída.** Voltar ao menu e um pedido de encerramento do player passam pela mesma tentativa de concluir o que estiver pendente. A interface bloqueia reentrada e mantém a rede durante a tentativa, com espera de até 2 s pelo ACK. Uma falha local deixa uma mensagem e permite tentar de novo ou voltar à mesa. O jogador pode escolher sair e recuperar depois quando a oferta já foi registrada pelo anfitrião. Um anfitrião com erro no próprio diário pode tentar novamente ou cancelar a saída. O papel Mestre remoto não tem o diário da autoridade. O ponto de entrada do player é [Application.wantsToQuit](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/application/wantstoquit).
- **Protocolo.** Versão 4 para exigir o cliente que guarda a credencial e entende o ACK persistente. O protocolo real de Relay e qualquer transporte fora do laboratório continuam fora da validação deste bloco.

**Reprodução no Mac.** Unity 6000.3.28f1 Mono, macOS 27.2.1 arm64, NGO 2.14.0 e UTP 2.7.4. Use uma pasta de compilação temporária em `$BANCADA_VS`. Os perfis dos processos são descartáveis. SHA-256 do diff de `Assets Packages ProjectSettings Tests/Network` sobre `5ad0fc4` na compilação de 10/12: `7605bc4400f450e90f5f5c3c692d0d17377b356ded7df42accc552f4937f8505`. SHA-256 do roteiro C# compilado: `73ed366cea3a90130100a19272c56808a80ce2eaf383f06a1b8965ac05d864b8`.

```sh
RPGZIN_E3_PORT=18003 bash Tests/Network/smoke-mac.sh vs "$BANCADA_VS"
RPGZIN_E3_PORT=18013 bash Tests/Network/smoke-mac.sh durable-run "$BANCADA_VS"
RPGZIN_E3_PORT=18023 bash Tests/Network/smoke-mac.sh run "$BANCADA_VS"
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
```

O roteiro `durable-run` interrompe dois processos descartáveis nos pontos marcados pelo teste, abre um novo host com o mesmo diretório de dados e tenta recuperar primeiro com GUIDs copiados e prova inválida. Depois usa a recuperação da ficha legítima. Os conjuntos de logs `durable.*/before` e `durable.*/after` registram a interrupção antes da escrita no cliente e após a escrita, antes do ACK. Os extratos de revisão omitem chaves, IDs, códigos e convites. A saída do executável é solicitada por `Application.Quit()` no player Mac e exercita o mesmo callback do Unity quando o SO encaminha um pedido normal. O atalho físico, Windows real e Relay em duas redes ficam para suas rodadas próprias.

**Resultado em 10/12.** Passaram VS-02 e os dois modos de VS-01. Nos dois cenários de interrupção, a nova mesa abriu em preparação e o host reenviou a concessão pendente à ficha legítima. A confirmação posterior fechou o diário do host e o perfil terminou com 1 XP e um recibo nos dois casos. GUIDs copiados com prova inválida e ACK enviado por conexão sem oferta foram recusados. O roteiro acionou Voltar ao menu com gravação bloqueada, observou a mensagem de falha e voltou à mesa para retentar. Também solicitou o encerramento do player com uma pendência, verificou a rede durante a espera, escolheu sair com o prêmio pendente e recuperou a mesma concessão em outro processo. A suíte CLI passou com **699 verificações**, incluindo falha antes da troca do diário e replay após a troca. A regressão E3 passou na mesma compilação, incluindo controle de vagas, retorno, perda do host e os contratos isolados. Uma prova adicional entre players confirmou que o host v4 recusa v3 na aprovação, antes da admissão. Os três comandos do player terminaram com código zero. Os logs agregados da execução ficaram na pasta temporária da bancada em `verified-vs.log`, `verified-durable.log` e `verified-e3.log`. O recorte fica em validação para VS-03.

### VS-03 · Revisão da fatia

- **Revisão e aceite em 10/12/2026.** Os hashes do diff de projeto e do roteiro C# conferem com a compilação registrada. Os logs confirmam VS-01/02 e a recuperação da concessão após reiniciar o anfitrião, com um único recibo. João aceitou a VS em loopback no Mac e autorizou o push e a abertura do PR. O merge fica com João.
- A rodada Relay em duas redes continua na [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22). A rodada de aceitação da VS em rede real, com os requisitos e métricas de WP-09 e execução em Windows, segue pendente. A prova em processos separados cobre a integração até a primeira vitória após derrota e retomada, com prêmio gravado e reaberto. A execução humana dos dois modos e a inspeção visual do estado pendente, da retomada e da confirmação de gravação ficam como **teste de polimento pendente**. A sequência manual segue os controles descritos acima, com perfil descartável.
- D-07/D-08 e WP-09 foram consultados na worktree `RPGzin-Diretrizes`. O trecho inicial de Cavernas Ígneas, a seleção de raças e kits e as dependências do plano ainda exigem decisão onde marcados como proposta. A prova técnica usa o conteúdo existente e controles mínimos. Integração ao planejador de E4-A, produção de mapa, arte e modelagem ficam para os blocos correspondentes.
- **Passagem para E4-B.** A decisão de [VS-03](blueprint/03-ROADMAP.md#vs-03-proposta) aceita o recorte demonstrado e registra as pendências acima para as rodadas correspondentes. A verificação física de fechamento pelo X, Alt+F4 no Windows e ⌘Q no Mac fica na rodada manual, junto com as mensagens de gravação e recuperação. E4-B (ameaça e comportamento de inimigos) parte da `main` após o merge da VS.

## E4 · Fundação de IA

### E4-A · Percepção em laboratório

João autorizou começar somente este bloco em 05/12/2026 enquanto a [rodada Relay em duas redes](https://github.com/Jota0404/RPGzin-Prototipo/issues/22) aguarda um segundo dispositivo. A execução foi do Codex na branch local `feature/e4-a-percepcao`, a partir da `main` em `56fe1fe`. A estimativa registrada no roadmap é GG para E4. João aceitou o recorte de laboratório em 05/12/2026 com base na entrega `c1f083c`.

#### IA-05 · Fronteira e memória da bancada

A autoridade produz um instantâneo somente leitura para um monstro vivo. A revisão identifica a captura. A geometria, as portas e a distância seguem a linha de visão do núcleo. Cada oponente vivo visível entra com a ameaça e a provocação que o núcleo calcula para o par observador–alvo. O recorte entrega aos aliados visíveis só identidade, posição e relação de lado, com os campos de ameaça neutros. PV, reações privadas e indicações ainda sem aceite ficam fora da observação.

A bancada recebe a observação e o orçamento de passos. A prova de geometria usa apenas a visão atual. A prova de perseguição recebe também o ID do foco vigente, fornecido pelo cenário, e a última casa vista desse alvo. A bancada devolve a lembrança atualizada ao cenário e refaz a grade a cada chamada, tratando células desconhecidas como opacas e intransitáveis. O alcance da decisão de bancada é de uma casa. A decisão de movimento usa PV neutro e risco de reação desativado. [Observação](../Assets/RPGzin/Core/DungeonPerception.cs) · [Bancada](../Assets/RPGzin/Lab/E4PerceptionLab.cs).

#### Evidência e reprodução

A revisão atual de E4-A nesta branch, sobre `ff14f5a`, passou com **693 verificações**, incluindo **26 de IA-05**, no macOS arm64 com .NET SDK 11.0.100. As assinaturas de ARQ-06 e ARQ-08 coincidiram com os SHA-256 do manifesto integrado. A regressão da primeira entrega ainda cobre portas abertas e fechadas, posição e PV de outro oponente oculto, terreno oculto e indicação de turno sem aceite. [Cenários CLI](../Tests/Rules/PerceptionTests.cs) · [Manifesto](evidence/e1-fixtures.sha256).

Da raiz do repositório, execute `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers`. Confira as 26 linhas `PASS IA-05` e o total de 693. Para repetir a comparação de arquitetura, gere as fixtures passando `-- --arq-06 arq-06.json` e `-- --arq-08 arq-08.bin` em duas execuções e compare com `docs/evidence/e1-fixtures.sha256`.

#### Prova de aggro sem linha de visão · 05/12/2026

João definiu que o monstro conserva o aggro enquanto o foco for válido e segue até a última casa em que viu o alvo. Ao chegar sem recuperar a visão, ele espera e passa o turno. A última posição acompanha somente o alvo visível. Para atacar, o monstro precisa recuperar a visão e cumprir os requisitos da ação. [Contrato de ameaça](blueprint/09-CONTRATO-COMBATE-E1.md#totens-e-ameaça-dec-1819).

- **Perseguição e troca de foco.** O deslocamento oculto preservou a lembrança e o caminho do provocador. Um cenário com orçamento de um passo iniciou o contorno de uma quina bloqueada mesmo com a distância até a última casa ainda igual. Ao mudar o foco para o mago visível, a decisão passou a usar a casa do mago.
- **Visão e alcance.** O ataque foi recusado contra alvo oculto dentro do alcance e contra alvo visível fora do alcance, com o estado autoritativo preservado. Após recuperar visão e alcance, o executor aplicou o ataque e registrou 8 PV de dano.
- **Espera e expiração.** Ao chegar à última casa, o monstro passou dois turnos na mesma posição, sem atacar. A provocação seguiu válida depois da primeira passagem e expirou normalmente na segunda. Sem foco vigente no cenário, a próxima decisão descartou a lembrança antiga.

#### Pendências antes da partida

- **Aceite de laboratório.** João aceitou a percepção, a perseguição até a última casa vista e a espera enquanto o foco estiver válido. O roteiro acima conserva a execução reproduzível da revisão aceita.
- **Integração.** O PR #26 integrou o laboratório. O vínculo ao `runauto`, a reavaliação durante o deslocamento, o fallback e a persistência da memória seguiram para o bloco E4-B após o aceite da VS.

### E4-B · Ameaça e comportamento individual

**Iniciado em 10/12/2026.** Worktree `RPGzin-E4-B`, branch `feature/e4-b-ameaca`, base limpa `32fa4ad89f86ff1dcc01fbda90e23ebb9ed84a7d` ([PR #28](https://github.com/Jota0404/RPGzin-Prototipo/pull/28)). E4-A aceito no laboratório e VS aceita no Mac em loopback. O bloco abrange IA-02 e os recortes de IA-03/04/05 necessários ao turno automático. A rodada Relay permanece na [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22). PARAM-02/03 ainda aguardam orçamento e limites calibrados da IA completa.

O núcleo mantém o alvo observado na comparação de ameaça enquanto ele continuar válido. Os demais candidatos entram na comparação quando visíveis. A provocação continua prioritária e expira pela ativação regular. Em empate de ameaça prevalece o menor ID. A seleção recebe o foco autorizado, sua última casa vista e a observação de E4-A. O caminho de Mestre × Jogadores mantém a condução manual. As entradas do modo Máquina continuam despachando `runauto` na autoridade.

A máquina reobserva a partir de cada casa livre que alcança e usa os executores comuns de movimento, ataque e habilidade. Cada deslocamento aceito consome o orçamento já existente. Uma recusa encerra a decisão, e a falta de alvo ou de trajeto também entrega o turno ao agendador. O cenário de bloqueio comprova a passagem do turno com foco válido e sem caminho. Os tetos gerais de PARAM-02/03 seguem pendentes de calibração.

A lembrança é privada da autoridade e acompanha o foco dentro do encontro. O replay de comandos recalcula a decisão usando as recepções e rolagens gravadas. O checkpoint e os eventos resolvidos v3 carregam a memória, e a migração da v2 preserva o estado disponível e começa com memória vazia. A recuperação após derrota descarta a memória do encontro abandonado. [Contrato de estado](blueprint/ARQ-08-ESTADO-AUTORITATIVO.md).

#### Evidência no Mac

A revisão local usa o diff sobre a base registrada acima. SHA-256 do diff em `Assets` e `Tests` é `5b1bdb495857a8796c0f597b8b26d22a5193dcf1c55889508a76f53a3727b27b` (`git diff --binary HEAD -- Assets Tests`).

- **Núcleo (.NET SDK 11.0.100, macOS 27.2.1 arm64).** 715 verificações aprovadas, com ameaça de dano e cura, empate, imunidade, provocação e expiração, morte e troca de foco, perda e retorno de visão, invariância a deslocamento oculto, espera na última casa, porta, corredor, controle, rejeição de ação e de despacho fora do turno, derrota e recuperação. A mesma decisão em combate foi verificada no replay, na restauração de um checkpoint com memória ativa e na reconstrução da memória a partir dos eventos. [Ameaça](../Tests/Rules/ThreatTests.cs) · [Percepção](../Tests/Rules/PerceptionTests.cs) · [Recusas](../Tests/Rules/AutomaticAbilityTests.cs).
- **ARQ-06/08.** ARQ-06 conserva a assinatura anterior. A mudança de assinatura de ARQ-08 corresponde à seção e à versão adicionadas. A prova v2 usa a fixture original produzida na base e verifica restauração pela cadeia completa e pelo checkpoint com sufixo, além de executar uma nova passagem após migrar para v3. [Manifesto](evidence/e1-fixtures.sha256).
- **Playtest CLI do Marco 2.** O executável completou nove composições, com 30 simulações por composição, no perfil histórico. A evidência da IA de E4-B vem dos cenários do núcleo.
- **VS-01/02 (Unity 6000.3.28f1, Mono, UDP loopback nas portas 17903–17904).** VS-02 gravou e reabriu a ficha, depois confirmou sua admissão. VS-01 confirmou o turno automático do goblin em Máquina × Jogadores e o turno comandado em Mestre × Jogadores. Os dois modos passaram por derrota, retomada, vitória e reabertura da ficha com 1 XP e um recibo. A compilação usou o diff de projeto `88e9f653b0dea0e27620417124062271d742c12a6042617f149218217603d87f` e o roteiro C# `73ed366cea3a90130100a19272c56808a80ce2eaf383f06a1b8965ac05d864b8`. O player rodou sem interface renderizada. Os logs da bancada ficaram em `/tmp/rpgzin-e4b-evidence`.
- **Recompensa durável no mesmo player (porta 17913).** `durable-run` passou nos dois pontos de interrupção. Depois do reinício do anfitrião, somente a ficha legítima recuperou a oferta e terminou com 1 XP e um recibo.

```sh
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-06 /tmp/rpgzin-e4b-evidence/arq-06.json
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-08 /tmp/rpgzin-e4b-evidence/arq-08.bin
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --verify-arq-08-v2 /tmp/rpgzin-e4b-evidence/arq-08-v2.bin
dotnet run --project Tests/Playtest/Playtest.csproj --configuration Release --disable-build-servers
RPGZIN_E3_PORT=17903 bash Tests/Network/smoke-mac.sh vs /tmp/rpgzin-e4b-evidence/unity-verified
RPGZIN_E3_PORT=17913 bash Tests/Network/smoke-mac.sh durable-run /tmp/rpgzin-e4b-evidence/unity-verified
```

**Aceite em 10/12/2026.** João aceitou E4-B no recorte validado no Mac e autorizou commit, push e abertura do PR. O merge fica com João. João autorizou iniciar E4-C após o merge do PR #29.

**Teste de polimento pendente.** Na rodada humana no Mac, jogar o primeiro encontro em Máquina × Jogadores e confirmar que o inimigo responde automaticamente. Na bancada de E4-B, repetir o cenário de perseguição para conferir a perda e retomada da visão e a espera na última casa. Abrir a fatia em Mestre × Jogadores e conferir o turno conduzido pelo mestre. Windows real, Relay em duas redes e a calibração de desempenho da IA completa mantêm suas rodadas próprias. [Roteiro da fatia](#vs-03--revisão-da-fatia) · [Issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22).


### E4-C · Coordenação do bloco inimigo

**Iniciado em 10/12/2026.** João autorizou o bloco após o merge do [PR #29](https://github.com/Jota0404/RPGzin-Prototipo/pull/29). Worktree de E4-C na branch `feature/e4-c-coordenacao`, base limpa `3976b902e008e9c3f84f0116eab248b751f6fae1`. Recorte técnico de DEC-28 e ARQ-16, com regressões de IA-02/03/04/05. As regras de vínculos, alertas, patrulhas e reforços dependem de dados ou decisões de produto do encontro. O [contrato de exploração](blueprint/11-REGRAS-EXPLORACAO-E-KITS.md) delimita a ativação.


No bloco composto só por inimigos automáticos, a autoridade dá preferência ao primeiro elegível que já vê um alvo permitido ao alcance do básico. O empate e a ausência de candidato preservam a fila de iniciativa. A abertura ainda aplica efeitos, controle e demais regras do agendador antes de autorizar qualquer ação. Nos blocos manuais ou mistos, o Mestre continua escolhendo entre elegíveis. Em movimento, somente o ator ativo calcula e executa sua rota. O seguinte observa o tabuleiro que a ação anterior deixou, inclusive a ocupação da casa final. Essa serialização resolve a disputa observada por uma única casa de ataque.

Na fatia Máquina × Jogadores, o anfitrião usa a detecção válida de um inimigo automático do encontro previsto para abrir o primeiro combate. O comando `detect` é revalidado pelo mesmo executor. A detecção de outro encontro não antecipa participantes. Ações hostis válidas mantêm o fluxo de abertura existente.

#### Evidência no Mac

- **Núcleo (.NET SDK 11.0.100, macOS 27.2.1 arm64).** 729 verificações, com 14 novas no recorte. Cobertura de prioridade, desempate, passagem, escolha manual, provocação oculta, invariância à posição oculta, corredor com destino disputado, reavaliação de ocupação, porta, isolamento entre encontros e entrada de reforço autorizado apenas na rodada seguinte. Replay reproduziu a ordem de ativações. A restauração completa e por checkpoint com sufixo chegou ao mesmo hash. [Cenários CLI](../Tests/Rules/EnemyCoordinationTests.cs).
- **ARQ-06/08.** As duas fixtures conferiram com o manifesto de E4-B. O coordenador deriva a decisão do estado autoritativo vigente e dispensa novos campos ou uma nova versão do checkpoint. [Manifesto](evidence/e1-fixtures.sha256).
- **VS-01/02 (Unity 6000.3.28f1 Mono, UDP loopback nas portas 17923–17924).** A gravação e a reabertura de ficha passaram em processos distintos. O mesmo encontro passou em Mestre × Jogadores e Máquina × Jogadores, com derrota, retomada, vitória e reabertura da ficha premiada. O roteiro confirmou o turno manual e a ação automática do goblin nos respectivos modos. Logs em `/tmp/rpgzin-e4c-evidence`.

A revisão local usa o diff de projeto sobre a base acima, com SHA-256 `b8708c639ad929cd5ec3bff42716a8e15bae749a067c3732da419b9abd8b7f74` (`git diff --binary HEAD -- Assets Packages ProjectSettings Tests/Network`). O cenário novo de regras tem SHA-256 `87b14e5935553547bc5190f2f21a6286a686dc4478838b55f39aa916bbbafb7f`.

```sh
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-06 /tmp/rpgzin-e4c-evidence/arq-06.json
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-08 /tmp/rpgzin-e4c-evidence/arq-08.bin
RPGZIN_E3_PORT=17923 bash Tests/Network/smoke-mac.sh vs /tmp/rpgzin-e4c-evidence/unity
```

**Aceite em 10/12/2026.** João aceitou o recorte validado no Mac, fez o merge do PR #30 e autorizou iniciar E4-D.

**Escopo pendente.** O contrato DEC-45 precisa dos vínculos explícitos de cada encontro e das regras de propagação para alertas e reforços. Patrulhas precisam de trajetos e condições do conteúdo. A execução sequencial coordena os destinos pela ocupação confirmada. A calibração de PARAM-02/03, Windows, Relay da [issue #22](https://github.com/Jota0404/RPGzin-Prototipo/issues/22) e o polimento têm rodadas próprias. Para o polimento, repetir o primeiro encontro nos dois modos e observar a abertura automática por detecção. O cenário CLI de corredor permite conferir a ocupação exclusiva e a passagem do segundo inimigo.


### E4-D · Chefe sintético

**Iniciado em 10/12/2026.** João autorizou o recorte após o merge do [PR #30](https://github.com/Jota0404/RPGzin-Prototipo/pull/30). Branch `feature/e4-d-chefe-sintetico`, base limpa `44824bbe5a4356a5e1cdf7240293014de02c3714`. O escopo é IA-06 e o recorte da mecânica de chefe de ARQ-16. Fases, limiares e efeitos de conteúdo real seguem os contratos de E5. Alertas, patrulhas e reforços permanecem registrados em E4-C.


A bancada usa duas habilidades preparadas do mesmo chefe. Com mais de 50% dos PV máximos, ele escolhe Impacto. Com 50% ou menos, escolhe Ruptura. Limiar, custo, alcance e dano são valores do cenário sintético. O seletor consulta os PV do próprio chefe, o foco de ameaça e a observação autorizada e devolve uma intenção. O executor aplica os custos, revalida o alvo e resolve os efeitos. O agendador oferece a ativação do jogador entre a declaração e a resolução. A preparação mantém a habilidade declarada se a fase mudar e o Vigor for bem-sucedido.

| Sinal | Resposta verificada na bancada | Resultado |
| --- | --- | --- |
| Impacto | Usar a interrupção no turno oferecido após o sinal. | O controle cancela a preparação uma vez. O custo permanece e o impacto deixa de ocorrer. |
| Ruptura | Deslocar-se para trás da parede durante o turno de resposta. | Ao concluir, o núcleo recusa o alvo que saiu da visão. A projeção do jogador oculta o sinal enquanto o chefe está oculto. |
| Ruptura | Passar o turno diante do sinal letal. | A habilidade resolve na abertura regular e causa derrota. A recuperação usa o checkpoint de encontro existente e limpa o sinal. |

O checkpoint v3 conserva a preparação pelo formato já integrado. Ao retomar, o núcleo conclui a habilidade original e o script calcula a próxima fase a partir dos PV atuais. Os eventos resolvidos reconstituem a autoridade sem executar o script. O replay de comandos reproduz a sequência de habilidades admitidas e seus resultados. [Política do chefe](../Assets/RPGzin/Core/BossEncounterPolicy.cs) · [Bancada](../Assets/RPGzin/Lab/E4BossLab.cs) · [Cenários CLI](../Tests/Rules/BossEncounterTests.cs).

#### Evidência no Mac

- **Núcleo (.NET SDK 11.0.100, macOS 27.2.1 arm64).** 17 verificações isoladas de E4-D e 746 na suíte completa. Os cenários exercitaram os dois sinais, ação fora de turno, controle, foco sem visão, mudança de fase com preparação ativa, derrota do chefe, derrota do grupo e recuperação.
- **ARQ-06/08.** Fixtures iguais às do manifesto integrado. A bancada conferiu o replay de comandos, checkpoint com preparação em curso, continuação com uma recepção nova e redução do diário com o mesmo hash. [Manifesto](evidence/e1-fixtures.sha256).
- **VS-01/02 (Unity 6000.3.28f1 Mono, UDP loopback nas portas 17933–17934).** O player compilou com os arquivos de E4-D. Passaram a gravação e a reabertura de ficha, a ação automática em Máquina × Jogadores, a condução manual em Mestre × Jogadores e o percurso de derrota, retomada e vitória. A compilação usou o diff de projeto `2a5a168b0224c63c15d74b4694f2aea0d90eccd75efe9abc6763358924a3f77a`. Os logs de todas as provas estão em `/tmp/rpgzin-e4d-evidence`.

A revisão local usa o diff sobre a base registrada acima. SHA-256 do diff em `Assets` e `Tests` é `5f7e8680ccefbbb147bc9dc0122654ee6a8c6465684d01b01fa5914f3ca6ac21` (`git diff --binary HEAD -- Assets Tests`).

#### Reprodução no Mac

```sh
mkdir -p /tmp/rpgzin-e4d-evidence
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --e4-boss
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-06 /tmp/rpgzin-e4d-evidence/arq-06.json
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-08 /tmp/rpgzin-e4d-evidence/arq-08.bin
RPGZIN_E3_PORT=17933 bash Tests/Network/smoke-mac.sh vs /tmp/rpgzin-e4d-evidence/unity
```

**Aceite em 10/12/2026.** João aceitou o recorte validado no Mac, fez o merge do PR #31 e autorizou iniciar E4-E.

**Limites do recorte.** A interação do chefe foi exercitada pela bancada CLI. O primeiro encontro da VS conserva seu elenco. **Teste de polimento pendente.** No encontro de conteúdo, conferir se o jogador percebe o sinal e identifica a janela de resposta antes de agir. A apresentação visual e as respostas específicas dependem do chefe definitivo de E5. A coordenação de derrota, fuga e checkpoints pelo diretor pertence a E4-E. Alertas, patrulhas e reforços automáticos continuam com as pendências registradas em E4-C.


### E4-E · Diretor, derrota e checkpoints

**Iniciado em 10/12/2026.** João autorizou E4-E após o merge do [PR #31](https://github.com/Jota0404/RPGzin-Prototipo/pull/31). Branch `feature/e4-e-diretor`, base limpa `3d1f9fcb723308164637f1acf697301ff94b8850`. Recorte de IA-01, IA-07 e ARQ-16 na bancada. A fatia de rede mantém seu limite de um encontro e as permissões atuais de sessão. Conteúdo real, parâmetros de performance e coordenação dependente de dados seguem seus blocos.


O diretor lê o estado autoritativo e propõe comandos para iniciar a aventura, detectar o próximo encontro, despachar o turno inimigo e concluir quando os objetivos acabarem. A fuga e a retomada dependem de solicitação autorizada. O executor comum revalida a revisão e as regras aplicáveis, inclusive a presença de todos os sobreviventes na saída. O diretor aguarda a ação do jogador no turno dele e a solicitação do jogador após uma derrota. Na fatia em rede, o anfitrião automático continua autorizado a iniciar e retomar com o grupo admitido, e o avanço termina no primeiro encontro. Mestre × Jogadores conserva o fluxo manual.

A bancada reúne o inimigo comum e o chefe sintético em dois encontros separados. Depois da primeira vitória, o jogador abandona o segundo encontro pela saída, perde duas vezes e retoma das duas derrotas. A última tentativa vence o chefe. Nas tentativas, o núcleo mantém os IDs dos participantes, a primeira vitória e seu recibo. O registro de recompensas de E2 concede um crédito por encontro vencido. O replay e as duas reconstruções ARQ-08 chegam à mesma conclusão e ao mesmo total sem conceder créditos adicionais. [Diretor](../Assets/RPGzin/Core/DungeonDirector.cs) · [Cenários CLI](../Tests/Rules/DirectorTests.cs).

**Correção de checkpoint.** O encerramento agora zera o índice do bloco que acabou de ser limpo. Um checkpoint v3 antigo de um encontro já encerrado pode conter o índice residual. A leitura aceita esse caso dentro dos limites da população e conserva o hash e os bytes do checkpoint até uma nova transição. O defeito foi reproduzido com uma derrota no turno do chefe. O mesmo arquivo reabriu byte a byte após a correção. A retomada seguinte preservou a primeira vitória e gerou um checkpoint válido. Os logs e o arquivo anterior à correção estão em `/tmp/rpgzin-e4e-evidence`. SHA-256 do arquivo antigo `ae4401e24a0833001aa592e1381a1be4ef263553d60f9ff4fd9f6b413a11797e`.

#### Evidência no Mac

- **Núcleo (.NET SDK 11.0.100, macOS 27.2.1 arm64).** 15 verificações de E4-E e 761 na suíte completa. O jogador da bancada envia apenas ações de personagem e solicitações autorizadas de início, fuga e retomada. As ativações e transições de autoridade são despachadas pelo diretor.
- **ARQ-06/08.** As fixtures conferiram com o manifesto integrado. A decisão do diretor deriva do estado já armazenado no checkpoint v3. [Manifesto](evidence/e1-fixtures.sha256).
- **VS-01/02 (Unity 6000.3.28f1 Mono, UDP loopback nas portas 17943–17944).** Passaram a reabertura da ficha e os dois modos da VS, com derrota, solicitação de retomada, vitória e reabertura da ficha premiada. O diff de projeto compilado tem SHA-256 `bdb4ff7296dea9114fdaabda3891eef3257b884f9362cecc6168dc8b91c6c1a8`.
- **Recompensa durável no mesmo player (porta 17953).** Os dois pontos de interrupção do roteiro passaram. Após reiniciar o anfitrião, a ficha legítima recuperou a oferta e terminou com 1 XP e um recibo nos dois cenários.

A revisão local usa o diff de `Assets` e `Tests` sobre a base acima. SHA-256 `2d9cf00d80c047f00c304af1747d1a7d28566dcce22fa2ee34bd27b2376c5918` (`git diff --binary HEAD -- Assets Tests`).

```sh
mkdir -p /tmp/rpgzin-e4e-evidence
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --e4-director
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-06 /tmp/rpgzin-e4e-evidence/arq-06.json
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-08 /tmp/rpgzin-e4e-evidence/arq-08.bin
RPGZIN_E3_PORT=17943 bash Tests/Network/smoke-mac.sh vs /tmp/rpgzin-e4e-evidence/unity
RPGZIN_E3_PORT=17953 bash Tests/Network/smoke-mac.sh durable-run /tmp/rpgzin-e4e-evidence/unity
```

**Aceite em 10/12/2026.** João aceitou o recorte validado no Mac, fez o merge do PR #32 e autorizou iniciar E4-F.

**Limites do recorte.** A aventura de dois encontros roda na bancada com um personagem. A fatia de rede continua com três personagens e um encontro. A solicitação de fuga foi exercitada na bancada e a autoridade reutiliza as regras de zona de saída testadas também com mais participantes em REG-08. A matriz PARAM-01, o laboratório ampliado e a calibração de performance seguem em E4-F. Windows e Relay mantêm suas rodadas. **Teste de polimento pendente.** Conferir em uma sessão humana as mensagens de derrota, pedido de retomada e preservação do crédito após a vitória.


### E4-F · Laboratório, replay e desempenho

**Iniciado após o merge do [PR #32](https://github.com/Jota0404/RPGzin-Prototipo/pull/32).** Branch `feature/e4-f-laboratorio-replay`, base limpa `4037284692a088d5e321e6b3b0b14067d6f22f30`. Recorte de IA-08/11, REQ-NF-01 e dos oráculos de terminação IA-03/04. A matriz usa oito sementes fixadas no piloto, cenário sintético e relógio lógico. Orçamento e limites de produto de PARAM-01–03 seguem para aceite explícito.


A matriz combina as sementes `1, 7, 19, 32, 97, 509, 858, 1081` com oito casos. A campanha reaproveita o diretor e o chefe de E4-E. Os outros casos exercitam corredor, foco isolado por ocupação, ameaça concorrente com provocação, três turnos consecutivos sem alvo, ação recusada, espera e expiração de relógio, e aproximação no mapa aberto 32 × 24. As composições sintéticas usam um ou dois jogadores e de um a dois inimigos. As rolagens de iniciativa mantêm a ordem do roteiro e as sementes variam os impactos no intervalo que leva ao ramo desejado. O prazo de 25 ms pertence ao relógio lógico da fixture.

Cada caso é executado duas vezes, depois de um aquecimento por cenário. O artefato canônico contém hash final, hash da cadeia de envelopes resolvidos, assinatura do replay e contagens. A reconstrução autoritativa verifica a extremidade esperada a partir do checkpoint inicial. O replay de comandos confere aberturas, deslocamentos, preparações, impactos e resultados. A campanha também conserva os oráculos de retomada e deduplicação de E4-E. O CSV registra dimensões, atores, revisões, passos, efeitos, alternativas e duração de cada chamada medida. `Stopwatch` cobre a decisão e a aplicação síncrona no núcleo com o diário habilitado. [Matriz executável](../Tests/Rules/E4Matrix.cs).

#### Resultado do piloto

**MacBook Air Apple M4, 16 GiB, macOS 27.2.1 arm64, .NET SDK 11.0.100, Release.** A matriz comparou 64 pares e mediu 496 chamadas. Os cenários de ausência de alvo passam o turno em todas as repetições. A recusa registra uma alternativa sem efeito. O acionamento antes do prazo mantém o turno, e no limite o encerra uma vez. A matriz confere o resultado esperado de cada caso. Ela conta passos e efeitos observáveis. A instrumentação de expansões internas e a amostra de aceite de PARAM-01–03 continuam pendentes.

| Caso no Mac | n | p50 | p95 | Máximo |
| --- | ---: | ---: | ---: | ---: |
| Corredor | 16 | 0,368 ms | 7,797 ms | 7,797 ms |
| Foco bloqueado | 16 | 0,227 ms | 0,485 ms | 0,485 ms |
| Ameaça concorrente | 16 | 0,240 ms | 0,570 ms | 0,570 ms |
| Sem alvo | 48 | 0,158 ms | 0,782 ms | 0,804 ms |
| Ação recusada | 16 | 0,138 ms | 0,325 ms | 0,325 ms |
| Espera de relógio | 48 | 0,093 ms | 0,221 ms | 0,223 ms |
| Expiração de relógio | 16 | 0,126 ms | 0,300 ms | 0,300 ms |
| Turno do chefe na campanha | 32 | 0,512 ms | 1,212 ms | 1,310 ms |
| Mapa 32 × 24 antes da otimização | 16 | 102,712 ms | 118,435 ms | 118,435 ms |
| Mapa 32 × 24 com a otimização | 16 | 5,972 ms | 8,719 ms | 8,719 ms |

O planejador agora encerra a expansão após comparar todos os destinos da primeira distância que oferece risco zero. Uma rota de maior distância pode vencer enquanto o risco da melhor rota for positivo. A suíte contém um caso que exige o desvio mais longo para eliminar o risco. Os 64 casos mantiveram a mesma assinatura antes e depois da mudança. Nesta amostra, p95 é calculado pelo posto mais próximo e coincide com o máximo nas linhas com 16 amostras. [Planejador](../Assets/RPGzin/Core/MonsterPlanning.cs).

**Paridade comprovada no Mac arm64 e Linux arm64 local.** Ambos passaram 762 verificações e produziram arquivos idênticos para ARQ-06, ARQ-08 e a matriz E4. O Linux rodou no Docker no mesmo Mac, com SDK .NET 11.0.100 e rede desligada. O CI Linux passa a comparar a matriz contra a assinatura registrada. A prova obrigatória de IA-08 em Windows real e a aprovação de equipamento, percentil e orçamento de PARAM-02 seguem pendentes. [Manifesto E4](evidence/e4-replay.sha256) · [Manifesto E1](evidence/e1-fixtures.sha256).

**Fatia no Mac (Unity 6000.3.28f1 Mono, UDP loopback nas portas 17963–17964).** VS-01 e VS-02 passaram no player compilado com o planejador otimizado. O roteiro confirmou os modos Mestre × Jogadores e Máquina × Jogadores, o percurso de derrota, retomada e vitória, e a reabertura da ficha em outro processo. SHA-256 do diff de projeto compilado `a69079ccec892053a669e7489d164598335e280a0134602b1e6e97206f9e2af2`.

A revisão usa o diff sobre a base acima. SHA-256 de `git diff --binary HEAD -- Assets Tests .github` é `38405485fda9d8699a04ba791477193a635e4d5bd38557002d977d06cf277cc2`. Logs, assinaturas e tempos brutos das duas revisões ficaram em `/tmp/rpgzin-e4f-evidence`.

#### Reprodução

```sh
mkdir -p /tmp/rpgzin-e4f-evidence
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --e4-matrix /tmp/rpgzin-e4f-evidence/e4-replay.json /tmp/rpgzin-e4f-evidence/e4-tempos.csv
shasum -a 256 /tmp/rpgzin-e4f-evidence/e4-replay.json
RPGZIN_E3_PORT=17963 bash Tests/Network/smoke-mac.sh vs /tmp/rpgzin-e4f-evidence/unity
```

No Windows x64, execute na raiz da mesma revisão com .NET SDK 11.0.100. Compare o resultado com `docs/evidence/e4-replay.sha256` e registre arquitetura e versão do SDK junto à evidência.

```powershell
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --e4-matrix e4-replay.json e4-tempos.csv
(Get-FileHash e4-replay.json -Algorithm SHA256).Hash.ToLowerInvariant()
Get-Content docs/evidence/e4-replay.sha256
```

**Aceite em 11/12/2026.** João aceitou o recorte validado no Mac e no Linux e autorizou commit, push e abertura do PR. Windows real e os limites de desempenho seguem pendentes. O merge fica com João. E5 aguarda autorização específica.

**Teste de polimento pendente.** Repetir a fatia no Mac em partida humana e observar a transição do turno automático no corredor. As rodadas de Windows, Relay e os limites de produto seguem os registros correspondentes.
