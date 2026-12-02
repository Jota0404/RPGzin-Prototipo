# ADR-0019 | Hierarquia de responsabilidades da IA

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O idealizador aprovou organizar primeiro arquitetura/planejamento da IA por hierarquia e manter a fatia integrada anterior ao aprofundamento. A IA precisa conduzir a instância sem confundir decisão estratégica, ação individual e execução de regra.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Controlador único com todas as decisões | Poucos módulos iniciais | Acoplamento de mapa, chefe, alvo, regra e rede |
| Hierarquia por responsabilidade com executor comum | Permite teste isolado e integração incremental | Requer contratos claros e prevenção de múltiplas autoridades |
| Framework diferente para cada inimigo/chefe | Liberdade local de autoria | Duplica execução e dificulta consistência/replay |

## Decisão

**[DECIDIDO; DEC-12]** Organizar IA em condução de masmorra, condução de encontro, mecânica específica de chefe e comportamento individual, com planejamento espacial e executor de regras compartilhados. Começar pelo planejamento e contratos mínimos; manter a fatia integrada antes de aprofundar o conjunto.

Aceite da direção pelo idealizador em 30/11/2026. Nomes de tipos, grafos exatos de estado, pontuações, pesos e técnica de decisão individual continuam propostas; não interpretar aprovação da hierarquia como aceite de todo o ADR-0006.

## Consequências

Diretor não modifica arbitrariamente população fiel; chefes especializam o encontro; políticas de ator usam percepção limitada; apenas o núcleo valida/aplica efeitos. IA pode ser testada sem rede. Utility AI e máquinas de estados detalhadas serão avaliadas como especificado em ADR-0006 e no documento de arquitetura.

## Critério de aceite e estágio

Direção aceita em E0; contratos são detalhados em E1 e exercitados na VS. Implementação da hierarquia é ARQ-16 em E4, junto de IA-01/04/05/06/08. Uma decisão documental não encerra esses itens.

## Critério de revisão

Rever se testes mostrarem autoridade duplicada, vazamento de percepção, contratos difíceis de simular ou custo injustificado. Alterar a técnica interna por novo ADR sem retirar os pilares de experiência por presunção.
