# ADR-0002 | Autoridade, papel e controlador

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-01. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Autoridade = mestre | Modelo atual simples de explicar | Impede host-jogador sem privilégio e mistura permissões |
| Autoridade, Role e IController separados | Suporta condução automática e host-jogador com validação comum | Mais contratos e testes; diferença entre transporte remoto e intenção humana deve ser explícita |

## Decisão

[PROPOSTA] Separar servidor autoritativo, Role = Master / Player / Spectator e IController com HumanController, RemoteController e AutomaticController. Propriedade e permissões validam DungeonCommand; ser host não concede comandos de mestre. A IA recebe capacidade explícita sobre monstros, sem fingir ser jogador.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-01; aceite em E3 por Integração de permissões. SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
