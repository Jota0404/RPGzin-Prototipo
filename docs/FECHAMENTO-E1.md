# Fechamento de E1 — regras e catálogo inicial

Auditoria de 04/12/2026. Base publicada `feature/e1-a` em `901cf31ce1fcbfe9652bd6bb0d8acb3c3b45f845`. Trabalho local na branch `audit/fechamento-e1`. A correção de REG-08 está em `4decc3e19be733bc1804f2a4b6697576dc7030b2`.

**Estado na auditoria inicial: E1 em desenvolvimento.** O recorte de PEND-06 já funciona no núcleo e no controlador do laboratório. O Play Mode automatizado no Mac já cobre os comandos dos controles novos. A interação gráfica manual integra o roteiro. Catálogo, regras experimentais, cenário comparativo e diagnóstico têm decisões ou aceites listados abaixo. Quando os critérios técnicos estiverem satisfeitos, a etapa pode ir **em validação**. A conclusão exige o aceite explícito do idealizador e o fechamento de E0.

Referências normativas: [roadmap E1](blueprint/03-ROADMAP.md#e1--regras-e-catálogo-inicial), [contrato de combate](blueprint/09-CONTRATO-COMBATE-E1.md), [D1–D4](blueprint/AGENDADOR-E1.md), [N1–N4](blueprint/CONTRATO-RESOLUCAO-E1.md), [exploração e kits](blueprint/11-REGRAS-EXPLORACAO-E-KITS.md) e [pendências](blueprint/10-PRONTIDAO-E-PENDENCIAS.md). O registro acompanha a revisão integrada no [PR #16](https://github.com/Jota0404/RPGzin-Prototipo/pull/16).

## Workflow manual de regras

O workflow **Regras do núcleo** (`.github/workflows/core.yml`) foi disparado via `workflow_dispatch` na branch publicada `feature/e1-a`. O GitHub registrou o SHA completo `901cf31ce1fcbfe9652bd6bb0d8acb3c3b45f845`, conclusão **success**, suíte Linux arm64 com **578 verificações aprovadas** e geração dos dois hashes do manifesto. O job terminou às 12:32 de 04/12/2026 em São Paulo. [Execução #47365797094](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47365797094) · [Job e logs](https://github.com/Jota0404/RPGzin-Prototipo/actions/runs/47365797094/job/145155117166)

## Evidência Windows e verificação local

- **Windows x64 em `603d3d12bb530915d499fbc28b748e69db09e334`.** O relatório registrou 578 verificações, paridade ARQ-06/08, compilação e abertura da cena no Unity 6000.3.28f1, Play Mode com teste de propriedade e executável Mono x64. O roteiro no executável cobriu iniciativa, movimento, alcance/visão, preparação, pulso, cura, totem, interrupção, morte, reinício do laboratório e prazos. O diff até o merge só acrescentou relatório e evidências em `docs/`. O botão de reinício do laboratório recria a sessão. A prova de retomada do checkpoint de jogo é a suíte de REG-08. [Relatório Windows](VALIDACAO-WINDOWS-E0-E1.md#e1--editor-play-mode-e-jogador-windows)
- **macOS arm64, .NET SDK 11.0.100.** `dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers` passou com 578 verificações na base e 579 com a correção. A nova asserção falhou antes da correção: o Mestre podia levantar um morto via `hp` e deixar a sessão em derrota. Com a retomada experimental habilitada, após a preparação um ajuste positivo em participante morto agora é rejeitado antes de alterar PV ou revisão. O teste prossegue pelo caminho normal de `recover`, reinício do encontro e replay sem duplicar recompensa. A correção preserva o ajuste de preparação e o comportamento das sessões legadas. [Regra](../Assets/RPGzin/Core/DungeonGame.cs) · [Regressão](../Tests/Rules/RecoveryTests.cs)
- **Paridade da fixture após a correção.** Regerei ARQ-06/08 localmente com as opções `--arq-06` e `--arq-08`. A comparação binária com os arquivos Windows passou. O SHA-256 de ARQ-06 JSON é `ebcea47720a91c551cd2bf9ff0e6e93082e0e5582c1ec9b23ce68939d5dd20c4`. O de ARQ-08 binário é `bbc3e778a9e945f58ddd74cd94b862cc8b8fa992453f3e8fc6c9b5ea62f15cf3`. O hash canônico de estado ARQ-08 é `7c3906d9e66299b92c1c49e5229acfdb65b8cf6068eaf16781c4e38dbfd9ef05`, com 16 eventos e checkpoint na sequência 14. A alteração local afeta a recuperação experimental no núcleo. A nova asserção foi executada no macOS. O laboratório gráfico aprovado usa outra sessão e continua coberto pelo relatório Windows. [Manifesto](evidence/e1-fixtures.sha256) · [Contrato do diário](blueprint/ARQ-08-ESTADO-AUTORITATIVO.md)

## Critérios auditados

| Critério | Código e evidência | Estado para E1 |
| --- | --- | --- |
| REG-01 | `E1PlayableProfile`, `E1AbilityPackage` e `AbilityPackageTests` verificam oito raças, cinco perfis de classe/função, equipamento da fixture e rejeição atômica de habilidades incompatíveis. | Matriz experimental demonstrada. PEND-01 exige aprovar o recorte de habilidades/equipamento e completar os dados e primitivas que esse recorte exigir. |
| REG-02 | `DungeonAbilities`, `DungeonEffects`, `DungeonMovement` e o resolvedor N1–N4. Testes de início e fim de turno, duração, alcance, visão, recarga, mitigação e cura. | Evidência técnica do perfil aprovado. Conferir as mesmas bordas no kit que for aceito para E1. |
| REG-03 | `DungeonThreat`, `ThreatTests` e `EffectsTests`. PV efetivos, divisão de cura, provocação, expiração, imunidade, controle/interrupção e escolha do alvo por humano/máquina. | Aprovar matriz, pesos, duração e exceções do cenário E1. Dados dos inimigos reais pertencem às etapas de conteúdo. |
| REG-04 | `EncounterOutcomeTests` executa quatro vezes o mesmo encontro, com scripts fixos e três papéis. Os resultados abaixo coincidem no macOS e CI. | Demonstração sintética concluída. Fixar cenário representativo e faixas antes da medição de aceite. |
| REG-05 | `AbilityPackageTests` muta a seleção original e o arquivo na aventura ativa. A partida mantém a ficha e os efeitos instalados; outra partida lê a versão modificada. Replay da anterior mantém os dados originais. | Evidência técnica pronta para aceite. Arquivo de perfil, migração e interface de preparação são E2. |
| ARQ-03 | Teste carrega habilidade com ID novo em XML e compõe dano, raiz e recarga no executor existente. Pacote inválido preserva a ficha anterior. | Prova por dados pronta para aceite. Primitivas novas podem exigir código e testes. |
| ARQ-06 | Fixture igual byte a byte em Windows x64, macOS arm64 e Linux arm64 com as fontes compatíveis. | Evidência técnica pronta para aceite. |
| ARQ-07 | `Tests/Rules/Core/Core.csproj` compila as fontes do núcleo sem referências Unity. Suíte local e CI manual passaram. | Evidência hospedada publicada para a base `901cf31`. A correção local tem verificação CLI própria. |
| ARQ-08 | `DungeonResolvedJournal` e `ResolvedJournalTests`: origem + eventos, checkpoint + sufixo e execução ao vivo coincidem. Rejeições de integridade e continuação sem novo sorteio verificadas. | Evidência técnica pronta para aceite. Armazenamento resiliente pertence a ARQ-11 em E2. |
| ARQ-15 | O pacote original `brasas-da-vigia` e a fixture `brasa-de-bancada` usam o mesmo carregador e executor, com proveniência. | Prova pronta para aceite. A composição de conteúdo original do MVP tem decisão própria. |
| OBS-01 | `DungeonDiagnostics` e `DiagnosticsTests` provam JSON Lines versionado, sequência, sessão, instância, ator e código fixo, sem conta, token ou perfil. Ativação explícita pela autoridade com limite configurável e exportação por `TextWriter` apenas no núcleo. | Schema e exportação sob teste. Falta aceitar PARAM-10. A recomendação para o aceite de E1 usa a prova CLI do exportador. Conector e operação de rede ficam com as etapas de sessão. |
| REG-06 | `DungeonScheduler`, `SchedulerTests`, `OpeningTests`, `TimingTests` e testes de visibilidade. 32 sementes, 1.504 ativações sem extras/omissões, morte entre blocos, ingresso só na próxima rodada, ordem original no timeout e filtragem de turno/candidatos/preparo. | D1–D4 demonstradas no núcleo e parte observada no jogador. Aceitar matriz PARAM-01 e política restante de PEND-05. |
| REG-07 | `EffectsTests`, `MartialTests`, `TotemBoardTests` e replay conferem mana, controle/Vigor, cancelamentos, pulsos, recargas, raiva, posturas, substituição e destruição de totens. O pacote de prova tem fogo e água. | Relógios aprovados exercitados. PEND-03/04 requerem aceite de valores, bordas e regras por conteúdo. Terra/ar têm lugar no catálogo aprovado e ainda carecem de dados e efeitos de suporte no pacote. |
| REG-08 | `DungeonRecovery` e `RecoveryTests` provam derrota, retorno a posição/mapa do checkpoint, encontro concluído preservado, encontro inacabado reiniciado e recompensa única mesmo por replay. Cura comum é rejeitada a zero PV. | Ressurreição, fuga e wipe no recorte provisório implementados e verificados no núcleo. Ver entrega e roteiro abaixo. |

## Encontro comparativo

Os quatro scripts usam o mesmo tabuleiro, paladino/xamã/mago, dois inimigos, atributos, sequência de dados e condições de partida. Todos vencem. O grupo tem 30 de mana inicial. A proteção e a cura gastam recursos para alterar aspectos diferentes do resultado.

| Política | Rodadas | PV perdidos pelo grupo | PV curados | Sobrecura | Absorção consumida | Mana gasta | Mana final |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Controle | 3 | 12 | 0 | 0 | 0 | 0 | 30 |
| Proteção | 3 | 6 | 0 | 0 | 6 | 6 | 26 |
| Cura | 3 | 12 | 12 | 0 | 0 | 4 | 27 |
| Dano | 2 | 4 | 0 | 0 | 0 | 4 | 27 |

O teste admite até cinco rodadas e verifica o sentido dos efeitos, o custo e a repetição exata da matriz. Serve de regressão funcional. O equilíbrio no conteúdo real depende do cenário e das faixas de PARAM-04 e do aceite IA-09 em E5. [Simulação e asserções](../Tests/Rules/EncounterOutcomeTests.cs) · [Parâmetros](PARAM-E0.md)

## Recomendações da auditoria para aceite provisório

1. **PEND-01 · Escopo do catálogo.** Preservar a lista aprovada de 32 habilidades, oito raças, facções mistas por padrão, grupo de três e guerreiro Arms/Protection. Recomendo aprovar uma faixa única experimental, um conjunto fixo por função, troca do tanque padrão por Guerreiro Protection e um perfil alternativo de Guerreiro Arms para teste de elegibilidade e execução. Para o primeiro roteiro, usar arma e escudo no tanque, arma de duas mãos em Arms e foco nos conjuradores. Proponho para o primeiro roteiro Luz Sagrada, Aura de Devoção e Fúria Íntegra no paladino; Onda Curativa e os quatro totens no xamã; Seta de Gelo, Nova Congelante e Contrafeitiço no mago; Provocar, Bloqueio com Escudo e Revanche em Protection; Golpe Heroico, Dilacerar e Cortar Tendão em Arms. Recomendo iniciar o recorte sem consumíveis e usar como primeiro consumível, quando incluído, uma bebida de mana de exploração. Fixar, por linha das 32 habilidades, custo, alvo, arma/postura, efeito, relógio e o marco de entrega quando houver primitiva pendente. O pacote atual tem 12 habilidades originais de prova. Selos/Julgamento, ar/terra de suporte e outros contratos do kit ainda requerem dados ou implementação após o recorte ser aceito.
2. **PEND-03/04 · Ameaça, recursos e relógios.** Manter N1–N4 e D1–D4 para o laboratório. PEND-02 tem aprovação experimental para fórmulas e grade. As bordas de agendamento já aprovadas dispensam nova decisão. Ratificar o perfil versionado de ameaça com 1 por PV perdido, metade arredondada para baixo dos PV restaurados distribuída entre inimigos que veem o alvo (resto por ID), desempate por ID, provocação do guerreiro por um turno regular do alvo e imunidade explícita por inimigo. Paladino gera ameaça por ações próprias, sem ganhar Provocar. Para o perfil de teste, preservar regeneração de mana por abertura, raiva começando em zero e zerada na saída, uma troca de postura por bônus, custo experimental atual e primeiro pulso do totem na próxima abertura regular do xamã. Recomendo preservar a raiva na troca de postura neste recorte. Aprovar em tabela os controles que impedem, interrompem e têm imunidade. Fixar fogo/água como provas de dano/cura, terra com proteção e ar com suporte, ambos no mesmo relógio de começo do turno do xamã. Fechar custos, raios, duração e alvos por conteúdo antes de cobrar esses efeitos no aceite.
3. **PEND-05 e PARAM-01 · Ingresso e informação.** Aceitar a matriz atual de 32 sementes como regressão de iniciativa e acrescentar casos dirigidos de ordem invertida, corredor bloqueado, ingressante antes da primeira ativação regular, morte e retomada. Para E1, recomendo considerar presente na abertura quem já estiver no tabuleiro no gatilho e tratar adesões após o gatilho como ingresso tardio. Manter filtragem por visibilidade, sem exposição de alvo/área sem aviso definido. Totens fixos pulsam no turno do dono e ficam fora da fila de ativações. Retorno de participante desconectado já existente deve preservar sua vaga e saldo conforme E3.
4. **PARAM-04 · Cenário e faixas de REG-04.** Usar um encontro de bancada com corredor, um inimigo corpo a corpo e um conjurador, com o trio padrão e uma repetição trocando Paladino por Guerreiro Protection. Fixar mapa, posições, fichas, dificuldade, sequência de dados e scripts antes de rodar. Para o primeiro aceite funcional, proponho quatro variantes concluindo em 2–5 rodadas por composição, proteção reduzindo os PV perdidos, cura efetiva positiva com mana consumida e dano dedicado reduzindo pelo menos uma rodada frente ao controle. Registrar PV, sobrecura, reservas e derrota por variante. Se o piloto pedir outra faixa, registrar a justificativa antes de congelar a execução de aceite.
5. **PEND-06 · Morte, ressurreição, fuga e recuperação.** Aprovar uma transição determinística mínima para cada caminho, conforme o recorte abaixo. Minha recomendação é manter o padrão de recuperação já implementado para o laboratório, com ressurreição fora de combate por aliado e fuga do grupo até uma saída explícita na fixture.
6. **PARAM-10 · Diagnóstico.** Ratificar JSON Lines v1 e retenção circular local em memória de 256 entradas por sessão (Info e Warning), exportação manual pelo Mestre com revisão local e Debug desligado por padrão. Para E1, recomendo aceitar a exportação pela prova CLI do núcleo, com inspeção do conteúdo exportado. Retenção em disco, coleta remota e visões de suporte por papel envolvem política e integração de sessão.

## Recorte exigível de PEND-06

O roadmap atribui o fechamento de PEND-06 a REG-08. DEC-21 e o contrato 09 exigem morte a zero, recuperação apropriada, preservação dos encontros concluídos e idempotência. O documento 12 inclui explicitamente ressurreição, valores pós-wipe, fuga e efeitos/totens. O critério IA-07 em E4 volta a exigir fuga, derrota e reinício coordenados pelo diretor. A duplicidade de etapas pede um contrato mínimo testável em E1 e uma prova integrada mais tarde.

| Caminho | Evidência existente e implementação pendente | Regra proposta para E1 |
| --- | --- | --- |
| Morte e derrota | Zero PV cancela preparação e remove o ator da vez. Cura comum recusa morto. A correção local bloqueia o atalho de ajuste de PV na retomada experimental. | Preservar a morte como estado explícito até uma transição válida de retorno. |
| Wipe e retorno | Checkpoint em memória. Recupera PV/mana ao máximo, raiva a zero, limpa recargas, preserva derrotados dos encontros concluídos e restaura posições e estado do inacabado. Totens, preparações, controles, ameaça e efeitos temporários de combate expiram. Absorções persistidas antes do encontro podem voltar pelo snapshot. | Ratificar esse padrão para o laboratório. Provar explicitamente wipe com efeito temporário e totem ativos, repetição do comando, duas rotas ARQ-08 e recompensa única na vitória seguinte. |
| Ressurreição individual | Falta uma ação específica. Ajuste técnico de PV e cura comum têm contratos próprios. | Só em exploração, por aliado vivo autorizado, adjacente ao morto e com casa do retorno livre. Por custo de teste versionado de 3 mana, voltar na casa do corpo com 25% dos PV máximos arredondados para cima, mínimo 1, sem repor outros recursos ou efeitos. Recusar em combate, com alvo vivo ou ocupado, a partir de um morto e sem saldo. Reenvio não cobra nem revive duas vezes. O custo/tipo definitivo do kit pode ser calibrado depois. |
| Fuga | Falta uma transição de fuga no núcleo E1. O encerramento forçado pelo Mestre é outra operação e fica bloqueado com recuperação experimental. | Marcar uma saída na fixture. Cada sobrevivente precisa alcançá-la com movimento legal. Quando todos os vivos estiverem na zona, a autoridade registra fuga uma vez e retorna ao checkpoint lógico. Preservar mortos, PV, mana e recargas atuais, limpar efeitos transitórios e reiniciar o encontro abandonado sem recompensa. Recusar se houver sobrevivente fora da zona; se todos morrerem antes da saída, seguir wipe. Provar que nenhuma rota duplica ator, objetivo ou recompensa e que é possível reentrar no mesmo encontro. |

O recorte exclui a credencial de retorno e a reabertura após perda de host de SES-04/05 (E3), a persistência resiliente de ARQ-11 (E2), a coordenação do diretor de IA-07 (E4) e os pontos de fuga, recompensas e calibração da masmorra real (E5). A tabela acima registra as recomendações da auditoria que antecederam a implementação. O bloco abaixo registra o comportamento entregue.

## Roteiro de validação após as decisões

1. Conferir matriz de catálogo, dados de ameaça e relógios aprovados, e rodar a suíte de núcleo nas configurações candidatas.
2. Executar REG-04 no cenário e nas faixas congeladas. Registrar a tabela de resultados junto do perfil usado.
3. Exercitar ressurreição, fuga e wipe no mesmo roteiro de dois encontros de REG-08, com rejeições, reenvio, continuidade por checkpoint e recompensa única.
4. Revisar a exportação de diagnóstico proposta e aceitar as provas ARQ-03/06/07/08/15 e REG-05. Reutilizar o relatório gráfico Windows para o recorte já verificado e validar separadamente mudanças futuras que atinjam esse fluxo.
5. Propor E1 em validação quando as lacunas acima estiverem resolvidas. Registrar o aceite explícito do idealizador e o fechamento de E0 antes de concluir.


## Entrega funcional de PEND-06 após o aceite provisório

Implementação em `02af7e0c28c6e9b04ea3167e50b206685a2a2d1d`.

- **Ressurreição.** Na exploração, um aliado vivo e autorizado pode levantar um personagem morto na casa original, se estiver adjacente, com visão, e a casa estiver livre. O custo experimental é 3 de mana e o alvo volta com um quarto dos PV máximos, arredondado para cima. A suíte cobre reenvio, ação em combate, identidade alheia e alvo já vivo.
- **Fuga.** A primeira entrada da fixture também marca a saída. No laboratório é a casa (2,3) e as adjacentes com visão da saída. O Mestre confirma quando todos os sobreviventes estão nessa área. O núcleo restaura o mapa, as posições e os inimigos do checkpoint, preserva mortos, PV, mana, recargas e recompensas já concedidas, e cancela os efeitos de combate. O encontro abandonado volta a ficar disponível.
- **Wipe.** O retorno restaura PV e mana, zera as recargas e preserva a recompensa anterior. O cenário em CLI usa dois encontros, com totem e controle ativos antes do wipe. Também cobre autorização, recusa de fuga com um sobrevivente fora da zona, restauração a partir da origem e do checkpoint e reaplicação de comandos.
- **Verificação local.** 591 verificações CLI no macOS arm64 com .NET 11.0.100. Fixtures ARQ-06/08 iguais byte a byte aos arquivos Windows publicados. Unity 6000.3.28f1 compilou os scripts do laboratório em modo batch no macOS, com os avisos preexistentes CS0108 e CS0414. Os controles novos rodam pelo mesmo controlador exercitado pela CLI. A evidência Windows anterior permanece associada a `603d3d1`. A rodada automatizada de Play Mode no Mac está registrada abaixo. A interação gráfica por clique permanece para a rodada manual.

### Roteiro manual dos controles novos

1. Abrir `Assets/Scenes/E1Laboratorio.unity` na worktree de fechamento e entrar em Play Mode. Selecionar Mestre e clicar **Fugir pela saída**. A abertura da fixture deixa os três jogadores dentro do alcance da saída. Conferir a volta à exploração.
2. Clicar **Iniciar combate**, avançar os turnos e usar a ação **Letal** do inimigo para causar uma morte individual. Retornar pela saída com os sobreviventes. Na exploração, selecionar um aliado com mana, aproximar-se do corpo com **Passo**, selecionar o corpo e clicar **Ressuscitar (3 mana)**. Conferir PV restaurados e mana debitada.
3. Reentrar, provocar uma derrota total e clicar **Retomar checkpoint** como Mestre. Conferir a exploração com PV e mana repostos. O roteiro do núcleo também verifica preservação do encontro anterior, totem e efeito ativos e recompensa única.


### Play Mode automatizado no Mac

Em 04/12/2026, na revisão `08698eddbe40d70d4a98d4210414c33753d95c62`, Unity 6000.3.28f1 abriu `Assets/Scenes/E1Laboratorio.unity` e executou **13 verificações aprovadas** com `E1LabView` ativo. O roteiro temporário chamou os mesmos manipuladores usados pelos controles e leu a resposta exibida pelo laboratório. Usou ajuste controlado de PV para preparar as mortes. O teste ocorreu em modo batch, sem cliques na interface.

| Verificação | Resultado |
| --- | --- |
| Iniciativa e identidade | Três candidatos. A identidade alheia indica e recebe recusa ao tentar aceitar a vaga. O dono aceita. |
| Fuga | Jogador não pode confirmar. O Mestre recebe recusa enquanto há sobrevivente fora da saída. Ao reunir o grupo, o encontro volta ao checkpoint e pode ser iniciado de novo sem conceder prêmio. |
| Ressurreição | Recusada em combate e à distância. Na exploração, o aliado adjacente restaura 5 PV ao custo de 3 mana. Reenvio para alvo vivo preserva a mana. A fuga preserva quem morreu. |
| Derrota e retomada | Só o Mestre retoma. O grupo volta com PV e mana no máximo, sem recompensa extra. Nova tentativa de retomada é recusada. |

A suíte CLI da mesma revisão aprovou **591 verificações**. REG-04 manteve as quatro variantes do encontro sintético. Cenário representativo e faixas de aceite continuam com prova própria.


## Atualização para publicação

Em 04/12/2026, o idealizador autorizou publicar a entrega de E1 e considerar concluídos os blocos entregues com a ressalva **teste de polimento pendente** para validações humanas. A interação manual com os controles novos entra nessa rodada posterior. As 591 verificações CLI e as 13 verificações automatizadas em Play Mode demonstram o recorte implementado. A matriz de catálogo e o encontro comparativo representativo de REG-04 continuam registrados acima com as suas lacunas técnicas e de evidência.
