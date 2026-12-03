# Aprofundamento da pesquisa após a primeira entrega

Revisão 0.2, 03/12/2026. Retomada de `a7c2e6f78a7f7a0eaa7cea6e9c7a03c1e3356945`, na mesma branch e checkout exclusivo. HEAD e índice estavam limpos; nenhum trabalho posterior foi sobrescrito. A referência segue 1.12 provisória: não foi encontrada aprovação expressa no material vigente disponível.

Os IDs anteriores foram preservados. F22–F36, O01–O08, RD01–RD03, M17, A14/C16/C17 e D08–D14 são acréscimos. D02 e G05 receberam alternativas explícitas. Nada neste aprofundamento certifica a instância integral.

## Spawns e posições

[reconstrucoes.json](reconstrucoes.json) preserva as linhas selecionadas de três conjuntos. O catálogo de fontes e os hashes ficam em [manifesto.json](manifesto.json), incluindo o SHA-256 do SQLite e do ZIP original. Cada conjunto herda classificação `reconstrucao`; `_record_key` identifica a tupla documentalmente, enquanto GUID/entry crus permanecem no namespace da base.

| Conjunto | Recorte | Linhas de criatura | Waypoints | Vínculos |
| --- | --- | ---: | ---: | --- |
| RD01 / F26 | CMaNGOS dump-base z2815, mapa 389 | 133 | 103 | 17 por GUID + 3 templates |
| RD02 / F27 | vMaNGOS SQLite 52896ed, mapa 389 | 136 | 147 | 40 associações de membros em creature_groups |
| RD03 / F34 | INSERTs da atualização CMaNGOS 3867 | 133 | 103 | 51 por GUID |

RD03 não é terceiro censo independente: é um delta que remove/reinsere a região no projeto CMaNGOS, extraído sem executar SQL. RD01 não representa o banco atual com todos os Updates. A pesquisa de histórico revelou essa diferença; não se misturaram automaticamente base, delta e ACID.

| Tipo externo | RD01 | RD02 | RD03 |
| --- | ---: | ---: | ---: |
| 11318 / T04 | 29 | 31 | 29 |
| 11319 / T03 | 14 | 14 | 14 |
| 11320 / T01 | 11 | 11 | 11 |
| 11321 / T02 | 13 | 14 | 13 |
| 11322 / T05 | 29 | 29 | 29 |
| 11323 / T06 | 22 | 22 | 22 |
| 11324 / T07 | 10 | 10 | 10 |
| Chefes B01–B04 | 4 | 4 | 4 |
| Maur / I01 | 1 | 1 | 1 |

São linhas de spawn configuradas, incluindo Maur. Servos invocados não devem ser adicionados como se fossem novas linhas da mesma tabela. A ausência de 8996 em `creature` não prova ausência de T08; summon e auras/eventos são evidências distintas. Nenhuma contagem virou `reference_total` histórico.

Comparação exata de entry+XYZ entre RD01 e RD02 encontra 121 posições coincidentes, sem tolerância ou aproximação. Restam 12 linhas de RD01 e 15 de RD02 sem correspondência exata. Esse pareamento não estabelece identidade histórica ou origem independente: ambos podem herdar dados anteriores comuns. F25 revela que F05 usa vMaNGOS; sua concordância com RD02 não é nova observação de Blizzard.

Posições abaixo são **coordenadas internas de reconstrução**, coincidentes nos conjuntos consultados; não são casas ou metros aprovados. Os registros S01–S04 apontam para as linhas completas de cada conjunto, sem trocar suas coordenadas históricas nulas.

| Chefe | X | Y | Z | GUID RD01 | GUID RD02 |
| --- | ---: | ---: | ---: | ---: | ---: |
| B01 | -147.548 | 38.7127 | -38.8039 | 3890129 | 48644 |
| B02 | -244.743 | 150.085 | -18.7494 | 3890132 | 48706 |
| B03 | -376.811 | 209.224 | -21.801 | 3890130 | 48740 |
| B04 | -384.867 | 146.045 | 7.82184 | 3890131 | 48750 |

Não se atribuiu área documental a cada spawn comum por corte arbitrário de coordenadas. É necessário confrontar todas as posições com geometria e observação da referência. L02 ficou mais delimitada, mas continua impeditiva.

## Patrulhas e aggro

O extrato contém todos os pontos das rotas selecionadas, inclusive espera e scripts de waypoint crus. Os nove spawns de RD02 com `movement_type=2` possuem rotas próprias:

| GUID RD02 | Entry | Pontos |
| --- | ---: | ---: |
| 1754 | 11318 | 6 |
| 1756 | 11321 | 20 |
| 48640 | 11318 | 22 |
| 48642 | 11320 | 31 |
| 48648 | 11318 | 9 |
| 48655 | 11318 | 6 |
| 48669 | 11318 | 9 |
| 48696 | 11323 | 32 |
| 48707 | 11323 | 12 |

F35 define, neste core vMaNGOS, 0=idle, 1=random e 2=waypoint. RD02 contém 33/94/9 linhas nessas categorias. Vagar localmente não é rota de patrulha com waypoints; não se traçou caminho entre amostras aleatórias. RD01 usa 0/1/2/4: oito GUIDs têm 103 pontos, incluindo um com modo 4. Esse código CMaNGOS foi mantido cru; não se aplicou o enum de outro core.

F28/F29 permitem interpretar as associações de RD02: flag 2 representa aggro conjunto na configuração; flag 3 combina formação e aggro. A ligação 48696→48690 tem flag 3 e distância configurada 15; as demais associações selecionadas têm flag 2. Isso não valida distâncias, aggro nem formação de Vanilla.

Há, por exemplo, vínculos explícitos do líder 48644 com 48643/48645 e de 48740 com 48737/48741. Esses registros sustentam **grupos configurados**, sem generalizar a toda a sala. F32 identifica os bits de aggro bidirecional no código CMaNGOS; os valores crus dos conjuntos permanecem separados. Vínculos ausentes em uma tabela não provam que assistência por proximidade inexiste.

O01/O02/O04 guardam o relato comunitário pertinente e seus limites. D08/D11 impedem transformar relatos de separabilidade em uma regra universal ou substituir o aggro histórico por configuração. P01/P02 continuam regiões relatadas, sem correspondência automática com os GUIDs acima. Não se certificou ciclo, velocidade ou retorno original de cada patrulheiro.

## Microtopologia

A revisão do grafo incorpora A14/C16/C17; O03 qualifica A08. Consulte [mapa e conexões](MAPA-E-CONEXOES.md) para a evidência por aresta. F22 tem revisão atual acessível, mas histórico e imagens antigas ligados não foram recuperados; sua atribuição ao patch exato continua aberta.

Os dumps registram triggers de entrada/saída e coordenadas relativas dos atores. Isso ajuda a localizar a instância sem demonstrar a superfície caminhável. Pontos de waypoint podem indicar percurso escolhido pelo emulador, não todas as alternativas permitidas pelo terreno. Também não provam LoS, paredes, colisão, largura ou altura exata de bordas.

D13 preserva a anomalia dos objetos de cenário: placas/braseiros selecionados estão fora do envelope das criaturas, sem prova do mesmo espaço navegável. Não foram transformados em objetos interativos ou obstáculos. Não há certificação de baús/coleta ausentes. L05/L07 permanecem abertas.

## Mecânicas

O extrato mantém templates e máscaras cruas, auras, listas de spells, probabilidades, alvos e intervalos configurados. A coleção principal mantém seus campos históricos desconhecidos. A comparação acrescenta um terceiro ID para Cleave (D02) e uma fonte de aura de veneno (D03); não elege um rank.

M17 acrescenta fuga candidata de T07, com o evento e script identificados. O05/D09 preservam discrepâncias do relato comunitário com as listas de habilidades. As configurações não são corroboração independente da execução no servidor original. Valores de repetição e alvo cru não viraram cooldowns adaptados ou políticas de IA aprovadas.

O histórico vMaNGOS F33 alterou spawns/movimento e mecânicas em novembro de 2026; os comentários inspecionados não identificam prova de 2006. O histórico CMaNGOS F34 menciona sincronização com TBC e conserva comentários ACID posteriores. Isso torna obrigatória a distinção de origem, mesmo quando o projeto-alvo é um cliente Vanilla. L04 continua bloqueada.

## Retorno e respawn

O06/O08 distinguem uma mudança histórica anterior de parâmetros de reconstrução. O patch 1.3 já alterou os tempos de respawn de RFC: relatos anteriores não podem ser transplantados para 1.12. Nenhuma fonte recuperada forneceu uma medição completa de respawn 1.12 por criatura.

O07 documenta a rotina genérica de retorno do vMaNGOS. Evade, retorno a um ponto, morte/respawn e reset da instância são operações distintas. Flags de aggro conjunto não implicam flags de evade/respawn conjunto. A configuração de um timer tampouco prova que um chefe morto reapareceria na mesma instância ativa. Não se converteu `reset_delay=0` em ausência de reset, nem `leash_range=0` em raio histórico zero.

L06 ainda precisa de comportamento efetivo observado na referência, incluindo condições de evade, recuperação, repopulação de chefes e tratamento da instância. Implementar os valores crus agora seria uma escolha de reconstrução ainda sem aceite.

## Reprodução e limites do extrato

Use [extrair-reconstrucoes.py](extrair-reconstrucoes.py), biblioteca padrão, com os snapshots identificados em F26/F27 e o arquivo de F34 como quarto argumento opcional. Exemplo, com arquivos locais já obtidos:

```text
python extrair-reconstrucoes.py cmangos.sql.gz mangos.sqlite reconstrucoes.json 3867_ragefire_chasm.sql
```

O script valida os hashes do dump-base e do SQLite, abre SQLite em `mode=ro` e interpreta apenas tuplas de INSERT do gzip/delta. Não executa SQL, migrations ou instalação de emulador. O delta expande somente o deslocamento numérico CGUID explicitamente declarado; não é um interpretador SQL geral. A reprodução do dump-base não aplica Updates, e a do delta não simula um banco final. Campos zero crus conservam seu significado de configuração e não preenchem desconhecidos históricos.

Os extratos são dados auxiliares atribuídos aos projetos de origem. Código dos emuladores não foi incorporado ao jogo. Consulte os [termos do Classic-DB](https://github.com/cmangos/classic-db/blob/04bc47631b680b99cdfeee88488dafb5e871c207/LICENSE.md) e o [repositório vMaNGOS](https://github.com/vmangos/core/tree/52896ed292d79c6c6e258a7f008332650cd8d2b8) para autoria/licença dos originais. Os downloads globais temporários não integram o commit.

## Frentes de busca e bloqueios restantes

| Frente adicional | Resultado desta rodada | Limite restante |
| --- | --- | --- |
| Relatos de época e notas de patch | F23/F24; data editorial e natureza separadas de build observado | Não provam censo, geometria ou IA de 1.12 |
| Relato espacial detalhado | F22, texto aberto | API/histórico e imagens aphasic indisponíveis; sem data exata certificada |
| Dados e histórico CMaNGOS | F26/F34, tuples/PK extraídos; commit e mudança ACID abertos | Base não atualizada; sincronização TBC/3.3.5a não equivale a prova Vanilla |
| Dados e histórico vMaNGOS | F27–F31/F33/F35, snapshot e código primário abertos | Ausência de fonte histórica por spawn/mecânica |
| Proveniência de base apresentada como Classic | F25 | Concordância com vMaNGOS não é evidência independente |
| Wow-Pro/Jame | Web e variante AMP falharam; HTTP direto recuperou a variante atual (F36). JSON-LD indica publicação em 2006 e revisão em 24/11/2026; corpo identifica Classic/Hardcore e menciona Forever | D14: texto atual não é snapshot de 2006; nenhuma nova mecânica histórica importada |
| LurkerLounge, tópico Repops in Instances de janeiro/2005 | Variantes pública/impressão falharam; HTTP direto respondeu 409 | Nenhuma conclusão histórica derivada dos snippets |
| ClassicDB, comentários antigos de quest 5761 | Página e HTML abertos; comentários achados na busca não vieram no conteúdo recuperado | Não usados como testemunho; marcador atual de base não fecha respawn histórico |
| Buscas dirigidas por 1.12, respawn, patrulha e sniff | Convergiram em guias já conhecidos, derivados e emuladores; novos commits pertinentes abertos | Não encontrado registro primário acessível que certifique toda RFC no patch |

As frentes acessíveis identificadas foram percorridas até esses limites; não se afirma exaustão universal da internet. Novas evidências úteis dependem de registro original datável, geometria de cliente legalmente disponível ou material ainda não recuperado. Não se repetiu a abertura dos guias gerais da primeira rodada nem se contou sua reprodução como progresso. F36 demonstra por que data de publicação antiga, sozinha, não autentica a versão do texto.

O idealizador ainda precisa confirmar o patch e avaliar o aceite do dossiê com suas limitações. Aceitar esta revisão documental não encerra L02–L07, CON-06/07/08 ou E5. Nenhuma implementação ou alteração/teste de E0/E1 foi iniciado.

## Continuação 0.3 — investigação discriminante

[IV01–IV12](QUESTOES-VERIFICAVEIS.md) registram pergunta, hipóteses, evidência favorável/contrária, investigação, conclusão permitida, impacto e decisão. [PL01 e limites](PLANTA-E-MAPA-TECNICO.md) confrontam mapas e registros publicados em 2006. RD01–RD03 e os 1020 registros crus permanecem intactos. F37–F48 não certificam 1.12.

## Revisão 0.4 — bloco espacial

[DS01/DS02](DECISOES.md) encerram decisões de referência/base. [Especificação espacial](ESPECIFICACAO-ESPACIAL.md), PL02 e IV13 acrescentam contornos relativos, camadas, relações com RD02 e limites de registro. Não se repete comparação de bases como escolha. F49 é pista metodológica posterior, F50 é observação Classic posterior; nenhum deles certifica 1.12.
