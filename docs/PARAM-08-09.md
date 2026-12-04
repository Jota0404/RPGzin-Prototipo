# Medição de plataformas, escala e legibilidade em E0

O [roadmap](blueprint/03-ROADMAP.md#parâmetros-sem-números-inventados-proposta) define PARAM-08 e PARAM-09 e os critérios que os consomem. Este roteiro registra medições iniciais e um método para definir os limites de aceite.

## PARAM-08 · Plataforma, tamanho e renderização

### Referência medida

Builds Unity 6000.3.28f1 de `295a870`, tag local `baseline-e0-20261202`, gerados no macOS. A execução gráfica observada foi no MacBook Air Apple M4, 16 GB, macOS 27.2.1. O aplicativo macOS contém binários arm64 e x86_64 e declara `LSMinimumSystemVersion=12.0` no `Info.plist`. A execução em macOS 12.0 e em Mac Intel precisa de evidência própria. A mesma linha de base compilou e abriu em Windows 26H2 x64 (build 26300.9974), Ryzen 5 3600, 15,93 GiB de RAM e Radeon RX590 GME, a 1360 × 768 e 100%. A tabela abaixo mede os pacotes gerados no Mac. [Linha de base](LINHA-DE-BASE-E0.md) · [Ambiente Windows](VALIDACAO-WINDOWS-E0-E1.md#ambiente-e-revisões)

| Alvo | Arquivos do jogador | Jogador descomprimido | Jogador em ZIP | Símbolos e debug descomprimidos |
| --- | ---: | ---: | ---: | ---: |
| macOS | 205 | 158.986.802 B | 61.162.341 B | 0 B |
| Windows x64 | 202 | 139.770.755 B | 52.372.385 B | 328.605 B |

Repita com `python3 Tests/CI/measure-build-size.py "$BASELINE_DIR/Builds"`. Foi usado Python 3.9.6 com zlib 1.2.12. O script mede o tamanho lógico dos arquivos, calcula ZIP Deflate nível 6 em arquivo temporário e separa símbolos e pastas de debug. A pasta auxiliar de debug macOS estava vazia. Os avisos externos, o instalador e outros materiais de uma futura candidata terão medição própria na composição final.

### Roteiro para decidir os limites

1. Registrar revisão, tipo de build, plataforma, versão do sistema, arquitetura, CPU, GPU, memória, resolução, escala da interface, VSync e limite de quadros. Usar o Mac e o Windows x64 já observados como pontos de comparação. Tratar a matriz de suporte mínimo como decisão após a evidência.
2. Em cada máquina, extrair a candidata em um diretório limpo e percorrer abertura do menu, preparação local e retorno. Registrar travamentos, falhas de interação e configurações necessárias. Para requisitos de execução, registrar cada aparelho efetivamente exercitado.
3. Para desempenho, usar o mesmo recorte funcional, resolução e câmera por plataforma. Registrar carregamento inicial à parte e medir a execução estável da preparação e de um encontro representativo. Como amostra inicial de bancada, coletar três execuções de 60 s depois de 30 s de aquecimento. Calcular p50 e p95 do tempo por quadro em cada execução. Registrar modo de coleta, contagem de amostras e métricas de CPU e GPU quando disponíveis. Investigar picos antes de propor limites de aceite. [Coleta de temporização de quadros na Unity 6.3](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/profile-rendering/frame-timing-manager/manager)

O roteiro de FPS ainda precisa de um encontro representativo e de captura de quadros no jogador. Nenhum limite de tamanho, FPS ou plataforma mínima foi aprovado nesta medição.

## PARAM-09 · Texto, foco e avisos

A [prova isolada](../Tests/UiProbe/README.md) mostrou o fluxo menu → preparação → ficha → menu em 640 × 480 e 960 × 680 no macOS, com indicação textual de foco por `>`. O UI Toolkit respondeu a Tab, Shift+Tab e Enter. O reteste no jogador Windows x64 confirmou as duas dimensões a 100% (96 DPI), foco, navegação e prontidão compartilhada. A escala independente de texto, a integração com a mesa e o leitor de tela seguem pendentes. [Reteste Windows](VALIDACAO-WINDOWS-E0-E1.md#e0--reteste-gráfico-de-arq-04)

Como referência técnica para avaliar o futuro menu, a WCAG 2.2 usa 4,5:1 para texto comum e 3:1 para texto grande. A prova usa texto branco com fundos nominais sRGB `#141A24` e `#303B4C`, que dão aproximadamente 17,46:1 e 11,32:1, respectivamente. São cálculos da paleta do código. A medição sobre a interface renderizada será feita nos estados normais, selecionados, desabilitados e sobre fundos variáveis. [Contraste mínimo na WCAG 2.2](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)

| Caso do roteiro | Evidência a coletar |
| --- | --- |
| Teclado no menu, na ficha e ao entrar ou sair da mesa | Ordem de foco, indicador visível, destino previsível ao voltar e ativação do controle correto. Testar Tab, Shift+Tab e Enter no layout final. [Foco visível](https://www.w3.org/WAI/WCAG22/Understanding/focus-visible.html) |
| Fonte e escala | Exercitar o tamanho padrão e um caso exploratório de texto ampliado a 200%. Registrar recortes, rótulos ilegíveis, rolagem e ações inacessíveis. Alterar tamanho de janela é um teste separado. [Ampliação de texto](https://www.w3.org/WAI/WCAG22/Understanding/resize-text.html) |
| Alcance, ameaça e perigo | Repetir a sequência em escala de cinza. Identificar cada sinal por rótulo, forma ou ícone. Registrar separadamente o comportamento com tecnologia assistiva. [Uso da cor](https://www.w3.org/WAI/WCAG22/Understanding/use-of-color.html) |

As referências da WCAG orientam a proposta de medição. Os limites do RPGzin e a validação de ACC-01/02 continuam no acompanhamento.
