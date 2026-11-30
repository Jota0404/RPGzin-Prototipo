# ADR-0014 | Reconexão e prova de propriedade

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-13. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Recursos do SDK investigados primeiro | Pode reaproveitar identidade/sessão suportadas | Suporte e limites nas versões usadas [A VERIFICAR] |
| Token de retorno próprio após investigação | Controle de propriedade do host local | Protocolo, expiração, segurança e armazenamento adicionais |
| GUID declarado como prova | Implementação simples | Inadequado: permite apropriação; não é opção recomendada |

## Decisão

[PROPOSTA] Investigar em E0/E3 suporte real de Multiplayer Services/Netcode usados: [A VERIFICAR na documentação da versão usada]. Mapear identidade estável ao GUID local e avaliar sessão/token secreto emitido pelo host ou mecanismo autenticado do SDK; não confiar no GUID enviado livremente.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Nunca enviar segredo em log ou interface de jogador; identidade lógica e credencial de retorno são separados.

## Critério de aceite e estágio

[PROPOSTA] ARQ-13; aceite em E3 por Investigação + teste de reconexão adversarial. Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
