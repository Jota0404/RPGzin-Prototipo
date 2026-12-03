# Especificação espacial descritiva — PL02

[Planta anotada](PLANTA-ESPACIAL.svg) · [Prévia](PLANTA-ESPACIAL.png) · [Contornos/regiões/camadas](espaco-descritivo.json) · [Vínculos e transformações RD02](vinculos-espaciais-rd02.json) · [Decisões](DECISOES.md)

DS01 aprova a referência Vanilla 1.12. DS02 encerra a seleção: RD02 é base de posições/patrulhas, com RD01/RD03 auxiliares. Não há nova seleção pendente. Este documento descreve geometria sem aprová-la como base de jogo nem certificá-la como 1.12. Nenhum dado depende de runtime, Unity ou escala em casas.

## Canais de evidência e certeza

- **H — evidência histórica:** F01 é guia de época sem patch certificado; F39–F47 têm amostras publicadas em 2006, sem registro geométrico completo. Não contêm malha autenticada de 1.12.
- **A — reconstrução adotada:** somente posições/patrulhas RD02/F27, com coordenadas, orientação, ordem e esperas preservadas. Não adota aggro, timers, IA ou geometria.
- **R — reconstrução cartográfica:** contornos simplificados em pixels F42 (port 2017). Fonte visual identificada, sem unidade de mundo. F50 é observação Classic publicada em 2023, em canal posterior explícito.
- **U — desconhecido:** superfície/colisão/LoS, vértices ocultos, cotas, passagens sobrepostas e registro não demonstrados. `null` não significa vazio ou ausência.
- **P — adaptação proposta:** AD05–AD07; nenhuma aprovada/aplicada.

## Contornos, superfícies e perigos

SF01–SF22 são descrições rastreáveis. Os vértices foram anotados manualmente na imagem F42 de 512×512 e arredondados; não são malha do cliente. O contorno delimita uma forma visível aproximada, não uma parede física. Pixel não representa largura de corredor nem distância de movimento. Não se supõe que o vazio ao redor seja sólido, lava ou vazio transitável. SF19–SF21 conservam faixas de relevo aparentes do cânion; SF22 registra uma fenda/brilho sem classificar seu piso. Não se convertem em paredes, passagens ou lava por conveniência.

| ID | Elemento | Áreas semânticas | Papel / camada | Evidência |
| --- | --- | --- | --- | --- |
| SF01 | Entrada curva e bolsa inicial | A01 | envelope_projetado / HL00 | F42: imagem 512×512; contorno visual aproximado |
| SF02 | Gargalo de aproximação | A02 | envelope_projetado / HL00 | F42: imagem 512×512; contorno visual aproximado |
| SF03 | Envelope do cânion com faixas paralelas | A03, A14 | envelope_projetado / HL00 | F42: x≈350–509, y≈166–379; sul arredondado e faixas paralelas. A14 não individualizado. |
| SF04 | Bolsa oeste e conexão do topo | A04, A05 | envelope_projetado / HL00 | F42: x≈263–337, y≈93–199; correspondência com A04/A05 é hipótese espacial, não certificada pelo marcador 1. |
| SF05 | Conector entre setores superiores | A03, A06 | envelope_projetado / HL00 | F42: x≈327–380, y≈121–177; atribuição ao grafo macro incerta. |
| SF06 | Transição oeste para o setor de lava | A06, A07, A08 | envelope_projetado / HL00 | F42: x≈278–329, y≈187–310; não individualiza os dois ramos do laço. |
| SF07 | Envelope externo do setor de pontes | A09 | envelope_projetado / HL00 | F42: imagem 512×512; contorno visual aproximado |
| SF08 | Faixa rochosa norte–sul no cruzamento | A09, A10 | faixa_rochosa / HL02 | F42: cruzamento do mapa, x≈194–231/y≈233–357; bordas simplificadas; não largura medida. |
| SF09 | Faixa rochosa transversal | A09, A10 | faixa_rochosa / HL02 | F42: imagem 512×512; contorno visual aproximado |
| SF10 | Plataforma central candidata | A10 | plataforma / HL02 | F42: marcador 2 / cruzamento; F50: 4:17; personagens sobre rocha entre lava |
| SF11 | Mancha de lava NW | A09 | perigo_lava_candidato / HL02 | F42: mancha visual no setor central; cobertura parcial, não inventário de todos os perigos. |
| SF12 | Mancha de lava NE | A09 | perigo_lava_candidato / HL02 | F42: mancha visual no setor central; cobertura parcial, não inventário de todos os perigos. |
| SF13 | Mancha de lava SW | A09 | perigo_lava_candidato / HL02 | F42: mancha visual no setor central; cobertura parcial, não inventário de todos os perigos. |
| SF14 | Mancha de lava SE | A09 | perigo_lava_candidato / HL02 | F42: mancha visual no setor central; cobertura parcial, não inventário de todos os perigos. |
| SF15 | Trecho de acesso periférico oeste | A09, A12 | eixo_projetado_sem_largura / HL04 | F01: p.3, marcador 3 da rampa; F42: faixa periférica oeste; projeção sem cota |
| SF16 | Envelope projetado da câmara final | A11, A12, A13 | envelope_multinivel / HL00 | F42: x≈75–243, y≈376–492; não é polígono de piso único; saliência deve ficar em camada própria. |
| SF17 | Saliência de Bazzalan sem borda levantada | A13 | superficie_superior_sem_contorno / HL05 | F01: p.4; posição elevada de Bazzalan; F42: marcador 4; câmara final |
| SF18 | Ressalto/pilar rochoso visto junto à plataforma | A09, A10 | obstaculo_visual_sem_colisao / HL02 | F50: 4:17; ressalto rochoso ao fundo |
| SF19 | Relevo aparente da faixa oeste do cânion | A03 | relevo_visual_sem_colisao / HL00 | F42: setor oriental alongado; faixas visíveis no interior de SF03 |
| SF20 | Relevo aparente da faixa central do cânion | A03 | relevo_visual_sem_colisao / HL00 | F42: setor oriental alongado; faixas visíveis no interior de SF03 |
| SF21 | Relevo aparente da faixa leste do cânion | A03 | relevo_visual_sem_colisao / HL00 | F42: setor oriental alongado; faixas visíveis no interior de SF03 |
| SF22 | Fenda/brilho entre faixas; superfície indeterminada | A03 | feicao_visual_nao_classificada / HL00 | F42: setor oriental alongado; faixas visíveis no interior de SF03 |

SF07 é o envelope de um setor que inclui rocha e lava. SF08/SF09/SF10 são faixas/plataforma candidatas; SF11–SF14 representam apenas manchas de lava exemplificadas. Não é inventário completo de bordas perigosas. F50 4:17 permite observar personagens sobre rocha entre lava e um ressalto ao fundo; não calibra seus vértices no Atlas. SF18 não recebe posição, colisão ou LoS por essa observação. Outros brilhos laranja em F42 podem incluir paredes: não foram automaticamente classificados como piso de lava.

## Alturas e ligações entre níveis

HL00 é contexto/projeção de nível desconhecido. HL02 descreve pontes/plataforma sem cota. HL03 é piso final inferior relativo, HL04 acesso/rampa e HL05 saliência superior. São relações descritivas, não fatias arbitrárias de Z. SF16 é o envelope projetado de uma câmara com sobreposição; não pode ser preenchido como um único piso caminhável. PL02 repete esse envelope nos cartões de nível apenas como contexto; o contorno de cada superfície continua desconhecido.

A12 começa no acesso oeste do setor A09, segundo F01 p.3 marcador 3. F42 permite descrever um trecho periférico em SF15; não autoriza fechar a rampa inteira por uma linha reta até Bazzalan. Essa restrição corrige a impressão possível do preenchimento de PL01, que era esquema de grafo. A11/A13 não são unidos por um piso plano. C13/C14 conservam relações macro; C17/C15 não ganham aterrissagem ou altura. Não existe nova passagem criada para ligar pontos RD02.

| Conexão | Origem / destino | Situação física | Relação de altura |
| --- | --- | --- | --- |
| C01 | A00 ↔ A01 | ligacao_macro_documentada_sem_medidas | nível/cota desconhecidos |
| C02 | A01 ↔ A02 | ligacao_macro_documentada_sem_medidas | nível/cota desconhecidos |
| C03 | A02 ↔ A03 | ligacao_macro_documentada_sem_medidas | nível/cota desconhecidos |
| C04 | A03 ↔ A04 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C05 | A04 ↔ A05 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C06 | A03 ↔ A06 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C07 | A06 ↔ A07 | ligacao_macro_documentada_sem_medidas | nível/cota desconhecidos |
| C08 | A06 ↔ A08 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C09 | A07 ↔ A09 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C10 | A08 ↔ A09 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C11 | A09 ↔ A10 | ligacao_macro_documentada_sem_medidas | nível/cota desconhecidos |
| C12 | A09 ↔ A11 | ligacao_macro_documentada_sem_medidas | nível/cota desconhecidos |
| C13 | A09 ↔ A12 | ligacao_macro_documentada_sem_medidas | HL02→HL04; início oeste candidato |
| C14 | A12 ↔ A13 | ligacao_macro_documentada_sem_medidas | HL04→HL05; continuidade não levantada |
| C15 | A04 → A03 | trajeto_fisico_nao_levantado | subida/queda local sem cotas |
| C16 | A03 ↔ A14 | trajeto_fisico_nao_levantado | nível/cota desconhecidos |
| C17 | A13 → A11 | trajeto_fisico_nao_levantado | HL05→HL03; queda relatada, aterrissagem desconhecida |

## Referenciais, orientação, origem e escala

F42 mantém origem no canto superior esquerdo, u para direita e v para baixo. TC01 usa `tela_x=50+1.35*u; tela_y=210+1.35*v`, sem rotação; o fator é somente ampliação gráfica. Não há conversão para coordenadas do mundo. RD02 mantém X/Y/Z/orientation e faixas de patch em seu referencial original. TR01 projeta `u=-Y; v=-X`; essa troca com inversões não transforma orientation em outro heading nem altera os valores originais. Z permanece separado.

TR01 para o painel: escala gráfica uniforme 1.452389012341955; translação (1214.2826762390275, 221.78138305419535). A escala é calculada dos limites das posições/waypoints apenas para enquadrá-los na página. Não é escala da caverna e não prova chão/parede. Nenhum spawn é movido, eliminado ou encaixado em polígono.

## Ensaio TR02 e relação com RD02

Pergunta IV13: uma similaridade entre o desenho e os pontos é suficiente? Ajuste com B02→marcador 2 e B03→marcador 3 de F42; B04→marcador 4 é teste fora do ajuste. Centros dos números foram escolhidos editorialmente em pixels, não levantados como posições exatas. B01 foi excluído: marcador 1 agrega Maur/Oggleflint e não pode ser controle individual.

Modelo em u=-Y/v=-X: qx=a*u−b*v+tx; qy=b*u+a*v+ty. Parâmetros: a=1.022900014329915; b=-0.049166217005306496; tx=353.4888612021756; ty=38.2732701136122. Rotação do ensaio -2.751833329743849 graus; escala 1.0240809324515094 pixels por unidade do dump. **Ensaio não adotado** como registro de geometria.

B04 previsto em (223.02188304954447, 439.13421009126364), centro editorial consultado (224, 456), resíduo (-0.9781169504555294, -16.86578990873636) e módulo 16.89412862548411 pixels. Não há tolerância de aceitação escolhida. Esse erro não é distância no mundo, e concordância aproximada de um terceiro chefe não valida bordas ou camadas.

B01 teria projeção de ensaio (321.1440168041249, 191.10347843702382); isso não o coloca no marcador 1 nem certifica a bolsa oeste como seu piso. A hipótese regional é explícita em RG04/D15. Para todas as 136 linhas e todos os waypoints, surface_id e layer continuam null. Áreas semânticas dos chefes são as do manifesto anterior; atribuição semântica não é pertencimento físico a um polígono.

A relação geometria/população é portanto rastreável como hipótese e lacuna: fonte/área de chefe, controles candidatos e teste de registro estão identificados; demais criaturas não recebem sala por proximidade. Trajetos configurados adotados são mantidos inteiros mesmo onde saem do envelope cartográfico. Nenhuma parte é recortada para fazê-los caber.

## Perfis verticais das patrulhas adotadas

| GUID RD02 | Pontos | Z mínimo | Z máximo | Atribuição física |
| --- | --- | --- | --- | --- |
| 1754 | 6 | -61.62 | -42.94 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 1756 | 20 | -21.8267 | -6.86676 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48640 | 22 | -62.96 | -54.3 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48642 | 31 | -49.87 | -18.0731 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48648 | 9 | -60.8065 | -35.323 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48655 | 6 | -63.8809 | -59.9511 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48669 | 9 | -62.0471 | -60.5234 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48696 | 32 | -26.6324 | -20.9371 | Sem superfície/camada atribuída; ordem e XYZ preservados |
| 48707 | 12 | -25.24 | -18.64 | Sem superfície/camada atribuída; ordem e XYZ preservados |

As amplitudes Z distinguem os dados 3D de uma linha achatada: cada ponto tem XYZ original no arquivo de vínculos. Não se inferem rampas, degraus ou elevadores entre dois pontos. Segmento é ordem configurada; a trajetória física entre pontos, o fechamento do ciclo, navegação, LoS, aggro e retorno não foram observados por isso. A diferença Z B04−B03 (29.62284 no dump) não é altura medida entre dois pisos nem alcance de salto.

## Prontidão por região

### RG01 — Exterior (A00)

**Forma:** Sem contorno exterior neste levantamento.

**Níveis:** Sem relação altimétrica medida com a instância.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos não levantados em F42; registro e versão por feature no JSON.

**RD02 adotado:** RD02 cobre o mapa 389; não extrapolar posições ao exterior.

**Limites:** A00 externo não compartilha o referencial RD02/map389; portal não medido.

**Prontidão:** Somente ligação lógica C01. Conversão técnica integral: **não pronta**.

### RG02 — Entrada e aproximação (A01, A02)

**Forma:** Bolsa curva seguida de gargalo sinuoso; superfícies estreitam relativamente.

**Níveis:** Cotas desconhecidas; não interpolar desnível por nuvem de criaturas.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF01, SF02 em F42; registro e versão por feature no JSON.

**RD02 adotado:** Pontos de entrada no RD02 permanecem sem atribuição a polígono/camada.

**Limites:** Sem largura mínima, teto ou posição exata do portal; brilhos laranja não classificados automaticamente como lava.

**Prontidão:** Forma relativa e sequência C01–C03 documentadas; sem prontidão métrica. Conversão técnica integral: **não pronta**.

### RG03 — Cânion e ramal sem saída (A03, A14)

**Forma:** Envelope alongado, faixas paralelas e bolsa arredondada ao sul.

**Níveis:** Faixas podem ter diferenças de nível; alturas e cruzamentos não identificados.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF03, SF05, SF19, SF20, SF21, SF22 em F42; registro e versão por feature no JSON.

**RD02 adotado:** GUIDs troggs/waypoints preservados, sem tomar o envelope de pontos por parede.

**Limites:** A14 não individualizado no contorno; nenhuma faixa foi declarada nova passagem.

**Prontidão:** Envelope relativo apenas; junções finas e A14 insuficientes. Conversão técnica integral: **não pronta**.

### RG04 — Câmara/ramal de Maur e Oggleflint (A04, A05)

**Forma:** Bolsa oval oeste com conexão estreita; associação ao grafo é hipótese de registro.

**Níveis:** Subida/queda relatadas; sem rampa e aterrissagem levantadas.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF04 em F42; registro e versão por feature no JSON.

**RD02 adotado:** B01 tem área semântica A05, mas nenhum polígono/camada aceito; não deslocar B01 para o marcador 1.

**Limites:** Marcador 1 é setorial e não prova o ponto de Oggleflint; ensaio TR02 não fornece controle independente para a bolsa.

**Prontidão:** Forma candidata identificada; associação espacial A04/A05 ainda insuficiente. Conversão técnica integral: **não pronta**.

### RG05 — Setor elemental e laço (A06, A07, A08)

**Forma:** Transição sinuosa entre bolsa superior, cânion e setor de lava.

**Níveis:** A08 elevado relatado; relação exata com A07 desconhecida.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF05, SF06 em F42; registro e versão por feature no JSON.

**RD02 adotado:** Patrulhas atravessam amplitudes de Z no RD02; isso não cria superfícies ou ligações no mapa.

**Limites:** Não há traçado verificável completo separando A07/A08; C09/C10 continuam macro.

**Prontidão:** Corredor/ramificação parcial; não pronto para topologia técnica fina. Conversão técnica integral: **não pronta**.

### RG06 — Pontes e plataforma de Taragaman (A09, A10)

**Forma:** Rede rochosa com cruzamento e manchas de lava entre braços; plataforma central.

**Níveis:** Rocha sobre/junto à lava observada em F50; altura vertical não medida.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF07, SF08, SF09, SF10, SF11, SF12, SF13, SF14, SF18 em F42; registro e versão por feature no JSON.

**RD02 adotado:** B02 é marco candidato de TR02; nenhuma superfície atribuída aos demais pontos. Trajeto 48707 tem Z configurado, não borda de ponte.

**Limites:** Bordas parcialmente ocultas; pilares não localizados em XY; sem colisão, LoS, dano ou largura.

**Prontidão:** Melhor documentada para forma relativa: cruzamento/plataforma/perigos candidatos. Continua sem escala/colisão para conversão técnica. Conversão técnica integral: **não pronta**.

### RG07 — Piso final de Jergosh (A11)

**Forma:** Câmara final irregular, separada da saliência superior no modelo descritivo.

**Níveis:** HL03 piso inferior relativo a HL05; sem cotas de piso.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF16 em F42; registro e versão por feature no JSON.

**RD02 adotado:** B03 preservado em (-376.811,209.224,-21.801); Z de criatura não é amostra de chão certificada.

**Limites:** Envelope inclui projeção de níveis distintos; não preencher toda a área como piso caminhável ou lava.

**Prontidão:** Câmara e nível relativo documentados; limite do piso inferior não levantado. Conversão técnica integral: **não pronta**.

### RG08 — Acesso elevado e saliência de Bazzalan (A12, A13)

**Forma:** Acesso começa a oeste do setor central; continuidade até saliência não levantada integralmente.

**Níveis:** HL04 é transição; HL05 acima do piso de Jergosh. Sem comprimentos, inclinação ou clearance.

**Certeza/evidência:** F01: guia de época sem patch certificado; F39–F47: amostras publicadas em 2006, sem registro preciso. F50 é observação Classic posterior quando aplicável. Contornos SF15, SF16, SF17 em F42; registro e versão por feature no JSON.

**RD02 adotado:** B04 preservado em (-384.867,146.045,7.82184), diferença Z para B03 é 29.62284 no dado, não altura certificada da saliência.

**Limites:** Não desenhar rampa curta nascendo em A11 sem prova. C17 sem borda de partida/aterrissagem.

**Prontidão:** Relação acesso/saliência/piso suficiente como requisito descritivo; rampa completa e colisão insuficientes. Conversão técnica integral: **não pronta**.

A09/A10 possuem melhor cobertura de forma relativa e interface rocha/lava para futura especificação. A11/A13 possuem a relação entre níveis como requisito preservado. A01/A02 oferecem sequência e contorno macro. As outras regiões permanecem mais incertas. Nenhuma dessas avaliações certifica metragem, largura útil ou colisão; o próximo trabalho técnico deverá preservar os nulls até medi-los ou registrar uma adaptação aprovada.

## Propostas específicas onde falta geometria

| ID | Proposta não aprovada | Impacto na fidelidade | Alternativa |
| --- | --- | --- | --- |
| AD05 | Adotar apenas os envelopes/contornos relativos F42 de PL02 como referência provisória de geometria; manter dimensões e colisões sem valor até levantamento próprio. | Permite próxima especificação de forma com origem posterior explícita; não equivale à geometria Vanilla nem resolve registro com RD02. | Manter pendente e levantar evidência geométrica discriminante. |
| AD06 | Na futura conversão, não disponibilizar C15/C17 como ligações jogáveis até validar partida e aterrissagem; manter o registro documental e o retorno pelas ligações bidirecionais existentes. | Remove atalhos relatados nessa versão de projeto; evita inventar altura/aterrissagem, mas reduz fidelidade potencial. | Manter pendente e levantar evidência geométrica discriminante. |
| AD07 | Se a conversão precisar avançar antes da observação contínua, representar A07/A08 reunindo-se antes da entrada em A09, sem criar segunda boca no setor de lava. | Escolhe uma hipótese de microtopologia sem prova histórica. C09/C10 continuam adjacências macro no dossiê; nenhuma mudança atual no grafo. | Manter pendente e levantar evidência geométrica discriminante. |

Essas são as decisões ainda pertinentes caso a futura conversão avance antes da prova geométrica. Patch e seleção RD02 não voltam à pauta. Aceitar a documentação PL02 não aprova automaticamente AD05–AD07, dimensões ou colisões.

## Investigação e limites desta rodada

F42 foi revisitado com hipótese nova: contornos por região, separação de níveis e teste de registro, conferindo o mesmo SHA256 do BLP já catalogado. F01 p.3 foi confrontado especificamente para localizar o início da rampa. F49 fornece pista metodológica posterior; não foi obtida malha 1.12 autenticada. F50 foi inspecionado em quadros 3:39/4:17/4:53/5:13, sem transformar edição de vídeo em travessia contínua. Guias atuais de Forever/Retail encontrados na busca não foram usados como prova da geometria Vanilla.

Próximo teste discriminante: cliente 1.12 identificado com WDT/WMO e transformações de colocação, ou percurso visual contínuo com marcos verificáveis e observação dos níveis. Registros de criaturas/waypoints sozinhos não resolvem o teste. Não há bloqueio novo que exija reabrir a seleção de base.

## Reprodução documental

`node docs/conteudo/cavernas-igneas/gerar-espaco.cjs` regenera SVG, vínculos RD02 e este documento a partir de espaco-descritivo.json, manifesto e dados crus. `--check` apenas compara os artefatos. A prévia PNG é renderização do SVG inspecionada, sem informação geométrica adicional. Sem runtime, rede, Unity ou testes E0/E1. Aceite espacial pendente; E5 não concluído.
