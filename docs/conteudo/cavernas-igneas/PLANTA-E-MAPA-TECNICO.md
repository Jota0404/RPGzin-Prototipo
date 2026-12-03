# Seguimento espacial vigente — revisão 0.4

A entrega atual é [PL02](PLANTA-ESPACIAL.svg), com [especificação por região](ESPECIFICACAO-ESPACIAL.md). DS01/DS02 encerram as escolhas de patch/base: 1.12 e RD02 para posições/patrulhas. PL01 e os pré-requisitos abaixo são o registro da rodada 0.3; sua pendência de seleção foi superada, mas registro geométrico, superfícies, colisão e LoS continuam em aberto. O envelope final não representa um piso único; a rampa começa no lado oeste do setor central conforme F01, com continuidade completa ainda não levantada.

---

# Planta documental e passagem a mapa técnico

[Abrir PL01 — SVG](PLANTA-DOCUMENTAL.svg) · [Dados editoriais](planta-documental.json) · [Questões verificáveis](QUESTOES-VERIFICAVEIS.md)

PL01 é uma planta documental anotada sem escala, unidades ou casas. O painel esquerdo organiza o grafo A00–A14/C01–C17 sobre formas relativas esquemáticas confrontadas com F01 p.3 e F42. Não é cópia calibrada de nenhum mapa. O painel direito projeta somente RD02/F27, em referencial próprio; a posição de seus pontos não registra nem corrige a planta esquerda. Não há arte, cena ou conteúdo de jogo.

Legenda: **C** = confirmado somente no registro citado; **R** = reconstruído de fonte identificada; **U** = desconhecido. Nenhum C significa `confirmado_referencia` ou autenticidade 1.12. O fato visual C (rocha junto à lava, F41) não tem posição registrada no grafo e aparece como nota, não como vértice de colisão. Contornos das superfícies são R, não fronteiras caminháveis medidas.

## Formas, junções e camadas relativas

| Área | Forma e ligação | Camada de altura | LoS / obstáculos |
| --- | --- | --- | --- |
| A00 | Exterior esquemático; ligação de entrada, sem contorno levantado. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A01 | Entrada sinuosa; orientação relativa reconstruída dos mapas. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A02 | Aproximação estreita entre faces de rocha; larguras e teto desconhecidos. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A03 | Junção do setor trogg; número e posição exata de bocas não medidos. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A04 | Ramal de Maur com subida relatada; marcador setorial, não posição exata. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A05 | Câmara de Oggleflint; perímetro e acompanhantes sem confirmação histórica. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A06 | Setor elemental com ramificação; não fixar a boca do laço pelo grafo macro. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A07 | Via direta candidata; superfície aproximada, não corredor medido. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A08 | Laço/via elevada; separação vertical e ponto de reunião desconhecidos. | via elevada relatada; cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A09 | Rede de braços rochosos e pontes entre lava; contornos aproximados. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A10 | Plataforma de Taragaman no setor de lava; bordas expostas observadas no registro, não perímetro completo. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A11 | Piso final de Jergosh; nível inferior relativo ao acesso da saliência, sem cota. | piso final inferior relativo | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A12 | Rampa final; ligação inclinada candidata, sem inclinação ou comprimento medido. | transição por rampa | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A13 | Saliência de Bazzalan; nível superior relativo, aterrissagem de C17 desconhecida. | saliência superior relativa | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |
| A14 | Cul-de-sac de troggs relatado; forma e registro espacial desconhecidos. | cota desconhecida | Paredes/rocha sugeridas visualmente; espessura, teto, colisão e LoS desconhecidos. |

As faixas de rocha e lava em A09/A10 são aproximações cartográficas de superfícies candidatas. Não se pode deduzir que toda área vazia seja lava, que todo preenchimento seja caminhável ou que o contorno bloqueie visão. Não se deduz dano de lava nem resistência a queda. Nenhum objeto decorativo do dump foi convertido em bloqueador.

C09/C10 preservam a alternativa macro do grafo anterior. O desenho não afirma duas bocas distintas em A09: a reunião pode ocorrer antes da lava. C15 e C17 são saltos/quedas relatados, sem altura ou aterrissagem validada; permanecem tracejados e direcionais. A14 é apenas posição editorial de um setor ainda não registrado.

## Confronto espacial e separação das populações

F42 agrega Maur e Oggleflint no marcador 1: usá-lo como ponto preciso de Oggleflint produziria registro injustificado. F01 e F42 também usam números diferentes para rampa/Jergosh; a diferença é de legenda e não prova mudança de mundo ou ordem. A forma macro converge, mas a ancestralidade das imagens é desconhecida.

O inset RD02 deriva de todas as 136 linhas `creature` de F27, sem omissões por conveniência. São 147 pontos de `creature_movement`, distribuídos por nove GUIDs; as linhas indicam sequência configurada, não trajeto observado, largura de corredor, aggro ou caminho de retorno. Pontos coincidentes podem se sobrepor. Os quatro chefes têm rótulo B01–B04; nenhuma posição RD01/RD03 foi incorporada. Transformação e limites do inset estão no JSON.

As camadas A11/A12/A13 são relações inferior/rampa/saliência; não há cotas de terreno. Os Z crus de chefes no inset pertencem apenas a RD02 e não calibram essas camadas. Não foi certificado que uma única transformação afim registre todo o mapa ilustrado ao mundo 3D.

## O que falta para mapa técnico

1. Decisão expressa do patch e escolha entre prova histórica pendente ou reconstrução identificada como base. Aprovar 1.12 sozinho não resolve geometria.
2. Marcos comuns verificáveis entre desenho, registro visual e coordenadas da mesma versão; esclarecer junção do laço, cul-de-sac e rampa/saltos.
3. Superfícies por nível, curvas de borda e ligações com altura suficiente para distinguir passagens sobrepostas; medir largura/comprimento apenas quando houver origem e unidade justificadas.
4. Separar superfície caminhável, parede, obstáculo, vazio/lava, colisão e bloqueio de visão por observação/teste próprio; documentar limites de cada resultado.
5. Registrar cada posição e ciclo de patrulha com orientação/esperas, composição inicial e teste de pull isolado; não derivar aggro da proximidade ou de vídeo mass pull.
6. Especificar retorno/evade/reset/respawn e estados de missão com evidência temporal/condicional ou decisão explícita de adaptação.
7. Só depois definir escala técnica/de casas e regras adaptadas. Os SVG units são coordenadas editoriais e não unidades do mundo.

## Reprodutibilidade e limite da rodada

`node docs/conteudo/cavernas-igneas/gerar-planta.cjs` regenera o SVG de JSON + RD02. O gerador não consulta rede e não altera dados crus. A validação compara geração, IDs, cobertura e arquivos; não certifica história nem acessibilidade física.

F37 não forneceu binário: ModDB retornou 403 e GameFront redirecionou ao catálogo. O port F42 foi inspecionado no commit fixado, mas é de 2017. Vídeos F39–F41 foram examinados em amostras datadas pela publicação; não houve percurso integral legível, build visível, pull isolado ou ciclo morte→reaparecimento. Esses limites encerram as tentativas equivalentes desta rodada, sem declarar exaustão de fontes futuras ou aceite do bloco.

F47/F48 completam a triagem dos cinco links RFC de F38: quatro vídeos acessíveis foram amostrados, um está indisponível. F47 acrescenta apenas contexto visual geral; 3:27 é ilegível e não sustenta registro de ponte/junção. IV12 documenta a hipótese e o limite. Não se afirma inspeção integral de todos os quadros.
