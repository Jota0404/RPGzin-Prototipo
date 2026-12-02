# Linha de base técnica de E0

O commit `295a8704d2a0977b9325581c5540864639668485` é a referência técnica reproduzida de `feature/e1-a`. A referência de produto e sua tag dependem de escolha e autorização específicas. O [roadmap](blueprint/03-ROADMAP.md) define o aceite de E0-02, ARQ-14 e CI-01.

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

### Resultados observados em 02/12/2026

- **Núcleo.** Roteiro executado sobre a revisão acima com código zero e 396 verificações aprovadas.
- **Build macOS.** O Unity registrou `RPGzin build concluída: Builds/Mac/RPGzin.app`. O binário do aplicativo foi confirmado como Mach-O universal para arm64 e x86_64.
- **Inicialização macOS.** O jogador foi iniciado com `-batchmode -nographics` por 8 s e encerrado pelo teste. O log confirmou inicialização do Unity 6000.3.28f1 e carregamento dos assemblies. O primeiro lançamento dentro da sandbox abortou no registro de aplicativo do macOS. O teste fora da sandbox usou dispositivo gráfico nulo, e a interação com menu e sessão local ainda precisa de teste gráfico.
- **Build Windows.** O Unity registrou `RPGzin build concluída: Builds/Windows/RPGzin.exe`. O binário foi confirmado como PE32+ x86-64. Os dois builds foram gerados no macOS usando `RPGzin.Editor.BuildGame.Both`, que encerrou com código zero. A execução do jogador no Windows permanece pendente.

## Histórico e higiene

- O trabalho do grimório está preservado em `4b09d11012fa12e97c5b0a9d4409e575a8db617b` e ancestrais, incorporados a `e22b542`, base histórica de implementação. Confirme com `git merge-base --is-ancestor 4b09d11 295a870`. A exportação usada aqui preserva a branch e a árvore de trabalho.
- A inspeção da cópia e dos arquivos versionados em `Assets/_Recovery` encontrou zero arquivos. A regra de ignore atual cobre caches e saídas como `Library`, `Temp`, `Logs`, `UserSettings` e `Builds`. Para eventual recuperação futura, o [ADR-0015](blueprint/adr/ADR-0015-linha-de-base-e-higiene-do-repositorio.md) propõe inspecionar, resguardar o que for útil e então deliberar sobre ignore. A decisão de integração continua aberta nesse ADR. O fluxo autorizado nesta cópia usa commits locais e exige autorização para push, merge ou publicação.
- O [inventário de terceiros](../THIRD_PARTY_NOTICES.md) registra as licenças e origens verificadas no material local e as lacunas de proveniência.

## Entrada para CI-01

Proposta para revisão. Cada commit ou PR executaria a suíte CLI; os jobs de build usariam o editor e os métodos pelos alvos acima, com logs e caminhos de saída distintos. Registrar revisão, SDK/editor, alvo, status e artefato em cada job. Separar execução real dos jogadores da compilação e exigir revisão antes da integração. Faltam aprovação de plataforma e responsáveis, runners, configuração/licenças do editor e política de retenção e de acesso aos artefatos. O roteiro pode ser executado localmente enquanto essas decisões estão abertas.
