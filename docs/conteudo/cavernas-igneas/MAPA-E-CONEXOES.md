# Mapa e conexões

O grafo é uma abstração documental. Nomes de áreas foram criados para organizar a pesquisa; não são nomes oficiais. Fonte/localizador e classe de cada nó/aresta constam nos arrays `areas` e `connections` do [manifesto](manifesto.json). F01 p. 3 é a referência cartográfica de época; F02/F04 são comparações Classic, com os limites de [fontes](REFERENCIA-E-FONTES.md).

```mermaid
flowchart TD
  A00 <--> A01
  A01 <--> A02
  A02 <--> A03
  A03 <--> A04
  A04 <--> A05
  A04 -. C15 .-> A03
  A03 <--> A06
  A06 <--> A07
  A06 <--> A08
  A07 <--> A09
  A08 <--> A09
  A09 <--> A10
  A09 <--> A11
  A09 <--> A12
  A12 <--> A13
  A03 <--> A14
  A13 -. C17 .-> A11
```

## Legenda de áreas

| ID | Nome documental |
| --- | --- |
| A00 | Exterior: Cleft of Shadow |
| A01 | Entrada |
| A02 | Aproximação |
| A03 | Encruzilhada |
| A04 | Ramal de Maur |
| A05 | Câmara de Oggleflint |
| A06 | Setor elemental |
| A07 | Via direta |
| A08 | Via elevada |
| A09 | Pontes de lava |
| A10 | Plataforma de Taragaman |
| A11 | Piso de Jergosh |
| A12 | Rampa final |
| A13 | Patamar de Bazzalan |
| A14 | Ramal sem saída dos troggs |

## Interpretação e limite

As arestas representam passagem física macro, não ordem obrigatória de mortes. Não há evidência suficiente para preencher `lock_condition`. C12 é inferência de adjacência macro, explicitamente `reconstrucao`; precisa de levantamento das junções antes de servir à autoria de grade. C15 é direcional e não certifica ponto seguro de aterrissagem. Os dois caminhos A07/A08 não devem ser colapsados no trabalho posterior.

O retorno documentado usa a entrada; não se inventou saída final. O grafo não modela teleporte de classe/item como corredor. Para ler o percurso principal, siga A01–A03–A06, escolha uma via e alcance A09; os ramos preservados devem ser verificados separadamente. Isso é leitura do grafo, não regra de progressão.

Alturas, largura, distâncias, casas, oclusão, bordas caminháveis e geometria interna de A09 estão sem medição. Não há certificação de ausência de portas, atalhos adicionais ou obstáculos. A revisão visual identificou os marcadores de referência, mas não produz planta de colisão. L05 impede afirmar que todos os caminhos/obstáculos foram reconstruídos. Nenhuma coordenada do desenho foi convertida em metro ou casa.

## Aprofundamento após a primeira entrega

F22 permitiu acrescentar A14/C16 e C17, além de qualificar A08 (O03). São indícios sem patch certificado. C17 tem risco e ponto de aterrissagem desconhecidos; a seta documental não aprova sua adaptação tática.

As [reconstruções extraídas](reconstrucoes.json) fornecem posições XYZ e caminhos de criaturas, com GUIDs por namespace. O [aprofundamento](APROFUNDAMENTO.md) explica a leitura. Esses pontos não são planta de colisão e não autorizam deduzir paredes, largura de ponte, atalhos ou LoS. A projeção espacial dos dados de emulador não substitui geometria de cliente identificado.

## Revisão espacial 0.3 — sem substituir o grafo

[PL01](PLANTA-DOCUMENTAL.svg) e [análise por área](PLANTA-E-MAPA-TECNICO.md) preservam A00–A14/C01–C17. IV02/IV03 distinguem marcador de setor de spawn e numeração de ordem. C09/C10 representam adjacência macro, não duas bocas físicas certificadas. C15/C17 carecem de aterrissagem/colisão. Nenhuma coordenada, escala ou dimensão histórica foi preenchida.

## Revisão 0.4 — especificação física rastreável

[PL02](PLANTA-ESPACIAL.svg) e [dados espaciais](espaco-descritivo.json) mantêm as 17 conexões acima. Cada aresta recebe estado físico e relação entre camadas; nenhuma ganha largura ou colisão por interpolação de pontos. O início do acesso A12 é localizado de forma candidata a oeste de A09 por F01 p.3 marcador 3, não deduzido de uma rampa curta em A11. A11/A13 permanecem em camadas distintas, com percurso completo e C17 desconhecidos. D15/IV13 registram a restrição adicionada em relação ao esquema PL01.
