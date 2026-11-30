# ADR-0015 | Linha de base e higiene do repositório

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-14. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Branch longa e referência suja | Preserva fluxo atual sem organização | Base ambígua e integração difícil |
| Baseline limpa/tag + branches curtas | Reprodução, revisão e atribuição de resultados | Exige preservar trabalho e autorização para operações Git |
| Apagar recuperação sem inspecionar | Reduz arquivos imediatamente | Pode perder trabalho; não recomendado |

## Decisão

[PROPOSTA] Propor referência limpa com tag após preservar alterações do grimório em commit/branch próprios; branches curtas, integração frequente e revisão por pares. Inspecionar Assets/_Recovery, preservar conteúdo útil, removê-lo do versionamento se aplicável e ignorar artefatos recuperáveis. Criar THIRD_PARTY_NOTICES com licenças verificadas.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-14; aceite em E0 por Inspeção documental + inspeção Git. Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
