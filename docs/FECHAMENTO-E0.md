# RPGzin | Fechamento de E0 para aceite

**04/12/2026 · E0 em validação.** A revisão final confere os sete critérios de saída e parte de `901cf31ce1fcbfe9652bd6bb0d8acb3c3b45f845`, ponta de `feature/e1-a` e merge do PR #16. João aceitou UI Toolkit para o primeiro fluxo funcional em 04/12/2026, com o registro em `c2e4a3b`. [Acompanhamento](ACOMPANHAMENTO.md) · [Roadmap](blueprint/03-ROADMAP.md#e0--alinhamento-e-pré-requisitos) · [PR #16](https://github.com/Jota0404/RPGzin-Prototipo/pull/16)

## Evidências Windows reaproveitadas

| Recorte | Revisão atribuída | Resultado conferido |
| --- | --- | --- |
| Linha de base | `295a8704d2a0977b9325581c5540864639668485`, tag anotada local `baseline-e0-20261202` | 396 verificações na exportação limpa. O Editor gráfico 6000.3.28f1 gerou e abriu a `SampleScene` em Windows x64/Mono. Foram exercitados menu, mesa local como mestre e retorno. [Log CLI](evidence/windows-e0-e1/e0-baseline.log) · [Build e abertura](VALIDACAO-WINDOWS-E0-E1.md#e0--build-e-abertura-da-linha-de-base) · [Identificação do pacote e hashes](evidence/windows-unity-retomada/builds-windows-x64.txt) |
| Bancada E0 | `2aec6ffebc3089dcd9b69ff632de11039dfe6fd3` | 396 verificações, planejador e piloto pareado de dano, cura e proteção executados em Windows x64. A comparação Git confirmou fontes da suíte iguais às da linha de base. [Suíte](evidence/windows-e0-e1/e0-regras.log) · [Planejador](evidence/windows-e0-e1/e0-planejador.log) · [Piloto](evidence/windows-e0-e1/e0-piloto.log) |
| Prova isolada de UI | `a32bfedc70a652db93ad98d13a6d8038414ee9d1`, com a mesma árvore `Tests/UiProbe` em `2aec6ff` e `d40bbea` | uGUI e UI Toolkit preservaram foco, navegação e estado nos dois tamanhos, a 100%. Um clique de retorno conservou **Pronta**. O segundo clique deliberado acionou **Repor ficha**. A causa da ocorrência inicial segue indeterminada. [Reteste](VALIDACAO-WINDOWS-E0-E1.md#e0--reteste-gráfico-de-arq-04) · [Sequência e controle](evidence/windows-unity-retomada/arq04-reproducao.txt) |

A indisponibilidade do Windows registrada em 03/12 foi superada pela retomada de 04/12. O relatório preserva o código 198 da execução batch por licença, a importação inicial com instalação em caminho longo e a recuperação gráfica com o mesmo Editor em caminho curto. O compare entre `603d3d1` e `901cf31` mostrou somente relatório e evidências, sem mudança em fontes executáveis, testes, dependências, configurações do jogo ou workflows. A conferência desta entrega foi documental e de revisão Git, com reaproveitamento das execuções registradas. [Histórico da retomada](VALIDACAO-WINDOWS-E0-E1.md#retomada-no-mesmo-windows)

## Critérios de saída

| Critério | Evidência de saída de E0 | Trabalho vinculado |
| --- | --- | --- |
| [E0-01](blueprint/03-ROADMAP.md#e0-01-proposta) | Recorte aceito. DEC-03, DEC-09/24, DEC-22/57 e DEC-51–53 e DEC-56 cobrem o conteúdo de referência, os dois modos, combate por blocos, facções, trio, controle múltiplo autorizado pelo grupo e pausa quando faltar mestre na sessão com mestre. [GDD](blueprint/01-GDD.md) · [ADR-0017](blueprint/adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md) | Implementação e provas da política de ausências seguem pelos [critérios de sessão](blueprint/03-ROADMAP.md#ses-04-proposta). |
| [E0-02](blueprint/03-ROADMAP.md#e0-02-proposta) | Referência e roteiro aceitos em 03/12. A tag resolve para `295a870`. Build e abertura local estão registrados em macOS e Windows. [Linha de base](LINHA-DE-BASE-E0.md) | Rede real segue em E3. [SES-02](blueprint/03-ROADMAP.md#ses-02-proposta) |
| [E0-03](blueprint/03-ROADMAP.md#e0-03-proposta) | Registro documental aceito em 03/12. PARAM-01–10 têm método e bloco responsável por área, com evidência ou condição para definir o limite. A bancada Windows agora está identificada, além da macOS. O critério permite registrar bloqueios explícitos. [PARAM-01–10](PARAM-E0.md#revisão-do-bloco-e0-03) · [Plataforma e legibilidade](PARAM-08-09.md) | Registrar responsáveis nominais no início dos blocos consumidores. Fixar os limites de produto conforme as condições documentadas de PARAM-01–10. |
| [ARQ-04](blueprint/03-ROADMAP.md#arq-04-proposta) | Comparativo conferido em macOS e Windows. Migração e suporte registrados. Escolha de UI Toolkit aceita em `c2e4a3b`. [ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md) | Em E2, validar foco entre painel e mesa com controles mínimos. O polimento visual vem depois do aceite funcional. [ADR-0005](blueprint/adr/ADR-0005-interface-do-produto.md) |
| [ARQ-14](blueprint/03-ROADMAP.md#arq-14-proposta) | Inspeção e inventário aceitos em 03/12. Conferidos novamente a tag, a ancestralidade do grimório `4b09d11`, a ausência de arquivos rastreados em `Assets/_Recovery` e os ignores de Unity. [Histórico e higiene](LINHA-DE-BASE-E0.md#histórico-e-higiene) · [Avisos de terceiros](../THIRD_PARTY_NOTICES.md) | A candidata à distribuição exige conferência de proveniência e avisos. Se usar o grimório anterior, seguem as lacunas de `biblioteca.jpg` e `brasao.png`. |
| [CI-01](blueprint/03-ROADMAP.md#ci-01-proposta) | Configuração inicial aceita em 03/12. Núcleo hospedado aprovado em `85a5c65` (PR #15). Roteiro de build Unity local por revisão com artefatos e logs registrados. [CI histórico](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47026032533) · [Configuração e condições](LINHA-DE-BASE-E0.md#entrada-para-ci-01) | Unity hospedado segue condicionado a runner licenciado, responsável nominal e política de artefatos. |
| [CON-06](blueprint/03-ROADMAP.md#con-06-proposta) | Referência aprovada e cobertura documental conferida. DEC-22/57 fixam Cavernas Ígneas Vanilla 1.12. O inventário cobre topologia, população e os quatro chefes. João aprovou RD02/vMaNGOS como base identificada para posições e patrulhas. [Inventário](REFERENCIA-CAVERNAS-IGNEAS.md) · [Registro de aceite no chat mestre](https://chatgpt.com/c/6b0d9447-966c-83e9-ae09-f595542ace38) | Pormenores históricos e adaptações espaciais ficam registrados para E5, nos critérios CON-07/08. |

### CON-06 · Alcance da referência

O inventário registra o patch e as fontes das três dimensões exigidas. O guia da época descreve a topologia, os grupos e os chefes Oggleflint, Taragaman, Jergosh e Bazzalan, com as ressalvas de versão registradas por dimensão. RD02 fornece a reconstrução aprovada de posições e patrulhas, com RD01 e RD03 auxiliares. Mecânicas, aggro, temporizadores e equivalência histórica continuam sujeitos à evidência própria. O registro de gestão informa que a aprovação está documentada no dossiê e que o commit local `a91da1339e4817ec9828a12cbfc6e0bda8f11e7e` reúne a entrega espacial. A conferência usou esse registro e o inventário versionado. A árvore desse commit do dossiê, mantida no Windows, estava indisponível neste checkout. [Inventário histórico](REFERENCIA-CAVERNAS-IGNEAS.md) · [Registro do dossiê e do aceite](https://chatgpt.com/c/6b0d9447-966c-83e9-ae09-f595542ace38)

Geometria caminhável, alinhamento espacial de spawns, colisões, ligações entre níveis e conversão para a grade compõem a entrega de E5. A referência de E0 já permite rastrear o que E5 deverá preservar ou adaptar. [CON-07](blueprint/03-ROADMAP.md#con-07-proposta) · [CON-08](blueprint/03-ROADMAP.md#con-08-proposta)

## Responsáveis

João, como idealizador, responde pelo aceite de E0 e pelas decisões de produto. A revisão confirma as atribuições de execução por área já registradas. Responsáveis nominais ainda pendentes nos blocos dependentes devem ser registrados antes do início de cada bloco conforme a DoR. [RACI](blueprint/03-ROADMAP.md#raci-por-etapa-proposta) · [Guia de contribuição](blueprint/06-GUIA-DE-CONTRIBUICAO.md#definition-of-ready--dor-proposta)

| Critérios | Atribuição existente |
| --- | --- |
| E0-01 | Idealizador e equipe |
| E0-02 e CI-01 | Engenharia, com a execução hospedada de Unity condicionada ao responsável do futuro runner |
| E0-03 | Regras/IA (PARAM-01–03), Regras e Playtest (04), Playtest e idealizador (05), Rede e Persistência (06–07), Interface, Engenharia e Playtest (08–09), Engenharia e idealizador (10). [Atribuições por parâmetro](PARAM-E0.md#revisão-do-bloco-e0-03) |
| ARQ-04 | Arquitetura e Interface |
| ARQ-14 | Arquitetura e Engenharia |
| CON-06 | Conteúdo e Regras |

## Condição para encerrar E0

Os sete critérios de saída têm evidência para o recorte de E0. Os limites com bloqueios explícitos satisfazem o registro requerido por E0-03 e seguem vinculados às etapas que os consomem. A integração da interface, as provas de sessão e a entrega espacial da masmorra seguem pelos seus próprios critérios.

| Critério exato | Lacuna | Ação mínima |
| --- | --- | --- |
| [Saída de E0](blueprint/03-ROADMAP.md#e0--alinhamento-e-pré-requisitos) · [DoD](blueprint/06-GUIA-DE-CONTRIBUICAO.md#definition-of-done--dod-proposta) | Falta registro de revisão por pares da consolidação. A revisão final documental conferiu os critérios, o diff e as evidências existentes. | Uma segunda pessoa revisa este fechamento e registra nome, revisão e resultado. João pode registrar o aceite de E0 após essa revisão. |

A revisão por pares é documental. Pode usar a tabela de critérios, o diff e os links das evidências já executadas.

`ACOMPANHAMENTO.md` é o registro de estado vivo. A entrega separada de E1 exige conferência própria antes da consolidação.
