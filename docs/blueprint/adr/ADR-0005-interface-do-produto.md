# ADR-0005 | Interface do produto

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-04. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| UI Toolkit | Candidata para estilos/layout e separação de apresentação | Compatibilidade de runtime, entrada, recursos gráficos e acessibilidade do projeto [A VERIFICAR] |
| uGUI | Alternativa candidata para UI runtime e fluxo de prefabs | Manutenção de hierarquias, layout e atualização precisa de avaliação |
| Manter IMGUI | Preserva protótipo e menor custo imediato | Custo contínuo de foco/layout/localização/acessibilidade; não presumir que seja impossível fazer produto |

## Decisão

[PROPOSTA] Avaliar UI Toolkit e uGUI para UI do produto e MVP/MVVM para separar apresentação. Planejar antes de E2; manter grimório IMGUI como protótipo é alternativa com dívida registrada. Nenhum framework é considerado escolhido.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Preservar arte, escala e navegação aprovadas; migração tecnológica não autoriza redesenho visual sem critério.

## Critério de aceite e estágio

[PROPOSTA] ARQ-04; aceite em E0 por Spike comparativo + revisão. Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
