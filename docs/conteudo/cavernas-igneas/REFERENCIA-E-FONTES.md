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
