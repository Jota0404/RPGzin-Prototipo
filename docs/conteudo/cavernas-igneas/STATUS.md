# Status exclusivo deste bloco

## Base e isolamento

- Repositório: Jota0404/RPGzin-Prototipo.
- Checkout exclusivo: `C:/Users/joão.barcelos/Documents/ChatGPT/RPGzin/cavernas-igneas-inventario`.
- Branch: `docs/cavernas-igneas-inventario`, criada da main publicada.
- SHA da base/documentação: `85a5c654ad4c11795bf219147ea96b5cb24e983c`.
- Main e origin/main coincidiram no clone novo; nenhuma alteração preexistente. Branch documental não existia nos refs clonados.
- HEAD de entrega: consultar `git log -1` nesta branch; não inserir no próprio commit um SHA autorreferente.
- AGENTS.md lido. As instruções específicas do idealizador para isolamento, escrita e acompanhamento deste bloco prevalecem sobre as orientações de E1 da raiz.

## Subentregas

| Subentrega | Estado | Evidência | Lacuna / próxima ação |
| --- | --- | --- | --- |
| Ambiente e leitura vigente | Verificados | Base e escopo em REFERENCIA-E-FONTES.md | Relê-los ao integrar, sem alterar E0/E1 |
| Referência histórica | Provisória | CON-06 no acompanhamento publicado; L01 | Idealizador confirmar patch |
| Fontes e divergências | Entregues para revisão | F01–F21; D01–D07 | Datas/patches não certificados permanecem explícitos |
| Estrutura espacial | Macroestrutura documentada; integral bloqueada | A00–A13; C01–C15 | L05: microtopologia, alturas e obstáculos |
| População e distribuição | Parcial; integral bloqueada | T01–T08; S01–S04; G01–G11 | L02: censo, variantes e coordenadas |
| Patrulhas e retorno | Regiões documentadas; trajetos bloqueados | P01/P02 | L03/L06: aggro, waypoints, reset, fuga, respawn |
| Elenco de chefes | Reconciliado entre fontes consultadas | B01–B04 | Não certifica patch nem spawns acompanhantes |
| Mecânicas | Candidatas rastreáveis; fidelidade bloqueada | M01–M16; D02–D04 | L04: confirmar versão e comportamento |
| Objetivos e interativos | Parcial | I01–I03; Q01–Q06 | L07: objetos condicionais/coleta/baús |
| Adaptações | Propostas delimitadas | AD01–AD04 | Regras e parâmetros futuros; L08 |
| Validação estrutural | Consultar VERIFICACAO.md | validar.cjs | Não certifica história |

## Estado de entrega e aceite

**Em revisão documental parcial; aceite integral bloqueado por L01–L07.** Não se presume aceite das limitações. Aceite do idealizador: **pendente**. Nenhum CON-06/07/08 ou estágio foi marcado concluído.

Próxima ação do idealizador: revisar o roteiro do README, confirmar o patch e dizer se aceita o dossiê parcial com bloqueios explícitos. Próxima ação de pesquisa: obter fontes primárias datáveis, comparar microtopologia, inventariar spawns e observar patrulhas completas; não substituir falta de evidência por configuração de emulador.

## Continuidade operacional

Ao retomar: conferir branch, `git status`, HEAD e este arquivo. Preservar o commit documental e os IDs; acrescentar evidência por registro. Não reiniciar por outra base nem misturar trabalho local de E0/E1. Validações deste bloco usam somente biblioteca padrão e Git; nenhuma suíte de E0/E1, Unity, build ou rede de jogo.

Commits são locais e limitados à pasta autorizada. Sem push, merge, PR ou publicação. O acompanhamento canônico deverá ser atualizado pelo responsável pela integração após revisão e aceite.
