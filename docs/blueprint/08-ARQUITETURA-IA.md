# RPGzin | Arquitetura e planejamento da IA

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Decisões e limite de aceite

**[DECIDIDO; DEC-09/10/11/12]** Combate por turnos com visão isométrica; masmorra com estrutura, mobs e chefes da referência WoW escolhida; manutenção da fatia jogável antes de aprofundar a IA; organização hierárquica para condução e comportamento. Essas escolhas não aprovam automaticamente todos os detalhes técnicos abaixo nem demonstram implementação.

**[PROPOSTA]** O detalhamento usa os contratos de ARQ-01/03/05/06/07/08 e IA-01 a IA-11. Tipos e métodos abaixo são modelos de contrato, não classes declaradas existentes. Utility AI permanece candidata em ADR-0006; a hierarquia de responsabilidades está aceita em ADR-0019. A máquina não precisa de IA generativa para conduzir o jogo.

## Hierarquia de responsabilidades

| Camada | Módulo conceitual | Decide | Não decide |
| --- | --- | --- | --- |
| Condução da aventura | DungeonDirector | Quais objetivos/encontros definidos estão habilitados; exploração, vitória, derrota e retomada | Não cria mobs, chefes ou salas extras para ajustar dificuldade |
| Condução do encontro | EncounterController | Ativação, participantes, patrulha/alerta previstos, combate, retorno e reinício | Não altera dano, recursos ou concessões fora do núcleo |
| Mecânica de chefe | BossEncounterScript | Fase, gatilhos, sequência e restrições específicas do chefe | Não aplica efeitos por acesso direto ao estado nem inventa fases não previstas |
| Comportamento individual | ActorPolicy + PerceptionModel | Ação, alvo e deslocamento conforme observação, ameaça e mecânica | Não conhece automaticamente todos os personagens ou suas intenções privadas |
| Planejamento espacial | ActionPlanner + NavigationQuery | Caminho e candidatos de posição legal, risco e alcance | Não move o ator nem ignora ocupação, cantos, visão ou custo |
| Execução de regras | CommandValidator + RuleExecutor | Legalidade, custo, efeitos, aleatoriedade e eventos resolvidos | Não escolhe estratégia por ser mestre, jogador ou IA |

O executor é a fronteira autoritativa comum, não uma IA superior. A hierarquia coordena responsabilidades; não é uma cadeia de permissões irrestritas. O script de chefe especializa o encontro e limita políticas individuais quando a mecânica exige, sem criar outro executor de combate.

```mermaid
flowchart TD
    D["Diretor da masmorra"] --> E["Controlador de encontro"]
    E --> B["Mecânica de chefe"]
    E --> A["Política do ator e planejamento"]
    B --> A
    P["Percepção e memória permitidas"] --> A
    A --> V["Validação e execução de regras"]
    V --> R["Eventos resolvidos"]
    R --> D
    R --> E
    R --> P
```

**[PROPOSTA]** Diretor e fases usam máquinas de estados hierárquicas com guardas/transições explícitas. Encontros comuns e chefes compartilham o ciclo-base. Políticas individuais podem começar com prioridades legíveis no laboratório e evoluir para pontuação de ações após comparação de comportamento. Não construir, simultaneamente, múltiplos frameworks de decisão para a mesma responsabilidade.

## Estados propostos, sem status de implementação

| Responsável | Estados de domínio candidatos | Exemplos de transição a testar |
| --- | --- | --- |
| Diretor | Preparation, Exploring, ResolvingEncounter, Completed, Defeated, Restoring | Pré-condições satisfeitas habilitam encontro; objetivo terminal emite conclusão; retomada restaura sequência confirmada |
| Encontro | Dormant, Patrolling, Alerted, Engaged, Resetting, Cleared | Percepção/ativador válido inicia; perda de combate segue política de retorno; morte/objetivo satisfaz Cleared |
| Chefe | Estados/fases definidos no conteúdo, com subestados Telegraphing/Resolving quando aplicáveis | Gatilho de fase, sinal, oportunidade de resposta, resolução ou interrupção |
| Ator | Idle, AcquiringTarget, Acting, Disabled, Returning, Dead | Sem alvo escolhe fallback; controle impede ação; retorno não permite atravessar geometria |

**[PROPOSTA]** Os nomes exatos e a presença de cada estado dependem dos comportamentos necessários; um mob sem patrulha não precisa percorrer Patrolling. Pausa de conexão é estado da sessão e não deve reexecutar uma fase do chefe. Limiar de fase, distância de alerta e condições de retorno são dados de referência/adaptação, não números inventados neste plano.

## Contratos que precisamos fechar junto das regras

| Contrato proposto | Entrada mínima | Saída e responsabilidade | Critérios existentes |
| --- | --- | --- | --- |
| PerceptionModel.Observe | Ator, revisão e acesso controlado ao mundo | ActorObservation: células/atores percebidos, memória autorizada e ameaça permitida | IA-05; REG-02 |
| RuleQuery.GetLegalActions | Observação, ator, recursos e turno | Ações/alvos/casas legais; sem gastar recurso | REG-01/02/03; IA-04 |
| ActorPolicy.Decide | Observação, ações legais, restrições de mecânica e IRandom quando necessário | ActionIntent com motivo, alvo, caminho e revisão esperada | IA-02/04/08 |
| NavigationQuery.FindPath | Origem, destino, custo/ocupação e geometria permitida | Caminho ou motivo de ausência de caminho; sem mutação | IA-03 |
| EncounterController.React | Eventos autorizados, definição e estado de encontro | Solicitações de transição/intenção para o núcleo | IA-01/06/07 |
| RuleExecutor.Apply | Comando com origem/permissão, ator e revisão | Eventos resolvidos ou rejeição sem mutação parcial | ARQ-01/08; IA-04 |
| CheckpointStore.Restore | Identidade da instância, versão e sequência | Estado e eventos posteriores deduplicados | ARQ-09/11; IA-07/08 |

Uma query de legalidade não pode vazar informação oculta indiretamente: não devolver IDs, coordenadas ou razões que revelem atores fora da observação permitida. Navegação usa conhecimento permitido ao ator; uma exceção de conhecimento do ambiente precisa estar declarada na política. O diretor pode conhecer objetivos globais para condução, mas não transfere essa onisciência ao seletor de alvo.

### Contrato mínimo do combate [PROPOSTA; REG-02/03]

Antes de implementar a decisão individual, especificar início/fim de turno, movimento/ação/reação, momento de renovação de recurso/recarga, aplicação de efeito periódico, resolução de controle, transições de fase e encerramento do encontro. A ordem precisa ser única e testável. Essa ordem ainda não está aprovada; será saída de E1, usando as regras atuais apenas como referência de migração.

Definir também: métrica de distância, custo de diagonal, linha de visão, ocupação, alcance, ameaça de dano/cura, troca de alvo, provocação e suas imunidades/exceções, morte, fuga, retorno e reinício. Parâmetros de WoW em tempo real precisam de tradução explícita para rodadas. Não escolher valores de habilidade, duração ou pesos sem o contrato e evidência da referência.

## Um turno automático, ponta a ponta [PROPOSTA]

1. Scheduler autoritativo confirma ator ativo, revisão e estado da sessão; é independente da tela aberta.
2. Núcleo aplica a ordem de início de turno aprovada e publica eventos correspondentes.
3. Observação e memória do ator são atualizadas; restrições de fase/provocação são consideradas.
4. Consultas enumeram ações e trajetos permitidos sem alterar estado.
5. Política produz intenção determinística para aquela observação; o resultado inclui motivo de decisão para diagnóstico.
6. Comando é revalidado por papel/capacidade interna, propriedade, recursos, turno, alcance, geometria e revisão.
7. Executor resolve a ação com IRandom e emite eventos; encontro/diretor/persistência consomem esses eventos.
8. Rejeição ou ausência de ação segue fallback limitado por PARAM-03. Revisão obsoleta exige nova observação; não gastar ação em rejeição nem repetir indefinidamente.
9. Scheduler encerra ou continua a ação conforme economia de turno aprovada. Clientes apenas recebem projeções filtradas.

**[PROPOSTA]** Ordem de empate, memória, algoritmo aleatório e versões fazem parte do registro reprodutível. IA não lê comando humano ainda não confirmado e não depende de frame, relógio de UI ou UnityEngine.Random para decisão do núcleo.

## Alvo, ameaça e decisões individuais [PROPOSTA]

Primeiro vêm as restrições: ator pode agir? ação é legal? há provocação aplicável? a habilidade possui exceção explícita de alvo? Só então uma política compara alternativas. Provocação não é peso que uma cura ou um alvo com pouco PV possa superar.

O alvo de um ataque comum segue o contrato de ameaça/troca de alvo de REG-03. Utility AI, se adotada, compara ações e posições dentro do conjunto permitido; não pode contornar o contrato de ameaça para perseguir o curador por conveniência. Habilidade que ataca alvo diferente pode fazê-lo quando essa regra estiver declarada na definição do encontro/habilidade.

Arbitragem sugerida: regra de chefe obrigatória e válida; restrição de alvo/controle; ação legal de prioridade ou maior utilidade; desempate estável; fallback seguro. A utilidade pode considerar alcance, recurso, risco e contribuição tática, mas normalização/pesos/limites ficam pendentes do laboratório. HP pode informar uma habilidade específica, não substituir ameaça como heurística universal.

## Fidelidade da masmorra [DECIDIDO; DEC-10; ADR-0018]

A primeira masmorra de conteúdo real será completa e estruturalmente equivalente à versão WoW escolhida. O cenário sintético e um trecho inicial continuam válidos como marcos intermediários, mas não contam como entrega da masmorra completa. A sugestão antiga de limitar a entrega final a dois chefes está substituída.

| Aspecto preservado | Evidência a registrar antes da implementação real | Adaptação permitida, com justificativa |
| --- | --- | --- |
| Topologia | Salas, corredores, conexões, entradas/saídas e transições de nível | Projeção e discretização em grade preservando adjacências e caminhos relevantes |
| População | Identidade e posições/grupos dos mobs; patrulhas e variações da versão de referência | Coordenadas na grade e comportamento traduzido para turnos; não substituir espécies para simplificar |
| Chefes | Mesmo elenco, locais e ordem/requisitos quando existirem | Tradução de sinais, recargas e efeitos para o sistema tático |
| Estrutura dos encontros | Ativadores, portas, dependências, eventos e objetivos da referência | Implementação por contratos de dados e mecanismos do núcleo |
| Comportamento característico | Habilidades, padrões e exceções identificados por fonte | Números, duração e escala conforme adaptação documentada; não afirmar identidade numérica de sistemas diferentes |

**[PROPOSTA; CON-06/07]** Criar DungeonReferenceManifest com dungeonId, versão/patch, fontes e inventário de elementos. Para cada elemento: referenceId, sourceLocation, runtimeDefinitionId, implementationEvidence e adaptationNote. Informação sem fonte é [A VERIFICAR], nunca preenchida como fiel por suposição. Conferência por cobertura e grafo de conexões, não apenas por parecer visualmente semelhante.

**[PROPOSTA; CON-08]** Modo de fidelidade fixa não cria hordas extras, troca chefes, muda população ou altera layout para compensar desempenho. O diretor gerencia as regras da instância. Aleatoriedade já prevista na referência pode existir se documentada; variação adaptativa nova é outro modo futuro e não integra o aceite de fidelidade.

[DECIDIDO; DEC-22] Cavernas Ígneas Vanilla foi escolhida. Versão/patch exato e manifesto de fontes continuam pendentes. Não assumir que Classic Era, Vanilla de um patch específico, Hardcore e versões refeitas têm conteúdo idêntico. Nenhum inventário de mobs/chefes foi validado ainda.

### Geometria e capacidade

**[PROPOSTA]** O mapa 32 x 24 descrito na base é uma restrição técnica existente, não autorização para cortar salas da referência. Depois do levantamento, comparar mapa maior, setores conectados e múltiplos níveis. O contrato deve preservar identidade da instância, objetivos e encontros ao cruzar setores. Escolher representação só após conhecer a topologia; não prometer suporte já implementado.

## Ordem de trabalho e entregas

| Entrega | Conteúdo | Aceite e estágio |
| --- | --- | --- |
| Arquitetura e contratos | Hierarquia, permissões de leitura, transições e regra de fidelidade | ADR-0018/19 aceitam direção; detalhamento técnico continua proposta de E0/E1 |
| Regras mínimas | Tanque/cura/dano, turno, ameaça, provocação e efeitos | REG-01 a REG-05 em E1 |
| Fatia jogável preservada | Encontro pequeno, três personagens, perfil salvo, UI mínima, rede e dois modos | VS-01 a VS-03; nenhum pedido de masmorra completa antes deste marco |
| IA aprofundada | Políticas, percepção, coordenação, chefe sintético, diretor, replay e terminação | E4; IA-01 a IA-08, IA-11 e ARQ-16 |
| Masmorra real incremental | Trechos e encontros da referência até cobrir a instância completa | E5; CON-01/02/03/07/08; integração SES-06 |
| Validação da experiência | Equilíbrio, progressão, redes reais e modos | IA-09 em E5; IA-10/MVP em E6 |
| Acabamento | Arte, animação, áudio e apresentação final | [PROPOSTA] Após comprovar o ciclo; sinais/UI funcionais já existem nos marcos anteriores |

Nenhuma classe/raça, quantidade final de jogadores ou primeira masmorra foi escolhida por este plano. Arte aprovada do grimório pode ser preservada enquanto usamos elementos provisórios legíveis na mesa.

## Cenários de laboratório [PROPOSTA]

| Cenário | Oráculo de verificação | Critérios |
| --- | --- | --- |
| Tanque gera ameaça e provoca | Alvo respeita contrato; expiração restaura regra prevista | REG-03; IA-02 |
| Curador fora da percepção | Decisão não muda só por alterar informação oculta | IA-05 |
| Porta/corredor bloqueado | Nenhum passo ilegal; ausência de caminho encerra decisão no limite | IA-03/04 |
| Conjurador sem recurso | Política escolhe alternativa válida ou encerra; não aplica efeito parcial | REG-02; IA-04 |
| Chefe sinaliza habilidade | Há resposta legal; interrupção e transição obedecem ordem | IA-06 |
| Grupo derrotado e reinício | Atores/objetivos retornam ao estado previsto sem prêmio duplicado | IA-07; ARQ-09 |
| Mesma partida reproduzida | Mesmos eventos canônicos por versão, conteúdo, semente e comandos | IA-08 |
| Chefes/mobs fixos | Diretor não muda manifesto ou spawn fora de regra da referência | CON-07/08 |

Cada execução usa parâmetros aprovados em PARAM-01 a PARAM-10. Zero violações de contrato na suíte; amostra, equipamento e limites de tempo ainda [definir em E0]. Simulação não comprova diversão.

## Referências profissionais e aplicação ao projeto

- [Michael Booth, Valve — The AI Systems of Left 4 Dead](https://cdn.fastly.steamstatic.com/apps/valve/2009/ai_systems_of_l4d_mike_booth.pdf): referência de comportamento hierárquico, percepção e separação de sistemas de condução. Sua população procedural e adaptação de ritmo não são adotadas para a masmorra fiel.
- [Kevin Dill e Dave Mark — Embracing the Dark Art of Mathematical Modeling in AI, GDC](https://gdcvault.com/play/1015683/Embracing-the-Dark-Art-of): referência para comparação de ações por utilidade, ainda candidata do laboratório.
- [Greg Donovan, Volition — The Vertical Slice Challenge, GDC](https://www.gdcvault.com/play/1022329/Inside-Unity-5-Engine-Architecture): referência de integração antes de ampliar produção; não significa que todos os estúdios usem um processo idêntico.

Hierarquia, contratos, etapas e critérios acima são aplicação de engenharia ao RPGzin, não uma alegação de que Valve ou Volition usam este desenho exato, nem de que a IA interna de WoW funciona desta forma.

## Integração com o combate aprovado

DEC-24/28: o controlador escolhe o próximo ator elegível dentro do bloco, não reordena livremente a fila global. Políticas respeitam ameaça/provocação e percepção. DEC-29/38: fila pública filtrada e avisos de conjuração não autorizam vazamento de inimigos ocultos nem decisões futuras. DEC-37: orçamento de CPU é separado dos prazos humanos. Contrato canônico no [documento 09](09-CONTRATO-COMBATE-E1.md); restrições temporais devem ser testadas antes de pontuar ações em E4.
