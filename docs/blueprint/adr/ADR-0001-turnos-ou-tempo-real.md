# ADR-0001 | Turnos ou tempo real

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O idealizador confirmou a adaptação da masmorra para visão isométrica e combate por turnos do RPGzin. A base anterior possui turnos; a tradução de mecânicas WoW continua exigindo contrato explícito.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Turnos sobre a base atual | Reaproveita regras, favorece leitura tática e diagnóstico | Exige converter recargas/tempo real para rodadas |
| Tempo real | Aproxima o ritmo do MMO de referência | Amplia sincronização, UX, IA e custo; precisa de investigação própria |

## Decisão

[DECIDIDO; DEC-09] Manter combate por turnos e apresentação isométrica no primeiro ciclo.

Direção aceita pelo idealizador em 30/11/2026. Semântica aprovada ampliada por DEC-13 a DEC-40, ADR-0020/0021/0022 e contrato 09. Fórmulas e casos ainda abertos seguem documento 10; não há aceite de implementação.

## Consequências

[DECIDIDO] Mecânicas em tempo real precisam de adaptação para o formato tático. [PROPOSTA] Critérios REG-02/03 verificarão ordem de turno, recargas e efeitos; UI funcional e testes acompanham a integração.

## Critério de aceite e estágio

[PROPOSTA] E0-01, REG-02. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever por decisão explícita do idealizador se evidências de teste indicarem que o formato impede a experiência desejada ou torna a adaptação inviável.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
