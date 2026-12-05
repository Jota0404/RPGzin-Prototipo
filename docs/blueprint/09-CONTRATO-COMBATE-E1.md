# RPGzin | Contrato de combate para E1

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Autoridade e situação

**[DECIDIDO]** Consolidação das respostas expressas do idealizador nesta conversa; IDs canônicos no GDD, DEC-13 a DEC-55. Aprovação de design não comprova implementação, equilíbrio nem término de E0. O novo combate por blocos substitui somente a ordenação individual estrita anterior; mantém economia de ações e demais regras aprovadas.

Propostas externas só podem complementar lacunas. Qualquer proposta do Claude que contradiga decisões expressamente aprovadas é descartada. Intenções inimigas totalmente reveladas, tokens de reação, velocidade por habilidade e execução simultânea automática não foram aprovados. Os números do encontro do Claude não são dados oficiais do projeto.

## Recorte e referência [DEC-14/22/23]

- Três personagens por grupo; catálogo de paladino Protection, xamã Restoration, mago Frost e guerreiro Arms/Protection. Padrão paladino/xamã/mago (DEC-51).
- Primeira masmorra: Cavernas Ígneas / Ragefire Chasm, Vanilla original pré-The Burning Crusade, com estrutura, mobs e chefes completos adaptados à grade e aos turnos.
- Classic Era pode auxiliar pesquisa; não equivale à escolha de um patch histórico exato. Manifesto de fontes, divergências e versão ainda não foi validado. Não há inventário de mobs/chefes declarado pronto.
- Oito raças/combinações Vanilla, facções mistas por padrão e catálogo de 32 habilidades escolhidos; níveis finais, itens e valores ainda pendentes. Área ofensiva comum atinge inimigos, sem fogo amigo.

## Iniciativa, blocos e rodada [DEC-24/25/27/28/30/33/39]

1. No início do combate, sortear iniciativa com atributo. Maior resultado joga antes; empate compara atributo e depois sorteio adicional registrado. A fila dos sobreviventes permanece durante o combate.
2. Participantes aliados consecutivos formam blocos. Não é uma fase única de todos os jogadores nem planejamento simultâneo de comandos.
3. No bloco de jogadores, escolher um personagem elegível. Qualquer aliado indica; o dono aceita. Ele completa seu turno antes de outro começar.
4. Após o turno, escolher o próximo entre os que ainda não jogaram no bloco. Cada personagem recebe apenas um turno regular por rodada. Não pode adiar para depois de um bloco inimigo.
5. No bloco inimigo, mestre ou máquina escolhe o próximo elegível, respeitando as regras e a percepção autorizada. Escolher a ordem não permite ignorar ameaça/provocação.
6. Morte remove o participante da fila, mas não une blocos nesta rodada. Recalcular blocos na próxima rodada, sem ressorteio geral. Todos os aliados podem ficar juntos se a iniciativa assim resultar; ataques concentrados continuam possíveis e exigem playtest.
7. Novo participante entra no cenário imediatamente, porém recebe o primeiro turno regular apenas na próxima rodada, quando sua iniciativa é sorteada e ele integra os blocos. Invocações podem ter regras próprias explícitas; não há regra genérica de turno gratuito aprovada.

Exemplo: guerreiro e xamã / inimigo A / mago / inimigo B. A ordem guerreiro-xamã pode ser invertida; o mago não atravessa o inimigo A para entrar no primeiro bloco.

## Economia e relógio de jogo [DEC-15/16/17/18]

- Turno regular: movimento, uma ação principal e uma ação bônus compartilhada pelas habilidades que a utilizam. Totem usa ação bônus; não permite colocar quatro livremente no mesmo turno.
- Mana natural, avanço de recargas e pulsos periódicos dos totens acontecem no início do próprio turno regular. Ações extras não avançam esses relógios.
- O autor de magia preparada conclui no início do seu próximo turno regular, sem gastar a nova ação principal. Trocar a ordem dentro do bloco não cria turnos extras.
- A duração não avança enquanto alguém pensa, confirma ordem, assiste animação ou reconecta. O cronômetro real limita decisões e não mede tempo ficcional.
- Ordem macro: periódicos e consequências, conclusão válida, mana/recargas (DEC-49). Ordem fina concorrente ainda precisa de contrato técnico. Variação do intervalo entre turnos ao trocar a ordem exige testes, sem deslocar silenciosamente efeitos para o fim global da rodada.
- Turno perdido processa relógios uma vez; duração comum expira no fim dos próximos turnos regulares do alvo (DEC-49). Entrada tardia e fronteiras ainda exigem tabela.

## Mana e preparação [DEC-13/16/17/20/31/32]

Mana é recurso compartilhado entre habilidades, sem espaços de magia. Ações e recargas seletivas limitam uso; valores e lista de habilidades estão pendentes. Regeneração natural pequena ocorre inclusive ao conjurar. Bebidas/preparação são fora de combate; vencer não restaura automaticamente todos os recursos.

Habilidade imediata resolve no turno. Preparada gasta mana e ação principal no início válido, mantém no máximo uma preparação por autor e tenta concluir no início do próximo turno regular. O novo turno mantém sua ação principal.

Preparação cancela por movimento voluntário após iniciar, deslocamento forçado, morte e interrupção/controle compatíveis. Pode mover antes de começar. Dano exige teste de Vigor; a fórmula escolhida para a dificuldade é `min(30, max(10, floor(danoRecebido / 2)))`, uma adaptação tática, não uma regra de WoW. D20 + bônus derivado de Vigor contra dificuldade, sem 1/20 automáticos; um teste por evento real de dano enquanto prepara (DEC-43/50). Conversão do bônus e controles compatíveis pendentes.

Ao concluir, revalidar vida do alvo, alcance e requisitos da habilidade. Alvo inválido faz falhar e encerrar, sem redirecionamento e sem reembolso de mana. Não gasta a nova ação principal. Entrada inválida antes de iniciar deve ser distinguida de uma magia validamente iniciada e depois interrompida.

Essa concentração pertence à preparação pendente; não torna totens ou buffs já aplicados dependentes de concentração contínua.

## Totens e ameaça [DEC-18/19]

Um totem ativo por elemento: terra, fogo, água e ar. Recolocar o mesmo elemento substitui o anterior; não há bloqueio de colocação até o antigo desaparecer. Colocação custa mana e a ação bônus. Totens são fixos, destrutíveis e têm alcance e duração próprios; pulsos periódicos ocorrem no início do turno regular do xamã. Vida, custos, raios, duração e primeiro pulso ainda precisam de dados.

Cada inimigo acumula ameaça conforme regras de dano e cura. Cura considera PV efetivamente restaurados, sem sobrecura. Provocação eleva ao topo se necessário e força o alvo temporariamente; ao terminar, volta a regra normal de ameaça. Valores, margem de troca, divisão da ameaça de cura, duração, imunidades e exceções explícitas permanecem pendentes. Menor PV não substitui universalmente ameaça.

**[DECIDIDO em 05/12/2026; DEC-19 e IA-05]** Perder a visão do alvo atual, por si só, preserva a ameaça acumulada e o foco enquanto a regra de ameaça ou de provocação o mantiver. O monstro pode se deslocar legalmente até a última casa em que viu o alvo. Ataques contra esse alvo exigem que a linha de visão seja restabelecida e que os demais requisitos da ação sejam atendidos. A última posição só é atualizada quando o alvo está visível. Se o monstro chegar à última casa sem recuperar a visão, ele espera enquanto o foco continuar válido. Os relógios e a expiração da provocação continuam seguindo as regras vigentes.

## Morte, derrota e retorno [DEC-21]

A zero PV, o personagem está morto; cura comum não ressuscita. Retorno depende de ressurreição apropriada ou recuperação após derrota total. Wipe retorna ao último checkpoint, preservando encontros concluídos, reiniciando os inacabados e impedindo recompensa duplicada. Recursos recuperados, posição exata de retorno, condições/custos da ressurreição, efeitos sobre preparação/totens e regras de fuga ainda precisam de especificação.

## Cronômetros e desconexão [DEC-26/34/35/36/37/40]

| Parâmetro aprovado para teste | Valor inicial | Regra |
| --- | --- | --- |
| Escolha do próximo ator | 10 s | Sem aceite, começa o próximo elegível da fila original |
| Execução individual | 60 s | Ao expirar, encerra o restante; mantém o que já foi executado |
| Pausa de reconexão | 60 s por jogador por combate | Desconexões repetidas consomem o saldo restante; reconectar encerra a pausa sem renovar saldo |

Valores configuráveis na sala, experimentais e não validados por playtest. O cronômetro individual pausa durante execução obrigatória, animações e resolução de efeitos; retoma quando se pode decidir. Não há ataque, uso de item ou controle pela máquina como substituto automático de jogador ausente.

O mestre humano usa os mesmos prazos para escolher/executar os turnos inimigos. A máquina usa orçamento técnico próprio (PARAM-02/03), sem aguardar o prazo humano. Não se confunde watchdog com tempo disponível ao jogador.

Desconexão pausa o combate dentro da tolerância. Retorno ou esgotamento retoma os prazos normais. Essa política de UX não comprova suporte de reconexão do SDK nem autentica propriedade. Perda do host e retomada de instância continuam nos contratos E3; migração automática não foi aprovada. Pausas sobrepostas precisam de especificação para impedir renovação indevida.

## Informação e autoridade [DEC-29/38]

Fila e blocos mostram somente participantes conhecidos. Inimigos ocultos não podem ser denunciados por retratos ou agrupamentos da interface; representação filtrada precisa de teste. Inimigo visível conjurando revela habilidade e conclusão prevista; alvo/área somente se a habilidade tiver aviso explícito. Isso não aprova antecipar todas as decisões inimigas.

**[PROPOSTA TÉCNICA]** Agendador autoritativo valida ator, bloco, rodada, elegibilidade, remetente, revisão e prazo. Comandos/eventos e aleatoriedade com semente permitem replay; determinismo não exige eliminar dados. Rede, relógio monotônico injetável, fronteira do prazo, comandos em trânsito, atomicidade de execução e pause/resume exigem especificação e testes antes de implementação final.

## Verificação e pendências

Critérios canônicos de aceite: REG-02/03/04/06/07/08 e SES-04/05/07 no [roadmap](03-ROADMAP.md). Casos executáveis propostos no [plano de testes](04-PLANO-DE-TESTES.md). Bloqueios reais em [10-PRONTIDAO-E-PENDENCIAS.md](10-PRONTIDAO-E-PENDENCIAS.md). Nenhum teste novo foi executado para aprovar este contrato.


## Extensão vigente

[Documento 11](11-REGRAS-EXPLORACAO-E-KITS.md) acrescenta básico complementar, raiva/posturas, resolução, exploração e abertura excepcional. Fila estável tem exceção da primeira rodada iniciada por habilidade, sem ativação duplicada nem ressorteio. A economia anterior recebe a oportunidade complementar de básico aprovada, sem consumir ação bônus.
