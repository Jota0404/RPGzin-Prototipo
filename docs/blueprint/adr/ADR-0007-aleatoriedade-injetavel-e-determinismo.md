# ADR-0007 | Aleatoriedade injetável e determinismo

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-06. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Geração aleatória sem injeção | Pouca mudança imediata | Não oferece controle/replay determinístico |
| IRandom injetável + inteiro/ponto fixo + ordem estável | Reprodução e simulação entre plataformas | É preciso versionar algoritmo e evitar fontes de não determinismo |
| Somente registrar resultados | Reprodução de histórico sem sortear de novo | Não permite ressimular decisões por mesma semente; usar como complemento |

## Decisão

[PROPOSTA] Propor IRandom injetada, SeededRandom para testes e ProductionRandom para produção. Nenhum acesso direto a System.Random ou UnityEngine.Random dentro do núcleo. Preferir inteiros/ponto fixo, ordem estável de coleções e regras de empate. Algoritmo e versão do gerador constam do registro.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-06; aceite em E1 por Análise estática + replay multiplataforma. Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
