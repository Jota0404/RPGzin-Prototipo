# Laboratório local de E1

No Unity Hub, abra `/Users/joao.barcelos/Documents/Projetos/RPG dos crias/RPGzin-E1-A` com o editor **6000.3.28f1**. No painel Project, abra `Assets/Scenes/E1Laboratorio.unity`, pressione **Play** e use a aba **Game**. A cena começa na escolha do primeiro bloco, com o perfil **e1-num-0** e a semente **32**. Selecione **Mestre** para inspecionar o estado completo. As identidades de jogador veem somente casas, participantes e avisos permitidos, além dos próprios PV, recursos e ações. Clique em um quadrado para selecionar o ator ou em uma casa para selecionar o destino. **P**, **B** e **A** são os saldos de principal, bônus e básico.

## Roteiro de uma rodada

1. Selecione **J2 Guerreiro**, clique em **J1** no tabuleiro e use **Indicar**. Tente **Aceitar** ainda como J2 e confira a rejeição. Troque para **J1 Mago** e aceite.
2. Use **Passo** em **(2,1)** para testar a quina e em **(2,2)** para testar o destino ocupado. Use **Rota** até **(3,2)** e confira que J1 atravessa J2, que permanece em **(2,2)**. Restam quatro pontos de movimento. Troque para **Mestre** para localizar **I2** e tente **Direta** com J1 através da parede. A autoridade rejeita o alvo dentro do alcance nominal de quatro casas. Volte a **J1 Mago** antes do passo seguinte.
3. Selecione **I1**, use **Básico**, depois **Preparar**, e confira o gasto de mana e da principal. Passe. Ainda como J1, indique **J3**, troque para **J3 Xamã**, aceite, selecione **I1** e use **Periódico**. Passe. J2 abre automaticamente por ser o último elegível. Como **J2**, tente **Básico** contra I1 a duas casas para conferir o alcance de uma casa. Passe.
4. Troque para **Mestre**, selecione **I1** e clique em **Escolher inimigo**. Confira o pulso na abertura de I1. Selecione **J1**, use **Direta** e passe os turnos de I1 e I2. Na rodada 2, indique J1 com uma identidade de jogador e aceite como J1. Confira a conclusão da preparação e a principal disponível.
5. Passe o turno de J1, indique e aceite J3. Com J3 ativo, selecione o J1 ferido e use **Curar**. Confira o ganho de PV e o novo saldo de mana.

## Situações controladas

- **Aviso de preparação.** Reinicie, passe o bloco de aliados, escolha I1 como **Mestre** e use **Preparar** com J1 selecionado. Troque para **J1 Mago**. Confira o aviso de habilidade e rodada prevista no I1 visível.
- **Totem.** Reinicie, indique e aceite J3. Use **Totem de fogo**. Confira a peça fixa em (2,4), o gasto de 2 de mana e a bônus usada. Outro jogador que veja a casa pode ver a peça, com PV e pulsos reservados ao dono e ao mestre. Passe J3, J1 e J2. Escolha I1 como **Mestre**, mova a (3,3), use **Selecionar totem Fire** e **Atacar totem**. Confira a remoção da peça e o consumo do básico.

- **Interrupção.** Reinicie, indique e aceite J1, prepare contra I1 e use **Passo** até **(1,3)**. Confira `Cancelled` e o custo de três pontos de mana mantido.
- **Morte.** Reinicie, passe os três turnos do bloco aliado sem atacar, escolha I1 como **Mestre** e use **Letal** em J1. A habilidade sintética resolve o dano pelo perfil; o quadrado de J1 fica preto ao chegar a zero PV.
- **Prazo.** A cena abre com **Tempo real** desligado, inclusive após **Reiniciar**. Clique em **Vencer prazo de escolha** para abrir o primeiro candidato da fila e em **Vencer prazo de decisão** para conferir `encerramento · prazo`. Esses botões adiantam o relógio local do agendador. Para testar a espera, ligue **Tempo real** no início da fase e aguarde 30 s durante a escolha ou 60 s durante a decisão.
- **Reinício.** Clique em **Reiniciar** e confira a rodada 1, os mesmos candidatos e posições, PV e mana iniciais e o histórico de combate vazio.

## Evidência CLI e Windows x64

Use o código de `02e37f6` com SDK .NET 11.0.100. As mesmas fontes passaram **578 verificações** em macOS arm64 e Linux arm64. O hash canônico final de ARQ-08 foi `7c3906d9e66299b92c1c49e5229acfdb65b8cf6068eaf16781c4e38dbfd9ef05`, com 16 eventos e checkpoint na sequência 14. Os hashes dos arquivos estão no [manifesto da fixture](evidence/e1-fixtures.sha256). Registre a revisão e arquitetura junto aos resultados do Windows real.

No PowerShell, na raiz de `RPGzin-E1-A`:

```powershell
New-Item -ItemType Directory -Force e1-evidence | Out-Null
git rev-parse HEAD | Tee-Object e1-evidence/revisao.txt
dotnet --info | Tee-Object e1-evidence/dotnet.txt
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers |
  Tee-Object e1-evidence/rules.log
if ($LASTEXITCODE -ne 0) { throw "Falha na suíte E1" }
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-06 e1-evidence/arq-06.json
if ($LASTEXITCODE -ne 0) { throw "Falha na fixture ARQ-06" }
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --no-build -- --arq-08 e1-evidence/arq-08.bin |
  Tee-Object e1-evidence/arq-08.log
if ($LASTEXITCODE -ne 0) { throw "Falha na fixture ARQ-08" }
Get-Content docs/evidence/e1-fixtures.sha256 | ForEach-Object {
  $expected, $name = $_.Trim() -split '\s+', 2
  $actual = (Get-FileHash "e1-evidence/$name" -Algorithm SHA256).Hash.ToLowerInvariant()
  if ($actual -ne $expected) { throw "Assinatura divergente em $name" }
  "$actual  $name"
} | Tee-Object e1-evidence/fixtures.sha256
```

Confira a arquitetura Windows x64 em `dotnet.txt`, as 578 verificações em `rules.log` e as duas assinaturas iguais às do manifesto. Os arquivos são sintéticos. O roteiro gráfico de ARQ-04 pertence a E0 e tem [instruções próprias](../Tests/UiProbe/README.md).
