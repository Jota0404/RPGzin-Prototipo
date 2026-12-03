# Comparativo de interface de E0

A prova de ARQ-04 usa uma ficha sintética e o mesmo estado para uGUI e UI Toolkit. O build ocorre em um projeto temporário a partir das configurações de `baseline-e0-20261202`, com Unity 6000.3.28f1, Input System 1.20.1 e uGUI 2.0.0. As cenas do RPGzin ficam fora do aplicativo de prova.

## Reproduzir no macOS

1. Na raiz do repositório, execute `bash Tests/UiProbe/build-mac.sh` com o Unity licenciado e o módulo macOS. Se o editor estiver em outro local, passe o caminho do executável em `UNITY_EDITOR`.
2. Abra o aplicativo indicado no terminal. **F1** seleciona uGUI, **F2** seleciona UI Toolkit, **F3** escolhe 640 × 480 e **F4** escolhe 960 × 680. **Esc** encerra a prova.
3. Em uGUI, entre na preparação pelo menu e abra a ficha. Pressione **Enter** para alternar a prontidão. Use **↓** e **Enter** para voltar à preparação e repita para voltar ao menu. Confira que o estado pronto sobrevive e que o marcador `>` volta ao primeiro botão em cada tela.
4. Alterne para UI Toolkit. Use **Tab** e **Enter** para repor a ficha. Use **Shift+Tab** e **Enter** para abrir a preparação, **Enter** para abrir a ficha e **Enter** para alternar a prontidão. Use **Tab**, **Enter** em cada tela para voltar ao menu.
5. Nos dois sistemas, alterne o tamanho da janela. Confira que título, estado, botões e marcador de foco continuam visíveis. Alterne de volta para uGUI e confira o estado compartilhado.

## Resultado em 02/12/2026

Build macOS concluído com código zero. Prova gráfica realizada no MacBook Air Apple M4.

| Verificação | uGUI | UI Toolkit |
| --- | --- | --- |
| Navegar e ativar | Clique, seta para baixo e Enter percorreram menu, preparação e ficha e voltaram ao menu. Tab deixou o primeiro botão selecionado na primeira prova. | Tab, Shift+Tab e Enter percorreram as mesmas telas e voltaram ao menu. |
| Foco ao trocar de tela | O marcador textual `>` seguiu a seleção do `EventSystem` e voltou ao primeiro controle ao mudar de tela. | O marcador textual seguiu o foco na árvore visual e voltou ao primeiro controle ao mudar de tela. |
| Estado | Alterou a prontidão, conservou o estado ao voltar ao menu e mostrou a atualização feita em UI Toolkit. | Leu o estado deixado por uGUI, repôs a ficha no menu, atualizou a prontidão na ficha e retornou com o novo estado. |
| Escala | Controles, texto e marcador visíveis em 960 × 680 e 640 × 480. | Controles, texto e marcador visíveis nos mesmos tamanhos. |

**Recomendação técnica.** Levar UI Toolkit ao próximo protótipo de menu e ficha por oferecer a navegação por Tab observada com o Input System nessa configuração. O uGUI continua viável com setas e pode receber navegação por Tab explícita. O trabalho funcional cobre navegação, escala, foco e ligação ao estado da sessão. O uGUI envolve a hierarquia do Canvas e o tratamento de Tab, caso exigido. O UI Toolkit exige configurar painéis e validar o foco entre menu e mesa. Esforço e desempenho de produção ainda precisam ser medidos.

O grimório atual é uma referência histórica. A prova usa estados sintéticos e o marcador de foco fornece uma indicação textual além do estilo dos botões. A verificação cobre teclado e apresentação do foco, com leitor de tela ainda pendente. Requisitos de escala e entrada de PARAM-08/09, integração com a mesa e execução em Windows real continuam pendentes. A escolha final de ADR-0005 permanece proposta.
