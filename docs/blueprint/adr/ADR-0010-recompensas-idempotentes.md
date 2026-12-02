# ADR-0010 | Recompensas idempotentes

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-09. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Marcar entregue antes de gravar inventário em separado | Deduplicação parece simples | Falha entre arquivos perde recompensa |
| Transação única de inventário + deduplicação | Atomicidade lógica com registro único | Formato/granularidade e sincronização precisam ser definidos |
| Journal Pending/Committed recuperável | Permite recuperar múltiplas gravações | Recovery e testes de fault points são obrigatórios |

## Decisão

[PROPOSTA] Propor rewardId derivado de instanceId, encounterInstanceId, playerId e rewardDefinitionId. Registrar intenção durável antes de exibir entrega; deduplicação, atualização de inventário e marca de conclusão precisam de transação única ou journal recuperável. Não tratar marca isolada anterior como concessão final.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Marcar somente a deduplicação antes do inventário não é solução suficiente: crash pode causar perda definitiva; a recuperação precisa completar ou reverter a operação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-09; aceite em E2 por Injeção de falha + repetição. Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
