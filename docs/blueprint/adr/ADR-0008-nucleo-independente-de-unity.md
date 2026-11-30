# ADR-0008 | Núcleo independente de Unity

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-07. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Separação apenas por pasta | Estrutura familiar | Não impede dependência de engine |
| Assembly Definition sem engine | Integração direta com projeto Unity | Provar build CLI/testes e configuração de referências |
| Biblioteca .NET própria | Fronteira e ferramentas independentes | Exportação/compatibilidade com Unity precisam de adaptação |

## Decisão

[PROPOSTA] Propor Assembly Definition com No Engine References ou biblioteca .NET e projeto de testes próprio. Adaptadores Unity, rede, armazenamento e apresentação ficam fora do núcleo.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-07; aceite em E1 por Build CLI + CI. Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR]. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
