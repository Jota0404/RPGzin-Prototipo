# ADR-0005 | Interface do produto

**Versão:** 2.2 | **Data da revisão:** 04/12/2026 | **Natureza:** planejamento

## Status

Aceito por João em 04/12/2026 para a primeira versão funcional de menu e ficha.

## Contexto

O comparativo isolado exercitou menu, preparação, ficha sintética e retorno em uGUI e UI Toolkit. A prontidão é compartilhada pelos dois, e o marcador textual acompanha o foco. Em macOS e no jogador Windows x64 com Unity 6000.3.28f1, o roteiro foi exercitado em 640 × 480 e 960 × 680. UI Toolkit respondeu a Tab, Shift+Tab e Enter. uGUI percorreu o fluxo com setas e Enter. [Prova isolada](../../../Tests/UiProbe/README.md) · [Reteste gráfico Windows](../../VALIDACAO-WINDOWS-E0-E1.md#e0--reteste-gráfico-de-arq-04)

No Windows, o reteste com eventos enviados à janela conservou **Pronta** com um clique em **Voltar ao menu**. Enter abriu a preparação em seguida, confirmando o foco restaurado. Uma ativação adicional sobre o segundo botão acionou **Repor ficha**. A causa do registro inicial de prontidão perdida segue indeterminada. O relatório preserva o roteiro com dispositivos físicos para investigação caso o comportamento reapareça. [Sequência e controle](../../evidence/windows-unity-retomada/arq04-reproducao.txt)

No jogo, `SessionMenu` alterna a apresentação e controla o bloqueio de entrada observado pela mesa. `TableSession` oferece estado e ações da sessão. A prova isolada usa o fluxo do grimório como referência funcional para navegação, foco, escala e atualização de estado. [SessionMenu](../../../Assets/RPGzin/Online/SessionMenu.cs) · [TableSession](../../../Assets/RPGzin/Online/TableSession.cs)

## Opções consideradas

| Opção | Custo para o primeiro fluxo | Suporte e riscos |
| --- | --- | --- |
| UI Toolkit | Montar o painel runtime de menu e ficha, ligar leitura e ações à sessão e integrar a entrega e a devolução de foco entre painel e mesa. | Validar Input System, ordem de Tab e Shift+Tab, navegação visível, escala, recursos gráficos e acessibilidade em macOS e Windows x64. |
| uGUI | Montar Canvas e hierarquia de controles, ligar os mesmos estados e ações, integrar seleção da mesa e configurar Tab explicitamente se exigido. | Validar EventSystem/Input System, ordem de navegação, escala e restauração de seleção nas duas plataformas. |
| Manter IMGUI | Menor custo imediato, com menu e grimório legados servindo de referência. | Mantém o custo recorrente de foco, layout, localização e acessibilidade. |

A estimativa de tempo depende da validação da integração com a mesa. A separação de apresentação e estado é um requisito do fluxo proposto. A escolha de um padrão específico de apresentação pode ser tratada no desenho de E2.

## Decisão

Usar **UI Toolkit para menu e ficha**. A navegação bidirecional por Tab já funciona no jogador publicado nas duas plataformas e a prova manteve foco, prontidão e escala nos tamanhos observados. Manter uGUI como alternativa técnica se a integração com a mesa revelar falha impeditiva de entrada ou foco. Validar o fluxo com controles mínimos. O polimento visual vem depois do aceite funcional.

## Consequências e verificação da integração

A decisão orienta os componentes e o vínculo de estado da interface de E2. A primeira entrega pode usar controles funcionais mínimos, preservando os requisitos de navegação e escala. A implementação dependente deve registrar evidências próprias.

Na transição menu → mesa → menu, conferir em macOS e Windows x64 que Enter ativa somente o controle focado, que a grade fica bloqueada enquanto o painel captura a entrada, que a mesa recebe o teclado ao assumir a entrada e que o retorno devolve o foco ao primeiro comando do menu. Conferir também prontidão, indicador de foco e escala com a interface integrada. Quadros, escala ampliada e tecnologia assistiva seguem o roteiro de parâmetros. [PARAM-08/09](../../PARAM-08-09.md)

## Critério de aceite e revisão

ARQ-04, em E0. O comparativo demonstra o fluxo funcional de menu e ficha inspirado no grimório. A decisão explícita, o custo em componentes e o suporte exigido orientam o início da UI de E2. Revisar o ADR se a integração revelar falha impeditiva, se uma mudança de SDK ou plataforma afetar o fluxo ou se o custo de cumprir o critério exceder o previsto. [Roadmap](../03-ROADMAP.md#arq-04-proposta)

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar o ADR sucessor e preservar a justificativa anterior.
