# ADR-0012 | Persistência versionada e recuperável

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-11. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Sobrescrever arquivo diretamente | Implementação curta | Escrita interrompida destrói versão íntegra |
| Temporário + validação + troca + backup | Recuperação e migração controladas | Garantias de filesystem/durabilidade por plataforma precisam de prova |
| Banco transacional local | Transações podem simplificar certos casos | Dependência, migrações e custo extra; avaliar se justificado |

## Decisão

[PROPOSTA] Propor armazenamento no adaptador Unity em Application.persistentDataPath. Escrever temporário no mesmo volume, validar schema/checksum, manter .bak e substituir pelo mecanismo atômico compatível com a plataforma. schemaVersion, checksum e migrações testadas fazem parte do formato.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-11; aceite em E2 por Falha de I/O + migração + teste manual. Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR]. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
