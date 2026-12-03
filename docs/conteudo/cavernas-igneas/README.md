# Entrega espacial vigente — revisão 0.4

[Planta PL02](PLANTA-ESPACIAL.svg) · [Especificação física](ESPECIFICACAO-ESPACIAL.md) · [Decisões aprovadas](DECISOES.md) · [Status](STATUS.md)

Forma relativa por região, níveis separados e dados RD02 preservados, sem runtime, casas ou cena Unity. A seleção de patch/base está encerrada. A geometria continua em descrição rastreável, sem certificação de colisão ou aceite integral.

---

# Cavernas Ígneas: dossiê preparatório

Data: 03/12/2026. Estado: **entrega documental para revisão; reconstrução integral bloqueada por evidências faltantes**. Aceite do idealizador pendente.

Referência histórica aprovada: Vanilla **1.12 — Drums of War** (DS01). **RD02/vMaNGOS adotado somente para posições/patrulhas** (DS02). Origem e limites em [DECISOES.md](DECISOES.md). Aggro, mecânicas, timers e geometria não foram aprovados automaticamente; fidelidade histórica continua sem certificação.

## Como revisar

1. Leia [referência e fontes](REFERENCIA-E-FONTES.md), inclusive as limitações de versão.
2. Confira [mapa e conexões](MAPA-E-CONEXOES.md), [população e encontros](POPULACAO-E-ENCONTROS.md) e [chefes e mecânicas](CHEFES-E-MECANICAS.md). Os registros detalhados e sua proveniência estão no [manifesto](manifesto.json).
3. Avalie [adaptações e divergências](ADAPTACOES-E-DIVERGENCIAS.md). Propostas não são dados históricos nem decisões aprovadas.
4. Consulte [verificação](VERIFICACAO.md) e [status](STATUS.md). Registre o aceite desta entrega espacial delimitada; patch e base já foram escolhidos por DS01/DS02. L02–L07 continuam abertas.

O manifesto é um inventário descritivo, sem compromisso com formato executável. IDs são documentais; referências externas têm namespace separado. `null` significa desconhecido, não ausência. Não há contagem certificada da população inteira.

## Continuação da pesquisa

A revisão 0.2 parte de `a7c2e6f`, sem alterações preexistentes. Leia o [aprofundamento](APROFUNDAMENTO.md): novas fontes, posições individuais, caminhos e vínculos de reconstruções foram acrescentados sem promovê-los a Vanilla comprovado. O [extrato auxiliar](reconstrucoes.json) possui três conjuntos separados, com proveniência no manifesto. O [extrator reproduzível](extrair-reconstrucoes.py) usa apenas a biblioteca padrão, sem executar SQL.

## Limite de integração

Este bloco fornece evidências para CON-06/07/08 e prepara conteúdo de E5. Não encerra esses requisitos, E5, E0 ou E1; não testa nem altera o núcleo. Implementação, números táticos, balanceamento para três personagens e contratos executáveis dependem de trabalho posterior autorizado.

O responsável pela integração deverá registrar posteriormente a entrega e seu aceite no acompanhamento canônico. Nenhum documento compartilhado foi alterado aqui.

## Reprodução local

Na raiz deste clone, execute `node docs/conteudo/cavernas-igneas/validar.cjs`. O validador usa apenas módulos nativos do Node.js e verifica consistência documental; não prova fidelidade histórica. O diff deve permanecer exclusivamente nesta pasta.

## Continuação 0.3

[Questões e hipóteses IV01–IV12](QUESTOES-VERIFICAVEIS.md) cobrem L01–L08 e D01–D14. [Planta documental PL01](PLANTA-DOCUMENTAL.svg) e [limites para mapa técnico](PLANTA-E-MAPA-TECNICO.md) separam forma macro, altura relativa e nuvem RD02. Nenhum patch, dataset ou adaptação foi aprovado nesta rodada.
