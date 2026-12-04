# Linha de base técnica de E0

O commit `295a8704d2a0977b9325581c5540864639668485` foi adotado como referência técnica inicial de E0 em 02/12/2026. A tag anotada local `baseline-e0-20261202` aponta para esse commit. Consulte seu destino com `git rev-parse 'baseline-e0-20261202^{commit}'`. Já `git rev-parse HEAD` mostra a revisão de trabalho de `feature/e1-a`, que inclui a documentação posterior. O HEAD era `e6013b9` no momento da criação da tag. O [roadmap](blueprint/03-ROADMAP.md) define o aceite de E0-02, ARQ-14 e CI-01.

## Reproduzir o núcleo

Execute a partir da raiz do repositório, em Bash ou Zsh, com Git, tar e SDK .NET 11. A execução observada em 02/12/2026 usou .NET 11.0.100, macOS 27.2.1 e um MacBook Air Apple M4 com 16 GB. A escolha do equipamento de aceite de PARAM-08 permanece aberta. O diretório de teste é independente da árvore de trabalho e fica disponível para inspeção.

```sh
(
  set -e
  set -o pipefail
  baseline=295a8704d2a0977b9325581c5540864639668485
  baseline_dir=$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-e0.XXXXXX")
  printf 'Revisão %s em %s\n' "$baseline" "$baseline_dir"
  git archive "$baseline" | tar -xf - -C "$baseline_dir"
  dotnet --version
  dotnet run --project "$baseline_dir/Tests/Rules/Rules.csproj" |
    tee "$baseline_dir/regras.log"
)
```

Resultado esperado nessa revisão: código de saída zero e `396 verificações aprovadas.` no fim do log. A suíte compila o núcleo e a sessão experimental do laboratório fora do editor. Para comprovar apenas a compilação, use `dotnet build` no mesmo projeto `Rules.csproj`.

## Builds de referência no Unity

Use uma exportação temporária do mesmo commit, o editor **6000.3.28f1** e módulos Mac/Windows. Com o editor licenciado na máquina, defina `UNITY_EDITOR` como caminho absoluto do executável Unity e `BASELINE_DIR` como caminho impresso pela exportação. Execute cada alvo separadamente para registrar saída, artefato e log por plataforma.

```sh
"$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$BASELINE_DIR" \
  -executeMethod RPGzin.Editor.BuildGame.Mac -logFile "$BASELINE_DIR/unity-mac.log"
"$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$BASELINE_DIR" \
  -executeMethod RPGzin.Editor.BuildGame.Windows -logFile "$BASELINE_DIR/unity-windows.log"
```

Para cada alvo, confira o código de saída, a mensagem `RPGzin build concluída` no log e o artefato em `Builds/Mac/RPGzin.app` ou `Builds/Windows/RPGzin.exe`, dentro da exportação. O método existente compila apenas `SampleScene.unity`, a cena do protótipo. A cena experimental tem o [roteiro local do laboratório](LABORATORIO-E1.md). Compile e execute o jogador como verificações distintas. Para conferir o jogador, abra a build no sistema correspondente e registre se o menu aparece e permite iniciar uma sessão local e voltar ao menu.

### Execução automatizada no macOS

Use o [script de build e conferência](../Tests/CI/unity-build.sh) para exportar uma revisão em uma pasta temporária, gerar os dois alvos com logs separados e conferir versão do editor, mensagens de sucesso, formato dos executáveis e presença dos dados do jogador. O script emite o SHA-256 de cada executável. Defina `UNITY_EDITOR` se o editor estiver fora do caminho padrão do Unity Hub.

```sh
bash Tests/CI/unity-build.sh build baseline-e0-20261202
bash Tests/CI/unity-build.sh verify "$BASELINE_DIR" "$BASELINE_DIR/unity-build.log"
```

O segundo comando é para artefatos existentes com log combinado, como o produzido por `BuildGame.Both`. Para logs separados, passe os caminhos macOS e Windows nessa ordem. A conferência passou nos artefatos reais já gerados em `295a870` e rejeitou log incompleto, versão divergente e pacote Windows sem os dados do jogador. O despacho dos dois alvos e a interrupção após falha foram testados com um editor simulado. Os builds Unity existentes foram reaproveitados.

### Resultados observados em 02/12/2026

- **Núcleo.** Roteiro executado sobre a revisão acima com código zero e 396 verificações aprovadas.
- **Build macOS.** O Unity registrou `RPGzin build concluída: Builds/Mac/RPGzin.app`. O binário do aplicativo foi confirmado como Mach-O universal para arm64 e x86_64.
- **Inicialização macOS.** O jogador foi iniciado com `-batchmode -nographics` por 8 s e encerrado pelo teste. O log confirmou inicialização do Unity 6000.3.28f1 e carregamento dos assemblies. O primeiro lançamento dentro da sandbox abortou no registro de aplicativo do macOS. O teste fora da sandbox usou dispositivo gráfico nulo, e a interação com menu e sessão local foi conferida no teste gráfico abaixo.
- **Build Windows.** O Unity registrou `RPGzin build concluída: Builds/Windows/RPGzin.exe`. O binário foi confirmado como PE32+ x86-64. Os dois builds foram gerados no macOS usando `RPGzin.Editor.BuildGame.Both`, que encerrou com código zero. Na coleta desta data, a execução do jogador no Windows ainda estava pendente.
- **Interação gráfica macOS.** Na build existente de `295a870`, abri **Jogar → Jogo local → Jogar como Mestre**, observei a mesa em preparação e voltei ao menu com **Sair da mesa**. Em **Jogar como jogador**, a seleção de raça foi exibida. Foi um teste do protótipo empacotado. A coleta de 02/12 se limitou à sessão local no macOS.

O relatório do Unity registrou cerca de 298 s para o build macOS e 155 s para Windows no mesmo Mac, em sequência. São duas medições do build do jogador, com etapas e cache distintos. Servem para estimar o custo do job inicial. PARAM-08 ainda precisa de amostras comparáveis, plataformas de aceite e medições em execução.

### Resultados observados no Windows x64 em 03 e 04/12/2026

- **Núcleo.** A suíte registrou 396 verificações aprovadas na exportação de `295a870` e em `2aec6ff`. As fontes da suíte são iguais nas duas revisões. [Log da base](evidence/windows-e0-e1/e0-baseline.log) · [Log de E0](evidence/windows-e0-e1/e0-regras.log)
- **Build e interação gráfica.** Em 04/12, o Editor gráfico 6000.3.28f1 executou `RPGzin.Editor.BuildGame.Windows` sobre `295a870` e gerou a `SampleScene` para Windows x64/Mono. O jogador completo abriu e percorreu **Jogar → Jogo local → Jogar como Mestre → Sair da mesa**. [Build e abertura](VALIDACAO-WINDOWS-E0-E1.md#e0--build-e-abertura-da-linha-de-base)
- A retomada preserva os diagnósticos do modo batch (código 198 por licença) e da primeira importação gráfica (arquivo do URP ausente na instalação de caminho longo). A reinstalação do mesmo Editor em caminho curto permitiu o build gráfico. [Histórico da retomada](VALIDACAO-WINDOWS-E0-E1.md#retomada-no-mesmo-windows)

## Histórico e higiene

- O trabalho do grimório está preservado em `4b09d11012fa12e97c5b0a9d4409e575a8db617b` e ancestrais, incorporados a `e22b542`, base histórica de implementação. Confirme com `git merge-base --is-ancestor 4b09d11 295a870`. A exportação usada aqui preserva a branch e a árvore de trabalho.
- A inspeção da cópia e dos arquivos versionados em `Assets/_Recovery` encontrou zero arquivos. `git check-ignore -v` confirmou as regras para `Library`, `Temp`, `Logs`, `UserSettings` e `Builds`. Se aparecer material em `Assets/_Recovery`, o [ADR-0015](blueprint/adr/ADR-0015-linha-de-base-e-higiene-do-repositorio.md) propõe inspecionar, resguardar o que for útil e deliberar sobre ignore após examinar o caso.
- O fluxo vigente nesta cópia usa revisão do diff, verificação local e commits focados em `feature/e1-a`. A tag anotada preserva a referência técnica e trabalho posterior fica na branch. Push, merge e publicação exigem autorização. Para eventual integração, a proposta do ADR-0015 prevê uma revisão por pares. O fluxo local fica registrado independentemente dessa decisão.
- O [inventário de terceiros](../THIRD_PARTY_NOTICES.md) registra as licenças e origens verificadas no material local e as lacunas de proveniência.

## Entrada para CI-01

O [workflow do núcleo](../.github/workflows/core.yml) atende PRs destinados a `main`, pushes em `main` e execução manual. Usa permissões de leitura, runner hospedado `ubuntu-24.04-arm` e a imagem oficial .NET SDK 11.0.100 fixada por digest. A arquitetura do runner coincide com a prova local. A imagem define o ambiente Ubuntu 26.04.1 do job. O GitHub registrou sucesso para o evento `push` na `main` em `85a5c65`, merge do PR #15 em 03/12/2026. [Execução hospedada do núcleo](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47026032533)

### Evidência Linux local

Em 02/12/2026, uma exportação de `baseline-e0-20261202` passou com **396 verificações** e código zero em Linux arm64, Ubuntu 26.04.1, SDK 11.0.100. A tentativa inicial em amd64 emulado parou na extração do arquivo, antes da suíte. Em arm64 foi necessário fornecer um diretório pessoal gravável ao usuário isolado do contêiner. Os arquivos compilados pela suíte permanecem iguais aos da referência.

Com Docker ativo, execute a partir da raiz. O contêiner recebe apenas a exportação dos arquivos da suíte e é removido ao terminar.

```sh
(
  set -e
  set -o pipefail
  image=mcr.microsoft.com/dotnet/sdk@sha256:df45bb838cf806ad4436aac1bf2246187824dd6b87c7c6d08b35238a33a57112
  docker pull --platform linux/arm64 "$image"
  git archive baseline-e0-20261202 Assets/RPGzin/Core Assets/RPGzin/Lab/E1LabSession.cs Tests/Rules |
    docker run --rm --pull=never --platform linux/arm64 --network none --cap-drop ALL \
      --security-opt no-new-privileges --user 10001:10001 --interactive \
      --env DOTNET_CLI_TELEMETRY_OPTOUT=1 --env DOTNET_NOLOGO=1 "$image" sh -ec '
        work=$(mktemp -d)
        export HOME="$work" DOTNET_CLI_HOME="$work"
        cd "$work"
        tar -xf -
        uname -sm
        dotnet --version
        dotnet run --project Tests/Rules/Rules.csproj
      '
)
```

### Preparação do runner Unity

Use a conferência abaixo antes de reservar tempo de build. Ela resolve o commit, lê a versão fixada em `ProjectSettings/ProjectVersion.txt` e verifica a versão do editor e os módulos Mono para macOS universal e Windows x64. A verificação lê arquivos locais e termina sem abrir o Unity. Licença, permissões da conta do runner e execução do jogador exigem verificações próprias.

```sh
bash Tests/CI/unity-build.sh check HEAD
```

Em 03/12/2026, a conferência passou no Mac local com Unity 6000.3.28f1 em `3868057` e em `baseline-e0-20261202`. Ela rejeitou revisão inválida, editor ausente, versão divergente e módulo Windows ausente. O comando de build preservou o código de falha de um editor simulado. Foram reaproveitados a suíte do núcleo e os builds reais registrados acima.

Para a configuração futura, o job do núcleo usa a revisão do PR ou commit. O job Unity deve usar a mesma revisão no runner macOS licenciado, executar `check` e `build` e registrar, por plataforma, o log, o resultado e o SHA-256 antes da revisão de integração. A revisão do PR e a ativação dos jobs e das regras de integração dependem de autorização. O script mantém os logs e artefatos na exportação temporária local.

**Configuração inicial aprovada em 03/12/2026.** João aprovou o núcleo no GitHub e os builds Unity locais em E0. Para a revisão que exigir build, rodar `bash Tests/CI/unity-build.sh check <revisão>` e `bash Tests/CI/unity-build.sh build <revisão>` com o SHA do commit ou PR. Registrar o resultado e os logs por plataforma antes da integração. A execução hospedada de Unity aguarda um runner macOS dedicado com licença, módulos e responsável nominal, além de uma política de acesso e retenção de artefatos.
