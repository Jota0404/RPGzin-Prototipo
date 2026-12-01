# ADR-0022 | Iniciativa por blocos e cronômetros

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

Busca-se coordenação sem uma fase obrigatória de todos os jogadores antes dos inimigos, preservando execução legível.

## Opções consideradas

| Opção | Benefício | Custo |
| --- | --- | --- |
| Iniciativa individual estrita | Ordem simples | Pouca escolha entre aliados |
| Equipe inteira antes dos inimigos | Coordenação livre | Concentra ações sem resposta |
| Planejamento simultâneo | Escolha em paralelo | Planos inválidos e resolução complexa |
| Blocos de iniciativa | Coordenação entre aliados consecutivos | Pode concentrar aliados e variar intervalo entre turnos |

## Decisão

[DECIDIDO; DEC-24 a DEC-40] Adotar blocos com turnos individuais e escolha do próximo elegível. Fila sorteada uma vez; recomposição na próxima rodada. Prazos, confirmação, visibilidade, preparação, ingresso e pausa conforme contrato. Substitui a ordenação individual estrita antes registrada em DEC-15, mantendo suas demais regras. ADR-0001 permanece Aceito para turnos/isometria.

Aceite de design pelo idealizador nesta conversa; consolidação em 01/12/2026. Não representa implementação aceita.

## Consequências

Prazos iniciais 10/60 s e pausa 60 s são configuráveis para teste. Não elimina foco de ataques nem comprova redução da espera. Máquina e mestre escolhem ordem inimiga sob mesmas regras; implementação autoritativa proposta, relógio testável e regras de fronteira ainda a especificar.

## Critério de aceite e estágio

[PROPOSTA] REG-06/07 em E1; SES-07 em E3; playtest VS/E6. Critérios canônicos no [roadmap](../03-ROADMAP.md); detalhes no [contrato](../09-CONTRATO-COMBATE-E1.md).

## Critério de revisão

Rever se testes mostrarem espera excessiva, baixa clareza, abuso de relógios ou concentração dominante. Não substituir por preferência externa sem decisão do idealizador.
