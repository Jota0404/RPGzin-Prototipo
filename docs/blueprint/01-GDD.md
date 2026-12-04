# RPGzin | Documento de design do jogo

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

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
| DEC-13 | [DECIDIDO] Mana como recurso compartilhado entre habilidades, combinada com ações e recargas seletivas; recuperação controlada, sem espaços de magia. |
| DEC-14 | [DECIDIDO] Três personagens por grupo; catálogo/composição ampliados por DEC-51/52/53. |
| DEC-15 | [DECIDIDO] Movimento, uma ação principal e uma ação bônus compartilhada por turno regular. A iniciativa individual antes escolhida foi substituída por DEC-24; a economia de ações permanece. |
| DEC-16 | [DECIDIDO] Pequena regeneração natural de mana no início do próprio turno regular, inclusive após conjurar; bebidas/preparação fora de combate; vitória não restaura tudo automaticamente. |
| DEC-17 | [DECIDIDO] Habilidades imediatas ou preparadas. Preparar consome ação principal e mana no início válido; conclui no início do próximo turno regular do autor, sem consumir a nova ação principal; uma preparação pendente por autor. |
| DEC-18 | [DECIDIDO] Totens de terra, fogo, água e ar: um ativo por elemento; novo totem substitui o anterior do mesmo elemento. Colocação custa mana e ação bônus; fixos, destrutíveis, com alcance/duração. Pulsos periódicos no início do turno regular do xamã. |
| DEC-19 | [DECIDIDO] Ameaça acumulada; provocação eleva ao topo quando necessário e força o alvo temporariamente. Cura gera ameaça somente sobre PV efetivamente restaurados, excluindo sobrecura. Coeficientes e durações ainda pendentes. |
| DEC-20 | [DECIDIDO] Preparação interrompível, sem reembolso após início válido. Constituição foi adaptada para Vigor (DEC-41/50); demais restrições preservadas. |
| DEC-21 | [DECIDIDO] A zero PV, personagem morto; cura comum não ressuscita. Ressurreição apropriada ou recuperação após derrota total. Wipe retorna ao último checkpoint, preserva encontros concluídos e reinicia os inacabados, sem duplicar recompensas. |
| DEC-22 | [DECIDIDO] Primeira masmorra: Cavernas Ígneas / Ragefire Chasm, do Vanilla original anterior a The Burning Crusade. Patch histórico exato e manifesto de fontes ainda precisam ser fixados. |
| DEC-23 | [DECIDIDO] Áreas ofensivas comuns sem fogo amigo; configurações ampliadas por DEC-51. |
| DEC-24 | [DECIDIDO] Iniciativa sorteada uma vez com atributo, mantida no combate. Aliados consecutivos formam blocos; execução individual, sem planejamento simultâneo automático. Substitui a ordenação individual estrita de DEC-15. |
| DEC-25 | [DECIDIDO] Após cada turno, escolher o próximo elegível do bloco. Um turno regular por personagem por rodada; cada turno termina antes de outro começar. |
| DEC-26 | [DECIDIDO] Prazo para escolher e prazo individual para jogar, configuráveis. Sem escolha confirmada, começa o próximo elegível da fila original. Ao expirar o turno, encerra o restante sem desfazer o executado nem jogar automaticamente pelo personagem. |
| DEC-27 | [DECIDIDO] Mortos saem da fila; uma morte não une blocos durante a rodada. Recalcular os blocos apenas na próxima rodada, sem ressorteio dos sobreviventes. |
| DEC-28 | [DECIDIDO] Controlador humano ou máquina escolhe o próximo inimigo elegível do bloco, respeitando ameaça, provocação e percepção autorizada. |
| DEC-29 | [DECIDIDO] Interface mostra fila/blocos dos participantes conhecidos; não revela inimigos ocultos nem suas ações futuras. |
| DEC-30 | [DECIDIDO] Adiar somente dentro do bloco. Antes de encerrá-lo, o personagem realiza ou perde seu turno; não transfere a vez para depois de um bloco inimigo. |
| DEC-31 | [DECIDIDO] Deslocamento forçado também cancela preparação, sem reembolso da mana gasta. |
| DEC-32 | [DECIDIDO] Na conclusão, alvo morto, fora de alcance ou inválido faz a magia preparada falhar e encerrar, sem redirecionamento/reembolso; nova ação principal preservada. |
| DEC-33 | [DECIDIDO] Novo participante entra no cenário imediatamente, mas recebe primeiro turno regular na próxima rodada; sorteia iniciativa e então integra os blocos. Invocações podem ter regras próprias explícitas. |
| DEC-34 | [DECIDIDO] Desconexão de jogador concede pausa automática limitada para reconexão; retorno ou fim da tolerância retoma os prazos. Não concede controle automático do personagem à máquina. |
| DEC-35 | [DECIDIDO] Cronômetro individual cobra tempo de decisão; pausa durante execução obrigatória, animações e resolução de efeitos e retoma quando o jogador pode agir. |
| DEC-36 | [DECIDIDO] Qualquer aliado indica o próximo personagem elegível; seu jogador aceita para começar. Sem aceite no prazo, aplica a fila original. |
| DEC-37 | [DECIDIDO] Mestre humano segue os mesmos prazos de escolha e execução nos turnos inimigos. Máquina tem limite técnico de processamento separado e não espera o cronômetro humano. |
| DEC-38 | [DECIDIDO] Inimigo visível preparando magia revela habilidade e conclusão prevista. Alvo/área aparecem somente conforme aviso explícito da habilidade; não revela decisões futuras não iniciadas. |
| DEC-39 | [DECIDIDO] Empate no resultado de iniciativa compara atributo de iniciativa; persistindo, sorteio adicional registrado fixa a ordem, sem preferência automática por lado. |
| DEC-40 | [DECIDIDO] Parâmetros iniciais de teste: 10 s para escolha; 60 s por turno; orçamento de pausa de reconexão de 60 s por jogador por combate, compartilhado pelas desconexões repetidas desse jogador e sem renovação. Configuráveis e não validados por playtest. |
| DEC-41 | [DECIDIDO] Atributos Vanilla: Força, Agilidade, Vigor, Intelecto e Espírito. Vigor fundamenta o antigo teste de Constituição; Espírito influencia regeneração. Conversões numéricas pendentes. |
| DEC-42 | [DECIDIDO] Acerto percentual, dano/cura em faixa pequena variável e armadura em redução percentual física. Críticos em efeitos diretos elegíveis, periódicos só por exceção; cura válida sem teste de acerto. |
| DEC-43 | [DECIDIDO] D20 automático em iniciativa/testes, animação curta opcional, sem clique extra. Agilidade fundamenta iniciativa. Testes comparam total com dificuldade, sem 1/20 automáticos. |
| DEC-44 | [DECIDIDO] Diagonal custa como passo reto, sem cortar quinas; alcance pela mesma contagem direta. Movimento divisível, atravessa aliados sem terminar na mesma casa; inimigos bloqueiam. Atores não bloqueiam visão; obstáculos opacos/portas fechadas bloqueiam. |
| DEC-45 | [DECIDIDO] Ação hostil válida ou detecção por hostil iniciam combate; entrar na sala não basta. Preparação hostil inicia combate ao começar. Puxadas ativam vínculos/alertas do encontro, não toda a sala automaticamente. |
| DEC-46 | [DECIDIDO] Parar exploração livre e incluir grupo nas posições reais, sem teleporte. Abertura por habilidade concede primeiro turno excepcional ao iniciador, consumindo ação exigida, sem outro turno regular na rodada. Segunda rodada segue iniciativa normal; detecção não concede prioridade. |
| DEC-47 | [DECIDIDO] Limite de separação fora de combate: aviso e bloqueio do afastamento adicional, permitindo retorno. Prontidão informativa solicitada por jogador, sem bloquear/iniciar combate. Cálculo e distância ainda pendentes. |
| DEC-48 | [DECIDIDO] Interface reduzida na exploração e completa em combate. Visão tática individual opcional na exploração, sem pausa; prévias sem executar habilidades, mesmos cálculos reais e percepção filtrada. Aggro calculável com incertezas explícitas. |
| DEC-49 | [DECIDIDO] Início regular: periódicos devidos e consequências, conclusão válida de preparação, recuperação de mana e recargas. Turno impedido/expirado processa relógios uma vez. Duração comum conta próximos turnos regulares do alvo e expira no fim, sem contar aplicação em turno já em andamento. |
| DEC-50 | [DECIDIDO] Um teste de Vigor por evento real de dano enquanto houver preparação; números visuais não são eventos. Dificuldade min(30,max(10,floor(dano/2))) preservada. Controles/exceções por habilidade pendentes. |
| DEC-51 | [DECIDIDO] Três personagens por grupo; quatro classes/cinco configurações: paladino Protection, xamã Restoration, mago Frost, guerreiro Arms/Protection. Padrão paladino/xamã/mago, pronto e editável. Substitui composição de DEC-14/23. |
| DEC-52 | [DECIDIDO] Oito raças e combinações Vanilla. Facções mistas permitidas por padrão, desativáveis na sala. Sem paladino tauren nem xamã anão. |
| DEC-53 | [DECIDIDO] Kit técnico mínimo por função, sem fixar níveis de desbloqueio final. Catálogo de 32 habilidades no documento 11. Paladino mantém kit Vanilla sem provocação acrescentada. |
| DEC-54 | [DECIDIDO] Básico complementar opcional, no máximo um por turno regular e separado da ação bônus. Botão direito com alvo explícito válido no alcance; sem busca de outro alvo, proximidade automática ou ataque por timeout. Sem básico durante preparação; compatibilidade por habilidade. Golpe Heroico aprimora o básico sem golpe duplicado. |
| DEC-55 | [DECIDIDO] Raiva por básico com dano, dano sofrido e geradores explícitos; gastos não geram de volta automaticamente. Zero ao entrar/sair do combate no laboratório. Batalha/Defesa trocáveis por ação bônus. Defesa bem-sucedida libera um uso de Revanche até fim do próximo turno regular; renova sem acumular. |
| DEC-56 | [DECIDIDO] A sessão usa três personagens. O grupo pode autorizar uma pessoa a controlar mais de um. Se faltar o mestre em uma sessão com mestre, pausar preservando o estado. João aprovou em 03/12/2026. [ADR-0017](adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md) |
| DEC-57 | [DECIDIDO] Vanilla 1.12, Drums of War, é a referência histórica de Cavernas Ígneas. João aprovou em 03/12/2026. [Inventário de fontes](../REFERENCIA-CAVERNAS-IGNEAS.md) |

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

Linhas sem etiqueta [DECIDIDO] são **[PROPOSTA]**. DEC-14/22/23 fixam grupo, classes, configurações e primeira masmorra; Must/Should/Could/Won't não aprovam os itens restantes por associação.

| Item | Recorte sugerido | Prioridade | Justificativa |
| --- | --- | --- | --- |
| Dois modos | [DECIDIDO; DEC-03] Mesmas regras/conteúdo, com mestre ou automático | Must | Pilar da experiência |
| Personagem e preparação | [DECIDIDO; DEC-04/05/07] Identidade, função e progressão persistentes | Must | Continuidade entre sessões |
| IA de masmorra | [DECIDIDO; DEC-06] Etapa exclusiva e aventura sem intervenção de mestre | Must | Centro do produto |
| Grupo-alvo | [DECIDIDO; DEC-51] Três personagens; padrão paladino/xamã/mago | Must | Quatro classes disponíveis, não quatro vagas |
| Fatia vertical | [DECIDIDO; DEC-11] Manter o marco integrado; [PROPOSTA] três personagens, um encontro, UI mínima, rede e um personagem salvo | Must | Descobrir incompatibilidades cedo |
| Classes | [DECIDIDO; DEC-51] Paladino, xamã, mago e guerreiro | Must | Catálogo no documento 11 |
| Especializações | [DECIDIDO; DEC-51] Paladino Protection; xamã Restoration; mago Frost; guerreiro Arms/Protection | Must | Cinco configurações iniciais |
| Raças | [DECIDIDO; DEC-52] Oito raças Vanilla | Must | Matriz no documento 11 |
| Combinações | [DECIDIDO; DEC-52] Combinações Vanilla | Must | Mistura de facção não libera novas combinações |
| Personalização | Nome, retrato e opções visuais limitadas | Must | Identidade persistente com custo contido |
| Masmorra | [DECIDIDO; DEC-10] Uma masmorra Classic completa com estrutura, mobs e chefes da referência escolhida, adaptada a turnos/isometria | Must | Cavernas Ígneas Vanilla escolhida (DEC-22); fontes/patch ainda em E0; entrega incremental sem limitar chefes |
| Progressão | Faixa curta, equipamento e pelo menos uma escolha de melhoria | Must | Validar continuidade sem reproduzir níveis 1 a 60 |
| Combate | Turnos, ameaça, provocação, dano, cura, recargas, controle e recursos | Must | Contratos necessários aos encontros |
| Salvamento | Perfil local e checkpoint, sem conta/nuvem | Must | Reutilização e recuperação com infraestrutura limitada |
| Localização | PT-BR e chaves externalizadas | Must | Evitar acoplamento de texto às regras/widgets |
| Localização adicional | EN | Could | Alvo opcional sem bloquear recorte PT-BR |
| Acessibilidade básica | Fonte ajustável, contraste/foco e sinais além da cor | Must | Legibilidade desde E2 |
| Temporizador de preparação | Tempo configurável | Could | Conveniência; não necessário ao ciclo |
| Saque pessoal | Recompensa pessoal; regra compartilhada posterior | Should | Reduz conflito no teste de progressão |
| Grupo misto de facções | [DECIDIDO; DEC-52] Permitido por padrão, desativável | Must | Cura e suporte entre aliados |
| Companheiros automáticos | Exclusão inicial sob revisão: RISCO-02 | Won't, provisório | Evitar custo de IA aliada até decidir grupo incompleto |
| Outros sistemas | Mundo aberto, economia, leilão, PvP, raides, profissões completas, procedural, temporadas | Won't | Não necessários à primeira masmorra cooperativa |
| Infraestrutura posterior | Contas, nuvem, migração automática de host | Won't | Custo e responsabilidade além do recorte |
| Expansões | Conteúdo posterior ao Classic | Won't | [DECIDIDO; DEC-01] Primeiro ciclo Vanilla |
| Base explorável | DEC-08 / BASE-01 | Could, sem compromisso | Avaliação de produto depois do lobby funcional |

**[PROPOSTA]** Repetir classes para compor o grupo é permitido no recorte. Caçador é próxima adição candidata, não escolha aprovada: ajudante exige IA, comandos e balanceamento específicos. O ranger atual não equivale a Caçador Classic implementado.

### Grupo do MVP [DECIDIDO; DEC-14]

Três personagens no recorte inicial. Não se presume escala automática para outros tamanhos nem IA aliada para preencher ausências. Política de sessão com menos de três personagens, múltiplos personagens por pessoa e composições alternativas continuam pendentes; [ADR-0017](adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md).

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

[DECIDIDO; DEC-15 a DEC-20, DEC-24 a DEC-40] Iniciativa por blocos, economia de ações e relógios seguem o [contrato de combate](09-CONTRATO-COMBATE-E1.md). Mana, recargas e pulsos avançam no início do próprio turno regular, não no fim global da rodada nem pelo tempo real. Durações específicas e distâncias em casas ainda exigem parâmetros. Mana/raiva entram primeiro; outros recursos acompanham suas classes. Cada habilidade informa custo, alcance, alvo, recarga, efeitos, ameaça e interação com visão. Provocação tem condições/duração explícitas. Controle/imunidades são legíveis e não produzem bloqueio permanente não anunciado.

**[PROPOSTA; IA-02/05/06/09/10]** Selecionar dificuldade antes do encontro, sem ajuste oculto de dano/PV/probabilidades no MVP. IA não lê comandos não confirmados nem dados fora da percepção; exceções de chefe são declaradas e sinalizadas. Taxa de vitória e duração são definidas por método e amostra, não inventadas. Simulação não comprova diversão.

## Progressão e modos

**[DECIDIDO; DEC-07]** Evolução continua entre sessões. **[PROPOSTA; PER-01, MVP-02]** Salvar experiência, faixa/nível, desbloqueios, inventário e configurações; recompensas pessoais e faixa curta inicialmente. Morte/wipe e recuperação básica seguem DEC-21. Quantidades recuperadas, ressurreição, fuga e descanso detalhado continuam pendentes e não dependem de ajuste manual de PV pelo mestre.

**[DECIDIDO; DEC-03]** Há condução humana e automática. **[PROPOSTA; SES-01]** Host pode ser jogador no automático; modo com mestre preserva editor/condução manual. Mestre remoto independente do host pode vir depois. Competição mestre x jogadores requer orçamento, restrições e vitória próprios: permissões administrativas ilimitadas não definem disputa equilibrada. Ser narrador ou adversário permanece decisão do idealizador.

## Rastreabilidade e distribuição

Critérios verificáveis estão em [03-ROADMAP.md](03-ROADMAP.md); arquitetura em [02-TDD.md](02-TDD.md). **[PROPOSTA; ARQ-15]** Separar conteúdo e motor desde E1 e avaliar pacote original no MVP. Essa opção não revoga DEC-02 silenciosamente: depende de decisão do idealizador sobre uso literal ou inspiração de design. Riscos e análise especializada estão em [05-REGISTRO-DE-RISCOS.md](05-REGISTRO-DE-RISCOS.md).

## Arquitetura da IA e fidelidade

[08-ARQUITETURA-IA.md](08-ARQUITETURA-IA.md) detalha DEC-10/12 e contratos propostos. A hierarquia e a fidelidade estão decididas; Cavernas Ígneas Vanilla e trio do MVP estão escolhidos (DEC-14/22). Manifesto/fontes/patch exato, valores de combate e técnica individual continuam pendentes. Contrato consolidado em [09-CONTRATO-COMBATE-E1.md](09-CONTRATO-COMBATE-E1.md); prontidão e bloqueios em [10-PRONTIDAO-E-PENDENCIAS.md](10-PRONTIDAO-E-PENDENCIAS.md).


## Contrato ampliado

[Documento 11](11-REGRAS-EXPLORACAO-E-KITS.md) detalha DEC-41 a DEC-55; [documento 12](12-PRIMEIRO-INCREMENTO.md) separa infraestrutura iniciável de parâmetros e contratos ainda impeditivos.
