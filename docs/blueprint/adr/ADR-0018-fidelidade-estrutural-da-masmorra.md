# ADR-0018 | Fidelidade estrutural da masmorra

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O idealizador esclareceu que a masmorra deve preservar estrutura, mobs e chefes de WoW, adaptando visão isométrica e combate por turnos. Uma instância curta com elenco reduzido não atende à entrega completa, embora continue útil como marco intermediário.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Adaptação livre e curta | Menor custo inicial | Não atende ao requisito esclarecido |
| Estrutura/elenco completos com adaptação tática | Preserva referência reconhecível e cabe no formato RPGzin | Exige levantamento, suporte de geometria e maior produção/validação |
| Reprodução literal de apresentação e tempo real | Aproxima representação do original | Conflita com turnos/isometria escolhidos |

## Decisão

**[DECIDIDO; DEC-10]** Preservar estrutura, população de mobs e elenco de chefes da masmorra e versão WoW escolhidas. Traduzir representação e combate para isometria/turnos, documentando adaptações de escala, duração e números. A entrega final inclui a masmorra completa; marcos de laboratório/trechos não são apresentados como completa.

Aceite da direção pelo idealizador em 30/11/2026. Escolha da masmorra e versão ainda pendente. Esta decisão não comprova implementação nem concede licença de conteúdo.

## Consequências

CON-06 registra referência/versão/fontes; CON-07 verifica cobertura estrutural/elenco; CON-08 impede variações novas que descaracterizem a referência. A sugestão anterior de dois chefes para a entrega final é substituída pelo elenco completo da referência. E5 cresce conforme o levantamento; estimativas precisam ser refinadas. VS permanece anterior ao aprofundamento.

## Critério de aceite e estágio

Direção de produto aceita em E0. Implementação só é aceita por CON-06 em E0 e CON-02/07/08 em E5, com manifesto, grafo e roteiros. Nenhum desses critérios está concluído por existir este ADR.

## Critério de revisão

Rever por decisão explícita do idealizador se custo, restrições técnicas ou estratégia de conteúdo inviabilizarem fidelidade. Não substituir/eliminar mobs, chefes ou salas silenciosamente.
