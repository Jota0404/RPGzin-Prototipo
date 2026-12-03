# Contrato numérico de resolução de E1

**PEND-02 · perfil experimental `e1-num-0` · N1–N4 aprovadas em 02/12/2026.** A aprovação autoriza as fórmulas para laboratório. Conteúdo final e balanceamento seguem em calibração.

Base conferida: cópia local `RPGzin-E1-A`, branch `feature/e1-a`, HEAD `a12f1ee2503adb8886583dbc24ebc19a2cced034`, árvore inicialmente limpa. `AGENTS.md` e `docs/ORGANIZACAO-DOS-AGENTES.md` não foram encontrados nas cópias locais nem nos caminhos consultados da `main`; aplicada a instrução AGENTS fornecida na sessão. Referência: blueprint v2.5 no commit [`6ca5e88`](https://github.com/Jota0404/RPGzin-Prototipo/tree/6ca5e88ca03e25f640a64d1c04848ca80384ed62/docs/blueprint), documentos 09–12, consultados remotamente, e [AGENDADOR-E1.md](AGENDADOR-E1.md) local.

## 1. Fronteiras de aprovação

| Situação | Contrato |
| --- | --- |
| **Aprovado — docs. 09/11, DEC-41–55** | Força, Agilidade, Vigor, Intelecto e Espírito; iniciativa fundamentada em Agilidade; Vigor na preparação; Espírito na regeneração. Acerto percentual; armadura reduz dano físico percentualmente; faixa pequena de dano/cura; crítico direto elegível, periódico só por exceção; cura válida não testa acerto. |
| **Aprovado — preservar** | D20 + bônus de Vigor ≥ `min(30,max(10,floor(danoRecebido/2)))`, sem extremos automáticos; um teste por evento real enquanto prepara. Zero PV é morte; cura comum não ressuscita. Relógios, ações, básico único, revalidação e atomicidade seguem o agendador aceito. |
| **Aprovado — grade** | Reto e diagonal custam igual; não cortar quinas; alcance Chebyshev separado de caminho/visão; atravessar aliado sem terminar ocupado; inimigo bloqueia. Movimento divisível não aumenta orçamento. |
| **Aprovado para laboratório — N1–N4** | Conversões, coeficientes, probabilidades, elegibilidades e ordens numéricas das seções 3–6, com as condições da seção 9. |

Não fechar PEND-01/03/08 por este documento: níveis finais, equipamento, ranks, custos, recargas, ameaça, posturas, procs e manifestação histórica de cada habilidade continuam nas respectivas pendências. Catálogo permanece com 32 habilidades e básico comum. UI renderizada/rede seguem pendentes; não reabrir fases, blocos ou prazos.

## 2. Base existente e migração necessária

Caminhos abaixo são relativos a `Assets/RPGzin/Core/`, no HEAD conferido.

| Código observado | Destino na adoção do contrato |
| --- | --- |
| `CombatMath.Attack` e `DungeonGame.Strike`: d20 contra CA, 1 erra/20 critica; crítico duplica dados. `Strike` tem cálculo próprio e Escudo +5 CA. | Substituir ambos os caminhos ativos de E1 pela resolução percentual comum; não reinterpretar a antiga CA como pontos de armadura. Escudo legado não é bloqueio com escudo Vanilla. |
| `CombatMath.Save/ApplyAffinity`: salvamento divide dano por dois; afinidades normal/metade/dobro/zero. | Não acumular automaticamente com armadura/resistência novas. Exceção explícita futura pode usar modificador; não herdar salvamento ofensivo genérico. Preservar utilitários/testes legados isolados. |
| `DungeonActor`/criação em `DungeonGame`: `dex` e `strength` são bônus pequenos; PV/CA fixos, sem ficha com cinco atributos. | Criar entradas distintas para atributos e derivados. Recriar fixtures; não converter `dex=2` silenciosamente em Agilidade 2 nem migrar CA 19 para armadura 19. |
| `DungeonScheduler.InsertInitiative`: d20 + `dex`, empate por `dex` e sorteio registrado; `OpenBudgets`: 6 casas. | Manter agendamento e sorteio; fornecer bônus derivado e atributo bruto ao desempate. Tornar 6 parâmetro. A desvantagem de `surprised` é legado, não regra numérica aprovada; perfil novo não a ativa implicitamente. |
| `DungeonEffects.ConfigureTurnStats/TestPreparationDamage`: bônus de Vigor e regeneração injetados; CD e relógio já corretos. | Manter fronteiras; substituir valores de fixture pelos derivados. Não reutilizar a concentração da marca do ranger como Vigor. |
| `DungeonGame.Damage`, `PeriodicDamage`, comandos `cure/heal/fireball`: dano pronto ou dados fixos; cura antiga pode alcançar morto. | Encaminhar efeitos E1 ao resolvedor comum, separar dano bruto/final/PV perdidos, proibir cura comum em morto. Periódico legado é fixture, não dano bruto a mitigar outra vez. |
| `DungeonGame` comandos `move/path` bloqueiam qualquer ocupado; máquina tem caminho próprio. | Unificar custo/validação conforme grade aprovada, inclusive travessia de aliado. Retirar limite fixo de seis passos por comando como regra de orçamento. |

## 3. Atributos e derivados — decisão N1

Entradas `F,A,V,I,E`: inteiros não negativos, já somados base/equipamento/efeitos autorizados; não são modificadores SRD. `L`: nível positivo. Nenhuma tabela racial/de progressão é criada aqui. NPC usa o mesmo perfil e declara capacidades. Coeficientes ficam em configuração versionada, congelada por combate e registrada no replay; mudanças de atributos por efeitos recalculam derivados, sem ressorteio da iniciativa existente.

| Atributo | Conversão experimental padrão |
| --- | --- |
| Força | `AP = APbase + kF×F + APextra`; `kF=2` para guerreiro/paladino/xamã e `1` para mago. Valor de bloqueio `BV = BVescudo + floor(F/20)`, somente se elegível. |
| Agilidade | `Armadura = max(0,ArmEquip + 2×A + ArmEfeitos)`; esquiva solicitada `5% + A×0,05 ponto percentual + bônus`; crítico físico `5% + A×0,05 pp + bônus`; iniciativa `d20 + floor(A/10)`. Desempate usa **A bruto**, depois o sorteio já existente. |
| Vigor | `PVmax = PVbase + 2×V`; bônus de preparação `floor(V/10)`. Sem sucesso/falha natural em 1/20, inclusive bônus alto. |
| Intelecto | Para usuário de mana: `ManaMax = ManaBase + 2×I`; crítico mágico/cura `5% + I×0,05 pp + bônus`. Para guerreiro, mana zero. Intelecto não acrescenta dano/cura diretamente. |
| Espírito | Para usuário de mana: `regen = floor(regenBase + E/20)`, proposta inicial `regenBase=1`, no início regular já aprovado, inclusive conjurando. Sem regeneração natural de PV em combate neste perfil. Quantidade final pertence à calibração PEND-03. |

`PVbase=20`, `ManaBase=10`, `APbase=APextra=0` são apenas defaults sintéticos. Poder mágico e de cura são campos explícitos de equipamento/efeito, inicialmente zero. Não derivar resistência mágica de Vigor/Espírito, acerto de Força, nem movimento de Agilidade. Não copiar números Vanilla em escala integral para dano/PV comprimidos.

Se um máximo mudar: manter valor atual e limitar ao novo máximo, sem cura/reposição proporcional; morto permanece morto. A iniciativa conserva o resultado e Agilidade fotografados na entrada. Vigor usa o valor vigente no evento. Mudança de Espírito vale na próxima regeneração devida.

A autoridade ativa N1 ao atribuir a ficha de cinco atributos durante a preparação. Um usuário de mana sem saldo prévio começa com zero e pode receber saldo inicial explícito pela configuração de habilidades. O máximo vem da ficha. Fichas legadas continuam no fluxo anterior. O diário em memória retém o perfil imutável da partida e reproduz as alterações da ficha. As chances solicitadas ficam em pontos-base brutos para o futuro resolvedor aplicar os limites da seção 4.

## 4. Acerto e defesas — decisão N2

Probabilidades inteiras em pontos-base (pb): `10000=100%`. Chance percentual ×100, truncada para baixo ao fechar o valor. Teste com inteiro uniforme `u∈[0,9999]`, sucesso se `u<p`; não usar d20 para probabilidades. Chances 0/100% não precisam consumir aleatoriedade. Registrar resultados, não rerrolar no replay.

**Ordem por alvo/componente:** validar → gastar uma vez segundo contrato existente → imunidade → acerto → defesa → resistência binária, se aplicável → crítico → faixa de dano/cura → mitigação/bloqueio → absorção → arredondamento → PV/consequências. Alvo inválido no início não gasta nem sorteia. Erro, imunidade ou defesa após início válido consomem a oportunidade/custo. Preparação ainda revalida ao concluir; valores numéricos usam estado na resolução, não no início.

| Etapa | Regra experimental |
| --- | --- |
| Acerto hostil direto/aplicação hostil | `H=clamp(9500 + bonusAcerto − penalidadeAcerto,0,10000)`. Bônus são pb; sem curva oculta de nível, perícia, dupla empunhadura, glancing/crushing ou vantagem SRD neste perfil. Erro encerra o componente. |
| Defesa física de arma | Uma segunda rolagem categórica: esquiva, aparo, bloqueio, normal. `D=clamp(esquiva,0,10000)`; `P=min(clamp(aparo,0,10000),10000−D)`; `B=min(clamp(bloqueio,0,10000),10000−D−P)`. Intervalos consecutivos `[0,D)`, `[D,D+P)`, `[D+P,D+P+B)`. Esquiva/aparo anulam; bloqueio continua com BV. |
| Elegibilidade | Esquiva: ataque físico de arma corpo a corpo e alvo capaz de defender. Aparo: mesmo requisito, capacidade explícita de aparar e arma adequada equipada. Bloqueio: arma física corpo a corpo ou à distância, capacidade de bloquear e escudo equipado. Magia, cura e pulsos não passam por essas defesas. Default: esquiva conforme A; aparo/bloqueio 5% se elegíveis, zero caso contrário. |
| Posição/controle | Sem direção frontal/costas no modelo inicial: defesas omnidirecionais, adaptação expressa. Controle com `impedeDefesas` desliga as três; raiz ou preparação, por si só, não desligam. Não inventar tags para as 32 habilidades nesta tarefa. |
| Crítico | Rolagem independente após sobrevivência às etapas anteriores: chance física ou mágica/cura, limitada a 0–100%. Multiplicador físico `2`; mágico/cura `1,5`. Bloqueado pode critar. Periódicos não criticam, salvo exceção explícita futura. |
| Cura e periódicos | Cura válida ignora acerto/defesas/resistência. Pulso já aplicado não rerrola acerto nem defesa; aplica sua mitigação na ocorrência. Aplicação hostil de efeito periódico testa acerto uma vez. Componentes que compartilham aplicação compartilham esse resultado; não sortear um novo acerto por consequência. Controle sem magnitude não sorteia crítico/faixa. Resistência binária decide a aplicação uma vez; pulsos vinculados não repetem esse teste, e seu modo de mitigação deve ser declarado separadamente. |

As chances defensivas e de crítico são **condicionais**, não percentuais absolutos de todos os ataques. Exibir chance efetiva após truncamento da tabela; não somar chances independentes. Bloqueio/esquiva/aparo válidos disparam a oportunidade de Revanche já aprovada, sem acumular; bloqueio que reduz dano a zero ainda é bloqueio. Não consomem token de reação e não concedem ataque adicional.

## 5. Mitigação, dano e cura — decisão N3

**Físico:** `rArm=min(0,75, Armadura/(Armadura+100+20×Lautor))`. Aplicar a todo componente físico salvo exceção explícita, inclusive periódico. Sangramento ignorar armadura precisará constar da definição validada, não do nome. Depois da redução percentual, subtrair BV se bloqueado, com piso zero. Armadura não altera acerto.

**Mágico:** resistência por escola `R≥0`; `rMag=min(0,75,R/(R+50+10×Lautor))`. Escolas fogo/gelo/natureza/arcano/sombra; sagrado usa `R=0` neste perfil, sem impedir imunidade explícita. Não aplicar armadura também. Dois modos declarados no componente:

- `redução`: dano multiplicado por `1−rMag`, deterministicamente, sem sorteio adicional de resistência;
- `binário`: após acerto, chance `rMag` de anular todo o componente, incluindo controle/dano vinculados; se passar, **não** reduzir novamente seu dano. Controle hostil sem dano exige modo binário. Habilidade mista exige declarar componentes vinculados ou independentes; sem classificação, definição é inválida.

Não reproduz distribuição histórica de resistências parciais. Imunidade é estado explícito, anterior aos dados; resistência 75% não é imunidade. Redução de armadura/resistência limita os pontos em zero, sem vulnerabilidade implícita. Proposta inicial sem penetração, vulnerabilidade ou redução fixa genérica; conteúdo que precisar delas exige extensão explícita, não afinidade antiga automática.

**Magnitude:** cada componente declara um centro `C≥0` em unidades de PV e escala: `C=base + coefAP×AP + coefSP×PoderMagico + coefHP×PoderCura`. Coeficientes não negativos e explícitos; zero por padrão. Para básico de arma, propor `C=2×DPSarma + AP/20`, normalizado por DPS, sem relógio de ataques ou vantagem automática da arma lenta. O fator 2 é unidade de normalização tática, não segundos por turno. Arma sem dados não ganha básico por fallback. Não presumir básico de varinha com escala de AP; seu perfil deve declarar escala própria.

Sortear uniformemente um dos cinco fatores `{0,90;0,95;1;1,05;1,10}`. Dano antes de absorção:

`D=max(0, C×fator×multiplicadorCritico×(1−redução) − BVseBloqueado)`.

Absorções consomem saldo na ordem estável de aplicação, ID como desempate, depois da mitigação; não são bloqueios. Usar precisão racional/fixa até `Dfinal=floor(max(0,D−absorvido))`. Sem mínimo artificial de 1. Cura `Hfinal=floor(C×fator×multiplicadorCritico)`; aplicar `min(Hfinal,PVmax−PVatual)` apenas em vivo. Sobrecura é separada e não produz ameaça.

Registrar bruto, crítico, mitigado, bloqueado, absorvido, final, PV efetivamente perdidos/restaurados e excesso. `PV'=max(0,PV−Dfinal)`. Para Vigor, usar **Dfinal positivo antes do limite de PV restantes**, mantendo a entrada atual de `Damage`; mitigação integral não gera teste. Raiva/ameaça consomem eventos próprios sem fórmula nova aqui. Cada evento indivisível preserva as consequências e fronteira de fim de combate de D1 do agendador. Dano em vários alvos não ganha novo básico.

**Validade numérica:** parâmetros finitos, divisores positivos, faixas ordenadas, PVmax≥1 e recursos≥0. Aritmética verificada de 64 bits; rejeitar configuração cujo pior caso transborde, antes de iniciar combate. Não saturar overflow silenciosamente. Chances/modificadores fora da faixa são limitados nas fórmulas; entradas estruturais negativas inválidas são rejeitadas. Aplicar arredondamento somente nos pontos declarados, sem truncamentos intermediários de dano. O perfil e as capacidades são dados da autoridade, nunca do comando do cliente.

## 6. Movimento — decisão N4

Manter **6 pontos por ativação regular** como parâmetro inicial, independente de classe/atributo/velocidade de arma. Uma aresta reta ou diagonal custa 1; um caminho de n passos custa n, inclusive ao atravessar aliados. Abertura excepcional usa o orçamento definido no agendador; ação extra não repõe movimento. Sem acumular saldo entre turnos.

Alcance direto `max(|dx|,|dy|)`; caminho contorna obstáculos e não mede alcance. Diagonal exige os dois ortogonais livres de terreno bloqueante e de inimigos; aliado intermediário não bloqueia. Destino nunca ocupado. Durante travessia de aliado, uma interrupção termina na última casa livre; debitar arestas efetivamente percorridas sem reembolso, sem deixar duas peças na mesma casa. Validar rota antes de iniciar; aplicar consequências por passo.

Raiz impede deslocamento voluntário. Modificador explícito de custo multiplica o custo da aresta e usa `ceil` (ex.: custo 2 permite três passos); não multiplicar orçamento e custo simultaneamente. O estado `prone` legado não ganha validade no catálogo novo por existir no código. Deslocamento forçado não gasta saldo voluntário e mantém o cancelamento de preparação já aprovado. Ataques de oportunidade legados não são uma defesa passiva nem recebem aprovação adicional por este contrato.

## 7. Exemplos e critérios mínimos de aceite

Fixtures sintéticas, não fichas/ranks aprovados. Rodar pelo mesmo resolvedor para humano/máquina, básico/skill/periódico e preview. Contar dados e eventos, além de PV.

| Caso | Resultado esperado |
| --- | --- |
| `F=40,A=30,V=35,I=20,E=40`, paladino; bases padrão; ArmEquip=240; BVescudo=3 | AP=80; Armadura=300; PVmax=90; mana=50; regen=3; Vigor +3; iniciativa +3; esquiva/crítico físico 6,5%; crítico mágico 6%; BV=5. |
| Iniciativa: A=30, d20=12; outro A=39, d20=12 | Ambos 15; A=39 precede. Se A também empatar, sorteio registrado. Nenhuma alteração na próxima rodada. |
| Vigor +3, dano final 25 | CD=12; d20=9 passa, 8 falha. Dano final 61 → CD=30. Natural 20 com +3 falha contra 30; natural 1 com +29 passa. Dano zero → nenhum teste. |
| H=95%, D=P=B=5%, crítico=10% | 5% erro; 4,75% esquiva; 4,75% aparo; 4,75% bloqueio; 80,75% defesa normal. Contato=85,5%; crítico total=8,55%, incluindo 0,475% bloqueio crítico. Soma dos resultados terminais desdobrados=100%. |
| Fronteiras | H=9500: u=9499 acerta, 9500 erra. Defesa 500/500/500: u=499 esquiva, 500 apara, 1000 bloqueia, 1500 normal. D=20%, P=20%, B solicitado=100% → B efetivo=60%, zero normal. |
| Básico DPS=8, AP=80; fator=1,05; crítico físico; alvo Arm=300; Lautor=10; BV=5 | C=20; bruto crítico=42; redução=50%; após armadura=21; após bloqueio=16. Absorção 3 → Dfinal=13. Alvo com 9 PV perde 9, excesso 4; Vigor recebe 13. |
| Mágico C=21, fator=1; crítico 1,5; R=50; Lautor=10 | rMag=25%. Redução: floor(31,5×0,75)=23. Binário: 25% anula tudo; sucesso causa floor(31,5)=31, sem segunda mitigação. Armadura não altera nenhum resultado. |
| Cura C=21, fator=1, crítico; alvo 80/90 | Hfinal=31; restaura 10; sobrecura=21; nenhum acerto. Alvo zero PV rejeitado. |
| Arredondamento/limites | C=1, fator=1, redução 75% → zero dano/testes de Vigor. Cura sem crítico 21×1,05 →22. Absorção integral gera zero dano, sem Vigor; bloqueio integral ainda habilita Revanche. |
| Grade | (1,1)→(4,4) livre: três diagonais, custo 3, alcance 3. Se rota exigir 7 passos, alcance pode continuar 3, mas orçamento 6 não alcança. Dividir percurso 2+4 custa 6. Quina/inimigo bloqueiam, aliado atravessável não vira destino. |

Testes adicionais obrigatórios: remover arma/escudo desliga só defesas correspondentes; magia/periódico não esquivam nem bloqueiam; acerto 0/100 e crítico 0/100; imunidade não sorteia; toda faixa de cinco fatores é alcançável; armadura/resistência crescentes nunca aumentam dano, respeitam teto de 75%; efeito binário nunca aplica só metade do controle; ausência de crítico periódico por padrão; erro consome básico substituído sem permitir segundo golpe; nenhum custo/efeito duplicado por reenvio; cura/saldo nunca ultrapassam máximo; mudança de máximo não ressuscita; negativo/overflow rejeitado sem mutação; morte/interrupção durante travessia não sobrepõe atores.

Comparar pares de armas com DPS igual e velocidades diferentes (mesmo centro), dano total de principal+básico+periódicos, tanque guerreiro/paladino nas mesmas entradas e sustentação de mana por várias rodadas. Incluir valores baixos, altos e saturados, equipamento ausente, cura excessiva, várias fontes e resistência + absorção. Cobertura aritmética/determinismo não substitui playtest nem aprova equilíbrio. As verificações desta seção são executadas à medida que as respectivas regras são implementadas.

## 8. Fontes primárias e limites históricos

Consulta em 01/12/2026. Fontes sustentam mecanismos, não todos os coeficientes deste perfil:

1. **Blizzard, manual original (copyright 2004–2005)**, [PDF oficial](https://bnetcmsus-a.akamaihd.net/cms/template_resource/263A8NGR8HLZ1556919642368.pdf), páginas PDF 49–52 e 58. Relaciona Força a poder/bloqueio, Agilidade a armadura/esquiva/crítico, Vigor a PV, Intelecto a mana e Espírito à regeneração. Distingue acerto, poder, armadura física e resistência parcial/total a magia. O manual contém descrições antigas; não prova fórmulas de um patch 1.12 nem uma tabela universal por classe/nível.
2. **Aggrend, Blizzard QA, 29–30/05 e 04/06/2019**, respostas oficiais em “[Bug] Hit tables”, [transcrição arquivada](https://www.bluetracker.gg/wow/topic/us-en/185675-bug-hit-tables/). Fonte primária de autoria Blizzard preservada por terceiro; URL oficial original retornou 404 nesta consulta. QA comparou Classic ao cliente 1.12: esquiva de criatura de mesmo nível 5%; contra +3 níveis, aparo 14%, erro observado 8% e supressão de crítico por nível. O esclarecimento sobre perícia explica o conhecido requisito de 9% de hit em um caso de raid. Isso **não** valida transportar esses números para todos os ataques, classes ou níveis de E1. As alegações do jogador na abertura do tópico não são confirmação da Blizzard.

Não foi confirmada em fonte primária acessível uma tabela completa de conversões, coeficientes de armadura/resistência, elegibilidade direcional ou ordem universal de crítico/bloqueio para o recorte final. Por isso, não atribuir ao WoW histórico: escalas comprimidas N1, regeneração por turno, d20 de iniciativa/Vigor, normalização de básico, chances condicionais N2, defesas omnidirecionais, bloqueio crítico, reduções N3 ou seis casas. São propostas do RPGzin. O manifesto histórico completo permanece PEND-08.

## 9. Aprovação experimental e condições

| ID | Decisão aprovada para laboratório | Consequência |
| --- | --- | --- |
| N1 | Adotar conversões comprimidas da seção 3 e seus defaults como perfil experimental configurável. | Separa atributos/derivados e elimina equivalência implícita com bônus SRD; regeneração final ainda será calibrada em PEND-03. |
| N2 | Adotar acerto separado, defesa categórica condicional e crítico independente; capacidades/equipamento, sem frente/costas, sem curvas de nível/perícia neste primeiro perfil. | Permite bloqueio crítico e evita importar tabela histórica incompleta; altera resultado em relação ao protótipo. |
| N3 | Adotar dano normalizado por DPS, faixa de cinco fatores, mitigação física e resistência por escola com modos redução/binário, ordem e arredondamento da seção 5. | Evita vantagem automática de arma lenta e dupla mitigação mágica; não pretende emular Vanilla integralmente. |
| N4 | Manter 6 pontos configuráveis, custos e interrupção de travessia da seção 6. | Fecha orçamento sem criar velocidade por atributo e resolve ocupação ao atravessar aliados. |

- N1 permite calibrar os coeficientes independentemente por classe. Uma revisão de coeficientes recebe um novo identificador de perfil.
- N2 exige que o componente declare explicitamente a elegibilidade ao crítico.
- N4 preserva as consequências já aplicadas durante a travessia de aliado. Uma interrupção volta à última casa livre sem desfazer ou duplicar consequências de passos já percorridos.

A autoridade instala as fichas com `SetE1Attributes`, equipamento e básico com `ConfigureNumericCombat`, e efeitos de laboratório com `ConfigureAbilityEffects`. O comando `attack` usa o básico equipado. `ability` aceita uma resolução numérica por alvo na fixture, incluindo impacto imediato, impacto preparado, cura ou aplicação hostil de periódico com pulso explícito. A mesma autoridade executa seus custos e consequências e grava o perfil, os impactos e as rolagens no diário em memória. `Replay` reaplica os comandos, o tempo e as rolagens gravadas.

N4 usa o saldo do perfil nas ativações regulares e preserva seis pontos na abertura excepcional. Se houver vários controles de movimento, usa o maior custo por aresta. Os comandos `move`, `path` e `runauto` passam pela mesma validação de passos e pela mesma execução. As simulações com fichas legadas continuam disponíveis e usam as regras de combate legadas com a grade N4. Reações de oportunidade legadas continuam restritas a essas fichas.

O catálogo, as fórmulas de ameaça e raiva, o balanceamento e a integração com rede e reconexão seguem pendentes.
