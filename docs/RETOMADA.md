# Guia de retomada do RPGzin

> Documento histórico do protótipo. Para retomar o trabalho em E1-A, use as [instruções locais](../AGENTS.md), o [acompanhamento atual](ACOMPANHAMENTO.md) e o [roteiro do laboratório](LABORATORIO-E1.md).

Use [Situação](SITUACAO.md) para saber o que está em cada versão, a cobertura dos testes e os limites de escopo. O repositório oficial é `/Users/joao.barcelos/Documents/Projetos/RPG dos crias/RPGzin-Prototipo`, com remoto privado no [GitHub](https://github.com/Jota0404/RPGzin-Prototipo). A pasta `/Users/joao.barcelos/Documents/ChatGPT/RPG Jogo` guarda materiais e contexto de trabalho. Revise a branch ativa e preserve as mudanças de outros responsáveis antes de editar o checkout compartilhado.

## Abrir, executar e gerar builds

1. Abra a raiz oficial no Unity Hub com Unity 6.3 LTS `6000.3.28f1`, conforme [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt). Use a cena [SampleScene](../Assets/Scenes/SampleScene.unity). No Mac em que o projeto foi verificado, o editor está em `/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity`. Versões dos pacotes e dependências ficam no [manifesto](../Packages/manifest.json) e no [arquivo de lock](../Packages/packages-lock.json).
2. Para jogar sem preparar o editor Unity, abra `Builds/Visual-Interna/Mac/RPGzin.app` ou `Builds/Visual-Interna/Windows/RPGzin.exe`. No Windows, extraia e mantenha a pasta completa. Para exercício local de uma ficha, escolha **Masmorra**, alterne papel pela barra, crie ficha como jogador e prepare/inicie como Mestre. Em rede, use **Hospedar sala** e **Entrar na sala** com duas instâncias da mesma build, ou três para testar duas fichas. O menu oferece diagnóstico local separado.
3. Para gerar as duas builds internas, no Editor use **RPGzin → Gerar builds internas visuais**. É preciso ter os módulos de destino instalados, incluindo Windows x64 com suporte Mono para a configuração usada. A rotina [VisualBuild](../Assets/RPGzin/Editor/VisualBuild.cs) compila `SampleScene` para os caminhos acima. Em linha de comando, feche antes o Unity que estiver com o projeto aberto:

   ```sh
   "/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity" \
     -batchmode -quit -projectPath "$PWD" \
     -executeMethod RPGzin.Editor.VisualBuild.Both \
     -logFile /tmp/rpgzin-build-visual.log
   ```

4. A rotina [BuildGame](../Assets/RPGzin/Editor/BuildGame.cs) gera os artefatos convencionais em `Builds/Mac` e `Builds/Windows`. Use a rotina visual para a rodada interna. Registre SHA, data, plataforma e caminho do binário ao guardar evidências. O Relay usa o projeto Unity Cloud já configurado, autenticação anônima e DTLS. Se a configuração do serviço falhar, confira a vinculação do projeto e as permissões de acesso. Evite divulgar preferências, argumentos de processos, códigos de salas e logs brutos.

## Arquitetura e pontos de entrada

| Parte | Onde começar | Responsabilidade e dependências |
|---|---|---|
| Inicialização e modos | [TableSession.cs](../Assets/RPGzin/Online/TableSession.cs), [SessionMenu.cs](../Assets/RPGzin/Online/SessionMenu.cs) | Inicialização após carregar a cena. O menu monta `DungeonView` para Masmorra e `EncounterView` para Demo do mago. [MoverHeroi](../Assets/RPGzin/Legacy/MoverHeroi.cs) preserva a demo original. Opções fecham o acesso ao tabuleiro enquanto abertas. |
| Rede e autoridade | [TableSession.cs](../Assets/RPGzin/Online/TableSession.cs) | Local executa no mesmo processo, Mestre 0/jogador 1. Online usa Netcode e Unity Transport, Relay com DTLS ou loopback em `127.0.0.1:7777`. Host identifica remetente, filtra snapshots por destinatário e envia JSON em mensagens sequenciadas confiáveis. Mudança no formato, filtro ou compatibilidade envolve host e todos os clientes. |
| Estado e regras | [DungeonGame.cs](../Assets/RPGzin/Core/DungeonGame.cs), [CombatMath.cs](../Assets/RPGzin/Core/CombatMath.cs), [MonsterPlanning.cs](../Assets/RPGzin/Core/MonsterPlanning.cs), [Encounter.cs](../Assets/RPGzin/Core/Encounter.cs) | `Apply` checa sessão, permissão, sequência e revisão antes de aceitar a ação. `View` produz o recorte por papel/visão. `CombatMath` usa dados injetáveis e `SecureDice` usa `RandomNumberGenerator.GetInt32` em produção. `MonsterPlanning` escolhe rota e alvo. `Encounter` abriga a demo e os tipos de dados reutilizados na masmorra. |
| Editor e grade | [DungeonVisibility.cs](../Assets/RPGzin/Core/DungeonVisibility.cs), [DungeonGame.cs](../Assets/RPGzin/Core/DungeonGame.cs), [GridStroke.cs](../Assets/RPGzin/Core/GridStroke.cs) | `DungeonMap` guarda terreno e calcula linha de visão. `Terrain.Empty` foi acrescentado ao fim do enum. `DungeonState` carrega dimensões, papel do editor e entradas quando permitido. Comandos carregam `endX/endY` para área, `stroke` para agrupar arraste e sequência/revisão para ordenar. Desfazer usa até 50 instantâneos de terreno, monstros e entradas, preservando fichas. |
| Rota e confirmação | [PathPreview.cs](../Assets/RPGzin/Core/PathPreview.cs), [ActionPreview.cs](../Assets/RPGzin/Core/ActionPreview.cs) | Rota e alcance usam as dimensões do snapshot; índices lineares seguem `y * width + x`. A confirmação é local até o segundo clique; depois o host revalida a sequência de coordenadas. Validar mudanças de movimento em alcance, rota, animação, host e IA. |
| Mesa, câmera e arte | [DungeonView.cs](../Assets/RPGzin/Online/DungeonView.cs), [DungeonEffects.cs](../Assets/RPGzin/Online/DungeonEffects.cs), [DungeonAudio.cs](../Assets/RPGzin/Online/DungeonAudio.cs) | Interface IMGUI, projeção isométrica, entrada do mouse, desenho em profundidade, oclusão, memória de terreno e HUD. Sprites e origem em [Resources/Visual](../Assets/RPGzin/Resources/Visual). A antiga [AmostraVisual](../archive/wp-02/amostra-visual/AmostraVisual.cs) está no arquivo histórico com seus recursos. |
| Exibição | [DisplayOptions.cs](../Assets/RPGzin/Online/DisplayOptions.cs) | Escala lógica, seleção de resolução suportada, janela/tela cheia, confirmação de 15 s e persistência das opções em `PlayerPrefs`. |
| Diagnóstico | [MailboxProbe.cs](../Assets/RPGzin/Online/MailboxProbe.cs), [DungeonProbe.cs](../Assets/RPGzin/Online/DungeonProbe.cs), [NetworkProbe.cs](../Assets/RPGzin/Online/NetworkProbe.cs) | Pontos de entrada optativos para reproduzir cenários por processo. O mailbox aceita `-rpgEditorSession`; os roteiros exercitam os comandos normais da sessão e não simulam cliques. |

Em produção, `TableSession` inicia Masmorra com `editorSession=true`. O construtor direto `DungeonGame()` e os cenários legados usam 12 × 10 com borda. No modo atual, entram um mapa vazio 32 × 24 e fichas sem posição até a liberação. Escolha explicitamente o modo correto em qualquer novo diagnóstico.

## Comandos úteis

Execute na raiz oficial. SDK .NET 11 para as duas suítes C# e Python 3 para integração. A verificação de merges é do usuário.

```sh
git status -sb
git log -10 --oneline --decorate
git ls-remote origin refs/heads/main
gh pr view 6 --json state,baseRefName,baseRefOid,headRefName,headRefOid,mergeable
gh pr view 7 --json state,baseRefName,baseRefOid,headRefName,headRefOid,mergeable

dotnet run --project Tests/Rules/Rules.csproj
dotnet run --project Tests/Playtest/Playtest.csproj

player="$PWD/Builds/Visual-Interna/Mac/RPGzin.app/Contents/MacOS/RPGzin-Prototipo"
python3 Tests/Integration/NetworkScenario.py "$player" LOCAL "$(mktemp -d /tmp/rpgzin-editor.XXXXXX)" editor
```

O argumento final `editor` ativa o cenário atual de preparação. A ausência dele exercita o fluxo legado. `RELAY` no lugar de `LOCAL` solicita o serviço Unity. [NetworkMagic.py](../Tests/Integration/NetworkMagic.py) usa o fluxo legado de magia. Os roteiros levantam processos separados, portanto deixam a porta de loopback de teste indisponível enquanto rodam. `Playtest.csproj` mede a simulação histórica em mapas abertos; execute quando for avaliar alterações de combate ou tática. Veja [Testes](../TESTES.md) para coberturas e versões.

## Roadmap e critérios de aceite

O planejamento abaixo recomenda a ordem de validação. Os itens a seguir partem dos requisitos e lacunas já registrados, com critérios propostos para tornar a próxima rodada verificável.

| Prioridade / marco | Trabalho e dependências | Aceite e evidência esperada |
|---|---|---|
| P0 · Base integrada | Usuário revisa #6 e #7 na ordem indicada. Depois, identificar a fonte integrada e gerar o mesmo conjunto de builds para os participantes. | Registrar SHA integrado, branch, plataforma e resultado da compilação. Executar regras e loopback do editor sobre essa base. Confirmar que lobby, permissões, portas, borracha/desfazer e duas entradas continuam funcionando. |
| P0 · Mesa pronta para playtest | Na build integrada, revisar os cinco pontos da rodada de câmera e HUD. Usar mapa com corredor, cantos, parede que encobre a peça e aliados na área da Bola de Fogo. | Capturar lista de resolução/zoom/papel e antes/depois da parede. Rota legal sem zigue-zague supérfluo; câmera acompanha, arraste para de seguir e F volta; parede permanece representada sem expor peça oculta. Registrar verde/azul/vermelho com símbolos legíveis, mira antes do clique, troca/cancelamento e consumo só ao confirmar. Conferir seleção, tooltip e legenda juntos; obter avaliação da barra pelo usuário. |
| P0 · Rede e execução real | Após identificar a build de teste, repetir editor via Relay e fazer uma sessão Mac/Windows em redes diferentes, chegando de um a dois convidados. | Instalar/executar no Windows real, abrir e fechar sala, manter lobby privado, liberar nos pontos combinados e completar combate com dados e turnos coerentes. Registrar papéis, redes, duração, latência percebida, perda de foco e comportamento ao cair conexão. Registrar pelo menos uma sessão prolongada, com duas horas como referência do roteiro anterior. |
| P1 · Legibilidade, controles e audiovisual | Depende da interface integrada e de participantes usando as duas plataformas. | Conferir as nove fichas na seleção e no mapa, três estados de porta, oclusão em diferentes posições, resolução/janela/tela cheia, reversão e persistência. Testar teclado, contraste, feedback além de cor, habilidades e os seis efeitos previstos. Registrar audição dos eventos e opção de silenciar. Propor retoques pontuais após avaliação das artes. |
| P1 · Equilíbrio e recorte de regras | Depende de sessões jogáveis estáveis. Usar [Playtest](../PLAYTEST-MARCO2.md) como base comparável. | Mesa humana com uma ficha e com duas, incluindo mago e grupo sem mago quando possível. Anotar composição, duração, uso de recursos, quedas e impacto entre encontros. Só calibrar após comparar as observações; registrar nova configuração e o motivo de cada ajuste. |
| P2 · Candidata a nova prévia | Depende dos itens de integração, validação de campo e triagem das limitações com o usuário. | Empacotar Mac/Windows e documentar versão, SHA, protocolo, limites, instruções e evidências. Publicação depende da decisão do usuário. |

## Checklist de passagem

- [ ] Verificar o checkout oficial, o estado dos PRs e se outro chat está usando os mesmos arquivos.
- [ ] Selecionar o SHA da próxima build, associar binários e preservar capturas e relatórios anteriores.
- [ ] Rodar a regressão de regras e editor na base escolhida antes do teste visual integrado.
- [ ] Reproduzir primeiro os pontos sem evidência final: mira antes do clique, arraste de câmera, parede e tooltip/legenda.
- [ ] Registrar data, SHA, build, modos, plataformas e evidências do próximo marco em [Situação](SITUACAO.md) e [Testes](../TESTES.md).
