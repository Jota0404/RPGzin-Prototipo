# RPGzin | Acompanhamento

**Atualizado em 03/12/2026.** Cópia `RPGzin-E1-A`, branch `feature/e1-a`. Referência técnica inicial `295a870`, confirmada pelo idealizador e fixada pela tag local anotada `baseline-e0-20261202`. A revisão de trabalho da branch inclui os commits documentais `b22e2a3` e `e6013b9` e as atualizações posteriores. Este registro vivo segue o [roadmap canônico](blueprint/03-ROADMAP.md) e o [guia de contribuição](blueprint/06-GUIA-DE-CONTRIBUICAO.md) e usa o [modelo v2.5](blueprint/TRACKER-MODELO.md).

## Etapas e aceite do usuário

| Etapa | Estado | Dependência e condição de passagem | Aceite explícito do usuário |
| --- | --- | --- | --- |
| E0 | em desenvolvimento | Completar as evidências de E0 e apresentar decisões/impedimentos, referência, parâmetros e responsáveis. | Pendente. |
| E1 | em desenvolvimento | Há implementação anterior de E1-A e extensões. E0 segue como dependência canônica. Completar os critérios de E1 antes de apresentar a etapa em validação. | Pendente para a etapa inteira. O aceite técnico histórico de E1-A.01–05 e o aceite da bancada E1-A.06 estão registrados abaixo. |

Em 03/12/2026, João autorizou avançar em desenvolvimento independente do roteiro gráfico de ARQ-04. A simulação de REG-06 é o primeiro recorte. E0 segue aberto, com a dependência canônica para o aceite de E1. Em cada fechamento de bloco, registrar responsável e estimativa quando definidos, ID do critério pai, revisão, evidência, impeditivo e aceite aplicável. Ao atender os critérios técnicos da etapa, registrar **em validação**, apresentar um roteiro e aguardar aceite explícito. Se houver defeito, corrigir e reapresentar a mesma etapa.

## E0 · Prontidão e referência

| Bloco | Critérios | Estado | Evidência e referência | Falta para validação |
| --- | --- | --- | --- | --- |
| Recorte de produto | [E0-01](blueprint/03-ROADMAP.md#e0-01-proposta) | concluído | DEC-03, DEC-09/24 e DEC-51–53 registram os dois modos, combate por blocos, trio, classes e facções. Em 03/12/2026, João aprovou três personagens, controle múltiplo autorizado pelo grupo e pausa quando faltar mestre em sessão com mestre ([DEC-56 e ADR-0017](blueprint/adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md)). | A implementação e os testes da política de ausência seguem pelos critérios de sessão. |
| Referência de conteúdo | [CON-06](blueprint/03-ROADMAP.md#con-06-proposta) | em validação | João aprovou Cavernas Ígneas Vanilla 1.12 em 03/12/2026 (DEC-57). O [inventário](REFERENCIA-CAVERNAS-IGNEAS.md) reúne evidência de topologia, população e chefes e registra o alcance de cada fonte. | Revisar o inventário de referência. As adaptações e a confirmação de pormenores históricos ficam explícitas por item no pacote de conteúdo. |
| Linha de base | [E0-02](blueprint/03-ROADMAP.md#e0-02-proposta) | concluído | João aprovou a referência e o roteiro em 03/12/2026. A tag anotada aponta para `295a870`. O [roteiro técnico](LINHA-DE-BASE-E0.md) registra CLI, builds macOS/Windows e abertura da mesa local no macOS na build existente. | A validação gráfica do laboratório E1, a execução em Windows real e a rede seguem pelos respectivos critérios. |
| Higiene e avisos | [ARQ-14](blueprint/03-ROADMAP.md#arq-14-proposta) | concluído | João aprovou a inspeção da tag, histórico, recuperação e ignore e o [inventário atual](../THIRD_PARTY_NOTICES.md) em 03/12/2026. A [política de integração](LINHA-DE-BASE-E0.md#histórico-e-higiene) registra a preservação do trabalho. | Conferir avisos e proveniência da candidata selecionada. Se usar o grimório anterior, confirmar origem de `biblioteca.jpg` e transformação de `brasao.png`. |
| CI e ambientes de build | [CI-01](blueprint/03-ROADMAP.md#ci-01-proposta) | concluído (configuração inicial) | Em 03/12/2026, João aprovou núcleo hospedado e builds Unity locais em E0. O [workflow hospedado](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47026032533) passou no merge do PR #15 em `85a5c65`. A [linha de base](LINHA-DE-BASE-E0.md#entrada-para-ci-01) registra os builds Mac/Windows e a conferência do ambiente. | A futura automação hospedada do Unity aguarda runner macOS licenciado, responsável nominal e política de artefatos. |
| Parâmetros e responsáveis | [E0-03](blueprint/03-ROADMAP.md#e0-03-proposta) | concluído (registro documental) | João aprovou em 03/12/2026 os métodos, o equipamento observado, as evidências e os bloqueios de [PARAM-01–10](PARAM-E0.md#revisão-do-bloco-e0-03). Planejador medido em `9b6c9b2` e piloto pareado de dano, cura e proteção em `c5f0d9f`, com saída idêntica em macOS e Linux arm64. | Limites, responsáveis nominais e validações seguem pendentes conforme cada parâmetro. Equilíbrio e desempenho final aguardam validação própria. E0 segue aberto. |
| Comparativo funcional de UI | [ARQ-04](blueprint/03-ROADMAP.md#arq-04-proposta) | bloqueado | A [prova isolada](../Tests/UiProbe/README.md) confirmou o fluxo e a persistência de estado no macOS. O comparativo foi [compilado em Windows x64](../Tests/UiProbe/README.md#build-windows-x64-em-03122026) e está disponível em ZIP local. | João confirmou acesso a uma máquina Windows x64, indisponível agora. Executar o roteiro quando houver acesso. Os resultados orientam a escolha de [ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md), ainda proposta, e a validação de foco com a mesa. |

**Direção do idealizador para a interface.** O grimório e o menu legados ficam como referência histórica. A interface futura será redesenhada com identidade própria e inspiração no estilo de WoW. Em ARQ-04, a referência ao grimório orienta os testes de navegação, foco, escala e atualização de estado no protótipo do novo menu. A apresentação visual fica para depois do aceite funcional do escopo da versão.

**E0-03 · Reprodução pelo idealizador em 03/12/2026.** João executou o piloto do commit `c5f0d9f` no terminal do VS Code em macOS, apontando explicitamente para o projeto em `RPGzin-E1-A`. A saída relatada coincide com as [tabelas de dano, cura e proteção](PARAM-E0.md#piloto-pareado-no-perfil-numérico).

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

O encerramento formal de E1 depende de E0, incluindo o comparativo ARQ-04 em Windows x64 e a validação de CON-06 em andamento fora deste checkout. E1 segue em desenvolvimento enquanto faltam as validações técnicas, decisões de produto e aceites acima.

### Evidência local da revisão de E1

Em `02e37f6`, a exportação limpa passou com **578 verificações** no macOS arm64 e em Linux arm64 sem rede. A prova adicional restaura dois pulsos comuns pendentes e confirma dano, Vigor, preparo e perda do turno na ordem D1–D3. [Manifesto SHA-256](evidence/e1-fixtures.sha256). O hash de estado v2 é `7c3906d9e66299b92c1c49e5229acfdb65b8cf6068eaf16781c4e38dbfd9ef05`. A fixture inclui 16 eventos e checkpoint na sequência 14. A consulta ao GitHub também encontrou o commit de referência `d40bbea`, sem checks ou execuções de push, PR ou disparo manual na consulta.

No Unity 6000.3.28f1, a cena `E1Laboratorio.unity` foi compilada e executada num player macOS temporário. O teste sem gráficos confirmou perfil, cinco atores, aceite autorizado, totem filtrado e reconstrução sem sorteio. Na janela do player de `ca288d3`, foram exercitados aceite e rejeição por identidade, rota pelo aliado, preparo e cancelamento com mana mantida, aviso de conjuração inimiga, abertura e fechamento por prazo, totem fixo, filtragem de detalhes e destruição pelo básico. O teste revelou que a seleção e o retorno da última ação atravessavam a troca de identidade. A correção em `a98a196` foi conferida na janela. A indicação pública continuou visível e o dono conseguiu aceitá-la. A validação de rede pertence a outro recorte.

Na revisão `db6dc1a`, uma exportação limpa expôs a ausência do arquivo de teste no diretório de execução. A suíte agora copia explicitamente os dois pacotes. Na nova exportação passaram **555 verificações**, e a assinatura da fixture permaneceu igual à da prova de ARQ-06. A revisão `db6dc1a` passou com essas mesmas 555 verificações em Linux arm64 local e SDK .NET 11.0.100, com a mesma assinatura do macOS. O Unity 6000.3.28f1 compilou o núcleo atualizado e produziu o aplicativo macOS da `SampleScene`. Uma segunda compilação executou `E1Laboratorio.unity` sem gráficos. A prova confirmou `e1-num-0`, cinco atores, indicação de turno, rejeição do aceite por outro jogador e aceite pelo dono. Esse resultado antecede o recorte interativo mais recente descrito abaixo.

### Próximas verificações

Em E1, revisar a simulação de iniciativa de REG-06. Em E0, executar o comparativo de ARQ-04 quando a máquina Windows x64 estiver disponível (João confirmou a indisponibilidade em 03/12/2026) e revisar a decisão de interface e o inventário de CON-06. As medições de quadros de PARAM-08 exigem um encontro representativo.
