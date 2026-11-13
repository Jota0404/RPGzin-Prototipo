# Simulações de preparação — 13/11/2026

Execute `dotnet run --project Tests/Playtest/Playtest.csproj` com SDK .NET 11. O robô usa sementes 1001–1030, mapa aberto, monstros automáticos e as regras de `DungeonGame`. São 30 tentativas por composição, 270 no total, sem recuperar recursos entre salas e sem ajuste artificial de PV. Em produção os dados continuam seguros e não usam essas sementes.

A simulação anterior colocava um inimigo por personagem em cada encontro e só contava derrota se todo o grupo caísse. Ela usava um mapa aberto, escolhia o inimigo mais próximo com acesso ao estado completo do Mestre, não transferia a Marca depois da morte do alvo e podia lançar Bola de Fogo sobre aliados. Isso favorecia arqueiros, escondia quedas individuais e não representa escolhas humanas. A nova política evita lançar a magia sobre aliados, reaplica a Marca quando possível e informa quantas vitórias terminaram com toda a equipe de pé. A IA já não conta monstros de encontros futuros como aliados ativos para matilha e desempate, embora eles continuem ocupando casas.

Configuração proposta para o teste: no primeiro encontro, um goblin por jogador; no segundo, um lobo por jogador, exceto grupos com mago, que enfrentam um lobo; no terceiro, um goblin por jogador e, em grupos sem mago, um lobo adicional. É uma recomendação para a sessão de teste; o Mestre continua livre para preparar o mapa. Goblins têm 18 PV e lobos 20 PV, adaptações da prévia.

| Grupo | Vitórias | Equipe inteira de pé | Rodadas médias nas vitórias | PV finais médios nas vitórias |
|---|---:|---:|---:|---:|
| Guerreiro | 30/30 | 30/30 | 7,9 | 40,3 |
| Mago | 28/30 | 28/30 | 6,9 | 18,8 |
| Ranger | 30/30 | 30/30 | 9,1 | 37,0 |
| Guerreiro + mago | 30/30 | 29/30 | 6,2 | 63,9 |
| Guerreiro + ranger | 30/30 | 30/30 | 8,1 | 80,7 |
| Mago + ranger | 30/30 | 30/30 | 6,3 | 62,9 |
| Guerreiro + guerreiro | 30/30 | 30/30 | 8,0 | 80,8 |
| Mago + mago | 30/30 | 27/30 | 7,1 | 46,8 |
| Ranger + ranger | 30/30 | 30/30 | 8,6 | 76,6 |

O robô ainda usa tática fixa, mapa aberto e conhecimento do Mestre para escolher o alvo; as próprias ações continuam sujeitas à linha de visão. Os números sugerem dificuldade baixa para grupos sem mago e maior risco para magos, mas amostras pequenas e uma única topologia não demonstram diversão ou equilíbrio geral. São necessárias sessões humanas antes de calibrar novamente.
