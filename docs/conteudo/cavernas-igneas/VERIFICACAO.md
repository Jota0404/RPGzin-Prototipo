# Verificação da entrega

## Rodada espacial 0.4 — decisões e dados

Retomada de `9d4580256945686d20fd6805ece4daea47b0cef6`, branch documental correta e checkout inicialmente limpo. DS01/DS02 registram a aprovação expressa de 1.12 e adoção de RD02 para posições/patrulhas; a comparação de bases como seleção foi encerrada. Aggro, timers, mecânicas, geometria e fidelidade não foram aprovados por extensão.

### Validação documental

`node docs/conteudo/cavernas-igneas/validar.cjs`: **PASS**. 229 IDs, oito lacunas cobertas, 15 divergências e 13 investigações. O validador confere decisões, IDs/referências, tabelas, links locais, grafo original e a correspondência dos artefatos PL01/PL02. L01 encerra apenas decisão de referência; L02–L07 permanecem impeditivas, L08 aberta.

### Dados espaciais e conexões

Oito regiões, 22 features, cinco camadas descritivas e 17 conexões preservadas. **136 posições e 147 waypoints/nove sequências RD02 conferidos linha a linha**, incluindo XYZ, orientation, ordem, esperas e chaves de origem. Zero atribuições aceitas a superfície física. Projeção e ensaio de registro são separados; nenhum ponto foi deslocado/recortado para caber em contorno. O ensaio TR02 não foi adotado; B01 excluído dos controles e B04 testado fora do ajuste. Dados crus `reconstrucoes.json` sem alterações em relação ao HEAD de entrada; RD01/RD03 intactos e separados.

### Planta, prévia e reprodução

`node docs/conteudo/cavernas-igneas/gerar-espaco.cjs --check`: **PASS** para SVG, vínculos JSON e especificação Markdown. O gerador usa apenas biblioteca padrão; não depende de runtime de jogo ou rede. SVG XML analisado com ElementTree; prévia PNG 2100×2100 renderizada com `sharp` e inspecionada visualmente. Hashes de SVG normalizado em LF e PNG ficam em `previsualizacao-espacial.json`; o validador detecta prévia desatualizada. Camadas finais estão separadas, sem contorno de piso inventado. PL01 anterior fica preservada como registro 0.3.

`node --check` em `gerar-espaco.cjs` e `validar.cjs`: **PASS**. A hash documental dos dados crus normaliza apenas CRLF/LF, sem alterar conteúdo ou coordenadas; hashes do snapshot SQLite/ZIP F27 continuam preservados.

### Whitespace e escopo

`git diff --check` e verificação do diff staged: **PASS**. Arquivos alterados somente em `docs/conteudo/cavernas-igneas/`; temporários de pesquisa removidos. Sem testes E0/E1, código/cenas de jogo ou documentos compartilhados. Commit local consultável em `git log -1`; sem push ou merge.

### Limite de aceite

Estrutura válida não prova geometria 1.12, colisão, largura, LoS ou percurso completo de rampa. Nenhuma região integralmente pronta para conversão métrica; A09/A10 têm melhor forma relativa, A11/A13 preservam relação entre níveis, demais limites por região na especificação. AD05–AD07 não aprovadas. Entrega espacial aguardando aceite; E5 e CON-06/07/08 não concluídos.

## Registros históricos de validação

Resultados abaixo descrevem rodadas anteriores; menções de aprovação/seleção pendente foram superadas por DS01/DS02.

## Escopo

Verificação documental independente de E0/E1. Nenhuma suíte Unity, build, teste de núcleo ou rede de jogo faz parte desta entrega. O validador não prova que o conteúdo corresponde ao servidor histórico.

## Comandos reproduzíveis

Na raiz do clone exclusivo:

```text
node docs/conteudo/cavernas-igneas/validar.cjs
git diff --check 85a5c654ad4c11795bf219147ea96b5cb24e983c --
git diff --name-only 85a5c654ad4c11795bf219147ea96b5cb24e983c --
git status --short --branch
```

## Critérios automatizados

- JSON válido, versão e referência provisória explícitas.
- IDs globais únicos e referências internas resolvidas, inclusive tipo de destino.
- Evidência/localizador por registro histórico; classificação distinta de reconstrução/adaptação.
- Quantidades positivas ou nulas; soma dos membros conhecidos igual ao grupo; nenhuma quantidade nula transformada em zero.
- Tipos e instâncias separados; tabelas de contagens reconciliadas com o manifesto.
- Grafo conectado, retorno macro dos chefes, direção de queda e diagrama reconciliado com arestas.
- Chefes comparados ao elenco das fontes; localização relativa e ligação de cada mecânica.
- Links locais existentes e diff limitado à pasta autorizada.
- `git diff --check` contra a base.

## Revisão histórica manual

Fonte, versão e localizador foram revisados. Páginas de guias foram abertas; a página cartográfica do guia de época foi renderizada e inspecionada. Material Classic não foi elevado a confirmação de 1.12. Comentários de versão posterior em ACID e diferenças de IDs foram preservados. Não se copiou agenda temporal de emulador. Limitações por fonte e acessos sem conteúdo aproveitável constam em REFERENCIA-E-FONTES.md.

Todos os chefes encontrados nas fontes aproveitadas foram reconciliados. Isso não certifica todos os mobs/spawns: L02–L07 permanecem impeditivos para aceite integral. Áreas têm localização macro; posições exatas, trajetos, microtopologia e aggro continuam explicitamente incertos. Os nulos significam desconhecimento.

## Resultado da primeira entrega (0.1)

Execução em 03/12/2026: **PASS**. Foram conferidos 123 IDs, 354 referências internas, 14 áreas, 15 conexões, 8 tipos comuns/servos, 4 registros de spawn de chefes, 11 observações de grupo, 2 regiões de patrulha, 4 chefes e 16 mecânicas candidatas. Os 14 links locais existentes na execução passaram. O validador encontrou dez arquivos novos, todos dentro da pasta autorizada. `git diff --check` não apontou problemas.

Esses números medem o inventário documental, não cobertura completa de spawns ou trajetos históricos. Resultado histórico explícito: **NOT_PROVEN**. Não foram executados testes de E0/E1. Os downloads temporários da conferência visual foram removidos; o hash e a URL do original foram preservados.

## Resultado da continuação (0.2)

Execução em 03/12/2026 após os acréscimos e remoção dos temporários: **PASS**. Manifesto com 160 IDs únicos e 512 referências internas resolvidas; 15 áreas, 17 conexões, 17 mecânicas candidatas e 29 links locais verificados. Todos os 13 arquivos novos/alterados em relação à base documental permanecem dentro da pasta autorizada.

O validador passou a conferir também os três conjuntos auxiliares: 1.020 tuplas com chaves documentais únicas; GUIDs de grupos e caminhos resolvidos no próprio conjunto; templates e quantidades reconciliados; coordenadas e timers finitos; tabelas do aprofundamento consistentes com os dados. As 402 linhas de spawn e os 353 waypoints são a soma de **conjuntos sobrepostos**, não o tamanho da masmorra. As 108 ligações por GUID também incluem versões distintas. RD01 tem 133 spawns, RD02 136 e RD03 133. O pareamento exato entry+XYZ de RD01/RD02 confirmou 121 correspondências, sem tolerância espacial ou inferência de identidade histórica.

O extrator foi executado com biblioteca padrão: gzip lido como texto, SQLite aberto somente para leitura, delta interpretado como tuplas sem executar SQL. Os hashes do dump-base e do SQLite foram conferidos; o ZIP vMaNGOS coincidiu com o digest publicado do asset. Depois de ajustar o recorte para tabelas existentes, a extração foi repetida para atualizar somente os dados afetados.

Revisão manual: campos históricos nulos preservados; metadados de versão e ancestralidade registrados; nenhuma fonte promovida a `confirmado_referencia`; ramal/salto rastreados no grafo; conflitos G05/D08 e ranks concorrentes explícitos. A leitura HTTP de F36 distinguiu publicação antiga de revisão recente, sem importar o texto atual como evidência de 2006.

`git diff --check` passou. A revisão do diff ficou limitada ao dossiê; os downloads globais e scripts temporários foram removidos após verificar o caminho absoluto da pasta criada nesta rodada. Nenhum build, teste Unity, rede de jogo ou suíte de E0/E1 foi executado. A integridade estrutural passou; fidelidade histórica integral continua **NOT_PROVEN**, e L01–L07 continuam bloqueando o aceite integral.
# Registro da continuação 0.3

Data: 2026-12-03. Entrada: `dff0c422cce7641f73137975abc24402f1f8a3a0`, na branch documental, sem alterações locais posteriores. Este registro acrescenta a validação da rodada; registros anteriores deste arquivo são mantidos.

## Validador documental

`node docs/conteudo/cavernas-igneas/validar.cjs`: **PASS**. São 189 IDs, 764 referências resolvidas, 15 áreas, 17 conexões e 42 links locais. IV01–IV12 cobrem as oito lacunas e as 14 divergências. Referências, colunas de tabelas, relações do grafo, conjunto de chefes e correspondências com os dados crus são verificados. Fontes F01–F48 permanecem com versão/localizador/limitação; `full_historical_fidelity: NOT_PROVEN`.

## Planta e geração

`node docs/conteudo/cavernas-igneas/gerar-planta.cjs --check`: **PASS**. SVG corresponde ao JSON/gerador; contém exatamente A00–A14/C01–C17, 136 posições e nove sequências de waypoint de RD02. As 147 linhas de waypoint pertencem somente a F27. Painel próprio, sem registro no desenho macro. Nenhuma escala, unidade, coordenada histórica ou classificação `confirmado_referencia` acrescentada.

XML do SVG analisado com `xml.etree.ElementTree`: **PASS**. Renderização local com a biblioteca `sharp` disponível, seguida de inspeção visual: **PASS**, incluindo ajuste de rótulo C11 e conferência de legenda/limites. Prévia raster e downloads de pesquisa eram temporários e foram removidos; o artefato entregue é o SVG autônomo. `node --check` em ambos os arquivos CJS: **PASS**.

## Preservação e isolamento

Comparação recursiva com o manifesto do HEAD de entrada: **2206 campos anteriores preservados**, exceto a versão do manifesto deliberadamente atualizada para 0.3.0. Novas notas e seguimentos não substituem as resoluções anteriores. `reconstrucoes.json` permanece idêntico ao commit de entrada, com 1020 tuplas nos três conjuntos separados. O validador também restringe arquivos alterados à pasta deste dossiê e confere a branch. Nenhum teste de E0/E1 executado; nenhum arquivo externo ao dossiê alterado por esta rodada.

## Verificação de whitespace

`git diff --check`: **PASS**. O validador executa adicionalmente a verificação desde a base documental. O commit local pode ser consultado por `git log -1`; seu SHA não é inserido no próprio conteúdo. Sem push ou merge.

## Alcance da validação

Validação estrutural e visual não certifica patch, posição no mundo, colisão, LoS, aggro ou respawn. L01–L07 continuam bloqueando aceite integral; nenhum CON-06/07/08 ou E5 encerrado, e nenhum aceite presumido.

---
