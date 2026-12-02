# Comparativo de interface de E0

A prova de ARQ-04 usa uma ficha sintética e o mesmo estado para uGUI e UI Toolkit. O build ocorre em um projeto temporário a partir das configurações de `baseline-e0-20261202`, com Unity 6000.3.28f1, Input System 1.20.1 e uGUI 2.0.0. As cenas do RPGzin ficam fora do aplicativo de prova.

## Reproduzir no macOS

1. Na raiz do repositório, execute `bash Tests/UiProbe/build-mac.sh` com o Unity licenciado e o módulo macOS. Se o editor estiver em outro local, passe o caminho do executável em `UNITY_EDITOR`.
2. Abra o aplicativo indicado no terminal. **F1** seleciona uGUI, **F2** seleciona UI Toolkit, **F3** escolhe 640 × 480 e **F4** escolhe 960 × 680. **Esc** encerra a prova.
3. Em uGUI, abra a ficha com o mouse, pressione **Enter** para alternar a prontidão, depois **↓** e **Enter** para voltar ao índice. Confira que a ficha continua pronta e que o primeiro botão está em foco.
4. Alterne para UI Toolkit e confira que o índice conserva a ficha pronta. Use **Tab**, **Enter** e **Shift+Tab** para repor a ficha e abrir a ficha pendente. Use **Enter** para alternar a prontidão e **Tab**, **Enter** para voltar.
5. Nos dois sistemas, alterne o tamanho da janela e confira que título, estado, botões e foco continuam visíveis. Alterne de volta para uGUI e confira o estado compartilhado.

## Resultado em 02/12/2026

Build macOS concluído com código zero. Prova gráfica realizada no MacBook Air Apple M4.

| Verificação | uGUI | UI Toolkit |
| --- | --- | --- |
| Navegar e ativar | Clique, seta para baixo e Enter funcionaram. Tab deixou o primeiro botão selecionado na configuração testada. | Tab, Shift+Tab e Enter navegaram e ativaram os controles. |
| Foco ao trocar de tela | O foco voltou ao primeiro controle com seleção explícita no `EventSystem`. | O foco voltou ao primeiro controle com `Focus()` na árvore visual. |
| Estado | Atualizou prontidão e mostrou o estado compartilhado ao retornar de UI Toolkit. | Leu o estado deixado por uGUI, repôs a ficha e atualizou a prontidão. |
| Escala | Controles e textos visíveis em 960 × 680 e 640 × 480. | Controles e textos visíveis nos mesmos tamanhos. |

**Recomendação técnica.** Levar UI Toolkit ao próximo protótipo de menu e ficha por oferecer a navegação por Tab observada com o Input System nessa configuração. O uGUI continua viável com setas e pode receber navegação por Tab explícita. O trabalho funcional cobre navegação, escala, foco e ligação ao estado da sessão. O uGUI envolve a hierarquia do Canvas e o tratamento de Tab, caso exigido. O UI Toolkit exige configurar painéis e validar o foco entre menu e mesa. Esforço e desempenho de produção ainda precisam ser medidos.

O grimório atual é uma referência histórica. A próxima prova deve representar o fluxo do futuro menu com texto e controles mínimos. Foco perceptível sem cor, requisitos de escala e entrada de PARAM-08/09 e execução em Windows real continuam pendentes. A escolha final de ADR-0005 permanece proposta.
