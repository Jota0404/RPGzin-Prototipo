# ADR-0004 | Conteúdo orientado a dados

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-03. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Classes/habilidades em ramificações de código | Simples para catálogo muito pequeno | Toda expansão altera núcleo e testes de classes |
| Definições serializadas e primitivas de efeitos | Conteúdo cresce sem ramos por nome de classe | Validador e executor ganham custo; primitiva inédita ainda exige código |
| ScriptableObjects de autoria com exportação | Conveniência no editor e runtime independente | Exige pipeline de exportação/versionamento; formato final a escolher |

## Decisão

[PROPOSTA] Propor AbilityDefinition, EffectDefinition, StatModifier, ItemDefinition e ClassDefinition, IDs estáveis e executor genérico de efeitos/modificadores. Núcleo não contém ramos específicos para nomes de classes; dados estáticos não se confundem com estado mutável.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-03; aceite em E1 por Teste de extensão por dados. Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
