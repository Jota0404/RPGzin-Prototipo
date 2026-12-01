# RPGzin | Prontidão e pendências para desenvolvimento

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Diagnóstico documental

Pilares, hierarquia da IA, trio inicial, primeira masmorra e contrato de iniciativa/recursos estão decididos. Esta revisão consolida o design; não fecha E0, não comprova implementação e não atribui porcentagem sem evidência. O histórico do protótipo no TDD não foi reauditado nesta atualização.

| Estágio | Entrega planejada | Situação demonstrável nesta revisão |
| --- | --- | --- |
| E0 — alinhamento e linha de base | Decisões, parâmetros, responsáveis e referência | Decisões ampliadas; manifesto, parâmetros e responsáveis ainda pendentes |
| E1 — núcleo de regras | Catálogo, recursos, ações, turnos e eventos verificáveis | Contrato definido parcialmente; nenhuma implementação nova aceita |
| E2 — personagens e preparação | Perfil persistente e configurações | Planejado; sem aceite novo |
| E3 — sessão e autoridade | Papéis, capacidade, rede e reconexão | Política de pausa definida; viabilidade técnica pendente |
| VS — encontro integrado mínimo | Três personagens, perfil, IA básica, UI/rede e dois modos | Planejado antes do aprofundamento E4 |
| E4 — IA dedicada | Diretor, encontro, chefe, ator e laboratório headless | Hierarquia escolhida; técnicas individuais e aceite pendentes |
| E5 — masmorra completa | Cavernas Ígneas e integração aprofundada | Referência escolhida; conteúdo/manifesto ainda não entregues |
| E6 — MVP validado | Sessões reais Mac/Windows, progressão e playtest | Sem validação do novo combate |
| E7/E8 — catálogo e expansões | Pacotes incrementais e opcionais | Posteriores ao MVP |

E4 mantém estágio exclusivo. Planejar sua arquitetura primeiro não dispensa E1 nem a fatia VS; visual final não bloqueia o laboratório. Estado de execução por critério pertence ao tracker, não a esta tabela de diagnóstico documental.

## Pendências sem reabrir decisões fechadas

| ID | Falta definir/verificar | Bloqueia | Ação e responsável |
| --- | --- | --- | --- |
| PEND-01 | Raças, combinações, facções, faixa/nível e kit mínimo das três classes; equipamentos e consumíveis | Catálogo jogável E1 / preparação E2 | Idealizador + regras; propor recorte sem repetir o questionário de iniciativa |
| PEND-02 | Atributos, sorteio de iniciativa, acerto, defesa, dano, cura, movimento, diagonal, alcance, visão e ocupação | Encontro verificável E1 | Regras especifica tabela de resolução e fixtures; números não viram balanceamento aprovado por conveniência |
| PEND-03 | Custos, regeneração, recargas seletivas, ameaça/taunt e parâmetros dos totens | Recursos/combate E1 e equilíbrio E5 | Regras propõe dados experimentais versionados e critérios de avaliação |
| PEND-04 | Ordem dos eventos de início, turno perdido por prazo/controle, durações autor/alvo, múltiplos danos e preparação | Agendador definitivo E1 | Engenharia/regras propõe tabela de transições compatível com os relógios aceitos; idealizador decide consequências de produto |
| PEND-05 | Entrada tardia antes da primeira ativação, saída/retorno de participantes, invocações e visibilidade filtrada dos blocos | E1/E3 | Especificar vida útil e informação autorizada sem turno extra nem vazamento |
| PEND-06 | Ressurreição, recuperação de recursos, fuga e estado de totens/efeitos no wipe | Derrota/retomada E1/E3/E5 | Regras + persistência, preservando encontros concluídos e deduplicação |
| PEND-07 | Comandos na borda do prazo, pausa sobreposta, autenticação, retorno e perda do host; suporte real SDK | Robustez E3 | Rede verifica versões e escreve cenários; 60 s de pausa não é garantia técnica de reconexão |
| PEND-08 | Manifesto completo de Cavernas Ígneas, patch/fontes e adaptações topológicas/de mecânicas | CON-06 e conteúdo E5 | Conteúdo pesquisa fonte original e registra divergências; nenhum inventário validado nesta revisão |
| PEND-09 | Técnica individual de IA, dados de percepção, contratos implementáveis e métricas PARAM-01/02/03 | Aprofundamento E4 | Regras/IA detalha proposta existente em ADR-0006 sem presumir aprovação de pesos/HSM/utility |
| PEND-10 | Responsáveis, referência técnica atual, CI, plataformas mínimas e demais PARAM; política de faltas e de mestre | Encerramento E0 / aceite de marcos | Equipe registra decisões/evidências; não marcar critérios concluídos por aprovação do design |

## Próximo incremento recomendado [PROPOSTA]

Preparar E1-A: estado/recursos, comando validado, início atômico de habilidade e eventos, com fixture mínima explicitamente experimental. Pode avançar em partes independentes enquanto PEND-01 a PEND-04 são fechadas; o encontro completo e o agendador definitivo dependem delas. Não começar por IA completa nem migração visual abrangente.

Antes de iniciar cada tarefa: cumprir DoR, registrar critério e responsável no tracker; antes de concluir: evidência e DoD. Não há código/build/teste funcional novo nesta revisão documental.
