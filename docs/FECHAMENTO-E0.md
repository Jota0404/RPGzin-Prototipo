# RPGzin | Fechamento de E0 para aceite

**04/12/2026 · E0 em validação.** A revisão documental parte de `901cf31ce1fcbfe9652bd6bb0d8acb3c3b45f845`, ponta de `feature/e1-a` e merge do PR #16. O aceite da etapa é de João. [Acompanhamento](ACOMPANHAMENTO.md) · [Roadmap](blueprint/03-ROADMAP.md#e0--alinhamento-e-pré-requisitos) · [PR #16](https://github.com/Jota0404/RPGzin-Prototipo/pull/16)

## Evidências Windows reaproveitadas

| Recorte | Revisão atribuída | Resultado conferido |
| --- | --- | --- |
| Linha de base | `295a8704d2a0977b9325581c5540864639668485`, tag anotada local `baseline-e0-20261202` | 396 verificações na exportação limpa. O Editor gráfico 6000.3.28f1 gerou e abriu a `SampleScene` em Windows x64/Mono. Foram exercitados menu, mesa local como mestre e retorno. [Log CLI](evidence/windows-e0-e1/e0-baseline.log) · [Build e abertura](VALIDACAO-WINDOWS-E0-E1.md#e0--build-e-abertura-da-linha-de-base) · [Identificação do pacote e hashes](evidence/windows-unity-retomada/builds-windows-x64.txt) |
| Bancada E0 | `2aec6ffebc3089dcd9b69ff632de11039dfe6fd3` | 396 verificações, planejador e piloto pareado de dano, cura e proteção executados em Windows x64. A comparação Git confirmou fontes da suíte iguais às da linha de base. [Suíte](evidence/windows-e0-e1/e0-regras.log) · [Planejador](evidence/windows-e0-e1/e0-planejador.log) · [Piloto](evidence/windows-e0-e1/e0-piloto.log) |
| Prova isolada de UI | `a32bfedc70a652db93ad98d13a6d8038414ee9d1`, com a mesma árvore `Tests/UiProbe` em `2aec6ff` e `d40bbea` | uGUI e UI Toolkit preservaram foco, navegação e estado nos dois tamanhos, a 100%. Um clique de retorno conservou **Pronta**. O segundo clique deliberado acionou **Repor ficha**. A causa da ocorrência inicial segue indeterminada. [Reteste](VALIDACAO-WINDOWS-E0-E1.md#e0--reteste-gráfico-de-arq-04) · [Sequência e controle](evidence/windows-unity-retomada/arq04-reproducao.txt) |

A indisponibilidade do Windows registrada em 03/12 foi superada pela retomada de 04/12. O relatório preserva o código 198 da execução batch por licença, a importação inicial com instalação em caminho longo e a recuperação gráfica com o mesmo Editor em caminho curto. O compare entre `603d3d1` e `901cf31` mostrou somente relatório e evidências, sem mudança em fontes executáveis, testes, dependências, configurações do jogo ou workflows. A conferência desta entrega foi documental e de revisão Git, com reaproveitamento das execuções registradas. [Histórico da retomada](VALIDACAO-WINDOWS-E0-E1.md#retomada-no-mesmo-windows)

## Critérios de saída

| Critério | Resultado da conferência | Condição restante |
| --- | --- | --- |
| [E0-01](blueprint/03-ROADMAP.md#e0-01-proposta) | Recorte aceito. DEC-03, DEC-09/24, DEC-22/57 e DEC-51–56 cobrem o conteúdo de referência, os dois modos, combate por blocos, facções, trio, controle múltiplo autorizado pelo grupo e pausa quando faltar mestre na sessão com mestre. [GDD](blueprint/01-GDD.md) · [ADR-0017](blueprint/adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md) | Implementação e provas da política de ausências seguem pelos critérios de sessão. |
| [E0-02](blueprint/03-ROADMAP.md#e0-02-proposta) | Referência e roteiro aceitos em 03/12. A tag resolve para `295a870`. Build e abertura local estão registrados em macOS e Windows. [Linha de base](LINHA-DE-BASE-E0.md) | Validação de rede segue pelo seu próprio recorte. |
| [E0-03](blueprint/03-ROADMAP.md#e0-03-proposta) | Registro documental aceito em 03/12. PARAM-01–10 têm método e bloco responsável por área, com evidência ou condição para definir o limite. A bancada Windows agora está identificada, além da macOS. O critério permite registrar bloqueios explícitos. [PARAM-01–10](PARAM-E0.md#revisão-do-bloco-e0-03) · [Plataforma e legibilidade](PARAM-08-09.md) | Atribuição nominal e limites de produto continuam nos critérios consumidores. O registro aprovado comporta esses bloqueios. |
| [ARQ-04](blueprint/03-ROADMAP.md#arq-04-proposta) | Spike comparativo conferido em macOS e Windows. Migração e suporte exigido estão registrados no [ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md). | João decide a tecnologia de menu e ficha. A prova de foco entre painel e mesa pertence à integração em E2. |
| [ARQ-14](blueprint/03-ROADMAP.md#arq-14-proposta) | Inspeção e inventário aceitos em 03/12. Conferidos novamente a tag, a ancestralidade do grimório `4b09d11`, a ausência de arquivos rastreados em `Assets/_Recovery` e os ignores de Unity. [Histórico e higiene](LINHA-DE-BASE-E0.md#histórico-e-higiene) · [Avisos de terceiros](../THIRD_PARTY_NOTICES.md) | A candidata à distribuição exige conferência de proveniência e avisos. Se usar o grimório anterior, seguem as lacunas de `biblioteca.jpg` e `brasao.png`. |
| [CI-01](blueprint/03-ROADMAP.md#ci-01-proposta) | Configuração inicial aceita em 03/12. Núcleo hospedado aprovado em `85a5c65` (PR #15). Roteiro de build Unity local por revisão com artefatos e logs registrados. [CI histórico](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47026032533) · [Configuração e condições](LINHA-DE-BASE-E0.md#entrada-para-ci-01) | Unity hospedado segue condicionado a runner licenciado, responsável nominal e política de artefatos. |
| [CON-06](blueprint/03-ROADMAP.md#con-06-proposta) | Referência aprovada e cobertura documental conferida. DEC-22/57 fixam Cavernas Ígneas Vanilla 1.12. O inventário cobre topologia, população e os quatro chefes. João aprovou RD02/vMaNGOS como base identificada para posições e patrulhas. [Inventário](REFERENCIA-CAVERNAS-IGNEAS.md) · [Registro de aceite no chat mestre](https://chatgpt.com/c/6b0d9447-966c-83e9-ae09-f595542ace38) | Pormenores históricos e adaptações espaciais ficam registrados para E5, nos critérios CON-07/08. |

### CON-06 · Alcance da referência

O inventário registra o patch e as fontes das três dimensões exigidas. O guia da época descreve a topologia, os grupos e os chefes Oggleflint, Taragaman, Jergosh e Bazzalan, com as ressalvas de versão registradas por dimensão. RD02 fornece a reconstrução aprovada de posições e patrulhas, com RD01 e RD03 auxiliares. Mecânicas, aggro, temporizadores e equivalência histórica continuam sujeitos à evidência própria. O registro de gestão informa que a aprovação está documentada no dossiê e que o commit local `a91da1339e4817ec9828a12cbfc6e0bda8f11e7e` reúne a entrega espacial. A conferência usou esse registro e o inventário versionado. A árvore desse commit do dossiê, mantida no Windows, estava indisponível neste checkout. [Inventário histórico](REFERENCIA-CAVERNAS-IGNEAS.md) · [Registro do dossiê e do aceite](https://chatgpt.com/c/6b0d9447-966c-83e9-ae09-f595542ace38)

Geometria caminhável, alinhamento espacial de spawns, colisões, ligações entre níveis e conversão para a grade compõem a entrega de E5. A referência de E0 já permite rastrear o que E5 deverá preservar ou adaptar. [CON-07](blueprint/03-ROADMAP.md#con-07-proposta) · [CON-08](blueprint/03-ROADMAP.md#con-08-proposta)

## Decisões e aceite

| Decisão restante | Recomendação | Impacto e critério |
| --- | --- | --- |
| Tecnologia de menu e ficha | Aprovar **UI Toolkit**, com uGUI como alternativa se a integração revelar falha impeditiva de foco ou entrada. | Define os componentes da UI de E2. A integração terá evidência própria de entrada, foco e retorno nos dois sistemas. [ARQ-04 e ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md) |
| Responsáveis nominais e tratamento dos limites em aberto | Confirmar João como responsável pelo aceite e confirmar quem responde pelos blocos consumidores antes de iniciar os trabalhos dependentes. Manter os bloqueios já registrados de PARAM-01–10 até haver evidência para fixar limites. | Resolve a atribuição nominal de PEND-10 sem transformar medidas de bancada em valores de produto. PARAM-08/09 ainda dependem de candidata representativa, escala ampliada e tecnologia assistiva. [E0-03](blueprint/03-ROADMAP.md#e0-03-proposta) · [RACI](blueprint/03-ROADMAP.md#raci-por-etapa-proposta) · [PEND-10](blueprint/10-PRONTIDAO-E-PENDENCIAS.md#pendências-sem-reabrir-decisões-fechadas) |
| Aceite de E0 | Registrar o aceite de João após a decisão de ARQ-04 e a revisão por pares desta consolidação. | Fecha a etapa segundo o roadmap e a DoD. Os aceites já registrados de E0-01, E0-02, E0-03, ARQ-14, CI-01 e da referência de CON-06 sustentam a revisão. [Saída de E0](blueprint/03-ROADMAP.md#e0--alinhamento-e-pré-requisitos) · [DoD](blueprint/06-GUIA-DE-CONTRIBUICAO.md#definition-of-done--dod-proposta) |

## Roteiro de revisão

1. Conferir a tag e os SHAs da tabela com o relatório Windows. Para a mesa local, usar o log e as capturas da linha de base. Para interface, conferir prontidão, foco e diferença entre uma e duas ativações no reteste.
2. Conferir o alcance de RD02 e as três dimensões do inventário de CON-06. Manter as lacunas de geometria e fidelidade no pacote de E5.
3. Revisar a migração e a verificação de integração propostas no ADR-0005. Usar o roteiro físico do relatório se a divergência de clique único voltar a ocorrer.
4. Registrar a revisão por pares, a decisão de interface, os encaminhamentos de responsáveis e o aceite explícito. Os testes pertinentes estão vinculados por revisão. A consolidação documental pode ser revisada pelo diff e pelos links de evidência.

`ACOMPANHAMENTO.md` é o registro de estado vivo. A entrega separada de E1 exige conferência própria antes da consolidação.
