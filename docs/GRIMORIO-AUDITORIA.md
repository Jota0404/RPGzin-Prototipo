# Grimório — auditoria e primeiro incremento

Base: main em 30dea60, merge do PR #9 (8484e47). A alteração do PR concentra o visual de raça e classe em AdventureSkin e DungeonView; esses arquivos permanecem intactos. SessionMenu controla o menu e a barra da sessão; ScreenLayout usa escala uniforme. DisplayOptions preserva confirmação de 15 segundos e reversão. DungeonAudio só oferece efeitos sintéticos e um interruptor persistente, sem canais de música ou volumes separados.

TableSession associa Master ao host e valida comandos no servidor. DungeonGame recebe explicitamente a autoridade do Mestre; TableSession publica dungeon.View(id, false) para cada cliente, ocultando mapa e entidades durante a preparação. O protocolo atual é RPGzin-editor-2, limitado a três participantes. Alterar a função exige auditar todos os comandos, os dados emitidos e as desconexões; uma troca cosmética de IsHost comprometeria a autoridade e o sigilo. Não houve alteração de rede neste incremento.

O checkout foi criado limpo em feature/grimoire-menu-lobby. Os seis arquivos citados na conversa não foram disponibilizados neste ambiente: conceito visual, grimório, página solta, runas, atlas de dez ícones e kit original. O diretório /mnt/data da conversa anterior não existe aqui. Portanto dimensões, canal alfa e transparência real não foram verificáveis. As fontes Alegreya e Titulo e os recursos antigos estão no projeto.

O primeiro incremento separa a navegação em GrimoireMenu, preserva IMGUI e a escala existente, conecta o fluxo de jogo atual e mantém as demos na área de diagnóstico. A moldura é temporária, gerada com o tema existente: não representa a arte aprovada. O salão novo, animação, runas, conteúdo completo do bestiário e integração dos assets permanecem pendentes. O fluxo online ainda leva à sessão existente, com host como Mestre. As opções de vídeo existentes continuam disponíveis; áudio informa seus limites reais.

Próximos passos: receber os seis originais, inspecionar seus canais e limites, integrar o livro e ícones em escala proporcional, revisar visualmente em resoluções diferentes, completar conteúdo e validar os fluxos. Antes de alterar o multiplayer, apresentar proposta de papéis autorizados pelo servidor, filtragem por destinatário, desconexão e compatibilidade para revisão.

## Integração das artes fornecidas em rpgzin-retratos

A tela inicial usa o livro 1536 × 1024 centralizado, a textura de madeira, três estados do botão e cinco recortes do atlas de medalhões. Os textos são controles IMGUI. O canal alfa decodificado do livro, do atlas e do kit de botões varia de 0 a 254. A página solta varia de 0 a 255 e as runas de 0 a 253. Essas duas peças destinam-se à fase de animação. A pasta contém os kits separados em PNG, mas não inclui o conceito composto nem o JPG listado na conversa de origem.
