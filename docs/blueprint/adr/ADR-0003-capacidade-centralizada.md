# ADR-0003 | Capacidade centralizada

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-02. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Limites distribuídos | Pouca mudança inicial | Deriva de capacidade entre núcleo/lobby/Relay |
| SessionConfig central validada | Um contrato para limites e capacidades | Precisa mapear restrições do serviço e distinguir atores/conexões |

## Decisão

[PROPOSTA] Propor SessionConfig com maxPlayers, maxSpectators, maxMasters e capacidade total derivada. Validar uma vez, propagar para núcleo, lobby, entradas, aprovação e adaptador Relay. Capacidade de serviço é investigada, não presumida.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-02; aceite em E3 por Teste parametrizado + serviço real. Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
