# RPGzin | Roadmap e rastreabilidade

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Leitura e governança

**[DECIDIDO]** Os pilares DEC-01 a DEC-12 estão no GDD. Turnos, fidelidade estrutural, fatia integrada e direção hierárquica estão definidos. **[PROPOSTA]** Detalhes técnicos e critérios de implementação abaixo continuam sujeitos à especificação e validação. Requisito decidido não significa implementação concluída. Nenhum requisito novo tem evidência de execução aceita.

O roadmap não contém status vivo. O estado por item fica exclusivamente no [TRACKER-MODELO.md](TRACKER-MODELO.md) ou na ferramenta escolhida que o substitua. Na matriz, a coluna de estado é um apontador ao tracker, não um estado adicional.

## Estágios e dependências [PROPOSTA]

| Etapa | Entrega | Depende de | Faixa relativa |
| --- | --- | --- | --- |
| E0 | Alinhamento e pré-requisitos | Revisão do idealizador/equipe | P [estimativa inicial, não compromisso] |
| E1 | Regras e catálogo inicial | E0 | G [estimativa inicial, não compromisso] |
| E2 | Perfil e preparação | Contratos de E1; decisão de UI ARQ-04 em E0 | G [estimativa inicial, não compromisso] |
| E3 | Sessão, papéis e grupo | Contratos de E1 e identidade mínima E2 | G [estimativa inicial, não compromisso] |
| VS | Fatia vertical (Vertical Slice) | E1 mínimo + E2 mínimo + E3-A | M [estimativa inicial, não compromisso] |
| E4 | Fundação da IA de masmorra | E1 + configurações mínimas E2; aprofundamento após VS | GG [estimativa inicial, não compromisso] |
| E5 | Primeira masmorra pronta e integração | Contratos E1/E2 + E3 + fundação E4 | G [estimativa inicial, não compromisso] |
| E6 | MVP integrado e validação | E2, E3, E4 e E5 aceitos | G [estimativa inicial, não compromisso] |
| E7 | Classic ampliado | MVP aceito | GG [estimativa inicial, não compromisso] |
| E8 | Expansões e opcionais | Estabilidade e demanda após base Classic | GG [estimativa inicial, não compromisso] |

P/M/G/GG são estimativas iniciais para discussão, sem conversão em dias. Dividir GG em subentregas antes de iniciar; esforço/risco não é porcentagem concluída. E0 não está concluído por existir documentação.

### Fronteiras entre entregas

**[PROPOSTA]** E1 verifica elegibilidade e efeitos por dados no núcleo. E2 verifica gravação/carregamento e interface; usa REG-01 como dependência, não o contabiliza outra vez. E3 verifica transporte, papel, capacidade e reconexão. VS verifica composição desses módulos com IA simples. E4 aceita a fundação de decisão e condução no laboratório sem dependência da rede completa. E5 verifica autoria real e integração aprofundada IA/rede. E6 verifica a jornada final, não soma novamente os testes unitários como novas funcionalidades.

[DECIDIDO; DEC-11] A manutenção de VS antes do aprofundamento E4 introduz dependência do adaptador mínimo E3-A, não da conclusão de E3. A fundação do núcleo pode ser construída em paralelo à rede; o marco impede aprofundar toda a IA sem provar integração mínima. Essa distinção evita tanto acoplamento ao SDK quanto uma integração tardia.

### Pré-requisitos de repositório em E0 [PROPOSTA; E0-02, ARQ-14, CI-01]

- Preservar trabalho do grimório em commit/branch própria antes de escolher referência limpa e tag (nome de exemplo: baseline-0.1; nome real [definir]).
- Preferir branches curtas e integração frequente com revisão por pares.
- Inspecionar Assets/_Recovery; salvar o que for útil e propor ignorar/remover artefatos de recuperação. Não apagar trabalho desconhecido.
- Preparar THIRD_PARTY_NOTICES para SRD 5.2.1 com atribuição aplicável, Bitter com licença real [A VERIFICAR], demais fontes/assets e pacotes Unity com termos [A VERIFICAR]. Licença de pacote não se presume por ser Unity.
- Definir CI de núcleo/testes e build de projeto Mac/Windows em commit/PR; runners, licença de editor e ferramenta [A DEFINIR]. Verificar execução real em plataformas separadamente da compilação.

[PROPOSTA] Referência de produto, permissões para mudanças de infraestrutura e preservação de trabalho são pré-condições do fluxo de E0.

## Parâmetros sem números inventados [PROPOSTA]

| ID | O que fixar | Método e responsável | Quando | Consumidores |
| --- | --- | --- | --- | --- |
| PARAM-01 | Amostra de simulação | Regras/IA propõe N sementes, composições, mapas e casos adversos; equipe aprova matriz antes de rodar. N não preenchido. | E0 | IA-01/03/09 |
| PARAM-02 | Decisão da IA | Regras/IA mede baseline no equipamento de referência; escolhe percentil, orçamento por decisão e limite de watchdog com idealizador. | E0 | IA-03/11, REQ-NF-01 |
| PARAM-03 | Terminação e fallback | Regras/IA define teto de operações, turnos sem progresso e tentativas; separa espera legítima de travamento, com fixture para cada caso. | E0 | IA-03/04 |
| PARAM-04 | Equilíbrio e duração | Design e playtest definem dificuldade, composição, política de recursos e faixas de duração/resultado; rever apenas por decisão registrada, nunca para esconder falha. | E0; instanciar cenário em E5 | REG-04, IA-09 |
| PARAM-05 | Playtest | Playtest e idealizador escolhem amostra, diversidade, questionário e escala antes da coleta; manter ao menos duas rodadas da v1. | E0 | IA-10, OBS-03 |
| PARAM-06 | Reconexão | Pausa de UX aprovada: 60 s por jogador por combate, saldo não renovável; rede/persistência verifica suporte SDK, janela técnica e prova de propriedade sem confundir com essa tolerância. | E0; verificar SDK em E3 | SES-04/05, ARQ-13 |
| PARAM-07 | Rede e entrada | Rede define redes-alvo, RTT/jitter/perda, confirmação visível, tamanho e limites de envelopes/listas, faixa N e custos Relay. | E0 | SES-02, ARQ-10, REQ-NF-02 |
| PARAM-08 | Plataformas/build/renderização | Interface/engenharia mede builds e quadros; escolhe SO/arquiteturas/hardware, resolução, percentis, limites de tamanho e FPS com idealizador. | E0 | REQ-NF-03/04/05 |
| PARAM-09 | Legibilidade/acessibilidade | Interface/arte e playtest escolhem contraste, intervalo de fontes, escala e casos de foco com referência registrada; medir e testar sem cor. | E0 | ACC-01/02 |
| PARAM-10 | Observabilidade e retenção | Engenharia e idealizador definem schema, exportação local, retenção, nível padrão e tratamento de dados pessoais/ocultos. | E0 | OBS-01/02/03, ARQ-08 |

Todo valor acima está **[definir em E0]**. Onde uma instância depende do conteúdo de E5, E0 fixa método, responsável, limites e seleção de amostra; E5 instancia o roteiro sem retroajustar o limite para aprovar o resultado.

## Critérios canônicos e métodos

Cada ID abaixo é requisito e critério de aceite correspondente; decomposições futuras usam sufixos sem perder o vínculo. Arquitetura tem justificativa no TDD/ADR, mas aceite formal só nesta lista. Evidências são ligadas por ID no tracker.

### E0 — Alinhamento e pré-requisitos

**[PROPOSTA] Objetivo:** Fechar recorte e parâmetros, escolher referência de produto, registrar decisões, responsáveis e infraestrutura de validação.

#### E0-01 [PROPOSTA]

**Enunciado verificável:** Registrar recorte de conteúdo, tamanho do grupo, modo de combate, facções e papel do mestre, distinguindo decisões de propostas.

**Método:** Revisão documental. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Idealizador e equipe decidem em E0; nenhuma lacuna estrutural pode ser tratada como aprovada.

#### E0-02 [PROPOSTA]

**Enunciado verificável:** Identificar uma referência limpa, uma tag e roteiro reproduzível da base, preservando trabalho existente.

**Método:** Inspeção + execução manual. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Equipe de engenharia registra commit/tag, build e resultados; operações Git dependem de autorização específica.

#### E0-03 [PROPOSTA]

**Enunciado verificável:** Registrar parâmetros de aceite e equipamento de referência antes de medir resultados.

**Método:** Revisão documental. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Responsáveis e idealizador fixam em E0 os parâmetros PARAM-01 a PARAM-10, ou registram um bloqueio; nenhum limite presumido.

#### ARQ-04 [PROPOSTA]

**Enunciado verificável:** Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2.

**Método:** Spike comparativo + revisão. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-14 [PROPOSTA]

**Enunciado verificável:** Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem.

**Método:** Inspeção documental + inspeção Git. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### CI-01 [PROPOSTA]

**Enunciado verificável:** Definir pipeline de núcleo, testes e builds Mac/Windows por commit/PR, com revisão antes de integração.

**Método:** Revisão de configuração + execução futura. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Ferramentas, runners, licenças e artefatos [A DEFINIR]; logs e execução real registrados antes de alegar CI operacional.

#### CON-06 [PROPOSTA]

**Enunciado verificável:** Fixar a masmorra e a versão/patch de referência, com fontes para topologia, população e chefes.

**Método:** Revisão de referência e inventário. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Cavernas Ígneas Vanilla já escolhida (DEC-22); conteúdo e regras fixam patch/fontes e registram manifesto. Referências faltantes ficam [A VERIFICAR]; E0 não encerra com a escolha em branco.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E1 — Regras e catálogo inicial

**[PROPOSTA] Objetivo:** Definir turno, efeitos, ameaça, percepção e contratos de dados/eventos. Provar funções e configurações no núcleo; não salvar nem manipular widgets.

#### REG-01 [PROPOSTA]

**Enunciado verificável:** Aceitar configurações compatíveis e rejeitar incompatíveis de raça, classe, função, habilidades e equipamentos no núcleo.

**Método:** Teste unitário. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Cobrir tabela de combinações aprovada em E0, incluindo guerreiro DPS/tanque; zero combinações inválidas aceitas na suíte.

#### REG-02 [PROPOSTA]

**Enunciado verificável:** Resolver ação, recurso, recarga, efeito periódico, distância e visão conforme convenção documentada.

**Método:** Teste unitário. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Casos de fronteira de início/fim de turno, duração e alcance enumerados pelo responsável de regras em E1; zero divergências com o contrato.

#### REG-03 [PROPOSTA]

**Enunciado verificável:** Resolver ameaça de dano/cura, provocação, expiração, interrupções, controle e imunidades por regras explícitas.

**Método:** Teste unitário. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Tabela de resultados esperados aprovada por regras em E1; pesos, durações e exceções constam dos dados versionados.

#### REG-04 [PROPOSTA]

**Enunciado verificável:** Demonstrar efeitos distintos de proteção, cura e dano no encontro de laboratório.

**Método:** Simulação controlada. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Comparar scripts com/sem uso de cada função, dano recebido, recuperação, recursos e conclusão; equipe fixa cenário e faixas em E0/E1 antes da medição. Não exigir identidade de DPS.

#### REG-05 [PROPOSTA]

**Enunciado verificável:** Impedir mudança de ficha ativa por alteração do arquivo local após início da aventura.

**Método:** Teste unitário + integração. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Mutar configuração enviada e arquivo local; estado autoritativo conserva a configuração validada, salvo comando explicitamente permitido.

#### ARQ-03 [PROPOSTA]

**Enunciado verificável:** Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste.

**Método:** Teste de extensão por dados. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-06 [PROPOSTA]

**Enunciado verificável:** Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais.

**Método:** Análise estática + replay multiplataforma. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-07 [PROPOSTA]

**Enunciado verificável:** Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR].

**Método:** Build CLI + CI. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-08 [PROPOSTA]

**Enunciado verificável:** Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4.

**Método:** Integração de replay/checkpoint. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-15 [PROPOSTA]

**Enunciado verificável:** Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador.

**Método:** Integração de substituição de conteúdo. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### OBS-01 [PROPOSTA]

**Enunciado verificável:** Registrar logs estruturados com nível, versão, sequence, sessionId, encounterInstanceId, actorId e código de decisão/erro.

**Método:** Teste de contrato + inspeção. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Schema e política de retenção PARAM-10 definidos em E0; sem segredos, tokens ou perfil completo nos logs.

#### REG-06 [PROPOSTA]

**Enunciado verificável:** Resolver iniciativa estável, desempates, blocos por rodada, seleção elegível e entrada tardia conforme contrato 09.

**Método:** Teste unitário + simulação de turnos. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Cobrir ordem interna, adiamento limitado ao bloco, uma ativação regular por rodada, morte sem fusão imediata e entrada só na próxima rodada; zero ativações indevidas. Responsável de implementação/aceite: [definir antes de iniciar].

#### REG-07 [PROPOSTA]

**Enunciado verificável:** Resolver mana, preparação e totens segundo os relógios e cancelamentos aprovados.

**Método:** Teste unitário + replay. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Cobrir início válido/gasto único, Constituição, movimento voluntário/forçado, alvo inválido sem reembolso, ação principal nova preservada, substituição por elemento e ausência de avanço em ações extras; fechar PEND-03/04 antes do aceite. Responsável de implementação/aceite: [definir antes de iniciar].

#### REG-08 [PROPOSTA]

**Enunciado verificável:** Resolver morte a zero PV e contrato de wipe/checkpoint sem cura comum ressuscitar nem recompensa duplicada.

**Método:** Teste unitário + simulação de derrota. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Concluir PEND-06; cenário com encontro concluído e outro inacabado preserva/reinicia corretamente; recompensa aplicada uma única vez, inclusive ao repetir eventos. Responsável de implementação/aceite: [definir antes de iniciar].

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E2 — Perfil e preparação

**[PROPOSTA] Objetivo:** Implementar persistência e interface de identidade/configuração. Provar salvar/carregar e trocar função pela tela; não repetir o aceite da regra de elegibilidade REG-01.

#### PER-01 [PROPOSTA]

**Enunciado verificável:** Salvar e recarregar identidade, aparência, evolução, inventário e configurações do personagem.

**Método:** Integração de persistência. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Comparação de campos persistentes antes/depois de fechar e reabrir o processo; nenhuma perda ou troca de identidade na suíte.

#### PER-02 [PROPOSTA]

**Enunciado verificável:** Trocar DPS/tanque pela interface de preparação, carregar configuração salva e reorganizar a barra.

**Método:** Teste manual + integração. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Mesmo GUID de personagem antes/depois; habilidades/equipamento configurados são preservados após reinício; regra de compatibilidade pertence a REG-01.

#### PER-03 [PROPOSTA]

**Enunciado verificável:** Cancelar prontidão ao mudar configuração e impedir início com ficha inválida.

**Método:** Integração de interface. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Exercitar cada campo editável e mudança concorrente; versão confirmada coincide com a configuração iniciada.

#### PER-04 [PROPOSTA]

**Enunciado verificável:** Informar itens/habilidades ausentes e apresentar o conjunto básico proposto somente se autorizado no escopo.

**Método:** Teste manual + integração. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Conferir requisitos e origem dos itens; zero concessões implícitas por selecionar função. Catálogo básico: [definir em E0].

#### ARQ-09 [PROPOSTA]

**Enunciado verificável:** Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente.

**Método:** Injeção de falha + repetição. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-11 [PROPOSTA]

**Enunciado verificável:** Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR].

**Método:** Falha de I/O + migração + teste manual. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-12 [PROPOSTA]

**Enunciado verificável:** Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13.

**Método:** Integração de persistência. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### LOC-01 [PROPOSTA]

**Enunciado verificável:** Externalizar todos os textos novos de UI em chaves de localização e separar IDs de conteúdo dos rótulos.

**Método:** Análise estática + teste de fallback. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Nenhuma string nova de produto fixa em widget/regra; exceções técnicas e diagnósticas inventariadas.

#### LOC-02 [PROPOSTA]

**Enunciado verificável:** Disponibilizar textos PT-BR do recorte e avaliar EN como alvo opcional.

**Método:** Teste manual + pseudolocalização. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Cobrir chaves da fatia UI, fallback e expansão de texto; EN só é aceite se incluído no escopo aprovado.

#### ACC-01 [PROPOSTA]

**Enunciado verificável:** Permitir tamanho de fonte ajustável, foco perceptível e contraste legível.

**Método:** Teste manual + medição. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Escala/contraste PARAM-09 fixados em E0 com referência apropriada e equipamento-alvo; sem limite presumido.

#### ACC-02 [PROPOSTA]

**Enunciado verificável:** Expressar sinais de combate por texto/forma/ícone além de cor.

**Método:** Teste manual sem cor. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Roteiro distingue alcance, ameaça e perigo sem depender exclusivamente de cor.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E3 — Sessão, papéis e grupo

**[PROPOSTA] Objetivo:** Separar autoridade e papéis; validar capacidade, propriedade, schema e reconexão. E3-A fornece rede mínima para a fatia; restante amplia robustez/grupo-alvo.

#### SES-01 [PROPOSTA]

**Enunciado verificável:** Hospedar como jogador sem acesso aos comandos de mestre; impedir controle do personagem de outro cliente.

**Método:** Integração/rede. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Matriz de papel, propriedade e comando; zero comandos indevidos aceitos. Inclui interface do host e envio direto de comando.

#### SES-02 [PROPOSTA]

**Enunciado verificável:** Propagar a capacidade configurada ao núcleo, lobby, entradas, aprovação de conexões e Relay.

**Método:** Integração com adaptador + teste real. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Variar N em faixa suportada [definir em E0], testar N e excedente; repetir com serviço real após verificar limites.

#### SES-03 [PROPOSTA]

**Enunciado verificável:** Publicar somente visão e informações permitidas por papel, inclusive para a interface do host-jogador.

**Método:** Integração/rede. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Inspecionar snapshots de preparação e aventura; zero campos ocultos indevidos nas respostas testadas; sem promessa contra inspeção da memória do host.

#### SES-04 [PROPOSTA]

**Enunciado verificável:** Concluir investigação de reconexão da versão usada e validar recuperação do mesmo personagem sem apropriação por outro cliente.

**Método:** Investigação documental + integração/rede. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Documentar suporte real e credencial de retorno; janela [definir em E0]. GUID declarado sozinho não autentica propriedade.

#### SES-05 [PROPOSTA]

**Enunciado verificável:** Tratar perda de cliente/host com mensagem clara, pausa/retorno conforme política e abertura do checkpoint quando disponível.

**Método:** Injeção de falha + teste manual. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Roteiro de desconexão em preparação, combate e recompensa; política fixada em E0. Encerramento seguro não implica migração de host.

#### ARQ-01 [PROPOSTA]

**Enunciado verificável:** SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional.

**Método:** Integração de permissões. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-02 [PROPOSTA]

**Enunciado verificável:** Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores.

**Método:** Teste parametrizado + serviço real. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-10 [PROPOSTA]

**Enunciado verificável:** Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário.

**Método:** Teste de entradas malformadas. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-13 [PROPOSTA]

**Enunciado verificável:** Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio.

**Método:** Investigação + teste de reconexão adversarial. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### OBS-02 [PROPOSTA]

**Enunciado verificável:** Restringir logs/snapshots da interface por papel e emitir métricas de sessão e reconexão.

**Método:** Integração de filtragem. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Nenhuma informação oculta de desenvolvimento aparece na interface do jogador; inspeção com papéis diferentes.

#### SES-07 [PROPOSTA]

**Enunciado verificável:** Aplicar escolha confirmada, prazos, pausa limitada e projeção da iniciativa sem vantagem por duplicação de comandos ou vazamento de ocultos.

**Método:** Integração/rede + relógio simulado. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Cobrir 10/60/60 s configuráveis, aceite/fallback, execução fora do prazo, pausa de animações, desconexões repetidas/sobrepostas e autenticação de retorno. Mestre usa mesmos prazos; máquina orçamento separado. Fechar PEND-05/07 antes do aceite. Responsável de implementação/aceite: [definir antes de iniciar].

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### VS — Fatia vertical (Vertical Slice)

**[PROPOSTA] Objetivo:** Um encontro pequeno, três personagens, um personagem salvo, IA simples, UI mínima, rede e dois modos. Aceite de integração, sem duplicar entregas dos módulos.

#### VS-01 [PROPOSTA]

**Enunciado verificável:** Executar um encontro pequeno em rede com três personagens, UI mínima e ambos os modos de condução.

**Método:** Integração/rede + teste manual. **Estágio de aceite:** VS.

**Medição, limite e responsável:** Mesmo encontro concluído com mestre e com IA simples; cenário e sequência registrados; sem ferramentas de mestre no automático.

#### VS-02 [PROPOSTA]

**Enunciado verificável:** Persistir pelo menos um personagem e reutilizá-lo na sessão em rede da fatia vertical.

**Método:** Integração ponta a ponta. **Estágio de aceite:** VS.

**Medição, limite e responsável:** Fechar/reabrir o jogo, carregar personagem e entrar; resultado comprova composição dos módulos, sem recontar PER-01.

#### VS-03 [PROPOSTA]

**Enunciado verificável:** Registrar problemas de integração e revisar a decisão de aprofundar a IA.

**Método:** Revisão de marco. **Estágio de aceite:** VS.

**Medição, limite e responsável:** Equipe aceita roteiro e evidências VS-01/02; bloqueios de integração resolvidos ou excluídos por decisão explícita antes do aprofundamento.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E4 — Fundação da IA de masmorra

**[PROPOSTA] Objetivo:** Percepção/contratos, ameaça e inimigos, coordenação, chefes, diretor, checkpoints lógicos e laboratório. Não depende da conclusão de E3.

**[DECIDIDO; DEC-06]** Estágio exclusivo e central de IA. **[PROPOSTA]** Subentregas E4-A percepção; E4-B ameaça/inimigos; E4-C coordenação; E4-D chefes; E4-E diretor/derrota/checkpoint; E4-F laboratório/replay/performance. Aceitar fundação por IA-01 a IA-08, IA-11 e ARQ-05. IA-09/10 não bloqueiam a saída de E4; pertencem ao equilíbrio do conteúdo real E5/E6. Laboratório sintético não equivale à masmorra pronta.

#### IA-01 [PROPOSTA]

**Enunciado verificável:** Conduzir a masmorra sintética de teste do início ao fim sem mestre, incluindo iniciativa, objetivos e encerramento.

**Método:** Simulação headless. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Execuções com comandos exclusivamente de personagens; cenários e sementes PARAM-01; zero comandos humanos de mestre e zero bloqueios.

#### IA-02 [PROPOSTA]

**Enunciado verificável:** Selecionar alvos conforme ameaça/provocação, expiração e exceções declaradas.

**Método:** Teste unitário + simulação. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Comparar decisões aos oráculos REG-03; zero desvios na suíte. Empates têm regra estável documentada.

#### IA-03 [PROPOSTA]

**Enunciado verificável:** Evitar travessia de obstáculos, loops e paralisação por falta de alvo/caminho.

**Método:** Simulação adversarial + watchdog. **Estágio de aceite:** E4.

**Medição, limite e responsável:** N sementes PARAM-01; zero travamentos e zero passos ilegais; limites de operações/decisão PARAM-02/03 fixados em E0, antes de rodar.

#### IA-04 [PROPOSTA]

**Enunciado verificável:** Submeter ações da IA ao executor comum e aplicar alternativa segura quando rejeitadas.

**Método:** Teste unitário + injeção de ação inválida. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Matriz de motivos de rejeição; zero ações inválidas aplicadas e nenhum retry infinito; limite de tentativas PARAM-03.

#### IA-05 [PROPOSTA]

**Enunciado verificável:** Restringir decisão à percepção/memória autorizada, sem ler intenção não confirmada ou informação oculta indevida.

**Método:** Teste de invariância + simulação. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Alterar dados ocultos mantendo percepção idêntica; decisão idêntica, salvo exceção explícita e anunciada.

#### IA-06 [PROPOSTA]

**Enunciado verificável:** Executar fases de chefe, interrupções e sinais com oportunidade legal de reação.

**Método:** Teste unitário + simulação roteirizada. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Cada sinal tem pelo menos uma resposta legal antes da resolução no roteiro de referência; casos de controle, transição e derrota constam do contrato.

#### IA-07 [PROPOSTA]

**Enunciado verificável:** Resolver fuga, derrota e reinício sem duplicar atores, objetivos, recompensas ou progresso.

**Método:** Integração do núcleo + repetição de eventos. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Comparar IDs e totais após sequências repetidas; zero duplicatas e zero perdas; usa o mecanismo ARQ-09 já verificado em E2.

#### IA-08 [PROPOSTA]

**Enunciado verificável:** Reproduzir eventos com versão, configuração, conteúdo, semente e comandos idênticos.

**Método:** Replay determinístico Mac/Windows. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Hashes canônicos dos eventos iguais entre as duas plataformas; sem timestamps/IDs aleatórios não normalizados no cálculo.

#### IA-11 [PROPOSTA]

**Enunciado verificável:** Medir orçamento de tempo de decisão no equipamento de referência.

**Método:** Benchmark headless. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Registrar distribuição e percentil escolhido, pior caso e limite PARAM-02. Responsável de IA e idealizador fixam equipamento/meta em E0; sem valor presumido.

#### ARQ-05 [PROPOSTA]

**Enunciado verificável:** IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente.

**Método:** Teste unitário + simulação. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### REQ-NF-01 [PROPOSTA]

**Enunciado verificável:** Tempo de decisão da IA

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Benchmark headless com sementes e mapas de referência; medir distribuição, percentil escolhido e pior caso no equipamento especificado. Limite e equipamento PARAM-02: [definir em E0] por engenharia e idealizador.

#### ARQ-16 [PROPOSTA]

**Enunciado verificável:** Implementar responsabilidades distintas de diretor, encontro, chefe e ator sobre um executor autoritativo comum.

**Método:** Teste unitário + simulação headless + integração. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Injetar observação, eventos e comandos em cada módulo; política não altera HP/posição/objetivos diretamente, percepção não vaza segredos e execução não depende da UI. Oráculos IA-01/04/05/06/08 e orçamento PARAM-02/03.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E5 — Primeira masmorra pronta e integração

**[PROPOSTA] Objetivo:** Criar mapa, objetivos, inimigos, chefes, recompensas e checkpoints; integrar IA/rede em SES-06; revalidar contratos no conteúdo real e medir equilíbrio.

**[DECIDIDO; DEC-10]** E5 visa a masmorra completa, com estrutura, mobs e chefes da referência escolhida. **[DECIDIDO; DEC-22]** Cavernas Ígneas Vanilla é a primeira masmorra. Patch/fontes e manifesto são CON-06 em E0. A entrega pode ser incremental, mas dois chefes não limitam o aceite final. Fidelidade e condução fixa são CON-07/08; sinais e equilíbrio, CON-03/IA-09.

#### IA-09 [PROPOSTA]

**Enunciado verificável:** Avaliar equilíbrio da masmorra real em composições suportadas e situações adversas.

**Método:** Simulação headless do conteúdo real. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Matriz de composições, N sementes, duração, recursos, vitórias e causas de derrota PARAM-01/04. Engenharia e design fixam parâmetros em E0 e conteúdo em E5, sem ajustar limites após ver resultados.

#### CON-01 [PROPOSTA]

**Enunciado verificável:** Carregar masmorra versionada por dados com entradas, caminhos, encontros, objetivos e recompensas válidos.

**Método:** Validador + integração de conteúdo. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Zero referências quebradas; validação de conectividade e sequência em todos os pontos obrigatórios; incompatibilidades geram erro legível.

#### CON-02 [PROPOSTA]

**Enunciado verificável:** Concluir a masmorra real nos dois modos com objetivos e chefes aprovados no recorte.

**Método:** Integração + teste manual. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Roteiros completos nos dois modos, sem edição corretiva e com todos os chefes, mobs e caminhos da referência definida em CON-06/07. IA de laboratório ou trecho parcial não substitui este teste.

#### CON-03 [PROPOSTA]

**Enunciado verificável:** Revalidar na masmorra real os contratos aceitos em IA-01 a IA-08 e IA-11.

**Método:** Regressão de conteúdo + benchmark. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Mesmos oráculos sobre obstáculos, percepção, fases, derrota e replay; orçamento de decisão também no conteúdo real. Aceite novo é da aplicação do conteúdo, não recontagem da fundação.

#### SES-06 [PROPOSTA]

**Enunciado verificável:** Integrar diretor e políticas de IA aprofundadas ao transporte real, mantendo papéis e projeções filtradas.

**Método:** Integração/rede. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Depende de E3 e fundação E4; clientes não executam simulações autoritativas concorrentes, modo automático progride sem UI de mestre. Não compõe aceite headless E4.

#### CON-07 [PROPOSTA]

**Enunciado verificável:** Cobrir a estrutura, mobs e chefes da referência completa, com cada adaptação de representação/combate documentada.

**Método:** Comparação de grafo/manifesto + teste manual e integração. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Confrontar elementos esperados/implementados por ID e conexão; nenhuma sala, grupo ou chefe previsto pode ser omitido/substituído sem decisão registrada. Medir cobertura contra manifesto CON-06; não inventar quantidades.

#### CON-08 [PROPOSTA]

**Enunciado verificável:** Preservar população, chefes e estrutura da referência durante a condução automática.

**Método:** Simulação + auditoria de eventos. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Executar sequências diversas de jogadores com manifesto fixo; nenhum spawn/substituição/alteração de layout novo fora de regra documentada. Variação original documentada não é variação adaptativa nova; amostra PARAM-01 definida em E0.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E6 — MVP integrado e validação

**[PROPOSTA] Objetivo:** Sessão real, progressão entre sessões, retomada, textos essenciais, Mac/Windows e redes distintas; playtest e correções impeditivas.

**[PROPOSTA]** Incluir orientações de funções e textos essenciais do grimório; corrigir falhas impeditivas segundo definição em E0. Um protótipo local sem mestre não é o MVP integrado.

#### IA-10 [PROPOSTA]

**Enunciado verificável:** Avaliar clareza, justiça e diversão em playtest humano e revisar problemas encontrados.

**Método:** Playtest estruturado. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Ao menos duas rodadas, preservando o mínimo da v1; amostra, perfis e escala PARAM-05 definidos em E0, após cada rodada plano de correções. Sem usar média como prova universal de diversão.

#### MVP-01 [PROPOSTA]

**Enunciado verificável:** Concluir sessão do grupo-alvo sem mestre e repetir roteiro no modo com mestre.

**Método:** Playtest + integração/rede. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Capacidade escolhida em E0; todos entram, concluem e saem sem ferramenta de desenvolvimento; zero falhas impeditivas no roteiro de aceite.

#### MVP-02 [PROPOSTA]

**Enunciado verificável:** Receber recompensas, salvar e reutilizar personagens em uma nova sessão após encerrar o jogo.

**Método:** Integração ponta a ponta. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Confrontar IDs e inventário entre sessões, incluindo retorno do checkpoint e eventos repetidos; testa integração, não refaz o aceite unitário ARQ-09.

#### MVP-03 [PROPOSTA]

**Enunciado verificável:** Executar builds reais Mac e Windows em redes domésticas distintas.

**Método:** Teste manual + integração/rede. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Resultados por versão, sistema, equipamento e cenário; atender REQ-NF-01 a 05; gerar binário não comprova execução.

#### MVP-04 [PROPOSTA]

**Enunciado verificável:** Distribuir uma candidata de teste com documentação, instruções e limitações conhecidas.

**Método:** Revisão de release. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Sem falhas impeditivas conforme definição fixada em E0; licenças e riscos de distribuição revisados; nenhuma publicação automática autorizada.

#### OBS-03 [PROPOSTA]

**Enunciado verificável:** Vincular playtest estruturado, incidentes e métricas às versões de código/conteúdo.

**Método:** Revisão de evidências. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Formulários PARAM-05 e IDs de sessão permitem investigar cada ocorrência; informação pessoal minimizada.

#### REQ-NF-02 [PROPOSTA]

**Enunciado verificável:** Latência em rede doméstica

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Medir RTT e tempo entre comando e confirmação visível; emular perda/jitter e confirmar em redes domésticas distintas. Limite e equipamento PARAM-07: [definir em E0] por engenharia e idealizador.

#### REQ-NF-03 [PROPOSTA]

**Enunciado verificável:** Plataformas e versões mínimas

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Definir sistemas, arquiteturas e hardware; instalar e executar os roteiros em Mac/Windows mínimos selecionados. Não inferir mínimo pela versão do motor. Limite e equipamento PARAM-08: [definir em E0] por engenharia e idealizador.

#### REQ-NF-04 [PROPOSTA]

**Enunciado verificável:** Tamanho de build

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Medir pacote comprimido e instalação descomprimida por plataforma, com conteúdo incluído e símbolos discriminados. Limite e equipamento PARAM-08: [definir em E0] por engenharia e idealizador.

#### REQ-NF-05 [PROPOSTA]

**Enunciado verificável:** Taxa de quadros e estabilidade visual

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Capturar tempos de quadro e percentil escolhido em lobby e combate com cena representativa, resolução e escala definidas. Limite e equipamento PARAM-08: [definir em E0] por engenharia e idealizador.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E7 — Classic ampliado

**[PROPOSTA] Objetivo:** Pacotes incrementais de raças, classes, árvores, masmorras e itens. Ajudantes, invocações, furtividade e formas entram com testes próprios; totens mínimos do xamã já fazem parte do recorte E1/VS.

#### CON-04 [PROPOSTA]

**Enunciado verificável:** Aceitar cada pacote Classic com regras, salvamentos e suporte nos dois modos.

**Método:** Regressão + playtest por pacote. **Estágio de aceite:** E7.

**Medição, limite e responsável:** Catálogo versionado, migração testada e nenhuma dependência de expansão para conteúdo Vanilla; casos específicos por classe registrados.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E8 — Expansões e opcionais

**[PROPOSTA] Objetivo:** Pacotes de expansões e avaliação de profissões, desafios e autoria; DEC-08/BASE-01 para base explorável. Rever escopo se houver antecipação.

#### CON-05 [PROPOSTA]

**Enunciado verificável:** Avaliar cada expansão/opcional com compatibilidade e justificativa de produto.

**Método:** Revisão de escopo + regressão. **Estágio de aceite:** E8.

**Medição, limite e responsável:** Entrada depende de estabilidade do catálogo e demanda registradas; base explorável remete exclusivamente a DEC-08 e BASE-01.

#### BASE-01 [PROPOSTA]

**Enunciado verificável:** Avaliar base explorável somente depois de testar o lobby funcional; manter fora do requisito confirmado.

**Método:** Revisão de produto. **Estágio de aceite:** E8.

**Medição, limite e responsável:** Idealizador compara utilidade observada no lobby, custo e efeito no MVP; registrar decisão sem presumir aprovação.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

## Matriz de rastreabilidade

[PROPOSTA] Estado é fonte externa; decisões de produto e aceite de implementação são eixos distintos.

| ID | Estágio | Método de teste | Estado (fonte externa) |
| --- | --- | --- | --- |
| E0-01 | E0 | Revisão documental | [tracker](TRACKER-MODELO.md) |
| E0-02 | E0 | Inspeção + execução manual | [tracker](TRACKER-MODELO.md) |
| E0-03 | E0 | Revisão documental | [tracker](TRACKER-MODELO.md) |
| REG-01 | E1 | Teste unitário | [tracker](TRACKER-MODELO.md) |
| REG-02 | E1 | Teste unitário | [tracker](TRACKER-MODELO.md) |
| REG-03 | E1 | Teste unitário | [tracker](TRACKER-MODELO.md) |
| REG-04 | E1 | Simulação controlada | [tracker](TRACKER-MODELO.md) |
| REG-05 | E1 | Teste unitário + integração | [tracker](TRACKER-MODELO.md) |
| PER-01 | E2 | Integração de persistência | [tracker](TRACKER-MODELO.md) |
| PER-02 | E2 | Teste manual + integração | [tracker](TRACKER-MODELO.md) |
| PER-03 | E2 | Integração de interface | [tracker](TRACKER-MODELO.md) |
| PER-04 | E2 | Teste manual + integração | [tracker](TRACKER-MODELO.md) |
| SES-01 | E3 | Integração/rede | [tracker](TRACKER-MODELO.md) |
| SES-02 | E3 | Integração com adaptador + teste real | [tracker](TRACKER-MODELO.md) |
| SES-03 | E3 | Integração/rede | [tracker](TRACKER-MODELO.md) |
| SES-04 | E3 | Investigação documental + integração/rede | [tracker](TRACKER-MODELO.md) |
| SES-05 | E3 | Injeção de falha + teste manual | [tracker](TRACKER-MODELO.md) |
| VS-01 | VS | Integração/rede + teste manual | [tracker](TRACKER-MODELO.md) |
| VS-02 | VS | Integração ponta a ponta | [tracker](TRACKER-MODELO.md) |
| VS-03 | VS | Revisão de marco | [tracker](TRACKER-MODELO.md) |
| IA-01 | E4 | Simulação headless | [tracker](TRACKER-MODELO.md) |
| IA-02 | E4 | Teste unitário + simulação | [tracker](TRACKER-MODELO.md) |
| IA-03 | E4 | Simulação adversarial + watchdog | [tracker](TRACKER-MODELO.md) |
| IA-04 | E4 | Teste unitário + injeção de ação inválida | [tracker](TRACKER-MODELO.md) |
| IA-05 | E4 | Teste de invariância + simulação | [tracker](TRACKER-MODELO.md) |
| IA-06 | E4 | Teste unitário + simulação roteirizada | [tracker](TRACKER-MODELO.md) |
| IA-07 | E4 | Integração do núcleo + repetição de eventos | [tracker](TRACKER-MODELO.md) |
| IA-08 | E4 | Replay determinístico Mac/Windows | [tracker](TRACKER-MODELO.md) |
| IA-09 | E5 | Simulação headless do conteúdo real | [tracker](TRACKER-MODELO.md) |
| IA-10 | E6 | Playtest estruturado | [tracker](TRACKER-MODELO.md) |
| IA-11 | E4 | Benchmark headless | [tracker](TRACKER-MODELO.md) |
| CON-01 | E5 | Validador + integração de conteúdo | [tracker](TRACKER-MODELO.md) |
| CON-02 | E5 | Integração + teste manual | [tracker](TRACKER-MODELO.md) |
| CON-03 | E5 | Regressão de conteúdo + benchmark | [tracker](TRACKER-MODELO.md) |
| CON-04 | E7 | Regressão + playtest por pacote | [tracker](TRACKER-MODELO.md) |
| CON-05 | E8 | Revisão de escopo + regressão | [tracker](TRACKER-MODELO.md) |
| MVP-01 | E6 | Playtest + integração/rede | [tracker](TRACKER-MODELO.md) |
| MVP-02 | E6 | Integração ponta a ponta | [tracker](TRACKER-MODELO.md) |
| MVP-03 | E6 | Teste manual + integração/rede | [tracker](TRACKER-MODELO.md) |
| MVP-04 | E6 | Revisão de release | [tracker](TRACKER-MODELO.md) |
| BASE-01 | E8 | Revisão de produto | [tracker](TRACKER-MODELO.md) |
| ARQ-01 | E3 | Integração de permissões | [tracker](TRACKER-MODELO.md) |
| ARQ-02 | E3 | Teste parametrizado + serviço real | [tracker](TRACKER-MODELO.md) |
| ARQ-03 | E1 | Teste de extensão por dados | [tracker](TRACKER-MODELO.md) |
| ARQ-04 | E0 | Spike comparativo + revisão | [tracker](TRACKER-MODELO.md) |
| ARQ-05 | E4 | Teste unitário + simulação | [tracker](TRACKER-MODELO.md) |
| ARQ-06 | E1 | Análise estática + replay multiplataforma | [tracker](TRACKER-MODELO.md) |
| ARQ-07 | E1 | Build CLI + CI | [tracker](TRACKER-MODELO.md) |
| ARQ-08 | E1 | Integração de replay/checkpoint | [tracker](TRACKER-MODELO.md) |
| ARQ-09 | E2 | Injeção de falha + repetição | [tracker](TRACKER-MODELO.md) |
| ARQ-10 | E3 | Teste de entradas malformadas | [tracker](TRACKER-MODELO.md) |
| ARQ-11 | E2 | Falha de I/O + migração + teste manual | [tracker](TRACKER-MODELO.md) |
| ARQ-12 | E2 | Integração de persistência | [tracker](TRACKER-MODELO.md) |
| ARQ-13 | E3 | Investigação + teste de reconexão adversarial | [tracker](TRACKER-MODELO.md) |
| ARQ-14 | E0 | Inspeção documental + inspeção Git | [tracker](TRACKER-MODELO.md) |
| ARQ-15 | E1 | Integração de substituição de conteúdo | [tracker](TRACKER-MODELO.md) |
| OBS-01 | E1 | Teste de contrato + inspeção | [tracker](TRACKER-MODELO.md) |
| OBS-02 | E3 | Integração de filtragem | [tracker](TRACKER-MODELO.md) |
| OBS-03 | E6 | Revisão de evidências | [tracker](TRACKER-MODELO.md) |
| LOC-01 | E2 | Análise estática + teste de fallback | [tracker](TRACKER-MODELO.md) |
| LOC-02 | E2 | Teste manual + pseudolocalização | [tracker](TRACKER-MODELO.md) |
| ACC-01 | E2 | Teste manual + medição | [tracker](TRACKER-MODELO.md) |
| ACC-02 | E2 | Teste manual sem cor | [tracker](TRACKER-MODELO.md) |
| CI-01 | E0 | Revisão de configuração + execução futura | [tracker](TRACKER-MODELO.md) |
| REQ-NF-01 | E4 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-02 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-03 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-04 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-05 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| SES-06 | E5 | Integração/rede | [tracker](TRACKER-MODELO.md) |
| CON-06 | E0 | Revisão de referência e inventário | [tracker](TRACKER-MODELO.md) |
| CON-07 | E5 | Comparação de grafo/manifesto + teste manual e integração | [tracker](TRACKER-MODELO.md) |
| CON-08 | E5 | Simulação + auditoria de eventos | [tracker](TRACKER-MODELO.md) |
| ARQ-16 | E4 | Teste unitário + simulação headless + integração | [tracker](TRACKER-MODELO.md) |
| REG-06 | E1 | Teste unitário + simulação de turnos | [tracker](TRACKER-MODELO.md) |
| REG-07 | E1 | Teste unitário + replay | [tracker](TRACKER-MODELO.md) |
| REG-08 | E1 | Teste unitário + simulação de derrota | [tracker](TRACKER-MODELO.md) |
| SES-07 | E3 | Integração/rede + relógio simulado | [tracker](TRACKER-MODELO.md) |

### Vínculo dos pilares [DECIDIDO]

| Decisão | Critérios de implementação relacionados |
| --- | --- |
| DEC-01 | E0-01; REG-01; CON-04/05 |
| DEC-02 | CON-01/02/04 |
| DEC-03 | SES-01/06; VS-01; MVP-01 |
| DEC-04 | PER-01; ARQ-12 |
| DEC-05 | REG-01/05; PER-02/03/04 |
| DEC-06 | IA-01 a IA-11; ARQ-05; E4 |
| DEC-07 | PER-01; ARQ-09/11; MVP-02 |
| DEC-08 | BASE-01 |
| DEC-09 | REG-02/03; ADR-0001 |
| DEC-10 | CON-06/07/08; CON-02; ADR-0018 |
| DEC-11 | VS-01/02/03 |
| DEC-12 | ARQ-16; IA-01/04/05/06/08; ADR-0019 |
| DEC-13 a DEC-23 | REG-01/02/03/04/07/08; CON-06/07; ADR-0017/0020/0021 |
| DEC-24 a DEC-40 | REG-06/07; SES-07; VS-01; IA-10; ADR-0022 |
| DEC-41 a DEC-44; DEC-49/50 | REG-02/03/06/07; documento 11 |
| DEC-45 a DEC-48 | REG-06; SES-07; PER-03; IA-05; documento 11 |
| DEC-51 a DEC-55 | REG-01/02/03/04/07; PER-02; IA-09/10; documento 11 |

## RACI por etapa [PROPOSTA]

R = executa; A = responde pelo aceite (um por linha); C = consultado; I = informado. Todos os nomes são [definir]; preencher antes de iniciar. O idealizador confirma decisões de produto mesmo quando a aceitação técnica tem outro A.

| Etapa | Idealizador | Regras/IA | Rede/persistência | Conteúdo | Interface/arte | Playtest |
| --- | --- | --- | --- | --- | --- | --- |
| E0 | A [definir] | R [definir] | R [definir] | C [definir] | C [definir] | C [definir] |
| E1 | C [definir] | A/R [definir] | C [definir] | R [definir] | C [definir] | C [definir] |
| E2 | C [definir] | C [definir] | A/R [definir] | C [definir] | R [definir] | C [definir] |
| E3 | C [definir] | C [definir] | A/R [definir] | I [definir] | R [definir] | R [definir] |
| VS | A [definir] | R [definir] | R [definir] | R [definir] | R [definir] | R [definir] |
| E4 | C [definir] | A/R [definir] | C [definir] | R [definir] | C [definir] | R [definir] |
| E5 | C [definir] | R [definir] | R [definir] | A/R [definir] | R [definir] | R [definir] |
| E6 | A [definir] | R [definir] | R [definir] | R [definir] | R [definir] | R [definir] |
| E7 | A [definir] | R [definir] | C [definir] | R [definir] | R [definir] | R [definir] |
| E8 | A [definir] | C [definir] | C [definir] | R [definir] | C [definir] | R [definir] |
