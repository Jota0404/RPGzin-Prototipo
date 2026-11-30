# ADR-0016 | Conteúdo desacoplado e substituível

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-15. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Conteúdo acoplado ao código/motor | Atalho inicial | Substituir universo exige retrabalho e não rastreia proveniência |
| Pacotes desacoplados e origem/licença por item | Permite conteúdo original e troca sem mudar núcleo | Autoria/validação adicionais; não equivale a licença |
| Nomes e arte originais desde o MVP | Reduz dependência de material específico de terceiros | Pode alterar intenção literal DEC-02; escolha do idealizador |

## Decisão

[PROPOSTA] Propor separar motor de nomes, arte, narrativa, mapas e definições por pacotes de dados. Catalogar origem/licença e permitir pacote original. Essa separação facilita substituição; não concede direito de distribuir conteúdo de terceiros.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Conteúdo desacoplado não concede direitos. Adoção de pacote original é decisão de produto pendente, não revogação automática de DEC-02.

## Critério de aceite e estágio

[PROPOSTA] ARQ-15; aceite em E1 por Integração de substituição de conteúdo. Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
