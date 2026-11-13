# Simulação reproduzível de equilíbrio — 13/11/2026

Para reproduzir: `dotnet run --project Tests/Playtest/Playtest.csproj` com SDK .NET 11. O robô usa sementes 1001–1030, não o gerador seguro de produção. Para cada uma das três classes solo e seis pares de classes, monta três encontros, com um inimigo por jogador em cada encontro, e tenta vencer usando movimento, ataques, habilidades e controle automático dos monstros. Não aplica ajustes artificiais de PV durante o combate. A simulação executa as regras integradas `DungeonGame`; não simula a interface, a rede, interpretação de jogadores ou estratégias humanas.

A versão inicial, com 7 PV no goblin e 8 no lobo, produziu 5/5 vitórias para todas as seis composições distintas no teste exploratório, com guerreiro e ranger solo terminando com mais de 40 PV em média. Ajustamos para 18 e 20 PV para que os ataques e a Bola de Fogo não eliminem os encontros com tanta frequência em um único golpe. O dano e a CA dos monstros continuam adaptações da prévia. Resultados com 30 sementes por composição:

| Grupo | Vitórias | Rodadas médias por vitória | PV finais médios por vitória |
|---|---:|---:|---:|
| Guerreiro | 30/30 | 6,0 | 40,1 |
| Mago | 28/30 | 6,9 | 18,8 |
| Ranger | 30/30 | 6,8 | 38,4 |
| Guerreiro + mago | 30/30 | 8,0 | 48,6 |
| Guerreiro + ranger | 30/30 | 7,5 | 79,0 |
| Mago + ranger | 30/30 | 7,8 | 53,5 |
| Guerreiro + guerreiro | 30/30 | 7,4 | 81,7 |
| Mago + mago | 27/30 | 9,2 | 34,1 |
| Ranger + ranger | 30/30 | 7,2 | 79,3 |

Essas amostras são pequenas e dependem da tática fixa e do mapa aberto escolhido. A taxa de vitória não comprova diversão nem equilíbrio geral; grupos sem mago ainda sofreram pouco dano, e jogadores reais podem escolher caminhos e táticas diferentes. Não há recuperação automática de recursos entre salas. É necessário playtest humano antes de declarar o equilíbrio concluído.
