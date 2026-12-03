# Seguimento vigente — revisão 0.4

IV01 foi respondida por DS01: 1.12 aprovado. A seleção de base em IV05/IV11 foi respondida por DS02: RD02 adotado para posições/patrulhas. Não reabrir essas decisões nem pedir aprovação novamente. Os textos 0.3 abaixo são registro histórico, preservados; as hipóteses de fidelidade continuam abertas. IV13 trata da especificação espacial e do ensaio de registro, sem mudar coordenadas.

---

# Questões verificáveis e investigação discriminante

Rodada 0.3, 2026-12-03; retomada de `dff0c422cce7641f73137975abc24402f1f8a3a0`. Nenhuma aprovação nova. As conclusões anteriores permanecem nos registros originais; os acréscimos abaixo restringem o que se pode inferir. Todas as lacunas L01–L08 e divergências D01–D14 estão cobertas.

As fontes F37–F46 têm versão e localizador no catálogo. “Observado” significa observado nas amostras indicadas, sem atestar build, servidor ou totalidade da execução. Concordância entre bases derivadas não é confirmação independente.

## IV01 — L01

**Pergunta:** Há decisão expressa aprovando 1.12 para este bloco?

**Evidência favorável:** 1.12 já estava indicado como candidato no estado anterior e no acompanhamento consultado.

**Limites/contrária:** Pedido atual exclui aprovação automática; nenhum aceite expresso encontrado nos documentos disponíveis.

**Hipóteses concorrentes:** Patch aprovado em documento disponível. / Patch continua apenas candidato.

**Nova investigação:** Revisão dos documentos disponíveis, STATUS, referência e pedido atual, sem inferir aprovação a partir da seleção de fontes.

**Resultado:** Não localizado aceite expresso; permanece provisoria_sem_aceite.

**Conclusão permitida:** Pesquisar época compatível é autorizado; certificar a reconstrução como 1.12 não é.

**Impacto:** Toda geometria, população e mecânica continuam sem certificação de patch.

**Próxima ação/decisão:** Idealizador aprovar expressamente 1.12 ou escolher outra referência; manter pendente não impede pesquisa documental.

**Localizadores e versões:** F37 (catálogo de 2006; compatibilidade TOC 11200 declarada): catálogo/changelog; compatibilidade de cliente não é decisão do idealizador; F42 (Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200): Atlas.toc; versão e data do port.

## IV02 — L02 / L05 / D07

**Pergunta:** O marcador 1 do Atlas permite registrar as coordenadas de Oggleflint no desenho?

**Evidência favorável:** F42 agrega Maur e Oggleflint sob a mesma entrada de legenda. F01 usa marcador de Maur no ramal.

**Limites/contrária:** Uma etiqueta de setor não individualiza o ponto de nascimento do chefe; nenhum par de pontos de controle visual/XYZ foi certificado.

**Hipóteses concorrentes:** Marcador 1 representa ponto exato de Oggleflint. / Marcador 1 é referência de setor/objetivo com subentrada do chefe.

**Nova investigação:** Leitura conjunta da imagem BLP, AtlasMaps.lua e Atlas.toc no mesmo commit identificado; comparação com F01 p.3.

**Resultado:** A legenda sustenta a segunda hipótese; marcador isolado não fornece correspondência geométrica.

**Conclusão permitida:** Rejeitar uso de 1 como ponto de controle de Oggleflint. Não resolve posição histórica de Maur nem elite do voidwalker.

**Impacto:** Planta principal e nuvem RD02 ficam em painéis separados, sem sobreposição de spawns.

**Próxima ação/decisão:** Obter pares verificáveis de marcos visuais e coordenadas da mesma versão; até lá manter registro espacial pendente.

**Localizadores e versões:** F42 (Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200): AtlasMaps.lua, RagefireChasm; marcador 1; F01 (versão não certificada): p.3; Maur no mapa; F27 (asset db-sqlite-52896ed.zip, publicado 2026-12-03T11:17:18Z; commit 52896ed292d79c6c6e258a7f008332650cd8d2b8): creature 48644; coordenadas de Oggleflint.

## IV03 — L05 / D06

**Pergunta:** As duas rotas A07/A08 chegam a A09 por bocas distintas e a numeração impõe ordem?

**Evidência favorável:** F01 e F42 mostram curvas, ramificações e rede rochosa em torno da lava; grafo conserva alternativa macro.

**Limites/contrária:** Legendas diferem: F01 3 é rampa e 5 Jergosh; F42 3 é Jergosh. Numeração não é gatilho nem percurso obrigatório. Não há registro contínuo datado da junção do laço.

**Hipóteses concorrentes:** Laço volta ao setor elemental antes da transição para lava. / Rotas chegam por junções separadas no setor das pontes.

**Nova investigação:** Confronto da semântica das legendas com C09/C10, procurando evidência de duas bocas, não apenas concordância do elenco.

**Resultado:** Numeração descartada como prova de ordem. Geometria da junção continua indeterminada.

**Conclusão permitida:** C09/C10 são adjacências macro preservadas, não prova de duas aberturas físicas. C15/C17 continuam alternativas relatadas, sem landing/collision certificados.

**Impacto:** SVG usa conectores descontínuos, junção desconhecida e não transforma cada aresta em corredor medido.

**Próxima ação/decisão:** Registrar travessia contínua do laço com marcos comuns; ou aprovar uma das topologias como adaptação explícita.

**Localizadores e versões:** F01 (versão não certificada): p.3; mapa e legenda; F42 (Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200): imagem e AtlasMaps.lua; numeração 1–4.

## IV04 — L05 / D13

**Pergunta:** Quais bordas, níveis e obstáculos são sustentados sem inventar colisão ou LoS?

**Evidência favorável:** F41 0:53/2:54 mostra rocha adjacente à lava; F42 representa ilhas/braços rochosos; F01 descreve rampa e saliências.

**Limites/contrária:** Imagem zenital não resolve espessura, teto, alcance de salto ou bloqueio de visão. Gameobjects fora do envelope de criaturas não comprovam erro ou bloqueio.

**Hipóteses concorrentes:** Contorno cartográfico coincide com superfície e colisão. / Contorno simplifica projeção e níveis; colisão deve ser medida separadamente.

**Nova investigação:** Amostragem visual datável de borda, confronto de mapas e separação dos níveis finais por relação, sem converter XYZ em escala gráfica.

**Resultado:** Confirmada apenas a presença de interface rocha/lava no registro visual; extensão completa e efeitos continuam desconhecidos.

**Conclusão permitida:** É permitido representar lava e superfícies candidatas com bordas aproximadas; não afirmar LoS nem dano/queda em todo contorno.

**Impacto:** Planta sem unidades, casas, escala de movimento, malha caminhável ou paredes de colisão; alturas relacionais.

**Próxima ação/decisão:** Levantamento de superfícies/arestas em versão escolhida, com amostras de colisão e LoS; alternativa é adaptação específica dos limites.

**Localizadores e versões:** F41 (publicação exibida 2006-10-03; build não exibido): 0:53 e 2:54; borda de lava; F42 (Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200): imagem BLP; rede rochosa; F01 (versão não certificada): p.3; rampa e mapa; F26 (dump-base z2815 para 1.12.1; consultado no commit 04bc47631b680b99cdfeee88488dafb5e871c207): gameobject; não prova colisão.

## IV05 — L02 / D01 / D10

**Pergunta:** 133 e 136 criaturas e 121 coincidências demonstram censo histórico independente?

**Evidência favorável:** RD01/RD03 têm 133; RD02 tem 136; há 121 coincidências exatas de entry/XYZ no pareamento anterior.

**Limites/contrária:** F25 identifica derivação de TheWoWDB de vMaNGOS; bases podem compartilhar ancestral. Vídeos parciais não permitem contagem de população original.

**Hipóteses concorrentes:** Concordância resulta de preservação independente de 1.12. / Concordância deriva de dados compartilhados e revisões posteriores.

**Nova investigação:** Procurado registro visual datável capaz de diferenciar censos; F39 é mass pull, F40 é final de combate e F41 é parcial.

**Resultado:** Nenhum dos vídeos discrimina 133 de 136 nem valida 121 posições. Nuvem RD02 identifica somente configuração do conjunto.

**Conclusão permitida:** Manter RD01, RD02 e RD03 separados; nenhum censo ou posição sobe de classificação.

**Impacto:** Não povoar planta histórica com união ou seleção das linhas; painel RD02 separado e rotulado.

**Próxima ação/decisão:** Manter pendente ou escolher RD01/CMaNGOS ou RD02/vMaNGOS como base identificada; a escolha assume fidelidade não comprovada, sem misturar variantes.

**Localizadores e versões:** F25 (página atual rotulada Classic Era 1.15.9.70576; origem declarada vMaNGOS 1.12): proveniência TheWoWDB; F26 (dump-base z2815 para 1.12.1; consultado no commit 04bc47631b680b99cdfeee88488dafb5e871c207): creature; RD01; F27 (asset db-sqlite-52896ed.zip, publicado 2026-12-03T11:17:18Z; commit 52896ed292d79c6c6e258a7f008332650cd8d2b8): creature; RD02; F34 (2022-04-12; Updates/3867_ragefire_chasm.sql): creature; RD03; F39 (publicação exibida 2006-09-08; build e data da gravação não exibidos): 2:13 e 3:14; massa não censitária.

## IV06 — L03 / D08 / D11

**Pergunta:** Acompanhantes e perseguições observadas comprovam grupos sociais ou patrulhas do patch?

**Evidência favorável:** F40 registra cultista presente no combate; RD01/RD02 configuram acompanhantes e vínculos; F39 registra perseguição.

**Limites/contrária:** Mass pull mistura encontros; presença não revela quem iniciou aggro. F40 não mostra população inicial completa. G05 diverge entre relato e configuração shaman+trogg.

**Hipóteses concorrentes:** Grupos vinculados seguem chefe/líder de forma obrigatória. / Proximidade e sucessão de pulls explicam o grupo observado sem vínculo fixo.

**Nova investigação:** Comparação de amostras 2006 com hipóteses de presença, quantidade e vínculo; não contar inimigos em tela como grupo de spawn.

**Resultado:** Presença de cultista observada, mas quantidade inicial e elo causal não discriminados. Nenhuma patrulha completa observada.

**Conclusão permitida:** D08/D11 e trajetos históricos permanecem abertos; caminhos configurados no inset são RD02, não observação de percurso.

**Impacto:** Não desenhar círculos de aggro ou formações históricas; não transformar linhas de waypoint em largura de corredor.

**Próxima ação/decisão:** Observar pull isolado e ciclo completo com retorno; ou selecionar comportamento de uma reconstrução por decisão expressa.

**Localizadores e versões:** F40 (publicação exibida 2006-10-25; build não exibido): 0:08 e 1:37; F39 (publicação exibida 2006-09-08; build e data da gravação não exibidos): 2:13 e 3:14; F26 (dump-base z2815 para 1.12.1; consultado no commit 04bc47631b680b99cdfeee88488dafb5e871c207): creature_linking e creature_movement; F27 (asset db-sqlite-52896ed.zip, publicado 2026-12-03T11:17:18Z; commit 52896ed292d79c6c6e258a7f008332650cd8d2b8): creature_groups e creature_movement.

## IV07 — L04 / D02 / D03 / D04 / D09

**Pergunta:** Os IDs de Cleave e a cadeia de veneno são equivalentes e qual variante pertence a 1.12?

**Evidência favorável:** F43/F44 mostram efeitos distintos para 5532/15584. F45 liga 3616 a 744, confirmado no destino F46.

**Limites/contrária:** Fontes Classic não certificam uso Vanilla. Guia cita Deadly Poison 2818; emuladores registram 3616. Vídeos amostrados não permitem ler rank, spell ou efeito de controle.

**Hipóteses concorrentes:** Nomes iguais justificam normalizar candidatos. / IDs e cadeia de disparo representam mecânicas potencialmente diferentes.

**Nova investigação:** Consulta dirigida a tooltip e efeito disparado, buscando discriminar equivalência; alternativas Classic usadas após consultas indisponíveis no ClassicDB.

**Resultado:** Equivalência automática rejeitada: 3616→744 no conjunto consultado, não 2818; 5532/15584 diferem em descritor. Não arbitrado 15496 nem rank histórico.

**Conclusão permitida:** M07 e conclusões anteriores preservados como candidatos com nota de revisão. D04 Fire Shield e D09 Wrath/Lightning Bolt/Strike continuam sem árbitro de patch.

**Impacto:** Adiar parâmetros de mecânicas; não copiar dano, alvos ou intervalo de base Classic para regra final.

**Próxima ação/decisão:** Manter candidatos; escolher dataset identificado para protótipo futuro; ou aprovar adaptação de uma habilidade por vez, explicitando efeito na fidelidade.

**Localizadores e versões:** F43 (base para Vanilla sem proveniência de build demonstrada nesta consulta): 5532; tooltip; F44 (Classic; não Vanilla 1.12 certificado): 15584; tooltip; F45 (Classic; não Vanilla 1.12 certificado): 3616; Effects → Poison; F46 (Classic; não Vanilla 1.12 certificado): 744; destino do efeito; F41 (publicação exibida 2006-10-03; build não exibido): 0:53/2:54; controle não legível.

## IV08 — L06 / D12

**Pergunta:** Mensagem de reset e timers configurados comprovam retorno/respawn em instância ativa?

**Evidência favorável:** F39 1:08 mostra mensagem de reset no chat. RD01/RD02 configuram 7200 s comuns/Maur e 36000 s chefes.

**Limites/contrária:** Mensagem não exibe causa, estado anterior ou morte seguida de reaparecimento; timers não determinam sozinho o ciclo do servidor. Relato de repop antecipado continua divergente.

**Hipóteses concorrentes:** Reset explícito da instância. / Reaparecimento natural ou respawn condicionado ao estado da instância.

**Nova investigação:** Procurado registro datável de retorno; mensagem observada separada de evidência de ciclo temporal. Sem observação contínua morte→repop.

**Resultado:** A mensagem não discrimina condições de reset nem valida os timers como duração efetiva. Leash/evade/HP restaurado não observados.

**Conclusão permitida:** Nenhum número de respawn ou regra de retorno histórica pode ser aprovado com esse registro.

**Impacto:** Não converter timers crus em regra; mapa técnico deve prever pontos de retorno apenas após evidência ou decisão de base.

**Próxima ação/decisão:** Manter pendente ou aprovar comportamento da reconstrução escolhida com rótulo explícito; cronômetro controlado é necessário para confirmação histórica.

**Localizadores e versões:** F39 (publicação exibida 2006-09-08; build e data da gravação não exibidos): 1:08; chat; F26 (dump-base z2815 para 1.12.1; consultado no commit 04bc47631b680b99cdfeee88488dafb5e871c207): creature.spawntimesecsmin/max; F27 (asset db-sqlite-52896ed.zip, publicado 2026-12-03T11:17:18Z; commit 52896ed292d79c6c6e258a7f008332650cd8d2b8): creature.spawntimesecsmin/max.

## IV09 — L07 / D05 / D07

**Pergunta:** Quais interativos são condicionais e a planta pode fixar Maur/objetos sem estado de missão?

**Evidência favorável:** Mapas localizam setor de Maur; dados de reconstrução contêm gameobjects e relações de missões.

**Limites/contrária:** Marcador é setorial; F01 tem erro de missão já rejeitado em D05. Vídeos consultados não documentam condição de missão/coleta/baú.

**Hipóteses concorrentes:** Objeto estático sempre presente. / Objeto ou interação depende de missão/estado/pool.

**Nova investigação:** Confronto da legenda setorial e escopo dos vídeos com necessidade de observação de estado; nenhuma nova evidência de condição obtida.

**Resultado:** Não há base para promover interativo condicional nem marcador para posição exata. D05 continua rejeitado, sem reintroduzir missão de outra masmorra.

**Conclusão permitida:** I01–I03 preservados com limites; nenhum objeto novo criado.

**Impacto:** Setor de Maur pode ser anotado; posição caminhável/objeto interativo não está fixada.

**Próxima ação/decisão:** Obter observação com quest log/estado identificado; ou adotar regras de missão de um dataset selecionado, como reconstrução.

**Localizadores e versões:** F01 (versão não certificada): pp.1–3; missão e Maur; F42 (Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200): AtlasMaps.lua; marcador 1; F27 (asset db-sqlite-52896ed.zip, publicado 2026-12-03T11:17:18Z; commit 52896ed292d79c6c6e258a7f008332650cd8d2b8): gameobject e templates; F40 (publicação exibida 2006-10-25; build não exibido): amostras sem estado de missão.

## IV10 — L01 / D14

**Pergunta:** Uma data antiga ou TOC 11200 autentica o mapa/texto como registro contemporâneo?

**Evidência favorável:** F37 anuncia pacote 1.8.1 em 2006; F42 declara Interface 11200. F39–F41 exibem publicação em 2006.

**Limites/contrária:** F42 declara versão e data de 2017. F36 sofreu revisão em 2026. Pacote original F37 não foi obtido. Data de publicação não mostra build da gravação.

**Hipóteses concorrentes:** Compatibilidade de cliente ou data de catálogo basta para atribuir versão. / Proveniência deve identificar o conteúdo efetivamente consultado e seu período.

**Nova investigação:** Tentativa de pacote contemporâneo no ModDB (403) e alternativa GameFront (redirecionamento); inspeção do port fixado e datas de publicação dos vídeos.

**Resultado:** Port é posterior; pacote 2006 não autenticado. Limite de acesso registrado e tentativas equivalentes interrompidas.

**Conclusão permitida:** Mapa F42 é reconstrução posterior; vídeos são registros publicados em 2006, sem comprovação do patch exato. Nenhum controle de acesso contornado.

**Impacto:** Legenda distingue confirmado no registro de confirmado no patch; não há elementos promovidos a confirmado_referencia.

**Próxima ação/decisão:** Versão arquivada identificada do pacote pode permitir comparação futura; até lá manter atribuição histórica pendente.

**Localizadores e versões:** F37 (catálogo de 2006; compatibilidade TOC 11200 declarada): catálogo e download público; F42 (Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200): Atlas.toc; X-Date e Version; F36 (Classic/Hardcore; menciona Forever. datePublished=2006-08-12T22:42:23+00:00; dateModified=2026-11-24T09:34:15+00:00): dateModified; F39 (publicação exibida 2006-09-08; build e data da gravação não exibidos): data expandida; F40 (publicação exibida 2006-10-25; build não exibido): data expandida; F41 (publicação exibida 2006-10-03; build não exibido): data expandida.

## IV11 — L08

**Pergunta:** A documentação já permite converter progressão e recompensas em regras de jogo?

**Evidência favorável:** Elenco e objetivos documentados fornecem candidatos para futura adaptação.

**Limites/contrária:** Patch, superfície, população, ranks e retorno permanecem pendentes; nenhuma aprovação de adaptação foi encontrada.

**Hipóteses concorrentes:** Adaptar já a progressão com parâmetros escolhidos. / Aguardar decisões mínimas de referência e base antes de projetar regras.

**Nova investigação:** Revisão dos pré-requisitos espaciais e históricos após esta rodada, sem criar conteúdo ou regras.

**Resultado:** Sem nova evidência de progressão; frente delimitada para não simular fechamento por preenchimento.

**Conclusão permitida:** L08 permanece aberta; AD01–AD04 continuam propostas.

**Impacto:** Nenhuma escala de casas, recompensa, cena ou contrato técnico gerado.

**Próxima ação/decisão:** Decidir patch e base; aprovar adaptações específicas separadamente quando forem concretamente propostas.

**Localizadores e versões:** F01 (versão não certificada): guia e objetivos; sem aprovação de adaptação; F27 (asset db-sqlite-52896ed.zip, publicado 2026-12-03T11:17:18Z; commit 52896ed292d79c6c6e258a7f008332650cd8d2b8): configuração de reconstrução; não regra adaptada.

## Alternativas concretas, nenhuma aprovada

| Escolha | Efeito na fidelidade e no avanço |
| --- | --- |
| Manter L01–L07 pendentes | Preserva a exigência de prova histórica; permite documentação, mas impede promover planta e população a reconstrução técnica certificada. |
| Aprovar 1.12 como referência | Resolve somente a decisão L01; não transforma mapa, vídeos ou dumps em prova de patch. |
| Selecionar RD01/CMaNGOS base ou RD02/vMaNGOS como base identificada | Permite futura conversão espacial e comportamental do conjunto escolhido, assumindo sua proveniência de reconstrução; não fundir spawns, vínculos ou timers. RD03 é delta e exige aplicação/verificação identificada, não terceiro mundo pronto. |
| Aprovar adaptação específica de topologia | Por exemplo, escolher retorno do laço antes da lava e manter C15/C17 indisponíveis até definir aterrissagem. Resolve essa escolha de projeto, com perda explícita da pretensão de reprodução literal nesses pontos; não aprova colisão, escala ou restante da masmorra. |
| Aprovar adaptação específica de mecânica/retorno | Requer proposta de efeito e parâmetros revisável; esta rodada não oferece valores finais nem aprovação implícita. |

A opção de topologia é apenas alternativa para decisão; o grafo original C01–C17 permanece preservado. Não foi implementada.

## IV12 — L03 / L05 / L06 / D14

**Pergunta:** Os dois registros restantes do índice permitem localizar a junção do laço ou observar um ciclo de aggro/retorno?

**Evidência favorável:** F47 é acessível e tem publicação exibida 2006-11-21; apresenta combate no setor de lava.

**Limites/contrária:** F48 indisponível; F47 parcial/pixelado não registra travessia contínua identificável nem ciclo temporal de retorno.

**Hipóteses concorrentes:** A travessia registrada diferencia as junções concorrentes. / As amostras só confirmam aspectos gerais, sem discriminar a junção ou o comportamento.

**Nova investigação:** Aberto F47 após falha da ferramenta web; conferidos descrição/data e três trechos. F48 aberto no navegador após falha web, com aviso explícito de indisponibilidade. Alternativas visuais independentes F39–F41 já consultadas.

**Resultado:** Nenhuma nova ligação, patrulha ou regra de retorno certificada; limite do conjunto de cinco links RFC do índice registrado.

**Conclusão permitida:** Não preencher lacunas com a descrição do grupo de jogadores ou com quadros ilegíveis. Quatro vídeos acessíveis amostrados; um indisponível.

**Impacto:** Sem mudança de arestas, colisão, população ou regras. PL01 permanece documental.

**Próxima ação/decisão:** Manter pendente até registro contínuo legível com marcos comuns ou decidir base de reconstrução identificada; não repetir tentativas equivalentes do vídeo indisponível.

**Localizadores/versões:** F47, publicação 2006-11-21, 1:25/3:27/5:34; F48, versão original não recuperada, aviso na página; F38, índice de 2016, tabela RFC. Publicação não comprova build.

## IV13 — L02 / L05 / D15

**Pergunta:** Os contornos cartográficos podem ser registrados às posições RD02 sem achatar níveis ou deslocar criaturas?

**Evidência favorável:** B02/B03/B04 fornecem candidatos de associação com marcadores distintos; F42 permite descrever envelopes relativos e F50 observar uma plataforma entre lava.

**Limites/contrária:** Marcadores são editoriais e aproximados, sem controles de parede. B01 não tem marcador individual. F49 é Cataclysm e não fornece malha 1.12; F50 não percorre toda a rampa.

**Hipóteses concorrentes:** Uma similaridade global aproxima a cartografia às posições, ainda sem validar superfícies. / Distorções cartográficas/níveis ou associações de marcadores impedem registro físico suficiente.

**Nova investigação:** Traçados contornos em pixels F42, distinguindo envelope de piso. Ajuste TR02 com B02/B03 e teste B04 fora da amostra; B01 excluído. Inspeção visual Classic dirigida à plataforma e níveis finais; pista WMO posterior limitada a método.

**Resultado:** Ensaio e resíduos reproduzíveis em vinculos-espaciais-rd02.json. Nenhuma transformação adotada para geometria, superfície ou spawn. Cobertura regional e conexões físicas descritas em PL02.

**Conclusão permitida:** Pode-se documentar forma relativa e relação semântica de chefes; não extrair paredes/larguras/colisão de pontos nem achatar envelope final. Escolha de RD02 já encerrada, fidelidade/registro continuam abertos.

**Impacto:** PL02 separa contorno, nuvem adotada e camadas; todas as atribuições de spawn a superfície física permanecem null.

**Próxima ação/decisão:** Levantar geometria de cliente 1.12 identificado ou decidir AD05/AD06/AD07 para futura conversão. Aceite desta entrega não implica aprovar essas adaptações.

**Versões/localizadores:** F42 port 2017, imagem fixada; F27 snapshot RD02 52896ed; F49 artigo 2012/Cataclysm, §World Map Objects; F50 Classic publicado 2023-01-18, 4:17/4:53/5:13; F01 p.3 marcador 3, patch não certificado.
