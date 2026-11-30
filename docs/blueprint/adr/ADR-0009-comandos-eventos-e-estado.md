# ADR-0009 | Comandos, eventos e estado

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-08. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Mutação livre + snapshots ocasionais | Menor infraestrutura inicial | Quatro mecanismos separados para replay/retomada/diagnóstico |
| Comandos/eventos + checkpoints versionados | Um contrato para replay, estado e integração | Redutor, ordenação, compatibilidade e retenção têm custo |
| Event sourcing integral de todo histórico permanente | Auditoria detalhada | Custo possivelmente excessivo; não é requisito da solução mínima proposta |

## Decisão

[PROPOSTA] Propor comandos validados que geram eventos imutáveis e um redutor que atualiza o estado. Log contém comandos aceitos e eventos resolvidos, semente, versões e ordem. Checkpoint contém estado serializado e posição do log; log sozinho não é checkpoint.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Checkpoint conserva estado e posição do log; retenção/compactação limitam custo. Eventos resolvidos e ressimulação por comandos têm papéis distintos.

## Critério de aceite e estágio

[PROPOSTA] ARQ-08; aceite em E1 por Integração de replay/checkpoint. Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
