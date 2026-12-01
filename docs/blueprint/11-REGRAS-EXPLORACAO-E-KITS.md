# RPGzin | Regras recentes, exploração e kits

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Autoridade e substituições

[DECIDIDO] Respostas expressas posteriores à v2.4, IDs DEC-41 a DEC-55 no GDD. Decisão de design não significa implementação, equilíbrio ou fidelidade histórica validada. Substituem seis atributos SRD, trio limitado a guerreiro/xamã/mago, seis raças e exclusão de guerreiro Protection. Mantêm grupo com três personagens. Propostas de paladino tauren e xamã anão foram descartadas em favor das combinações Vanilla.

## Resolução, grade e relógios

Cinco atributos: Força, Agilidade, Vigor, Intelecto, Espírito. Vigor fundamenta resistência da preparação com d20 e dificuldade preservada; falta conversão atributo→bônus. Espírito influencia regeneração, sem mudar o início regular. Agilidade fundamenta iniciativa. Rolagens automáticas, animação opcional curta, histórico de dado/bônus/total, sem confirmação extra; 1/20 não decidem testes automaticamente.

Acerto percentual, armadura reduz dano físico percentualmente; dano/cura com faixa pequena variável. Críticos para efeitos diretos elegíveis; periódicos somente por exceção. Cura válida sem acerto. Fórmulas, limites, multiplicadores, resistências e arredondamento pendentes.

Passos retos/diagonais com mesmo custo, sem cortar quinas. Alcance direto pela mesma métrica, separado de caminho e visão. Movimento divisível, sem ampliar orçamento; mover após iniciar preparação cancela. Atravessa aliados sem terminar ocupado; inimigos bloqueiam. Atores não bloqueiam visão; obstáculos opacos e portas fechadas bloqueiam.

Início regular: periódicos devidos, consequências e testes de Vigor por evento real de dano; conclusão válida da preparação; depois mana e recargas. Pulsos de totens continuam no início regular do xamã. Turnos sem ação processam relógios uma vez. Duração comum conta próximos turnos regulares do alvo e expira ao final; aplicação no turno em andamento não o conta. Ordem entre dois periódicos concorrentes e mortes simultâneas ainda exige contrato.

## Exploração e detecção

[DECIDIDO] Limite de separação fora do combate: aviso e bloqueio de afastamento adicional, permitindo retorno. [PROPOSTA] Usar maior distância por caminho caminhável entre participantes em vez de centro móvel. Valor, mortos/desconectados, portas e recuperação de separação já existente ainda precisam de especificação. Não há distância em casas aprovada.

[PROPOSTA DE CONTROLE] WASD contínuo por casas e clique alternativo, com personagem próprio selecionado. A ideia foi discutida, mas a aprovação da visão tática não fixou todos os detalhes da entrada; confirmar esquema definitivo antes de implementação. Não autoriza deslocamento em tempo real durante combate.

Entrar na sala não inicia combate. Ação hostil válida, inclusive provocação sem dano quando disponível, ou detecção por hostil disparam combate. Preparação hostil inicia combate ao começar, com custo normal e conclusão no próximo turno regular. Aggro, níveis, furtividade/percepção e vínculos de mobs precisam de dados da referência; sem raio numérico validado. Alertas/patrulhas podem juntar outros mobs, sem ativar a sala inteira por conveniência.

Parar exploração livre na transição e preservar posições reais do grupo, sem teleporte. Personagens já presentes entram na abertura, não são ingresso tardio DEC-33. Iniciador por habilidade tem primeiro turno excepcional, gasto da ação apropriada e nenhuma segunda ativação na primeira rodada; depois segue fila normal. Não promove aliados do bloco junto. Detecção usa fila normal. Ainda especificar término da abertura, blocos excepcionais, comandos concorrentes, habilidade bônus como abertura e efeitos de início; não conceder ataque gratuito pela interface.

## Prontidão e visão tática

Qualquer jogador solicita prontidão, colegas sinalizam. Todas as confirmações não iniciam combate e ausência de confirmação não o impede. Não protege contra detecção. Regras de limpar sinalização após mudanças de estado ainda pendentes.

Exploração com interface reduzida e grade discreta; combate com apresentação tática completa. Visão tática opcional e individual na exploração sem pausa no mundo. Exibe grade, distâncias, áreas, auras conhecidas e obstáculos; consultar não executa habilidade nem gasta recurso. Mesmos cálculos do núcleo e informações autorizadas, sem revelar ocultos. Aggro calculável com incertezas, sem garantia contra patrulhas. Ângulo/zoom/atalho não escolhidos.

## Raças e classes

Três personagens por grupo. Catálogo: paladino Protection; xamã Restoration; mago Frost; guerreiro Arms ou Protection. Padrão paladino/xamã/mago, pronto e editável. Alternativas não significam quatro vagas nem qualquer composição equilibrada.

| Facção | Raça | Paladino | Xamã | Mago | Guerreiro |
| --- | --- | --- | --- | --- | --- |
| Aliança | Humano | Sim | Não | Sim | Sim |
| Aliança | Anão | Sim | Não | Não | Sim |
| Aliança | Gnomo | Não | Não | Sim | Sim |
| Aliança | Elfo noturno | Não | Não | Não | Sim |
| Horda | Orc | Não | Sim | Não | Sim |
| Horda | Tauren | Não | Sim | Não | Sim |
| Horda | Troll | Não | Sim | Sim | Sim |
| Horda | Renegado | Não | Não | Sim | Sim |

Grupos mistos ativos por padrão, desativáveis na sala; cura/suporte entre aliados normalmente. Isso não libera combinações adicionais de raça/classe.

## Catálogo aprovado para laboratório

Seleção por função, sem fixar níveis/ranks/desbloqueios definitivos nem toda a árvore de talentos. Configurações podem compartilhar habilidades respeitando requisitos. Cada definição histórica ainda precisa de validação de versão, efeitos e requisitos antes de implementação.

| Classe | Habilidades | Quantidade |
| --- | --- | --- |
| Paladino | Aura de Devoção; Fúria Íntegra; Selo da Retidão; Julgamento; Consagração; Escudo Sagrado; Martelo da Justiça; Luz Sagrada | 8 |
| Xamã | Onda Curativa; Raio; Choque Terreno; Totem Pele de Pedra; Totem Calcinante; Totem Fonte de Cura; Totem Graça do Ar | 7 |
| Mago | Seta de Gelo; Nova Congelante; Polimorfia; Contrafeitiço; Armadura Gélida; Explosão Arcana | 6 |
| Guerreiro, catálogo compartilhado | Golpe Heroico; Dilacerar; Cortar Tendão; Investida; Grito de Batalha; Provocar; Fender Armadura; Bloqueio com Escudo; Pancada com Escudo; Revanche; Grito Desmoralizador | 11 |

32 habilidades mais sistema comum de básico. Paladino sem provocação importada/adaptada; aumentar ameaça não equivale a forçar alvo. Selos/Julgamento, bloqueio, alvos/ameaça de totens e requisitos de postura ainda precisam de contrato. Manual antigo pode conter descrições de fases anteriores de Vanilla; não substitui manifesto do patch.

## Básico, raiva e posturas

Básico complementar opcional, no máximo um por turno regular, independente de ação bônus. Botão direito no inimigo válido dentro do alcance da arma comanda o ataque no próprio turno, sem caminhar automaticamente. Não acrescentar um básico por skill, alvo de área ou bônus. Sem skill disponível, pode usar somente básico, sem segundo golpe. Habilidade que incorpora/substitui golpe não ganha básico duplicado. Enquanto prepara magia, sem básico; instantânea por si só não o impede. Compatibilidade por arma/ação, sem bônus universal a todas as classes.

Alvo explícito e revalidado, sem escolher outro por proximidade. Ao terminar turno voluntariamente, só atacar se intenção/alvo tiverem sido armados explicitamente. Timeout não dispara ataque nem substitui jogador ausente. Definir momento da oportunidade, erro/esquiva, cancelamento e movimento. Golpe Heroico aprimora oportunidade única; geração de raiva desse golpe ainda precisa de decisão.

Raiva por básico com dano, dano sofrido e geradores explícitos; gastos não geram automaticamente de volta. Quantidades pendentes. Laboratório começa cada combate em zero e descarta saldo ao sair: simplificação própria, não cópia do decaimento Vanilla.

Batalha/Defesa trocáveis pela única ação bônus; requisitos por habilidade/equipamento. Retenção/perda de raiva e modificadores das posturas pendentes. Bloquear/esquivar/aparar libera uma oportunidade de Revanche até fim do próximo turno regular; novos gatilhos renovam sem acumular.

## Verificação e limites

Fonte de aprovação: respostas do idealizador nesta conversa. Referências auxiliares: [matriz oficial](https://news.blizzard.com/en-us/article/23090134/wow-classic-primer-for-new-players) e [manual](https://us.media.blizzard.com/manuals/wow/wow-classic-manual-enUS.pdf). Sem nova validação histórica integral das 32 habilidades ou medição de equilíbrio nesta consolidação.

Critérios relacionados: REG-01/02/03/06/07/08, SES-07, PER-02/03 e IA-02/05/09/10, conforme etapas do roadmap. Próximo incremento e bloqueios no [documento 12](12-PRIMEIRO-INCREMENTO.md).
