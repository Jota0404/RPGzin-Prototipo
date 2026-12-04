# Parâmetros de aceite em E0

Registro de evidências, métodos propostos e dependências de PARAM-01 a PARAM-07 e PARAM-10. Os critérios e as dependências de estágio seguem o [roadmap](blueprint/03-ROADMAP.md). Medições de plataforma e legibilidade estão em [PARAM-08/09](PARAM-08-09.md).

## Simulação, decisão e equilíbrio

| Parâmetro | Evidência e método proposto | O que falta para fixar o aceite |
| --- | --- | --- |
| PARAM-01 · Amostra | O laboratório numérico usa a semente fixa 32. Usá-la como cenário de referência inicial. Para a matriz ampliada, versionar a lista de sementes, as configurações e as entradas. Cruzar por composição e cenário: corredor, rota bloqueada, ameaça concorrente, derrota e retomada. Executar a mesma matriz ao comparar revisões e registrar a menor sequência que reproduz cada falha. [Fixture do laboratório](../Assets/RPGzin/Lab/E1LabSession.cs) | Regras/IA define o tamanho da amostra com base na variação do piloto e no tipo de falha que a matriz precisa revelar. Composições incompletas dependem da política de ausências. O simulador legado usa as classes do protótipo e fica como evidência daquele perfil. |
| PARAM-02 · Tempo de decisão | A prova abaixo mediu o planejador corpo a corpo existente. Para a IA completa, registrar por decisão o cenário, o tamanho da grade, atores, operações, resultado e tempo. Usar p50 para a execução típica e p95 para observar a cauda por cenário. | Medir a decisão inteira no equipamento de aceite. Definir orçamento e watchdog com base nessa amostra. O tempo observado da operação isolada não define o orçamento de ação de E4. |
| PARAM-03 · Terminação e alternativa | Propor fixtures distintas para alvo inalcançável, ausência de ação legal, comando rejeitado, espera pelo relógio e repetição sem mudança no estado. Contar tentativas, operações e turnos. Identificar progresso por mudança observável de estado ou fase e registrar o motivo da saída. | Regras/IA define tetos de tentativas, operações e turnos sem progresso a partir do piloto. Comparar o motivo de saída com a regra aplicável em cada fixture. O relógio do agendador já tem campo para prazo da máquina. A política de alternativa ainda precisa de verificação própria. |
| PARAM-04 · Equilíbrio e duração | Provar proteção, cura e dano em pares de execuções com o mesmo mapa, composição, semente e condições iniciais. Variar a política de uso da função. Registrar resultado, rodadas, dano recebido, PV efetivamente recuperados, sobrecura e recursos restantes. Manter o cenário sintético para regressão e repetir no conteúdo aprovado quando disponível. | Aprovar dificuldade, composição e política inicial de recursos. Escolher as faixas de duração e resultado depois do piloto, antes da execução de aceite. |

### Medição do planejador atual

Em 02/12/2026, executei em Release com .NET SDK 11.0.100 no MacBook Air M4, 16 GB, macOS 27.2.1. O núcleo usado na medição é o mesmo da referência `295a870`. A prova chama `FindMeleePlan` diretamente, usa reações desativadas para manter as entradas comparáveis e verifica o alvo esperado em cada chamada. Cada caso tem 20 chamadas de aquecimento e 200 medições com `Stopwatch`.

| Cenário | p50 | p95 | Máximo observado | Alocação média por chamada |
| --- | ---: | ---: | ---: | ---: |
| Arena 7 × 5 | 0,0508 ms | 0,0543 ms | 0,1347 ms | 20.424 B |
| Mapa aberto 32 × 24 | 32,0042 ms | 33,3499 ms | 44,4150 ms | 61.122.968 B |
| Mapa 32 × 24 dividido por parede | 16,0744 ms | 17,2186 ms | 18,7462 ms | 30.548.288 B |

```sh
dotnet run --project Tests/Benchmarks/Planner/Planner.csproj --configuration Release --disable-build-servers
```

O cenário aberto mostrou o maior custo e deve continuar na amostra de bancada. O teste mede um planejador e sua alocação em uma única thread. Autoridade, rede, execução da ação, ameaça e condução da masmorra precisam de medidas próprias.

### Piloto pareado no perfil numérico

Em 02/12/2026, executei no macOS com .NET 11.0.100 o perfil `e1-num-0` e a semente 32 da fixture do laboratório. Cada par de dano e cura reconstrói o encontro e repete o mesmo prefixo de comandos até a ação observada. O controle termina a coleta antes da ação. A variante executa o comando e mede novamente na mesma rodada. A prova confere o pareamento e repete as variantes para verificar a consistência.

| Caso | Rodada | PV do mago | Mana do autor | Sobrecura |
| --- | ---: | ---: | ---: | ---: |
| Controle do dano | 1 | 20 → 20 | 12 → 12 | 0 |
| Dano direto do guarda | 1 | 20 → 14 | 12 → 11 | 0 |
| Controle da cura | 2 | 14 → 14 | 13 → 13 | 0 |
| Cura do xamã | 2 | 14 → 20 | 13 → 11 | 3 |

O par de proteção configura uma segunda fixture no executor de combate. O mago ataca o goblin usando a mesma fita de rolagens `20,1,1,501,1,3,9501`. Os dois casos usam bloqueio de 2 PV. A variante adiciona uma camada de absorção de 5 PV antes do mesmo ataque.

| Caso | PV do goblin | Dano bruto | Absorvido |
| --- | ---: | ---: | ---: |
| Controle com bloqueio | 18 → 4 | 16 | 0 |
| Bloqueio e absorção | 18 → 9 | 16 | 5 |

Em 03/12/2026, o [piloto completo](../Tests/Benchmarks/LabPair/Program.cs) produziu a mesma saída byte a byte no macOS e no Linux arm64 em contêiner local sem rede. Ambos usaram .NET SDK 11.0.100. A execução Linux usou a [imagem fixada da linha de base](LINHA-DE-BASE-E0.md#evidência-linux-local). SHA-256 da saída padrão: `78e88f38f95420e41f1c1c68fafa42b2491d861dab28992352629c382f0dafab`.

Execute na raiz do repositório e compare a saída com as duas tabelas.

```sh
dotnet run --project Tests/Benchmarks/LabPair/LabPair.csproj --configuration Release --disable-build-servers
```

O piloto cobre o efeito imediato de cada ação. A duração, o desfecho e as faixas de equilíbrio dependem de encontros completos e representativos para a validação de REG-04 em E1.

## Playtest, rede e registros

| Parâmetro | Evidência e método proposto | O que falta para fixar o aceite |
| --- | --- | --- |
| PARAM-05 · Playtest | Preparar roteiro com entrada, primeira decisão de combate, resolução e encerramento. Registrar função, modo, experiência com RPG tático e necessidade de ajuda. Questionário inicial de clareza, justiça e diversão em escala de 1 a 5, com um exemplo observado e código de sessão. O plano pede ao menos duas rodadas da v1. [Plano de testes](blueprint/04-PLANO-DE-TESTES.md) | Playtest e idealizador aprovam amostra, diversidade e escala antes da coleta. Escolher os participantes e a candidata representativa. |
| PARAM-06 · Reconexão | A pausa de UX aprovada é de 60 s por jogador por combate, sem renovação do saldo. O relógio simulado cobre desconexões repetidas. Em E3, medir separadamente recuperação do transporte, retorno à sessão e reassociação ao mesmo ator. Ensaiar perda breve, nova queda, retorno após a tolerância e perda do host, com papéis controlados. [Testes de tempo](../Tests/Rules/TimingTests.cs) | Medir janela do serviço e comprovar identidade do participante em rede real. DEC-56 já define a pausa na sessão com mestre quando ele faltar. |
| PARAM-07 · Rede e entrada | Usar loopback para funcionalidade, rede doméstica local para transporte e duas redes distintas para Relay. Registrar região, RTT, jitter, perda, bytes por direção e tempo do comando até confirmação visível. Para entradas, levantar tamanhos reais e verificar fronteiras de envelopes e listas com fixtures autorizadas. Relay cobra por subserviço conforme uso. [Cobrança dos subserviços](https://docs.unity.com/en-us/mps-sdk/mps-billing) | Obter evidência em redes-alvo e configurar teto de conexões e de atores conforme a política aprovada. Definir limites de transporte e orçamento depois de medir a carga e verificar a cobrança do projeto. |
| PARAM-10 · Observabilidade | Propor JSON Lines versionado com `schemaVersion`, `buildVersion`, `contentHash`, `level`, `sequence`, `sessionId`, `encounterInstanceId`, `actorId` e `eventCode`. Usar IDs de diagnóstico por sessão. Proposta inicial de nível Info, exportação local revisável e Debug opt-in. Separar log de diagnóstico de eventos determinísticos de replay. | Aprovar retenção, revisão de exportação e lista de campos por papel. Exercitar a remoção de códigos de sala, credenciais, perfis completos e informação oculta nos testes de OBS-01/02. |

### Fronteira técnica de reconexão

O lock registra Multiplayer Services 2.4.1 e NGO 2.14.0. No cache da versão fixada, as APIs de Sessions incluem `GetJoinedSessionIdsAsync` e `ReconnectToSessionAsync`. A Unity documenta que essa reconexão pressupõe que o participante ainda pertence à sessão. O fluxo atual de [TableSession](../Assets/RPGzin/Online/TableSession.cs) cria ou entra numa alocação Relay diretamente e associa o ator à sessão de jogo existente. A disponibilidade das APIs permite planejar a prova de E3. A integração do retorno, a identidade persistente e a janela efetiva aguardam essa prova. [Documentação da Unity sobre reconexão](https://docs.unity.com/en-us/mps-sdk/join-session)

## Revisão do bloco E0-03

O [critério E0-03](blueprint/03-ROADMAP.md#e0-03-proposta) pede o registro dos parâmetros de aceite e do equipamento de referência. Quando falta condição para fixar um parâmetro, o critério permite registrar o bloqueio. As bancadas observadas são o MacBook Air M4 com 16 GB e macOS 27.2.1 e o Windows x64 descrito em [PARAM-08/09](PARAM-08-09.md#referência-medida). A especificação mínima de produto aguarda evidência na candidata. A referência técnica é `295a870`, marcada com a tag local anotada `baseline-e0-20261202`. Os métodos e as evidências posteriores estão no histórico da branch. As áreas abaixo seguem o roadmap. A atribuição nominal aguarda confirmação no acompanhamento.

| Parâmetros | Área para revisão | Condição para fixar os limites |
| --- | --- | --- |
| PARAM-01 a PARAM-03 | Regras/IA | Confirmar composições de teste, medir a decisão inteira e escolher amostra, orçamento e tetos com a matriz representativa. |
| PARAM-04 | Regras e playtest | Aprovar cenário, dificuldade, recursos e composição. Medir duração e desfecho com os três papéis em encontros completos para definir as faixas. |
| PARAM-05 | Playtest e idealizador | Confirmar público, formulário e escala e selecionar a candidata para as rodadas humanas. |
| PARAM-06 e PARAM-07 | Rede e persistência | Conservar a tolerância aprovada de 60 s por jogador por combate. A janela técnica, propriedade do ator e limites de tráfego e capacidade dependem da prova em rede. |
| PARAM-08 e PARAM-09 | Interface, engenharia e playtest | Confirmar os mínimos de produto, medir quadros no jogador representativo e completar os casos de [legibilidade e acessibilidade](PARAM-08-09.md#param-09--texto-foco-e-avisos). A abertura da linha de base e o comparativo isolado já foram exercitados no Windows. |
| PARAM-10 | Engenharia e idealizador | Validar a proposta de registro local, retenção e exportação com revisão de campos por papel. |

Para a revisão do bloco:

1. Conferir a tag com `git rev-parse 'baseline-e0-20261202^{commit}'` e comparar com `295a870`.
2. Reproduzir o piloto e comparar o efeito imediato de dano, cura e proteção com as tabelas. Consultar a medição já registrada do planejador e o roteiro de plataforma e legibilidade.
3. Conferir os métodos, as áreas responsáveis e os bloqueios de PARAM-01 a PARAM-10. A tolerância de pausa de 60 s por jogador por combate é o valor de produto já aprovado em PARAM-06.

O [acompanhamento](ACOMPANHAMENTO.md#e0--prontidão-e-referência) registra o aceite documental do bloco. A atribuição de responsáveis nominais, os limites e as validações pendentes seguem as condições da tabela.
