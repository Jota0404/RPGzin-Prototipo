# ADR-0013 | Identidade local persistente

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-12. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Identidade transitória de conexão | Já associada ao transporte | Não preserva perfil ao reiniciar |
| GUID local permanente + characterId | Simples para grupo de confiança e sem conta | Perda de arquivo e cópia de identidade; GUID não autentica |
| Conta permanente e nuvem | Recuperação entre dispositivos | Infraestrutura fora do MVP proposto |

## Decisão

[PROPOSTA] Propor GUID de perfil gerado uma vez e armazenado localmente; personagem tem GUID próprio. Mapear identidade lógica a conexão transitória. Perder arquivo/backup pode perder identidade; não há conta nem nuvem no recorte proposto. GUID é identificação, não segredo de autenticação.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-12; aceite em E2 por Integração de persistência. Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
