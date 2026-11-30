# RPGzin | Documento de design do jogo

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Autoridade das decisões

Etiquetas se aplicam a requisitos e afirmações normativas: **[DECIDIDO]** identifica escolha já estabelecida pelo idealizador; **[PROPOSTA]** identifica recomendação sem aprovação. Prioridade MoSCoW não é aprovação. Descrições do protótipo são fatos históricos do documento-base, não requisitos aceitos da nova versão.

### [DECIDIDO] Decisões já estabelecidas pelo idealizador

- Raças, classes e especializações devem partir do Classic; conteúdo de expansões fica para depois.
- Existirão masmorras pré-prontas baseadas nas originais de WoW.
- Existirão modo com mestre e modo cooperativo conduzido pela máquina.
- O personagem ficará salvo no perfil, preservando sua identidade visual e evolução.
- Antes da aventura, será possível escolher uma função compatível com a classe e ajustar habilidades, barra de ações e equipamentos.
- A IA de masmorra deve ser central, equilibrada e agradável, com estágio dedicado de desenvolvimento.
- Haverá progressão entre sessões.
- Uma base explorável entre aventuras permanece em avaliação; não é requisito confirmado.

| ID | Decisão canônica |
| --- | --- |
| DEC-01 | Primeiro item do bloco acima: referência Classic e expansões posteriores |
| DEC-02 | Segundo item: masmorras pré-prontas baseadas nas originais |
| DEC-03 | Terceiro item: dois modos de condução |
| DEC-04 | Quarto item: identidade visual e evolução no perfil |
| DEC-05 | Quinto item: preparação de função e configuração |
| DEC-06 | Sexto item: IA central com estágio dedicado |
| DEC-07 | Sétimo item: progressão entre sessões |
| DEC-08 | Oitavo item: base explorável em avaliação |
| DEC-09 | [DECIDIDO] Manter combate por turnos e apresentação isométrica |
| DEC-10 | [DECIDIDO] Masmorra completa com estrutura, mobs e chefes da referência escolhida, com adaptação tática |
| DEC-11 | [DECIDIDO] Manter a fatia jogável antes do aprofundamento da IA |
| DEC-12 | [DECIDIDO] Organizar o planejamento da IA por hierarquia de responsabilidades |

**[DECIDIDO] DEC-08 é a única definição de situação da base explorável. [PROPOSTA] BASE-01:** decidir somente depois de testar o lobby funcional; avaliar utilidade, custo e impacto no MVP. Os demais documentos referenciam esses IDs, sem criar outra decisão.

## Visão e fronteiras

**[DECIDIDO; DEC-01/03/06]** RPG tático cooperativo de masmorras inspirado em WoW Classic/Vanilla; modo sem mestre como pilar. Projeto entre amigos, sem finalidade comercial por enquanto. A experiência busca coordenação de personagens, encontros com identidade e continuidade entre sessões.

**[DECIDIDO; DEC-09; ADR-0001]** Manter combate por turnos e projeção isométrica. **[PROPOSTA]** Preservar a grade e adaptar regras na base Unity/C#. Regras do protótipo derivadas de SRD serão adaptadas gradualmente; trocar nomes não constitui migração de regras. Não se propõe trocar de motor.

**[DECIDIDO; DEC-01]** Classic/Vanilla significa o jogo original. Não incorpora automaticamente Burning Crusade, expansões seguintes, Season of Discovery ou recursos do WoW moderno. A cobertura do catálogo é incremental.

## Ciclo principal [DECIDIDO; DEC-02 a DEC-07]

1. Abrir o grimório e selecionar ou criar personagem salvo.
2. Hospedar ou entrar em sala e escolher a forma de condução.
3. Selecionar masmorra e preparar o grupo.
4. Escolher função compatível, habilidades, equipamentos e barra.
5. Confirmar preparação, explorar, enfrentar encontros e chefes.
6. Obter progressão entre sessões e reutilizar personagens.

**[PROPOSTA]** A escolha de dificuldade ocorre antes do encontro; prontidão, checkpoints, saque pessoal e parâmetros de recuperação seguem os critérios abaixo. O ciclo não depende de uma base explorável (DEC-08).

## Identidade, função e configuração

| Camada | Exemplo | Natureza e contrato |
| --- | --- | --- |
| Identidade | Orc guerreiro com nome/aparência | [DECIDIDO; DEC-04] Preservada entre sessões |
| Evolução | Experiência, itens e desbloqueios | [DECIDIDO; DEC-07] Trocar função não reinicia evolução |
| Função | Tanque ou causador de dano | [DECIDIDO; DEC-05] Compatível com a classe |
| Configuração | Proteção, espada/escudo e habilidades defensivas | [PROPOSTA; PER-02] Salvar/carregar por função |
| Barra | Ordem de botões e atalhos | [DECIDIDO; DEC-05] Configurável; [PROPOSTA] não executar rotação automaticamente |
| Estado da aventura | PV, recursos, posição e chefes derrotados | [PROPOSTA; ARQ-08/11] Separado da identidade e do conteúdo estático |

**[DECIDIDO; DEC-04/05]** O mesmo orc guerreiro usado como DPS pode entrar como tanque em outra sessão sem perder aparência ou evolução. **[PROPOSTA; REG-01, PER-02/04]** Carregar configuração de Proteção, revisar espada/escudo e habilidades, reorganizar a barra e apontar requisitos ausentes. Selecionar função não concede equipamento nem torna qualquer classe elegível.

### Preparação [PROPOSTA; PER-02 a PER-04, REG-05]

- Trocas de função, talentos e equipamento antes do início; troca durante a masmorra, pontos seguros e custo de reespecialização ficam pendentes.
- Tempo livre até todos confirmarem; temporizador opcional configurável/visível somente se escolhido.
- Mudança após prontidão invalida confirmação. Host revalida propriedade e requisitos e inicia com configuração imutável validada.
- Conjuntos básicos para funções liberadas são recomendação sujeita ao recorte; itens superiores continuam vinculados à evolução.
- Possível normalização de poder é exibida antes de entrar, sem apagar conquistas permanentes.

## Recorte do MVP e priorização

Todas as linhas abaixo são **[PROPOSTA]**, exceto os pilares identificados como [DECIDIDO]. Must/Should/Could/Won't descrevem prioridade sugerida deste ciclo; o idealizador confirma o recorte em E0.

| Item | Recorte sugerido | Prioridade | Justificativa |
| --- | --- | --- | --- |
| Dois modos | [DECIDIDO; DEC-03] Mesmas regras/conteúdo, com mestre ou automático | Must | Pilar da experiência |
| Personagem e preparação | [DECIDIDO; DEC-04/05/07] Identidade, função e progressão persistentes | Must | Continuidade entre sessões |
| IA de masmorra | [DECIDIDO; DEC-06] Etapa exclusiva e aventura sem intervenção de mestre | Must | Centro do produto |
| Grupo-alvo | Cinco personagens, tanque/cura/três DPS; mestre adicional opcional no modo humano | Should | Referência de composição, ainda depende da decisão sobre grupos incompletos |
| Fatia vertical | [DECIDIDO; DEC-11] Manter o marco integrado; [PROPOSTA] três personagens, um encontro, UI mínima, rede e um personagem salvo | Must | Descobrir incompatibilidades cedo |
| Classes | Guerreiro, sacerdote e mago | Should | Cobrir funções com escopo pequeno |
| Especializações | Guerreiro Arms/Protection; sacerdote Holy; mago Frost | Should | Duas funções do guerreiro; quatro árvores no recorte |
| Raças | Humano, orc, morto-vivo | Should | Identidade inicial limitada |
| Combinações | Guerreiro humano/orc/morto-vivo; sacerdote humano/morto-vivo; mago humano/morto-vivo | Should | Recorte da referência Vanilla; não aprova todas as combinações possíveis |
| Personalização | Nome, retrato e opções visuais limitadas | Must | Identidade persistente com custo contido |
| Masmorra | [DECIDIDO; DEC-10] Uma masmorra Classic completa com estrutura, mobs e chefes da referência escolhida, adaptada a turnos/isometria | Must | Referência/versão em E0; entrega incremental até a instância completa, sem limite artificial de dois chefes |
| Progressão | Faixa curta, equipamento e pelo menos uma escolha de melhoria | Must | Validar continuidade sem reproduzir níveis 1 a 60 |
| Combate | Turnos, ameaça, provocação, dano, cura, recargas, controle e recursos | Must | Contratos necessários aos encontros |
| Salvamento | Perfil local e checkpoint, sem conta/nuvem | Must | Reutilização e recuperação com infraestrutura limitada |
| Localização | PT-BR e chaves externalizadas | Must | Evitar acoplamento de texto às regras/widgets |
| Localização adicional | EN | Could | Alvo opcional sem bloquear recorte PT-BR |
| Acessibilidade básica | Fonte ajustável, contraste/foco e sinais além da cor | Must | Legibilidade desde E2 |
| Temporizador de preparação | Tempo configurável | Could | Conveniência; não necessário ao ciclo |
| Saque pessoal | Recompensa pessoal; regra compartilhada posterior | Should | Reduz conflito no teste de progressão |
| Grupo misto de facções | Aliança/Horda juntos; restrições raça/classe selecionadas | Could | Facilita reunir amigos; decisão em E0 |
| Companheiros automáticos | Exclusão inicial sob revisão: RISCO-02 | Won't, provisório | Evitar custo de IA aliada até decidir grupo incompleto |
| Outros sistemas | Mundo aberto, economia, leilão, PvP, raides, profissões completas, procedural, temporadas | Won't | Não necessários à primeira masmorra cooperativa |
| Infraestrutura posterior | Contas, nuvem, migração automática de host | Won't | Custo e responsabilidade além do recorte |
| Expansões | Conteúdo posterior ao Classic | Won't | [DECIDIDO; DEC-01] Primeiro ciclo Vanilla |
| Base explorável | DEC-08 / BASE-01 | Could, sem compromisso | Avaliação de produto depois do lobby funcional |

**[PROPOSTA]** Repetir classes para compor o grupo é permitido no recorte. Caçador é próxima adição candidata, não escolha aprovada: ajudante exige IA, comandos e balanceamento específicos. O ranger atual não equivale a Caçador Classic implementado.

### Grupo incompleto: decisão pendente [PROPOSTA; RISCO-02]

Cinco personagens com um por pessoa e sem aliados automáticos exigem cinco pessoas presentes. Dispensar mestre não resolve ausência de participantes. Não há opção escolhida:

| Opção | Benefício | Custo/risco |
| --- | --- | --- |
| Uma pessoa controla mais de um personagem | Preserva composição sem IA aliada | Mais carga cognitiva, múltipla propriedade/turnos e UI |
| Grupos de três a cinco com escala | Menor dependência de agenda | Mais combinações, calibração e cuidado com mecânicas obrigatórias |
| Companheiros controlados pela IA | Completa função ausente | Novo escopo de IA aliada, configuração e avaliação de justiça |

Escolha pelo idealizador em E0, registrada em ADR-0017; isso pode alterar grupo-alvo e exclusões do MVP.

## Catálogo Classic de referência [DECIDIDO; DEC-01]

Raças: humanos, anões, gnomos, elfos noturnos, orcs, trolls, taurens e mortos-vivos. O elfo genérico existente não é uma entrega pronta de elfo noturno. Identidade, arte e regras continuam exigindo adaptação.

| Classe | Árvores de referência |
| --- | --- |
| Guerreiro | Arms, Fury, Protection |
| Mago | Arcane, Fire, Frost |
| Sacerdote | Discipline, Holy, Shadow |
| Ladino | Assassination, Combat, Subtlety |
| Caçador | Beast Mastery, Marksmanship, Survival |
| Bruxo | Affliction, Demonology, Destruction |
| Druida | Balance, Feral, Restoration |
| Paladino | Holy, Protection, Retribution |
| Xamã | Elemental, Enhancement, Restoration |

**[PROPOSTA]** Usar estes nomes ingleses como rótulos provisórios das árvores em todos os documentos até padronizar tradução PT-BR (07-GLOSSARIO). Árvores de talentos e função não são equivalentes; Feral pode sustentar configurações distintas. Não se promete reproduzir todos os talentos ou o equilíbrio original.

## Regras de design [PROPOSTA; REG-01 a REG-05]

Tanque administra ameaça/proteção; curador escolhe recuperação/prevenção; DPS combina dano, controle, interrupção e sobrevivência. Cada função precisa ter efeito verificável, sem exigir igualdade numérica de contribuição. Chefes devem exigir colaboração além de PV maior.

Com turnos definidos por DEC-09, propõe-se: recargas/efeitos por rodada, convenção única de aplicação/expiração e distâncias em casas. Mana/raiva entram primeiro; outros recursos acompanham suas classes. Cada habilidade informa custo, alcance, alvo, recarga, efeitos, ameaça e interação com visão. Provocação tem condições/duração explícitas. Controle/imunidades são legíveis e não produzem bloqueio permanente não anunciado.

**[PROPOSTA; IA-02/05/06/09/10]** Selecionar dificuldade antes do encontro, sem ajuste oculto de dano/PV/probabilidades no MVP. IA não lê comandos não confirmados nem dados fora da percepção; exceções de chefe são declaradas e sinalizadas. Taxa de vitória e duração são definidas por método e amostra, não inventadas. Simulação não comprova diversão.

## Progressão e modos

**[DECIDIDO; DEC-07]** Evolução continua entre sessões. **[PROPOSTA; PER-01, MVP-02]** Salvar experiência, faixa/nível, desbloqueios, inventário e configurações; recompensas pessoais e faixa curta inicialmente. Regras de derrota, descanso/recursos, fuga e reinício são fechadas em E0 e não dependem de ajuste manual de PV pelo mestre.

**[DECIDIDO; DEC-03]** Há condução humana e automática. **[PROPOSTA; SES-01]** Host pode ser jogador no automático; modo com mestre preserva editor/condução manual. Mestre remoto independente do host pode vir depois. Competição mestre x jogadores requer orçamento, restrições e vitória próprios: permissões administrativas ilimitadas não definem disputa equilibrada. Ser narrador ou adversário permanece decisão do idealizador.

## Rastreabilidade e distribuição

Critérios verificáveis estão em [03-ROADMAP.md](03-ROADMAP.md); arquitetura em [02-TDD.md](02-TDD.md). **[PROPOSTA; ARQ-15]** Separar conteúdo e motor desde E1 e avaliar pacote original no MVP. Essa opção não revoga DEC-02 silenciosamente: depende de decisão do idealizador sobre uso literal ou inspiração de design. Riscos e análise especializada estão em [05-REGISTRO-DE-RISCOS.md](05-REGISTRO-DE-RISCOS.md).

## Arquitetura da IA e fidelidade

[08-ARQUITETURA-IA.md](08-ARQUITETURA-IA.md) detalha DEC-10/12 e contratos propostos. A hierarquia e a fidelidade estão decididas; a escolha de masmorra/versão, valores de combate, técnica individual e tamanho de grupo continuam pendentes.
