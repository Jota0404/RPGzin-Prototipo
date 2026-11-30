# RPGzin | Changelog da documentação

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Versão 2.1 — data da revisão: 30/11/2026

Registradas as confirmações do idealizador: turnos/isometria, fidelidade estrutural e de mobs/chefes completos, manutenção da fatia integrada e direção hierárquica. Acrescentados documento 08, ADR-0018/0019 e requisitos ARQ-16/CON-06/07/08. ADR-0001 aceito; ADR-0006 permanece proposta de detalhamento. Corrigidas referências atuais a masmorra curta/dois chefes; consolidado sincronizado. Nenhuma implementação nova foi aceita por esta atualização.

Arquivos de planejamento são preparados para revisão documental em branch própria, preservando as alterações locais do jogo. O PR anterior da blueprint foi mesclado; a direção nova não implica que E0 ou qualquer implementação esteja concluída.

## Versão 2.0 — data da revisão: 30/11/2026

Reorganização da blueprint 1.0 em documentos de função única; decisões do idealizador preservadas literalmente; recorte e arquitetura continuam propostas. Adicionados rastreabilidade, métodos/parametrização, ADRs, fatia vertical, testes, riscos, RACI, CI/DoR/DoD, observabilidade, localização e acessibilidade. Resumo item a item em 00-RESUMO-DAS-MUDANCAS.md.

A reescrita usa como base o documento RPGzin-Blueprint-WoW-Revisao.md e o pedido PROMPT-GPT-RPGzin-Blueprint-v2.md. Não houve nova auditoria técnica do jogo. Fatos do repositório não foram ampliados além da fonte original. Arquitetura/SDK/licenças sem informação ficam [A VERIFICAR]; metas e pessoas ficam [definir].

Referência histórica da v1: checkout local Jota0404/RPGzin-Prototipo, feature/grimoire-menu-lobby, commit 90186ba, com alterações locais em GrimoireMenu.cs, SessionMenu.cs, fontes Bitter e Assets/_Recovery. A origem registrou leitura de código/documentação sem execução de jogo/testes/builds e sem verificar coincidência com remoto. Números históricos de testes referem-se às versões antigas, não à nova proposta.

A fonte consolidava README, docs/SITUACAO.md, docs/RETOMADA.md, docs/GRIMORIO-AUDITORIA.md e regras do protótipo; a situação histórica citada era anterior à revisão. Não havia blueprint independente localizado. Esses relatos de autoria foram retirados do corpo dos documentos.

As propostas v2 foram produzidas em diretório de planejamento separado. Nenhuma alteração do código do jogo, commit, push, tag, branch, PR, .gitignore, licença ou CI foi executada para este pacote. Alterações locais anteriores permanecem trabalho preexistente. Isso não equivale a garantir que outros processos não modifiquem o checkout.

### Mapa de fontes herdadas

- README.md, docs/SITUACAO.md e docs/RETOMADA.md: visão, restrições e resultados históricos.
- docs/GRIMORIO-AUDITORIA.md, GrimoireMenu.cs e SessionMenu.cs: interface/menu; GrimoireMotion.cs foi apenas identificado no inventário original, sem auditoria detalhada.
- DungeonGame.cs e MonsterPlanning.cs: estado, comandos, regras e planejamento corpo a corpo descritos na origem.
- TableSession.cs: associação host/mestre, protocolo, Relay e identidade transitória.
- DungeonView.cs: identificadores e apresentação de classe/raça.
- REGRAS-MARCO2.md, Packages/manifest.json e ProjectSettings/ProjectVersion.txt: regras anteriores, dependências e motor.

### Referências externas presentes na origem

- [Taking Your First Steps in World of Warcraft Classic](https://news.blizzard.com/en-us/article/23317716/taking-your-first-steps-in-world-of-warcraft-classic).
- [WoW Classic Primer for New Players](https://news.blizzard.com/en-gb/article/23090134/wow-classic-primer-for-new-players).
- [Blizzard End User License Agreement](https://www.blizzard.com/en-us/legal/2c72a35c-bf1b-4ae6-99ec-80624e1b429c/blizzard-end-user-license-agreement).

São referências herdadas, não parecer jurídico nem nova verificação de documentação de SDK. Reconexão, UI, licenças e garantias de filesystem exigem investigação específica nas versões usadas. Nenhuma alegação de implementação, desempenho, correção ou segurança da nova direção é feita.

## Versão 1.0 — data da revisão: 30/11/2026

Proposta inicial de mudança do RPGzin para masmorras cooperativas inspiradas em Classic, com nove estágios, personagens persistentes e IA central. Sem implementação ou aceite de funcionalidades novas; referência conceitual preservada pela versão 2.0.
