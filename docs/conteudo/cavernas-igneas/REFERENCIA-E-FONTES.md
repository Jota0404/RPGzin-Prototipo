# Estado vigente da referência — revisão 0.4

[DS01/DS02](DECISOES.md) aprovam Vanilla 1.12 como referência desejada e RD02 como base somente para posições/patrulhas. Registros de pesquisa abaixo preservam o estado anterior; menções de patch pendente foram superadas por DS01. Não há certificação automática de equivalência histórica.

---

# Referência e fontes

## Autoridade e base

Base publicada consultada: `85a5c654ad4c11795bf219147ea96b5cb24e983c`, `origin/main`, clone novo de `https://github.com/Jota0404/RPGzin-Prototipo.git`. A pasta de trabalho inicial estava vazia e não era repositório. Não havia main local anterior para comparar; main e origin/main coincidiram após o clone. Não se acessou a máquina do outro chat.

Foram lidos AGENTS.md e somente trechos pertinentes dos documentos listados abaixo. A instrução específica do usuário prevalece sobre as orientações de AGENTS.md para trabalhar em feature/e1-a e atualizar o acompanhamento global: este bloco usa branch própria e STATUS.md próprio.

| Documento na base | Localizador | Resultado para este bloco |
| --- | --- | --- |
| docs/blueprint/03-ROADMAP.md | CON-06; E5; CON-07/08 | Pesquisa não equivale ao aceite de implementação |
| docs/blueprint/08-ARQUITETURA-IA.md | fidelidade, manifesto, DEC-22; hierarquia | Cavernas Ígneas escolhida; patch pendente; direção não substitui população |
| docs/blueprint/10-PRONTIDAO-E-PENDENCIAS.md | PEND-08 e fronteira E5 | Manifesto completo ainda exigido |
| docs/blueprint/11-REGRAS-EXPLORACAO-E-KITS.md | exploração e detecção; prontidão | Preservar posições na abertura; entrar na sala não ativa todos os mobs |
| docs/ACOMPANHAMENTO.md | parágrafo de CON-06 | 1.12 candidata, sujeita à escolha do idealizador |

`docs/REFERENCIA-CAVERNAS-IGNEAS.md` não existe nesta base. Busca textual em docs por 1.12, Drums of War e aprovação de patch não encontrou decisão posterior expressa. Não se consultou histórico de outros chats.

## Catálogo e rastreabilidade

O catálogo completo é o array `sources` de [manifesto.json](manifesto.json). Cada citação em `evidence` contém `source_id` e localizador específico; a classificação se aplica ao registro, sem promover o material a prova de patch.

- **F01**: [guia BradyGames, hospedado pela Pearson](https://ptgmedia.pearsoncmg.com/imprint_downloads/brady/wow/ragefirechasm/ragefire_chasm_hrgs.pdf), quatro páginas. Material de época; edição/data exatas não certificadas no próprio excerto. Não é prova de 1.12. Página 3 renderizada localmente com Poppler e conferida visualmente; páginas 1–4 abertas em texto. Não redistribuímos o PDF. SHA-256: `40717c50d48f0f3a94e8a4e7440b12c347aec663b91cf0c9bb8af7b56996455c`.
- **F02/F03**: [guia de masmorra](https://www.icy-veins.com/wow-classic/ragefire-chasm-dungeon-guide) e [missões](https://www.icy-veins.com/wow-classic/ragefire-chasm-quests-guide), Abide, Icy Veins. Atualizados em 18/11/2024 para Classic Anniversary; não registros originais de Vanilla.
- **F04**: [guia de tipsoutbaby, Wowhead](https://www.wowhead.com/classic/guide/ragefire-chasm-dungeon-strategy-wow-classic), atualizado 20/11/2024; cabeçalho consultado indica 1.15.8. Similaridade textual com F02 impede contar os dois como corroboração independente sem ressalvas.
- **F05**: [TheWoWDB, NPCs da zona](https://thewowdb.com/classic/npcs/by-zone/ragefire-chasm/), rotulado Classic Era, build 1.15.9.70576. Contagens são alegações da base, não censo histórico.
- **F06–F12**: páginas de entidades do ClassicDB, sem snapshot de patch exposto no texto acessível. Não se pressupõe independência em relação a outras bases comunitárias.
- **F13**: [CMaNGOS/Classic-DB, ACID](https://github.com/cmangos/classic-db/blob/04bc47631b680b99cdfeee88488dafb5e871c207/ACID/acid_classic.sql), reconstrução comunitária fixada por commit. O próprio bloco de RFC indica dados 3.3.5a em vários comentários. Útil para levantar candidatos e conflitos; proibido usá-lo como prova automática de 1.12. Nenhum SQL foi executado.
- **F14–F20**: páginas de feitiços Classic no Wowhead, ligadas por F04. Tooltip não comprova que a IA histórica do chefe usava esse rank, alvo ou timer.
- **F21**: comentário de usuário na [página do Searing Blade Warlock](https://www.wowhead.com/classic/npc=11324/searing-blade-warlock). Testemunho sem data histórica validada, útil apenas como indício da associação com servo.

## Acessos sem evidência aproveitável

Em 03/12/2026, a ferramenta web não abriu a [publicação oficial indicada pelo projeto](https://worldofwarcraft.blizzard.com/en-us/news/21881587), a variante com título na URL, páginas pertinentes de Warcraft Wiki e duas entidades de Keldurn. Não atribuímos novas afirmações a essas páginas. O acesso direto a um caminho presumido de script CMaNGOS também falhou; a pesquisa migrou para o diretório ACID identificado pelo conector GitHub.

Buscas retornaram guias Forever, TBC, Hardcore e vídeos Classic/Anniversary; não foram incorporados como observação histórica. Nenhum vídeo datável de servidor original 1.12 foi inspecionado integralmente. Snippets não sustentam registros do inventário. ClassicDB e páginas NPC do Wowhead abriram sem tabelas completas de habilidades/coordenadas no texto acessível: não se preencheu o conteúdo omitido por memória.

## Classes de evidência

- `confirmado_referencia`: prova atribuível à referência exata; nenhum fato externo recebeu esta classe nesta revisão.
- `indicio_sem_patch`: material de época ou Classic convergente, sem confirmação do patch.
- `reconstrucao`: emulador, agrupamento documental ou inferência explicitada.
- `desconhecido_conflitante`: fontes insuficientes ou incompatíveis.
- `adaptacao_proposta`: escolha futura de representação, nunca fato histórico.

Uma ausência em fonte resumida não demonstra inexistência. Posições relativas não certificam coordenadas; grupos observados não certificam aggro compartilhado; pulls relatados não fixam a composição inteira.

## Fontes adicionais da revisão 0.2

F22–F36 estão descritas integralmente no manifesto: URLs, autoria disponível, versão representada, localizadores, afirmações e limitações. O [aprofundamento](APROFUNDAMENTO.md) registra os avanços e todas as frentes de acesso tentadas nesta rodada.

- F22: [Basin Wiki](https://theamazonbasin.com/wiki/index.php/Ragefire_Chasm), relato espacial/comportamental sem revisão histórica datada certificada. Histórico/API e imagens antigas não recuperados.
- F23: [reprodução de notas de patch 1.3](https://www.tentonhammer.com/guides/wow-patch-1-3), autoria editorial e data de republicação separadas da versão histórica.
- F24: [relato de Paul Lynch de 21/10/2006](https://www.paullynch.org/wowblog/?p=35), testemunho datado, sem build da observação. Cronologia compatível não equivale a prova de patch.
- F25: [proveniência declarada de TheWoWDB](https://thewowdb.com/classic/dungeons/), que identifica vMaNGOS como origem de sua base. A classificação visual Classic Era não comprova dados de servidor Blizzard.
- F26/F34: dump-base CMaNGOS e atualização 3867, tratados como conjuntos distintos. F34 foi aberto no diff do commit; seus INSERTs foram extraídos, sem executar migrations. Não se confundiu arquivo-base com instalação atual.
- F27: snapshot vMaNGOS, fixado por asset, commit e hashes. F28–F32/F35: código primário dos respectivos emuladores, usado apenas para interpretar configuração. F33: histórico da revisão RFC em vMaNGOS, sem fonte original de 2006 identificada nos comentários inspecionados.
- F36: guia de Jame recuperado por HTTP direto, com revisão recente identificada em metadados e mistura explícita de linhas modernas no texto. Não foi tratado como snapshot da publicação original.

Os três conjuntos auxiliares herdam proveniência e classe de evidência; as tuplas possuem chaves documentais próprias. Concordância de coordenadas ou contagens entre bases de ancestralidade potencialmente comum não é corroboração histórica independente. Nenhum fato ganhou `confirmado_referencia` nesta rodada.

## Acréscimo 0.3 — fontes discriminantes, F37–F46

Fontes anteriores F01–F36 preservadas. Cada vídeo é uma origem primária para o que aparece no registro, sem provar build. O índice F38 só serviu à descoberta. O port F42 e as bases Classic F44–F46 não são Vanilla comprovado.

### F37 — Atlas 1.8.1 — catálogo e tentativa de pacote

[GameWatcher / ModDB; autoria do pacote não verificada](https://www.moddb.com/games/world-of-warcraft/downloads/atlas-1-81) · consulta 2026-12-03. **Versão:** catálogo de 2006; compatibilidade TOC 11200 declarada.

**Localizador:** Arquivo atlas_v1.8.1.zip; entrada 2006-09-06; changelog TOC 11200.

**Uso:** Distingue catálogo contemporâneo de binário efetivamente inspecionado.

**Limites:** Download público retornou 403; nenhum binário autenticado. MD5 anunciado 8146e2fa8b58148ef05a38809780e9fe, não calculado. Alternativa GameFront, mesmo pacote, redirecionou ao catálogo..

### F38 — Videos of retail sources for vanilla wow dungeons

[Progression annexe; autor individual não identificado](https://progression-annexe.blogspot.com/2016/02/videos-of-retail-sources-for-vanilla.html) · consulta 2026-12-03. **Versão:** índice publicado 2016-02-08; vídeos associados a 2006.

**Localizador:** Tabela Ragefire Chasm; links atro9Qa9A7s, mPwlxa55JaI e 6F1EPe9UqKE.

**Uso:** Localiza registros visuais consultados separadamente em F39–F41.

**Limites:** Não é registro primário de combate. Descreve F41 como warlock enslave; descrição do próprio vídeo menciona priest mind control. Nenhuma das descrições resolve o mecanismo..

### F39 — RFC Agro Everything Run

[Eidibye / YouTube](https://www.youtube.com/watch?v=atro9Qa9A7s) · consulta 2026-12-03. **Versão:** publicação exibida 2006-09-08; build e data da gravação não exibidos.

**Localizador:** Duração 5:19; amostras 0:15, 1:08, 2:13 e 3:14; data na descrição expandida.

**Uso:** Corredor rochoso e massa de inimigos em perseguição; mensagem de reset no chat em 1:08.

**Limites:** Amostragem descontínua, baixa resolução, execução deliberadamente mass pull. Não permite censo, identificação de todos os inimigos, vínculos sociais ou cronômetro de respawn. Publicação compatível com época de 1.12 não comprova build/servidor..

### F40 — RFC Cloth 3-man

[kontingency / YouTube](https://www.youtube.com/watch?v=mPwlxa55JaI) · consulta 2026-12-03. **Versão:** publicação exibida 2006-10-25; build não exibido.

**Localizador:** Duração 3:03; amostras 0:08 e 1:37; data na descrição expandida.

**Uso:** Cultista identificado em tooltip inicial e cultista hostil presente no combate posterior; piso rochoso inclinado.

**Limites:** Não estabelece composição inicial completa, quantidade de acompanhantes, elo de aggro, rank de veneno ou ligação exata com A13. Identificação do alvo posterior limitada pela resolução..

### F41 — Taragaman the Hungerer

[mojoslinger / YouTube](https://www.youtube.com/watch?v=6F1EPe9UqKE) · consulta 2026-12-03. **Versão:** publicação exibida 2006-10-03; build não exibido.

**Localizador:** Duração 4:07; amostras 0:53 e 2:54; data na descrição expandida.

**Uso:** Borda de rocha junto à lava e bacia de lava entre superfícies rochosas.

**Limites:** Não mede largura/altura/dano, não confirma segurança de travessia, elegibilidade de controle ou identidade de feitiço. Descrição e índice F38 divergem; interface ilegível não arbitra o conflito..

### F42 — Atlas — mapa RagefireChasm e legenda do port

[Atlas; crédito visual Map: Niflheim / Addon: Dan Gilbert; port laytya e colaboradores](https://github.com/laytya/Atlas/blob/5e308f755a530e26e6073d4a969456921de70441/Atlas/Images/Maps/RagefireChasm.blp) · consulta 2026-12-03. **Versão:** Atlas.toc Version 1.13.0; X-Date 01.04.2017; Interface 11200.

**Localizador:** Commit 5e308f755a530e26e6073d4a969456921de70441; Atlas/Atlas.toc, Atlas/AtlasMaps.lua e imagem 512×512.

**Uso:** Legenda A entrada; 1 Maur e Oggleflint subordinado; 2 Taragaman; 3 Jergosh; 4 Bazzalan. Forma geral comparável a F01 p.3.

**Limites:** TOC 11200 não data o desenho em 2006. Origem comum com F01 desconhecida; concordância não conta como confirmação independente. Marcador 1 não é coordenada de Oggleflint. BLP SHA256 3d6b66f355d65187ff25860c228781a8bd179e841744cb86b6084bfb6610ee41; blob f603f0507195cf693326450f75eb50929757d069..

### F43 — Cleave — spell 5532

[ClassicDB; base comunitária](https://classicdb.ch/?spell=5532) · consulta 2026-12-03. **Versão:** base para Vanilla sem proveniência de build demonstrada nesta consulta.

**Localizador:** Spell 5532; tooltip e propriedades.

**Uso:** Descritor instantâneo, dano normal +10 ao inimigo e aliado próximo.

**Limites:** Não prova uso por Oggleflint em servidor 1.12; não é equivalente automático a outro spell com mesmo nome..

### F44 — Cleave — spell 15584

[Wowhead Classic](https://www.wowhead.com/classic/spell=15584/cleave) · consulta 2026-12-03. **Versão:** Classic; não Vanilla 1.12 certificado.

**Localizador:** Spell 15584; tooltip.

**Uso:** Descritor de próximo ataque corpo a corpo, +30 e até três alvos; difere de F43.

**Limites:** Usar para discriminar candidatos de dados, não importar números, ranks ou associação histórica ao chefe..

### F45 — Poison Proc — spell 3616

[Wowhead Classic](https://www.wowhead.com/classic/spell=3616/poison-proc) · consulta 2026-12-03. **Versão:** Classic; não Vanilla 1.12 certificado.

**Localizador:** Spell 3616; Effects / Apply Aura Proc Trigger Spell e link Poison.

**Uso:** Aura passiva em si mesmo que aponta para Poison 744.

**Limites:** Não comprova chance/frequência/uso histórico por Bazzalan; nome não estabelece equivalência com Deadly Poison 2818..

### F46 — Poison — spell 744

[Wowhead Classic](https://www.wowhead.com/classic/spell=744/poison) · consulta 2026-12-03. **Versão:** Classic; não Vanilla 1.12 certificado.

**Localizador:** Destino do link Poison no efeito de 3616; efeito periódico Nature.

**Uso:** Identifica a cadeia consultada 3616 → 744.

**Limites:** Não certifica rank ou associação a Bazzalan no patch de referência; não substitui M07 silenciosamente..

Alternativa pertinente de F37: [GameFront — Atlas v1.81](https://www.gamefront.com/games/world-of-warcraft/file/atlas-v1-81), catálogo com upload 2006-08-28; link de download redirecionou ao catálogo, não entregou pacote. Duas datas de catálogo não são duas verificações do binário. Não houve tentativa de contornar o 403. Consultas de 3616/15584/2818 no ClassicDB não produziram página acessível útil; Wowhead Classic foi alternativa identificada para a cadeia e o descritor, sem promover versão.

### F47 — Pally Stole my Totem

[Darren Goodwin / YouTube](https://www.youtube.com/watch?v=OrYIsItq9VY) · consulta 2026-12-03. **Versão:** publicação exibida 2006-11-21; build não exibido.

**Localizador:** Duração 6:51; descrição expandida; amostras 1:25, 3:27 e 5:34.

**Uso:** Rocha junto à lava e combate contra alvo Searing Blade Warlock em 5:34; busca de travessia discriminante.

**Limites:** 3:27 ficou pixelado e não sustenta identificação de ponte/junção. Amostras descontínuas não demonstram ciclo de patrulha, pull isolado ou retorno/respawn. Minimap e publicação não certificam build ou registro no grafo. Descrição anuncia grupo de cinco shamans; isso não é composição de encontro..

### F48 — Vídeo qUHpAq8G7e4 — referência indisponível do índice F38

[Autor não recuperado / YouTube; descoberta em F38](https://www.youtube.com/watch?v=qUHpAq8G7e4) · consulta 2026-12-03. **Versão:** F38 associa outubro de 2006; não verificado na página original.

**Localizador:** Página do vídeo; aviso de indisponibilidade na interface.

**Uso:** Limite de acesso documentado, sem alegações sobre o conteúdo.

**Limites:** Ferramenta web falhou; navegador exibiu Este vídeo não está mais disponível. Não recuperados título, autoria, data ou conteúdo originais. Outros registros independentes do mesmo índice foram consultados como alternativas pertinentes; não substituem este vídeo..

### F49 — World of MapCraft — relato de montagem de minimapas

[Cal Henderson](https://www.iamcal.com/world-of-mapcraft/) · consulta 2026-12-03. **Versão:** artigo 2012-06-16; cliente da época Cataclysm, não Vanilla 1.12.

**Localizador:** §Instances / World Map Objects / Multi-layered Maps.

**Uso:** Identifica OrgrimmarInstance, LavaDungeon.wmo e montagem por grupos; indica necessidade de preservar camadas..

**Limites:** Não fornece nesta consulta malha 1.12 autenticada nem cotas de superfícies. Bounding boxes de grupos não são piso/parede. Não importar a geometria Cataclysm para 1.12..

### F50 — Wow Classic. Гайд: Огненная пропасть. / WoW Classic Guide: Ragefire Chasm

[Eriden / YouTube](https://www.youtube.com/watch?v=DnehWUcaPuc) · consulta 2026-12-03. **Versão:** WoW Classic declarado; publicação exibida 2023-01-18; build não exibido.

**Localizador:** Duração exibida 6:01; descrição expandida; quadros 3:39, 4:17, 4:53 e 5:13.

**Uso:** Em 4:17, personagens sobre faixa/plataforma rochosa entre lava e ressalto rochoso ao fundo; pisos de encontros em outros quadros..

**Limites:** Não é Vanilla comprovado. Cortes/legendas ocultam partes das bordas; 5:13 não expõe percurso completo da rampa. Não mede largura, colisão, LoS ou alturas. Usado somente no canal de observação Classic, sem importar mecânicas..
