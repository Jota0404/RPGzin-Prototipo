# População e encontros

Este arquivo ajuda a ler o [manifesto](manifesto.json); não é lista executável de spawns. Tipos, spawns de chefes, agrupamentos relatados e regiões de patrulha são coleções distintas. A localização regional dos tipos é reconstrução e tem evidência própria, separada da identidade. A revisão 0.2 acrescenta posições individuais de emuladores em [reconstrucoes.json](reconstrucoes.json), separadas da população histórica ainda não certificada.

## Elenco comum e contagens externas

Valores nas duas últimas colunas são marcadores relatados pelas respectivas bases. Não são mínimo/máximo de uma distribuição nem variantes confirmadas. `null` significa desconhecido. Fonte: F05, tabela NPCs, e F06–F12, entidades individuais; T08 usa F13/F21.

| ID | Tipo | ClassicDB | TheWoWDB |
| --- | --- | ---: | ---: |
| T01 | Earthborer | 11 | 11 |
| T02 | Molten Elemental | 13 | 14 |
| T03 | Ragefire Shaman | 14 | 14 |
| T04 | Ragefire Trogg | 29 | 31 |
| T05 | Searing Blade Cultist | 29 | 29 |
| T06 | Searing Blade Enforcer | 20 | 22 |
| T07 | Searing Blade Warlock | 10 | 10 |
| T08 | Voidwalker Minion | null | null |

Os totais parciais dessas bases não podem ser somados aos grupos observados: haveria sobreposição, além de tratamento distinto de servos. `reference_total` fica nulo para todos os tipos. Nenhum spawn comum individual recebeu coordenada fictícia. T08 deve ser preservado mesmo sem constar no resumo de F05; seu modo de criação continua por validar.

## Grupos e instâncias

`spawns` contém quatro registros de localização relativa de chefes. `groups` contém onze observações, incluindo padrões incompletos; não são onze grupos certificados para a instância inteira. G05/G09/G10 incluem o respectivo chefe no total. S01–S04 apontam para esses encontros e não adicionam outra criatura à contagem.

G07 é padrão descrito com abrangência incerta, não instância replicável. G11 inclui chefe conhecido e acompanhantes desconhecidos: seu total não pode virar um por conveniência. Membros com tipo nulo permanecem desconhecidos. Contagens pontuais estão exclusivamente no manifesto, junto dos localizadores de origem.

`aggro_link` histórico está nulo em todos os grupos. Os vínculos configurados de emulador agora estão nas tabelas auxiliares, sem substituir esses nulos. Proximidade e possibilidade de separar um pull não estabelecem vínculo universal. Ninguém pode preencher regiões intermediárias repetindo esses grupos até atingir um total de base. G05 preserva a leitura inicial e registra alternativas e conflito D08; não deve ser implementado diretamente.

## Patrulhas e comportamento

P01/P02 identificam regiões relatadas, sem número certificado de patrulheiros, waypoints, esperas, retorno ou vínculo. Não são necessariamente dois indivíduos. Reset, fuga, leash, raio de detecção e timers de respawn estão abertos em L03/L06. Relato qualitativo de repopulação não sustenta duração numérica.

Candidatos M08–M16 vêm da configuração ACID F13. Seu uso no servidor original está bloqueado em L04. F13 mistura versões nos comentários: preservar o papel característico de cada inimigo exige validar essas habilidades antes de traduzi-las. Ausência de script específico não prova ausência de comportamento.

A nova evidência de configuração acrescenta M17 e os registros O01–O08. Os [resultados da comparação](APROFUNDAMENTO.md) distinguem vagar local, caminho explícito, assistência, evade e repopulação. Os trajetos inteiros dos dumps foram preservados, inclusive pontos de espera, sem identificá-los automaticamente com P01/P02.

## Objetivos e interativos

`objectives` registra Q01–Q06; `interactives`, I01–I03. São contexto histórico e elementos pertinentes à estrutura/encontros, sem importar toda a economia ou cadeia externa. Requisitos de matar criaturas não demonstram quantos spawns existiam. Não se criou objeto de chão para itens de drop.

Adaptação de recompensas, experiência e progressão está pendente. Loot genérico foi deixado fora do inventário estrutural; isso não afirma que não existia. Baús, coleta e interativos condicionais não estão certificados (L07). Nenhum objeto de missão de expansão foi incluído.

## Seguimento visual 0.3

F39 é mass pull e não discrimina vínculos ou censo; F40 registra cultista presente, sem quantidade inicial ou composição completa. IV05/IV06 mantêm conjuntos separados. PL01 tem painel RD02 exclusivo com todos os 136 spawns e 147 waypoints; não registra esses pontos no desenho principal nem os chama de históricos. Não se infere retorno a partir de caminho configurado.

## Revisão 0.4 — RD02 adotado, coordenadas intactas

DS02 adota RD02 exclusivamente para posições/patrulhas. [Vínculos espaciais descritivos](vinculos-espaciais-rd02.json) preservam 136 posições e nove caminhos/147 pontos, com chaves de origem, XYZ, orientation e ordem. Coordenadas projetadas e ensaio TR02 ficam separados; nenhuma atribuição a superfície física foi aceita. Comparação com RD01/RD03 permanece como evidência auxiliar, não seleção pendente. Grupos, aggro, mecânicas e timers não foram aprovados.
