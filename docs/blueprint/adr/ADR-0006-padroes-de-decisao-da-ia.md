# ADR-0006 | Padrões de decisão da IA

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-05. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Menor PV como alvo geral | Heurística simples já descrita na base | Não respeita intenção de tanque/ameaça |
| Hierarquia de estados + utility AI | Fluxo explícito e pontuação testável | Pesos/empates precisam de contrato e percepção restrita |
| Árvore de comportamento alternativa | Autoria visual pode ajudar se necessária | Introduz outro sistema; só avaliar após encontro completo |

## Decisão

[PROPOSTA] Propor máquina de estados hierárquica para diretor e fases de chefe; utility AI para pontuar ações comuns por ameaça, distância, risco e recursos. Provocação é restrição obrigatória quando aplicável, não um peso finito que outro termo possa vencer. Exceções de chefe constam de dados e sinais.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-05; aceite em E4 por Teste unitário + simulação. IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
