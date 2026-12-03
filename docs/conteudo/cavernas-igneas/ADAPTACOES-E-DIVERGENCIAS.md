# Adaptações e divergências

## Propostas para revisão futura

AD01–AD04 do [manifesto](manifesto.json) são propostas, sem autoridade histórica. A futura representação deverá preservar conectividade, ramos e elenco, com quadrados simples. Dimensões/células só poderão ser escolhidas depois de resolver junções e obstáculos de L05.

Desníveis, bordas e perigos precisam continuar legíveis na projeção isométrica. A conversão de empurrão, efeitos de área e dano periódico exige especificação posterior de regras. Não há valores propostos de casas, dano, custo, recarga ou balanceamento. Três personagens é decisão existente; a pesquisa não autoriza reduzir população nem acrescentar companheiros IA.

## Integrações futuras de leitura

| Referência vigente na base | Integração posterior |
| --- | --- |
| 08-ARQUITETURA-IA.md, responsabilidades e fidelidade | Diretor habilita conteúdo aprovado; encontro coordena ativação e retorno; comportamento individual não muda manifesto |
| 11-REGRAS-EXPLORACAO-E-KITS.md, exploração/detecção | Preservar posições e detecção validada; não ativar toda a sala nem inventar raio |
| 11-REGRAS-EXPLORACAO-E-KITS.md, relógios de efeitos | Traduzir mecânicas confirmadas para eventos aprovados; não transportar segundos diretamente |
| 03-ROADMAP.md, CON-06/07/08 | Após aceite e pesquisa complementar, ligar registros históricos a dados/evidências de implementação |

São pontos de integração, não contratos C#, componentes Unity ou APIs novos. E0/E1 devem ser relidos por quem integrar; este bloco não garante compatibilidade e não altera seu andamento.

## Divergências rastreadas

D01–D14 no manifesto preservam fontes e resoluções conservadoras. Nenhum conflito foi resolvido por preferência estética ou facilidade de IA. Números contraditórios permanecem nas colunas de origem; referência certificada permanece desconhecida. A revisão 0.2 acrescenta conflitos de composição, vínculo, proveniência e revisão temporal; veja o [aprofundamento](APROFUNDAMENTO.md).

Vanilla original, Classic 2019/Era/Anniversary, Season of Discovery, expansões e servidores privados são linhas distintas. Nenhum dado SoD ou de masmorra refeita foi incorporado. ACID é explicitamente reconstrução com referências posteriores, sem força de prova de Vanilla. Guias que recontam outros guias não são novas observações do servidor original.

## Decisões do idealizador e pendências de pesquisa

1. Confirmar ou substituir a hipótese de patch 1.12 (L01). É a única escolha histórica de produto indispensável nesta revisão.
2. Avaliar se aceita esta entrega documental **parcial**, com L02–L07 bloqueados. Aceite parcial não certifica conteúdo completo nem libera implementação fiel integral.

Censo, patrulha, geometria, mecânica e interativos são trabalho de evidência, não perguntas para o usuário preencher. Próxima pesquisa: registro primário datável da referência aprovada, comparação espacial completa e auditoria de reconstruções identificadas. Se indisponível, a limitação exige aceite expresso e registrado, nunca presumido.

## Seguimento 0.3 — conclusões anteriores preservadas

Todas as divergências D01–D14 têm seguimento em [IV01–IV11](QUESTOES-VERIFICAVEIS.md) e no manifesto. D02/D03: O11 distingue descritores 5532/15584 e cadeia 3616→744 no dado consultado; não arbitra uso Vanilla. D06: números de legenda não impõem ordem. D07: marcador 1 agrega Maur/Oggleflint, não é spawn exato. D14: Interface 11200 em port de 2017 não prova mapa de 2006. Nenhuma dessas restrições encerra as lacunas históricas nem altera silenciosamente a resolução anterior. Alternativas concretas de decisão estão no documento IV; nenhuma aprovada.

## Revisão 0.4 — seleção encerrada e nova divergência espacial

DS01/DS02 aprovadas em [DECISOES.md](DECISOES.md). D01/D10 continuam como diferenças de evidência, mas não bloqueiam seleção: RD02 já é a base para posições/patrulhas; RD01/RD03 são auxiliares. D15/IV13 tratam de registro cartográfico, início da rampa e separação de níveis. PL01 foi esquema de grafo, não levantamento; PL02 não herda seus preenchimentos como piso físico. AD05/AD06/AD07 são propostas específicas não aprovadas; descrição e impacto em ESPECIFICACAO-ESPACIAL.md e no manifesto.
