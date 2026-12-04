# Comparativo de interface de E0

A prova de ARQ-04 usa uma ficha sintética e o mesmo estado para uGUI e UI Toolkit. O build ocorre em um projeto temporário a partir das configurações de `baseline-e0-20261202`, com Unity 6000.3.28f1, Input System 1.20.1 e uGUI 2.0.0. As cenas do RPGzin ficam fora do aplicativo de prova.

## Gerar o comparativo

Na raiz do repositório, use Unity 6000.3.28f1 licenciado com o módulo do alvo. O script monta um projeto temporário e imprime o caminho do aplicativo. Se o editor estiver em outro local, defina `UNITY_EDITOR` com o caminho do executável. O comando anterior `bash Tests/UiProbe/build-mac.sh` continua disponível para macOS.

```sh
bash Tests/UiProbe/build.sh mac
bash Tests/UiProbe/build.sh windows
```

Para Windows, copie o diretório `Builds/UiProbe` gerado inteiro para a máquina de teste, mantendo o executável, as DLLs e a pasta de dados juntos. Abra `E0UiProbe.exe` em Windows x64.

## Roteiro gráfico em macOS e Windows

1. Abra o aplicativo indicado no terminal. **F1** seleciona uGUI, **F2** seleciona UI Toolkit, **F3** solicita 640 × 480 e **F4** solicita 960 × 680. **Esc** encerra a prova.
2. Em uGUI, entre na preparação pelo menu e abra a ficha. Pressione **Enter** para alternar a prontidão. Use **↓** e **Enter** para voltar à preparação e repita para voltar ao menu. Confira que o estado pronto sobrevive e que o marcador `>` volta ao primeiro botão em cada tela.
3. Alterne para UI Toolkit. Use **Tab** e **Enter** para repor a ficha. Use **Shift+Tab** e **Enter** para abrir a preparação, **Enter** para abrir a ficha e **Enter** para alternar a prontidão. Use **Tab** e **Enter** em cada tela para voltar ao menu.
4. Nos dois sistemas, alterne o tamanho da janela. Confira que título, estado, botões e marcador de foco continuam visíveis. Alterne de volta para uGUI e confira o estado compartilhado.
5. Registre a versão do sistema, se o jogador abriu, a escala de tela, os tamanhos exibidos no aplicativo e qualquer tecla ou ação divergente.

## Resultado em 02/12/2026

Build macOS concluído com código zero. Prova gráfica realizada no MacBook Air Apple M4.

| Verificação | uGUI | UI Toolkit |
| --- | --- | --- |
| Navegar e ativar | Clique, seta para baixo e Enter percorreram menu, preparação e ficha e voltaram ao menu. Tab deixou o primeiro botão selecionado na primeira prova. | Tab, Shift+Tab e Enter percorreram as mesmas telas e voltaram ao menu. |
| Foco ao trocar de tela | O marcador textual `>` seguiu a seleção do `EventSystem` e voltou ao primeiro controle ao mudar de tela. | O marcador textual seguiu o foco na árvore visual e voltou ao primeiro controle ao mudar de tela. |
| Estado | Alterou a prontidão, conservou o estado ao voltar ao menu e mostrou a atualização feita em UI Toolkit. | Leu o estado deixado por uGUI, repôs a ficha no menu, atualizou a prontidão na ficha e retornou com o novo estado. |
| Escala | Controles, texto e marcador visíveis em 960 × 680 e 640 × 480. | Controles, texto e marcador visíveis nos mesmos tamanhos. |

**Recomendação técnica.** Levar UI Toolkit ao próximo protótipo de menu e ficha por oferecer a navegação por Tab observada com o Input System nessa configuração. O uGUI continua viável com setas e pode receber navegação por Tab explícita. O trabalho funcional cobre navegação, escala, foco e ligação ao estado da sessão. O uGUI envolve a hierarquia do Canvas e o tratamento de Tab, caso exigido. O UI Toolkit exige configurar painéis e validar o foco entre menu e mesa. Esforço e desempenho de produção ainda precisam ser medidos.

O grimório atual é uma referência histórica. A prova usa estados sintéticos e o marcador de foco fornece uma indicação textual além do estilo dos botões. A verificação cobre teclado e apresentação do foco, com leitor de tela ainda pendente. A escala ampliada e a integração com a mesa continuam no roteiro de PARAM-08/09. A escolha final de ADR-0005 permanece proposta.

## Build Windows x64 em 03/12/2026

O Unity 6000.3.28f1 gerou o jogador Windows no Mac e encerrou com código zero. O executável foi identificado como PE32+ x86-64 e o script confirmou os dados do jogador. O ZIP local `Builds/Validacao-E0/ARQ-04-Windows-x64.zip` passou na verificação de integridade e contém a pasta `UiProbe` completa. SHA-256 do ZIP: `f1deab27723de690cc212adb06e28a142d923f0aa378c8b5bf33aa430ac88426`. A abertura e o roteiro gráfico ainda estavam pendentes nessa data. O comparativo usa uma ficha sintética e pode ser executado antes de existir o encontro representativo para PARAM-08.

## Reteste no Windows x64 em 04/12/2026

O jogador publicado abriu e confirmou foco, navegação e prontidão compartilhada nas duas tecnologias, a 640 × 480 e 960 × 680, com DPI 96. No UI Toolkit, um clique em **Voltar ao menu** conservou **Pronta** e restaurou o foco em **Abrir preparação**. A segunda ativação deliberada em 640 × 480 acionou **Repor ficha**. A causa da ocorrência inicial segue indeterminada. O reteste enviou eventos do Windows à janela do jogador. [Relatório, capturas e roteiro físico opcional](../../docs/VALIDACAO-WINDOWS-E0-E1.md#e0--reteste-gráfico-de-arq-04)
