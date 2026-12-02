# Laboratório local de E1

No Unity Hub, abra `/Users/joao.barcelos/Documents/Projetos/RPG dos crias/RPGzin-E1-A` com o editor **6000.3.28f1**. No painel Project, abra `Assets/Scenes/E1Laboratorio.unity`, pressione **Play** e use a aba **Game**. A cena começa na escolha do primeiro bloco, com o perfil **e1-num-0** e a semente **32**. O tabuleiro e os registros mostram o estado completo para inspeção local. Candidatos e prévia de rota usam a visão da identidade selecionada. Clique em um quadrado para selecionar o ator ou em uma casa para selecionar o destino. **P**, **B** e **A** são os saldos de principal, bônus e básico.

## Roteiro de uma rodada

1. Selecione **J2 Guerreiro**, clique em **J1** no tabuleiro e use **Indicar**. Tente **Aceitar** ainda como J2 e confira a rejeição. Troque para **J1 Mago** e aceite.
2. Use **Passo** em **(2,1)** para testar a quina e em **(2,2)** para testar o destino ocupado. Use **Rota** até **(3,2)** e confira que J1 atravessa J2, que permanece em **(2,2)**. Restam quatro pontos de movimento. Selecione **I2** e tente **Direta** através da parede, dentro do alcance nominal de quatro casas.
3. Selecione **I1**, use **Básico**, depois **Preparar**, e confira o gasto de mana e da principal. Passe. Ainda como J1, indique **J3**, troque para **J3 Xamã**, aceite, selecione **I1** e use **Periódico**. Passe. J2 abre automaticamente por ser o último elegível. Como **J2**, tente **Básico** contra I1 a duas casas para conferir o alcance de uma casa. Passe.
4. Troque para **Mestre**, selecione **I1** e clique em **Escolher inimigo**. Confira o pulso na abertura de I1. Selecione **J1**, use **Direta** e passe os turnos de I1 e I2. Na rodada 2, indique J1 com uma identidade de jogador e aceite como J1. Confira a conclusão da preparação e a principal disponível.
5. Passe o turno de J1, indique e aceite J3. Com J3 ativo, selecione o J1 ferido e use **Curar**. Confira o ganho de PV e o novo saldo de mana.

## Situações controladas

- **Interrupção.** Reinicie, indique e aceite J1, prepare contra I1 e use **Passo** até **(1,3)**. Confira `Cancelled` e o custo de três pontos de mana mantido.
- **Morte.** Reinicie, passe os três turnos do bloco aliado sem atacar, escolha I1 como **Mestre** e use **Letal** em J1. A habilidade sintética resolve o dano pelo perfil; o quadrado de J1 fica preto ao chegar a zero PV.
- **Prazo.** A cena abre com **Tempo real** desligado, inclusive após **Reiniciar**. Clique em **Vencer prazo de escolha** para abrir o primeiro candidato da fila e em **Vencer prazo de decisão** para conferir `encerramento · prazo`. Esses botões adiantam o relógio local do agendador. Para testar a espera, ligue **Tempo real** no início da fase e aguarde 30 s durante a escolha ou 60 s durante a decisão.
- **Reinício.** Clique em **Reiniciar** e confira a rodada 1, os mesmos candidatos e posições, PV e mana iniciais e o histórico de combate vazio.
