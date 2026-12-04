# RPGzin | Plano de testes

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Estratégia [PROPOSTA]

Pirâmide: base com testes unitários rápidos do núcleo; meio com simulação headless, persistência e integração/rede; topo com execução manual e playtest. A aprovação de um nível não substitui o seguinte. **Simulação não comprova diversão.** [DECIDIDO; DEC-11] A fatia jogável integrada é mantida antes do aprofundamento da IA. Ferramentas e provedores de CI são [A DEFINIR]. Ninguém é nomeado sem confirmação; os papéis abaixo recebem nomes no tracker.

| Nível | O que verificar | Quem executa | Quando | Evidência |
| --- | --- | --- | --- | --- |
| Unitário do núcleo | Compatibilidade, turno, recurso, efeitos, ameaça, controle, percepção e redução de eventos | Autor da mudança + CI; revisor técnico | A cada commit/PR | Relatório de testes, código/conteúdo e IDs cobertos |
| Simulação headless | Cenários, comportamento adverso, replay, terminação e benchmark | Regras/IA + CI | Suíte curta a cada commit/PR; matriz ampliada noturna e por marco | Semente, configuração, hashes, métricas, logs e relatório |
| Persistência/integração | Configurações, arquivos corrompidos, journal de recompensa e migrações | Rede/persistência + CI | A cada commit/PR da área e por marco | Fixtures, fault points, resultado de recuperação |
| Rede/integração | Permissões, capacidade, snapshots, entrada, reconexão e transporte real | Rede/persistência + CI quando disponível | Adaptadores em cada commit/PR; serviços reais conforme credenciais/custo aprovados e por marco | IDs de sessão, mensagens filtradas, RTT e resultado |
| Manual multiplataforma | UI, foco, fonte, sinais, instalação e jornada | Interface/arte + playtest | VS e E2/E3/E5/E6; regressões após mudanças relevantes | Roteiro e versão executados em Mac/Windows |
| Playtest humano | Leitura de função/chefe, justiça, diversão e composição | Playtest + idealizador | VS inicial; E5 no conteúdo real; E6 com ao menos duas rodadas; por pacote | Formulário estruturado, incidentes e ações |

## Mapa de cobertura por nível [PROPOSTA]

| Nível | IDs de critério |
| --- | --- |
| Núcleo/unitário | REG-01 a REG-05; IA-02/04/05/06; ARQ-03/05/06/07/08 |
| Simulação/benchmark | REG-04; IA-01 a IA-09 e IA-11; CON-03; REQ-NF-01 |
| Persistência/entrada | PER-01; ARQ-09/10/11/12; IA-07; MVP-02 |
| Integração/rede | SES-01 a SES-06; ARQ-01/02/10/13; OBS-02; VS-01/02; MVP-01/03; REQ-NF-02 |
| Manual/UI/plataformas | PER-02/03/04; ARQ-04; LOC-01/02; ACC-01/02; CON-01/02; REQ-NF-03/04/05 |
| Playtest | IA-10; OBS-03; VS-03; MVP-01/04; CON-04/05; BASE-01 |
| Revisão documental/infra | E0-01/02/03; ARQ-14/15; CI-01; OBS-01; RACI/DoR/DoD |

## Laboratório e conteúdo real [PROPOSTA]

E1 usa encontro sintético para oráculos de regras; VS compõe UI/rede/perfil com IA simples. E4 usa mapas controlados e cenários de corpo a corpo, distância, conjurador, parede/corredor, ausência de caminho/alvo, provocação, controle, chefe e derrota. N sementes e limites seguem PARAM-01/02/03. Não completar um cenário dentro do watchdog é falha, não vitória/derrota normal.

E5 repete contratos na masmorra real por CON-03 e executa IA-09 com matriz suportada; não herda automaticamente números de laboratório. E6 usa IA-10 para leitura e diversão, incluindo jogadores menos familiarizados e funções diferentes conforme PARAM-05. Amostra limitada é registrada, não generalizada.

## Fixtures mínimas [PROPOSTA]

- Configuração válida/inválida de guerreiro DPS/tanque, classe incompatível e requisitos de equipamento.
- Dano, cura, recurso insuficiente, expiração, múltiplos efeitos e desempate de ameaça/ordem.
- Provocação obrigatória versus exceção declarada de chefe; evento oculto com percepção inalterada.
- Obstáculo fechado, canto, destino ocupado, corredor bloqueado, sem alvo e retorno à área.
- Chefe com sinal e resposta legal na ordem de turnos; interrupção e transição de fase.
- Ação inválida de IA com fallback e limite de tentativas; zero avanço de estado indevido.
- Host-jogador tentando editar mapa/comandar monstro; cliente controlando ator alheio; snapshots sem dados ocultos.
- Capacidade N/excedente, desconexão em cada fase e retorno indevido com apenas GUID copiado.
- Arquivo truncado, checksum errado, versão futura, migrações e falha em cada ponto de gravação.
- Recompensa repetida, reinício/fuga, interrupção entre intenção/inventário/commit e retomada.
- Replay Mac/Windows com mesmos dados/algoritmo, ordenação e resultados resolvidos.
- UI com fonte maior, teclado/foco, contraste medido, sem cor e expansão de texto.

## Fidelidade e hierarquia [PROPOSTA]

ARQ-16 exige testes por responsabilidade de diretor/encontro/chefe/ator; políticas e scripts só emitem intenções. CON-06 fixa referência/patch/fontes. CON-07 compara grafo de conexões e IDs do manifesto com estrutura, mobs e chefes implementados. CON-08 audita eventos para impedir população ou layout adaptativos não previstos. Trechos/chefes de laboratório são marcos intermediários, não aceite da masmorra completa.

## Metas, execução e registro [PROPOSTA]

O roadmap contém método/responsável/estágio de cada critério; PARAM-01 a PARAM-10 ficam [definir em E0]. Taxas de vitória, duração, FPS e percentis não são fixados por este plano. O executor registra condição, valor medido, limite aprovado, resultado e versão; falta de limite não permite marcar concluído.

Template de execução: testRunId, criterionId, buildVersion/commit, contentVersion/hash, sistema/arquitetura, hardware, modo/papéis, parâmetros, semente quando aplicável, passos/comandos, resultado esperado/observado, anexos e responsável [definir]. Armazenar artefatos em destino de CI/controle de trabalho [A DEFINIR] ligado ao tracker. Tokens e dados pessoais não entram em anexos compartilhados.

## CI e promoção [PROPOSTA; CI-01]

Cada commit/PR proposto executa build/testes do núcleo e builds do projeto Mac/Windows com ferramentas [A DEFINIR]. Escolher runners, licença Unity, caches e credenciais em E0; se inviável, registrar bloqueio e nova decisão de estratégia antes de declarar integração autorizada. Suítes que requerem serviços reais têm custo/credenciais controlados e cobertura explícita por marco. Nenhuma falha é omitida por não caber no runner.

O [guia de contribuição](06-GUIA-DE-CONTRIBUICAO.md#definition-of-done--dod-proposta) exige evidências técnicas e testes automatizados pertinentes para concluir o bloco. Registrar revisão, playtest e outras verificações humanas pendentes na rodada de teste de polimento. Ao registrar evidência de plataforma, distinguir compilação cruzada e execução no sistema-alvo.

## Suíte do contrato consolidado [PROPOSTA; sem execução nesta revisão]

| Cenário | Oráculo esperado | Critério/etapa |
| --- | --- | --- |
| Sorteio e empate | Mesma semente/regras reproduzem fila; atributo e sorteio adicional resolvem empate sem preferência por lado | REG-06 / E1 |
| Escolha dentro de bloco | Apenas elegíveis escolhem; turno completo individual, sem duplicação ou adiamento para fora | REG-06 / E1 |
| Morte separando aliados | Remove morto sem juntar blocos; nova rodada recalcula sem ressorteio geral | REG-06 / E1 |
| Entrada tardia | Entra no cenário, sem turno até a próxima rodada; sem ativação retroativa | REG-06 / E1 |
| Troca de ordem entre rodadas | Nenhuma regeneração/recarga/pulso extra; medir intervalo de preparação e expiração | REG-06/07 / E1 |
| Preparação e interrupção | Gasto único no início válido; Constituição por dano, movimento voluntário/forçado e controle compatível; sem reembolso após cancelamento | REG-07 / E1 |
| Alvo inválido na conclusão | Falha e encerra sem redirecionar; ação principal do novo turno disponível | REG-07 / E1 |
| Totens | Um por elemento; substituição, ação bônus compartilhada, alcance/destruição e pulsos no turno do xamã | REG-07 / E1 |
| Ameaça e cura | Sobrecura não gera ameaça; provocação restringe alvo; desempate por menor PV não contorna contrato | REG-03 / E1 |
| Morte e wipe | Zero PV não aceita cura comum como ressurreição; preserva concluídos, reinicia inacabados e não duplica recompensa | REG-08 / E1; integração E3/E5 |
| Escolha e expiração | Indicação/aceite; sem escolha, fila original; expiração termina restante sem desfazer ação executada ou gerar ataque automático | SES-07 / E3 |
| Tempo sem decisão | Animação/execução obrigatória não consome prazo nem produz recursos; relógio injetável permite fronteiras exatas | SES-07 / E3 |
| Reconexões repetidas | Saldo 60 s por jogador/combate não renova; retorno retoma com propriedade validada; pausas sobrepostas seguem especificação fechada | SES-04/05/07 / E3 |
| Informações ocultas | Fila/blocos não denunciam ocultos; conjuração revela apenas habilidade, conclusão e avisos previstos | SES-07 / E3; IA-05 / E4 |
| Mestre e máquina | Mestre usa prazos humanos iguais; máquina usa orçamento técnico, respeita percepção/ameaça e não assume jogador desconectado | SES-07 / E3; IA-02/11 / E4 |

PEND-04/05/07 exigem especificação das fronteiras antes de converter cenários em resultados esperados completos. Fixtures numéricas são dados de teste, não valores oficiais de habilidades. Em VS/E6, medir espera, estouros de prazo, clareza, concentração de ataques e relevância das funções; não adotar as estimativas de tempo ou limites de aprovação do texto do Claude como medições.


## Regressões da revisão 2.5 [PROPOSTA; não executadas]

| Caso | Oráculo | Critério relacionado |
| --- | --- | --- |
| Oito raças/quatro classes | Aceitar matriz Vanilla e rejeitar paladino tauren/xamã anão; grupo misto ativo por padrão | REG-01; PER-02 |
| Abertura por skill/detecção | Consumo único, sem turno duplicado; ordem normal na segunda rodada; detecção sem prioridade | REG-06; SES-07 |
| Básico/raiva | Uma oportunidade; alvo explícito; sem golpe por timeout, sem básico extra por skill/alvo; Golpe Heroico não duplica | REG-02/07 |
| Posturas/Revanche | Troca usa bônus; requisitos respeitados; defesa libera um uso, renovação sem acumular | REG-03/07 |
| Relógios | Periódicos antes da preparação, um teste por dano, expiração no fim do turno alvo, sem duplicar início | REG-02/07 |
| Prontidão/visão tática | Não pausa/inicia/bloqueia combate; prévia não executa ação nem revela ocultos | PER-03; SES-07; IA-05 |
| Recursos e comandos | Gasto atômico, rejeição sem mutação e reenvio idempotente; fixtures aritméticas do documento 12 | REG-02; ARQ-08 |

Antes de completar oráculos, fechar as fronteiras indicadas em 12-PRIMEIRO-INCREMENTO.md. As fixtures não são parâmetros balanceados das 32 habilidades.
