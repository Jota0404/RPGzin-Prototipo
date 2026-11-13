# Checklist verificável da prévia 0.2.2

“Implementado e exercitado” exige recurso integrado e observado em teste de regras, rede ou interface. “Validado no Mac” indica a cobertura listada abaixo, não certificação de todas as combinações. Windows real, redes domésticas diferentes e playtest humano exigem acesso externo ao ambiente atual.

| Critério | Implementado e exercitado | Verificação neste Mac / pendência |
|---|---|---|
| Classes, espécies e controle individual | Sim | Guerreiro/anão, ranger/elfo e dois magos em rede; tentativa de controlar ficha alheia recusada |
| Habilidades das três classes e Bola de Fogo | Sim | Ataque extra, Surto, Segundo Fôlego, Marca, Cura, Mísseis, Escudo e Bola de Fogo em rede |
| Preparação de mapa e três encontros | Sim | Três combates percorridos na interface 0.2.1 com redução artificial de PV e campanha por comandos em rede |
| Movimento e portas | Sim | Porta comum e trancadas por Destreza e Força em rede; falha consome ação em teste determinístico |
| Iniciativa, turnos e surpresa | Sim | Desvantagem da surpresa e turnos em rede |
| CA, ataques, críticos e PV | Sim | Combate em rede; críticos e PV verificados com dados controlados |
| Salvamentos e dano compartilhado | Sim | Bola de Fogo com uma rolagem e salvamentos individuais em rede |
| Oportunidades e reações | Sim | Oportunidade, Escudo e gasto de reação verificados |
| Dados no host, histórico e ajustes | Sim | Histórico e ajustes observados em cenários de rede; gerador seguro usado na build |
| Visão individual e segredos | Sim | Cliente sem ficha, parede/porta, revelação e comando forjado verificados; não substitui auditoria de segurança |
| Goblins/lobos, manual e automático, prioridades | Sim | Monstro manual e lobo automático em rede; desempates exercitados em testes de regras |
| Efeitos de espada, flecha, escudo e magia | Sim | Os quatro estados confirmados em rede e o mesmo renderizador inspecionado na build Mac |
| Som e opções de vídeo | Sim | Controle de som na interface e início dos quatro sons verificados; audição humana pendente. Modo, resolução, confirmação e reversão automática testados no Mac |
| Equilíbrio para 1–2 jogadores | Parcial | 270 simulações com sementes fixas; falta playtest humano e ajuste após feedback |
| Builds e distribuição Windows/Mac | Parcial | Ambas compiladas; publicação em preparação. Mac executado, Windows pendente |

São **13/15 critérios implementados e exercitados (87%)** e **13/15 verificados neste Mac (87%)**, pela definição da tabela. A validação externa completa permanece **0/15**, pois depende dos cenários em Windows, redes distintas e participantes reais; não é uma porcentagem de linhas de código nem prova de segurança ou equilíbrio. A simulação de equilíbrio e suas limitações estão em [PLAYTEST-MARCO2.md](PLAYTEST-MARCO2.md).
