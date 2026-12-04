# RPGzin | Guia de contribuição

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Decisões e responsabilidades [PROPOSTA]

Preservar DEC-01 a DEC-12; mudança de pilar pede decisão explícita do idealizador. Recomendações e ADRs Proposto não autorizam implementação como escolha aprovada. RACI e tamanho relativo estão no roadmap; nomes e estimativas refinadas são preenchidos no tracker antes de iniciar.

## Estados oficiais do trabalho

| Estado | Definição |
| --- | --- |
| proposto | Registrado para avaliação, sem aprovação para iniciar nem evidência de aceite |
| pronto para iniciar | Escopo priorizado e DoR satisfeito |
| em desenvolvimento | Implementação iniciada pelo responsável |
| em validação | Implementação em verificação dos critérios técnicos |
| concluído | Critérios técnicos verificados e evidências registradas, com ressalva de teste de polimento quando houver validação humana pendente |
| bloqueado | Impedimento registrado impede avançar; causa e condição de desbloqueio identificadas |

**[PROPOSTA]** Usar apenas esses estados para tarefas. ADR tem ciclo próprio Proposto/Aceito/Substituído; rótulo DECIDIDO/PROPOSTA é autoridade de produto, não status de tarefa. Pendência, fase do jogo e estado transacional não são estados do tracker. Status vivo fica no tracker/ferramenta escolhida, não no roadmap.

## Definition of Ready — DoR [PROPOSTA]

Uma subentrega entra em pronto para iniciar somente com ID, critério verificável, método/limite de aceite definido quando necessário, dependências resolvidas, responsável nomeado e estimativa. ADR que afeta a implementação precisa de decisão ou escopo explícito de investigação, com saída verificável. Para GG, decompor antes de executar.

## Definition of Done — DoD [PROPOSTA]

Com os critérios técnicos atendidos, registrar o bloco como concluído, com a revisão de código ou conteúdo, as evidências, os testes automatizados pertinentes e a documentação atualizada. Implementação incompleta, falha conhecida ou verificação técnica faltante permanece registrada no estado aplicável. Registrar exceção quando um teste for inaplicável.

**[DECIDIDO]** Validação humana pendente entra na rodada posterior de **teste de polimento**. Isso inclui aceite humano, revisão por pares pendente, conferência manual da interface e playtest. Registrar **concluído** com a ressalva **teste de polimento pendente**, indicar o que precisa ser exercitado e seguir para o próximo bloco autorizado. Registrar o resultado quando a rodada acontecer. Reabrir o bloco se ela revelar um defeito.

Um componente aceito e uma integração posterior são entregas distintas somente quando têm critérios diferentes. Não repetir contagem do mesmo trabalho em E1/E2/VS/E6. Métricas de avanço usam itens mutuamente exclusivos e pesos acordados após decomposição; alterações de escopo alteram o denominador de forma registrada. Nenhuma porcentagem global é calculada antes disso.

## Formulário de sugestão

- **ID / autor / data:** [definir]
- **Problema ou oportunidade:** [definir]
- **Comportamento proposto e exemplo de uso:** [definir]
- **Etiqueta:** [DECIDIDO] existente por referência ou [PROPOSTA] nova.
- **Estágio afetado / requisitos relacionados:** [definir]
- **Entra no MVP ou depois? Por quê? MoSCoW:** [definir]
- **Dependências e impacto em regras, IA, rede, dados ou arte:** [definir]
- **Critério verificável, método, limite e fonte de evidência:** [definir]
- **Riscos e alternativa mais simples:** [definir]
- **ADR novo/alterado:** [definir]
- **Decisão da equipe/idealizador, responsável e estimativa:** [definir]

## Revisão e integração [PROPOSTA; ARQ-14, CI-01]

Preferir branches curtas com revisão por pares e integração frequente. CI de núcleo e builds Mac/Windows a cada commit/PR, ferramentas [A DEFINIR], deve fornecer relatórios e bloquear integração quando checagens pertinentes falharem. Execução em sistema-alvo é evidência diferente de compilação. Não presumir CI existente.

[PROPOSTA; ARQ-14] Preservar mudanças em andamento; inspecionar e preservar conteúdo útil de Assets/_Recovery antes de qualquer proposta de remoção.

## Primeira revisão em grupo

1. [DECIDIDO; DEC-09] Turnos e isometria confirmados; fechar os contratos de ação, recarga e efeitos antes de ampliar habilidades (ADR-0001).
2. Confirmar tamanho do grupo, classes/raças/árvores e alternativa para grupo incompleto (ADR-0017).
3. Escolher masmorra e versão de referência (CON-06); estrutura, mobs e chefes completos já estão definidos por DEC-10. Fixar duração-alvo, dificuldade e composição sem reduzir o elenco por suposição.
4. Definir mestre narrador, adversário com orçamento ou modos distintos.
5. Confirmar configuração livre na preparação, itens básicos, facções mistas, temporizador e trocas internas.
6. Definir derrota, recursos, checkpoints, progressão, política de saque e eventual normalização.
7. Distribuir responsáveis, revisar RACI e refinar P/M/G/GG sem converter em datas.
8. Referenciar DEC-08/BASE-01 para avaliação da base explorável.
9. Decidir tecnologia UI e política de migração antes de E2.
10. Fixar PARAM-01 a PARAM-10, investigar SDK/CI/licenças e decidir conteúdo literal/original e revisão jurídica.

## Fontes dos indicadores [PROPOSTA]

| Indicador | Fonte de dados | Critérios |
| --- | --- | --- |
| Entrega por estágio | Itens aceitos/evidência no tracker; sem duplicar pesos de requisitos e componentes | DoD, E0-01 |
| Bloqueios | Campo impedimento com responsável e condição de saída | DoR/DoD |
| IA | Logs de decisão/rejeição, watchdog, simulador, benchmark e replay | OBS-01, IA-01 a IA-11 |
| Sessão | Eventos de início/fim/desconexão/retorno e medições de transporte | OBS-02, SES-04/05, REQ-NF-02 |
| Progressão | Journal de recompensa, validação/checksum e fixtures de salvamento | ARQ-09/11, MVP-02 |
| Experiência humana | Formulários por sessão/função e incidentes correlacionados | IA-10, OBS-03 |

Dados privados e informação oculta de combate não são publicados na interface nem em evidência compartilhada sem filtragem. Fonte ausente significa indicador indisponível, não valor zero.
