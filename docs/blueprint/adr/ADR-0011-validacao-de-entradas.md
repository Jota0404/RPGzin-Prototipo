# ADR-0011 | Validação de entradas

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-10. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Desserializar e aceitar campos conhecidos | Menor validador | Entrada malformada/extra pode passar silenciosamente |
| Schema estrito + validação semântica | Limites e compatibilidade explícitos | Migração por versão e mensagens precisam de manutenção |

## Decisão

[PROPOSTA] Propor schema estrito antes de aceitar perfil/configuração/comando: campos obrigatórios, tipos, faixas, limites de listas/tamanho, IDs conhecidos, campos desconhecidos rejeitados na versão declarada. Verificar propriedade, revisão e permissões após validação estrutural.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-10; aceite em E3 por Teste de entradas malformadas. Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
