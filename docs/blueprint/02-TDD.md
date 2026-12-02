# RPGzin | Documento de design técnico

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Convenções e limites

Soluções técnicas novas são **[PROPOSTA]** salvo decisões explicitamente aceitas. Pilares DEC-01 a DEC-40 seguem o GDD e o contrato 09; ARQ-05 mantém técnica detalhada proposta apesar da hierarquia aceita em ADR-0019. Nomes de tipos/membros são modelos propostos, não declaração de código existente. A existência de uma pasta Core não comprova isolamento de assembly, CI ou execução headless.

## Base descrita pelo documento de origem

| Área | Informação disponível | Limite |
| --- | --- | --- |
| Plataforma | Unity 6.3 LTS 6000.3.28f1, C#, URP 2D | Nenhum mínimo de sistema operacional estabelecido |
| Rede | Netcode for GameObjects 2.14.0; Multiplayer Services 2.4.1; Relay | Reconexão/limites reais do SDK [A VERIFICAR na documentação da versão usada] |
| Regras | Core C# em Assets/RPGzin/Core, adaptação parcial SRD 5.2.1 | Assemblies e CI [A VERIFICAR] |
| Estado | DungeonGame, DungeonActor, DungeonCommand; estado em memória | Sem persistência/retomada completa |
| Conteúdo atual | Guerreiro/mago/ranger; humano/anão/elfo | Não equivale a elenco Classic |
| Mesa | Editor 32 x 24, portas, entradas, visão, câmera e prévias | Importação/exportação de masmorra é proposta |
| Autoridade | TableSession.Master associa mestre ao host | Separação por papel/controlador não implementada |
| Capacidade | Duas fichas, três participantes e duas conexões convidadas Relay | Centralização é proposta |
| IA atual | Planejamento corpo a corpo, caminhos, risco de oportunidade e desempate por alvo | Não constitui diretor de masmorra completo |
| UI | IMGUI e grimório com navegação/animação | Tecnologia de UI do produto ainda não escolhida |
| Identidade | Perfil anônimo com nome novo na inicialização | Não equivale a identidade permanente |
| Validação | Testes/simulações documentados da base anterior | Não comprovam comportamento da nova direção |

## Fronteiras de arquitetura [PROPOSTA; ARQ-01/07/08]

Núcleo contém estado, validação, resolução de efeitos e decisões. Adaptadores contêm rede, autoria Unity, armazenamento, relógio e apresentação. Comandos de HumanController, RemoteController e AutomaticController passam pelo mesmo validador; eventos resolvidos atualizam estado e projeções filtradas. A apresentação observa uma projeção autorizada e nunca usa widgets como fonte autoritativa.

A autoridade executa simulação; Role concede permissões; IController fornece intenções. O automático recebe capacidade interna explícita para condução e monstros. Role.Spectator não implica funcionalidade de espectador já incluída no MVP. Matriz de comandos enumera editar mapa, iniciar, comandar próprio ator, comandar monstro e ler visões; host-jogador usa as mesmas permissões de qualquer Player. Controle do computador host não é protegido contra inspeção local de memória.

SessionConfig separa capacidade de conexões, jogadores, atores por jogador, mestres e espectadores conforme ADR-0017. Propriedade de ator usa identidade lógica, não somente ID da conexão.

## Requisitos de arquitetura e ADRs [PROPOSTA]

| ID / estágio | Requisito e critério de aceite | ADR |
| --- | --- | --- |
| ARQ-01 / E3 | Separar servidor autoritativo, Role = Master / Player / Spectator e IController com HumanController, RemoteController e AutomaticController. Propriedade e permissões validam DungeonCommand; ser host não concede comandos de mestre. A IA recebe capacidade explícita sobre monstros, sem fingir ser jogador. **Aceite:** SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional. | [Autoridade, papel e controlador](adr/ADR-0002-autoridade-papel-e-controlador.md) |
| ARQ-02 / E3 | Propor SessionConfig com maxPlayers, maxSpectators, maxMasters e capacidade total derivada. Validar uma vez, propagar para núcleo, lobby, entradas, aprovação e adaptador Relay. Capacidade de serviço é investigada, não presumida. **Aceite:** Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores. | [Capacidade centralizada](adr/ADR-0003-capacidade-centralizada.md) |
| ARQ-03 / E1 | Propor AbilityDefinition, EffectDefinition, StatModifier, ItemDefinition e ClassDefinition, IDs estáveis e executor genérico de efeitos/modificadores. Núcleo não contém ramos específicos para nomes de classes; dados estáticos não se confundem com estado mutável. **Aceite:** Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste. | [Conteúdo orientado a dados](adr/ADR-0004-conteudo-orientado-a-dados.md) |
| ARQ-04 / E0 | Avaliar UI Toolkit e uGUI para UI do produto e MVP/MVVM para separar apresentação. Planejar antes de E2; manter grimório IMGUI como protótipo é alternativa com dívida registrada. Nenhum framework é considerado escolhido. **Aceite:** Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2. | [Interface do produto](adr/ADR-0005-interface-do-produto.md) |
| ARQ-05 / E4 | Propor máquina de estados hierárquica para diretor e fases de chefe; utility AI para pontuar ações comuns por ameaça, distância, risco e recursos. Provocação é restrição obrigatória quando aplicável, não um peso finito que outro termo possa vencer. Exceções de chefe constam de dados e sinais. **Aceite:** IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente. | [Padrões de decisão da IA](adr/ADR-0006-padroes-de-decisao-da-ia.md) |
| ARQ-06 / E1 | Propor IRandom injetada, SeededRandom para testes e ProductionRandom para produção. Nenhum acesso direto a System.Random ou UnityEngine.Random dentro do núcleo. Preferir inteiros/ponto fixo, ordem estável de coleções e regras de empate. Algoritmo e versão do gerador constam do registro. **Aceite:** Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais. | [Aleatoriedade injetável e determinismo](adr/ADR-0007-aleatoriedade-injetavel-e-determinismo.md) |
| ARQ-07 / E1 | Propor Assembly Definition com No Engine References ou biblioteca .NET e projeto de testes próprio. Adaptadores Unity, rede, armazenamento e apresentação ficam fora do núcleo. **Aceite:** Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR]. | [Núcleo independente de Unity](adr/ADR-0008-nucleo-independente-de-unity.md) |
| ARQ-08 / E1 | Propor comandos validados que geram eventos imutáveis e um redutor que atualiza o estado. Log contém comandos aceitos e eventos resolvidos, semente, versões e ordem. Checkpoint contém estado serializado e posição do log; log sozinho não é checkpoint. **Aceite:** Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4. | [Comandos, eventos e estado](adr/ADR-0009-comandos-eventos-e-estado.md) |
| ARQ-09 / E2 | Propor rewardId derivado de instanceId, encounterInstanceId, playerId e rewardDefinitionId. Registrar intenção durável antes de exibir entrega; deduplicação, atualização de inventário e marca de conclusão precisam de transação única ou journal recuperável. Não tratar marca isolada anterior como concessão final. **Aceite:** Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente. | [Recompensas idempotentes](adr/ADR-0010-recompensas-idempotentes.md) |
| ARQ-10 / E3 | Propor schema estrito antes de aceitar perfil/configuração/comando: campos obrigatórios, tipos, faixas, limites de listas/tamanho, IDs conhecidos, campos desconhecidos rejeitados na versão declarada. Verificar propriedade, revisão e permissões após validação estrutural. **Aceite:** Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário. | [Validação de entradas](adr/ADR-0011-validacao-de-entradas.md) |
| ARQ-11 / E2 | Propor armazenamento no adaptador Unity em Application.persistentDataPath. Escrever temporário no mesmo volume, validar schema/checksum, manter .bak e substituir pelo mecanismo atômico compatível com a plataforma. schemaVersion, checksum e migrações testadas fazem parte do formato. **Aceite:** Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR]. | [Persistência versionada e recuperável](adr/ADR-0012-persistencia-versionada-e-recuperavel.md) |
| ARQ-12 / E2 | Propor GUID de perfil gerado uma vez e armazenado localmente; personagem tem GUID próprio. Mapear identidade lógica a conexão transitória. Perder arquivo/backup pode perder identidade; não há conta nem nuvem no recorte proposto. GUID é identificação, não segredo de autenticação. **Aceite:** Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13. | [Identidade local persistente](adr/ADR-0013-identidade-local-persistente.md) |
| ARQ-13 / E3 | Investigar em E0/E3 suporte real de Multiplayer Services/Netcode usados: [A VERIFICAR na documentação da versão usada]. Mapear identidade estável ao GUID local e avaliar sessão/token secreto emitido pelo host ou mecanismo autenticado do SDK; não confiar no GUID enviado livremente. **Aceite:** Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio. | [Reconexão e prova de propriedade](adr/ADR-0014-reconexao-e-prova-de-propriedade.md) |
| ARQ-14 / E0 | Propor referência limpa com tag após preservar alterações do grimório em commit/branch próprios; branches curtas, integração frequente e revisão por pares. Inspecionar Assets/_Recovery, preservar conteúdo útil, removê-lo do versionamento se aplicável e ignorar artefatos recuperáveis. Criar THIRD_PARTY_NOTICES com licenças verificadas. **Aceite:** Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem. | [Linha de base e higiene do repositório](adr/ADR-0015-linha-de-base-e-higiene-do-repositorio.md) |
| ARQ-15 / E1 | Propor separar motor de nomes, arte, narrativa, mapas e definições por pacotes de dados. Catalogar origem/licença e permitir pacote original. Essa separação facilita substituição; não concede direito de distribuir conteúdo de terceiros. **Aceite:** Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador. | [Conteúdo desacoplado e substituível](adr/ADR-0016-conteudo-desacoplado-e-substituivel.md) |
| ARQ-16 / E4 | [DECIDIDO; DEC-12] Hierarquia de responsabilidades. [PROPOSTA] Validar diretor/encontro/chefe/ator com executor comum e percepção restrita; mesma suíte headless e integração sem mutação de regras pela política. | [Hierarquia da IA](adr/ADR-0019-hierarquia-de-responsabilidades-da-ia.md) |

As propostas de UI e baseline são decisões de E0; a migração/implementação se desdobra em E2 e em trabalhos de repositório explicitamente autorizados. Não se afirma UI Toolkit como padrão universal ou como única opção adequada do Unity 6; suporte específico precisa ser verificado no spike ARQ-04.

## Dados e autoria [PROPOSTA; ARQ-03/08/11/15]

[PROPOSTA; CON-06/07] DungeonReferenceManifest fixa masmorra/versão e mapeia salas, conexões, mobs e chefes aos IDs de conteúdo. Conversões para grade/turnos têm justificativa e fonte; a topologia do original não é reduzida para caber no mapa atual.

| Modelo | Conteúdo mínimo e separação |
| --- | --- |
| PlayerProfile | profileId, schemaVersion, personagens e preferências |
| CharacterProfile | characterId, identidade, aparência, classId, raceId e evolução |
| LoadoutDefinition | Função, specializationId, habilidades, talentos, equipmentIds e barra |
| AbilityDefinition / EffectDefinition | Primitivas e parâmetros de custo/alcance/recarga/efeito/ameaça |
| StatModifier / ItemDefinition / ClassDefinition | Modificadores, requisitos, combinações e referências por ID |
| DungeonDefinition | contentVersion, mapa, entradas, encounters, objetivos e recompensas |
| EncounterDefinition | Área, inimigos, percepção/alerta, reinício e dependências |
| BossDefinition | Estados/fases, transições, habilidades, sinais e exceções |
| AdventureState | Atores, recursos, objetivos, recompensas e checkpoint da instância |
| ReplayRecord | Semente/algoritmo, versões, configurações, comandos e eventos resolvidos |

**[PROPOSTA]** Escolher formato serializado estrito e versionado em ADR-0004; JSON é candidato, não decisão. ScriptableObjects podem servir à autoria Unity e ser exportados para dados sem dependência de Unity. O editor existente pode evoluir para importar/exportar e validar conteúdo, não para manter mapa codificado na UI. Um pacote original de teste deve usar o mesmo contrato.

### Comandos, eventos, checkpoint e log

**[PROPOSTA; ARQ-08]** Cada envelope contém schemaVersion, buildVersion, contentVersion/hash, sessionId, instanceId, sequence, commandId, actorId, identidade do remetente validada pelo transporte, payload e revisão esperada. Ações aceitas geram eventos imutáveis com eventId, sequence e resultados resolvidos. Aleatoriedade relevante entra no evento resolvido; informação temporal de diagnóstico não participa de hash determinístico.

O cabeçalho do registro inclui configuração, regra de ordenação, semente, algoritmo/versão de IRandom e estado inicial. Não registrar tokens de retorno. Reconstrução por eventos usa resultados gravados; ressimulação por comandos usa IRandom e versões idênticas. Esses dois modos são comparados, sem lançar dados de novo ao reaplicar evento.

Checkpoint é o estado serializado em uma sequência confirmada, com versão/checksum e posição do log. Log é sequência ordenada de comandos/eventos; não substitui snapshot nem dispensa retenção das versões de conteúdo. A retomada carrega checkpoint e aplica somente eventos posteriores, deduplicados. Histórico completo desde sempre não é requisito proposto: compactação e retenção são PARAM-10.

### Salvamento e recompensas

**[PROPOSTA; ARQ-09/11]** Adaptador Unity resolve Application.persistentDataPath; núcleo recebe armazenamento por interface. Validar temporário antes da troca final, manter .bak e oferecer restauração quando leitura falha. Checksum detecta corrupção; não autentica inventário. Versão futura é recusada de forma não destrutiva. Migração é sequencial por schemaVersion e tem fixture própria.

Intenção de recompensa durável precede exposição ao jogador. Marcar ID como concluído antes de atualizar inventário em outro arquivo pode perder a recompensa; usar registro transacional único ou journal com estado Pending/Committed recuperável. Uma repetição do mesmo rewardId retorna o mesmo resultado. Um novo replay/reinício não gera novo encounterInstanceId premiável sem regra explícita. Estados internos do journal não são estados de tarefas do tracker.

## IA de masmorra [DECIDIDO; DEC-06/12; detalhamento técnico PROPOSTA]

Hierarquia e contratos: [08-ARQUITETURA-IA.md](08-ARQUITETURA-IA.md). Diretor, encontro, mecânica de chefe e comportamento individual têm responsabilidades distintas; apenas o núcleo aplica efeitos. Fidelidade fixa por DEC-10 impede gerar população/layout diferentes para adaptar a partida.

IA significa decisão programada, verificável e executável sem rede no laboratório. Não requer modelo de linguagem, serviço pago por jogada ou aprendizado de máquina. Não implementar pipelines concorrentes antes de provar um encontro. A fatia integrada anterior ao aprofundamento está mantida por DEC-11.

| Camada [PROPOSTA] | Responsabilidade | Limite/critério |
| --- | --- | --- |
| Núcleo de regras | Resolver recursos, efeitos, ações, visão e turnos | Mesmo executor para humano/remoto/automático; IA-04 |
| Percepção e memória | Produzir observação autorizada e memória limitada | Sem onisciência; IA-05 |
| Decisão individual | Utility AI sobre ações legais | Ameaça/provocação antes de desempate por PV; IA-02 |
| Coordenação | Alertas, patrulhas, reserva de destinos e reforços previstos | Não ativar encontros indevidos; IA-03/07 |
| Chefe | Máquina de estados hierárquica com sinais e fases | Resposta legal e exceções declaradas; IA-06 |
| Diretor | Hierarquia de estados para objetivos, encontros, vitória/derrota/checkpoint | Ciclo completo sem mestre; IA-01/07 |
| Diagnóstico | Motivos de decisão, replay e simulação | Não publicar segredos ao jogador; IA-08/11, OBS-01/02 |

Fluxo: diretor ativa encontro válido; percepção restringe informação; política pontua alternativas legais; núcleo revalida e gera eventos; projeções/diretor atualizam. Pontuação considera ameaça, distância, risco e recursos com pesos de conteúdo versionados; provocação aplicável restringe o conjunto de alvos. Exceções de chefe são regras anunciadas, não efeitos escondidos de peso.

**[PROPOSTA]** Cobrir inimigo corpo a corpo, à distância e conjurador; obstáculos e ausência de alvo; perda de percepção/retorno à área; efeitos periódicos, interrupção/controle; cooperação de destinos; sinais e fases; fuga, derrota e reinício. Turno sem ação legal encerra com motivo, não com repetição indefinida.

### Fundação versus equilíbrio contínuo

**[PROPOSTA]** E4 aceita IA-01 a IA-08 e IA-11 no laboratório sintético, com contratos e watchdogs. IA-09 pertence a E5 e IA-10 a E6: calibrar conteúdo e experiência humana não reabre automaticamente a fundação. CON-03 aplica os contratos de laboratório à masmorra real. Uma regressão concreta gera correção rastreada, não uma etapa eternamente aberta.

A rede não é dependência da fundação headless. A fatia vertical valida integração mínima antes do aprofundamento E4; a integração completa IA/rede, SES-06, depende de E3 e E4 e pertence exclusivamente a E5.

## Rede, identidade e desconexão [PROPOSTA; ARQ-01/02/10/12/13]

Host executa simulação tanto no modo automático quanto humano; host e mestre não são sinônimos. Mestre remoto completo pode ser incrementado depois. GUID estável identifica, mas não prova propriedade. Investigar identidade/reconexão reais do SDK antes de escolher token próprio; compatibilidade com as versões informadas é [A VERIFICAR na documentação da versão usada].

[DECIDIDO; DEC-34/40] Perda de jogador pausa dentro do saldo inicial de 60 s por jogador por combate; retorno ou esgotamento retoma os prazos, sem renovar o saldo. Retorno exige prova de propriedade; a janela técnica do SDK ainda precisa de investigação e não é comprovada pela política de pausa. Perda do host encerra de maneira controlada; retomada parte do último checkpoint válido. Migração automática de host permanece proposta de exclusão do MVP. Validação de schema/permissão não constitui anti-cheat; perfis locais e host malicioso continuam limitações de confiança.

## Requisitos não funcionais [PROPOSTA]

| ID | Objeto | Método | Parâmetro/aceite |
| --- | --- | --- | --- |
| REQ-NF-01 | Tempo de decisão da IA | Benchmark headless com sementes e mapas de referência; medir distribuição, percentil escolhido e pior caso no equipamento especificado. | PARAM-02: [definir em E0]; aceite E4 |
| REQ-NF-02 | Latência em rede doméstica | Medir RTT e tempo entre comando e confirmação visível; emular perda/jitter e confirmar em redes domésticas distintas. | PARAM-07: [definir em E0]; aceite E6 |
| REQ-NF-03 | Plataformas e versões mínimas | Definir sistemas, arquiteturas e hardware; instalar e executar os roteiros em Mac/Windows mínimos selecionados. Não inferir mínimo pela versão do motor. | PARAM-08: [definir em E0]; aceite E6 |
| REQ-NF-04 | Tamanho de build | Medir pacote comprimido e instalação descomprimida por plataforma, com conteúdo incluído e símbolos discriminados. | PARAM-08: [definir em E0]; aceite E6 |
| REQ-NF-05 | Taxa de quadros e estabilidade visual | Capturar tempos de quadro e percentil escolhido em lobby e combate com cena representativa, resolução e escala definidas. | PARAM-08: [definir em E0]; aceite E6 |

Nenhum sistema mínimo, tamanho, latência, FPS ou prazo de IA está fixado. Engenharia da área propõe valores por benchmark inicial, idealizador aprova o nível de experiência em E0 e o tracker registra evidência. Sem fixação, o critério fica bloqueado, não automaticamente aceito.

## Observabilidade, localização e acessibilidade [PROPOSTA]

- **OBS-01:** registros estruturados candidatos JSON Lines, níveis Debug/Info/Warning/Error, IDs de correlação e código de motivo, versões e sequência. Formato final e retenção definidos em E0. Evitar dados pessoais e credenciais.
- **OBS-02:** métricas de início/conclusão, desconexão/reconexão e falhas de permissão; logs de desenvolvimento não aparecem na visão do jogador. Dados completos da simulação ficam restritos ao ambiente de diagnóstico.
- **OBS-03:** formulário de playtest ligado a código/conteúdo, sessão, função e incidente. Coleta não pressupõe telemetria externa ou consentimento para enviar dados a terceiros.
- **LOC-01/02:** textos novos externalizados, PT-BR Must, EN Could e [PROPOSTA]. IDs de código não são rótulos de UI. Testar fallback/pseudolocalização.
- **ACC-01/02:** fonte ajustável, foco, contraste mensurável, sinais por forma/ícone/texto além da cor, Must [PROPOSTA]. Valores e critérios são PARAM-09 [definir em E0]; não inventar conformidade com padrão de acessibilidade.

## Referências e implantação

O modelo de habilidades considera padrões de sistemas de habilidades orientados a dados, inclusive Gameplay Ability System como referência de design, sem copiar API nem afirmar implementação compatível. Documentação técnica das versões, licenças, suporte de plataformas/SDK e práticas de UI específicas: [A VERIFICAR]. Nenhuma implementação de CI, assembly, migração, reconexão, eventos ou nova UI é declarada existente. ADRs trazem alternativas, consequências e condição de revisão.

## Contrato de combate e agendador

**[DECIDIDO]** Semântica de jogo no [documento 09](09-CONTRATO-COMBATE-E1.md). **[PROPOSTA TÉCNICA]** Separar TurnScheduler (fila estável, blocos por rodada, elegibilidade e ator ativo), ResourceState, PendingCast e CombatClock (relógio real injetável), todos sem depender da tela. Estes nomes não indicam tipos implementados. Estado autoritativo registra ordem sorteada, desempates, atores que já jogaram, preparação, saldos de pausa e configurações. Projeção ao cliente filtra atores ocultos.

Clock de decisão e relógio ficcional são distintos; ação extra, animação, troca de ordem e reconexão não concedem regeneração/recarga adicional. Comandos rejeitados não alteram recursos. Início válido e gasto devem formar transição atômica; cancelamento posterior segue contrato sem reembolso. Autoridade resolve expiração e deduplica comandos. Fronteira do prazo, simultaneidade de efeitos e snapshots de pausa são PEND-04/07, não comportamento já aprovado por inferência.

Antes de implementar o agendador definitivo, especificar as transições ainda abertas no documento 10. Seed/IRandom e eventos resolvidos preservam replay com acaso; não se adota combate sem acaso por sugestão externa.
