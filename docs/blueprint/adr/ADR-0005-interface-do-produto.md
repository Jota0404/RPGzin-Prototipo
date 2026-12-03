# ADR-0005 | Interface do produto

**Versão:** 2.0 | **Data da revisão:** 03/12/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O [comparativo funcional](../../../Tests/UiProbe/README.md) exercitou uGUI e UI Toolkit em macOS com as mesmas telas e o mesmo estado. O jogador Windows x64 está disponível para executar o mesmo roteiro. No jogo, [SessionMenu](../../../Assets/RPGzin/Online/SessionMenu.cs) alterna a apresentação e controla o bloqueio de entrada observado pela mesa. [TableSession](../../../Assets/RPGzin/Online/TableSession.cs) fornece o estado e as ações da sessão.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| UI Toolkit | Candidata para estilos/layout e separação de apresentação | Compatibilidade de runtime, entrada, recursos gráficos e acessibilidade do projeto [A VERIFICAR] |
| uGUI | Alternativa candidata para UI runtime e fluxo de prefabs | Manutenção de hierarquias, layout e atualização precisa de avaliação |
| Manter IMGUI | Preserva protótipo e menor custo imediato | Custo contínuo de foco/layout/localização/acessibilidade; não presumir que seja impossível fazer produto |

## Decisão

[PROPOSTA] Avaliar UI Toolkit e uGUI para UI do produto e MVP/MVVM para separar apresentação. Planejar antes de E2; manter grimório IMGUI como protótipo é alternativa com dívida registrada. Nenhum framework é considerado escolhido.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

**Recomendação técnica em revisão.** Usar UI Toolkit para menu e ficha pela navegação por Tab e Shift+Tab observada no Mac. uGUI permanece alternativa se o resultado em Windows ou a convivência com a mesa indicar um problema de foco.

| Opção | Trabalho para migrar o primeiro fluxo | Suporte a verificar |
| --- | --- | --- |
| UI Toolkit | Montar o painel de menu e ficha, ligar ações e leitura de estado à sessão, devolver o foco ao sair da mesa e preservar o bloqueio de comandos da grade quando a interface captura a entrada. | Painel runtime com Input System, navegação por teclado e restauração de foco em macOS e Windows x64. |
| uGUI | Montar Canvas e controles, ligar os mesmos estados e ações, adicionar navegação explícita por Tab se exigida e preservar o bloqueio de comandos da grade. | EventSystem com Input System, ordem de navegação, escala e restauração de seleção nas duas plataformas. |

Na transição menu → mesa → menu, conferir que Enter ativa somente o controle focado, que o teclado chega à mesa quando ela assume a entrada e que a saída devolve o foco ao primeiro comando do menu. Os custos são descritos em componentes e integrações. A estimativa de tempo depende da validação desse fluxo.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Preservar arte, escala e navegação aprovadas; migração tecnológica não autoriza redesenho visual sem critério.

## Critério de aceite e estágio

[PROPOSTA] ARQ-04; aceite em E0 por Spike comparativo + revisão. Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2. Critérios canônicos e medição no [roadmap](../03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.
