# ADR-0023 | Retorno à mesa na alocação Relay

**Status:** Proposto para E3. A janela final de produto e a prova em serviço real seguem abertas.

O adaptador usa alocações manuais de Multiplayer Services 2.4.1, NGO 2.14.0 e UTP 2.7.4. `ReconnectToSessionAsync` depende de uma sessão gerenciada com associação ao serviço. `JoinAllocationAsync` permite solicitar uma nova conexão pelo código da alocação. O código é compartilhado entre os convidados e não estabelece o controle do personagem. Fechar ou perder o host pode encerrar a alocação. O TTL do Relay não equivale ao saldo de pausa do jogo.

| Opção | Aplicação no recorte |
| --- | --- |
| Migrar para sessões gerenciadas de Multiplayer Services | Permite retorno de membros segundo o SDK. Exige mudar o ciclo de vida da sala e ainda integrar a identidade da sessão ao ator. |
| Reentrar na alocação viva com credencial da autoridade | Conserva a sala manual e o mesmo adaptador de E3-A. A autoridade precisa reservar o vínculo e validar o retorno. |
| Usar apenas GUID da ficha ou código Relay | Ambos podem ser divulgados. Nenhum é credencial individual de retorno. |

Para prova de E3, solicitar nova conexão ao host vivo e reatribuir o vínculo somente mediante segredo aleatório emitido pela autoridade e entregue exclusivamente ao participante no canal de jogo. O segredo fica na memória do processo, reservado para o retorno durante a vida da mesa, e não é incluído na projeção, no diário ou no save. Relay usa DTLS. Loopback continua restrito à máquina local. Não há migração de host nem recuperação de um segredo perdido no fechamento do processo. A reserva experimental conserva a vaga até o encerramento da sala.

A pausa de Mestre ausente segue DEC-56. Proposta para pausas sobrepostas na bancada. Durante a ausência do Mestre, suspender o relógio e preservar o saldo dos Jogadores. Em combate sem essa pausa, os saldos dos Jogadores ausentes correm em paralelo e o relógio da decisão retoma quando nenhum saldo ativo mantém a pausa. Retornar não repõe saldo. O valor aprovado é 60 s por Jogador por combate.

[Retorno a uma sessão gerenciada](https://docs.unity.com/en-us/mps-sdk/join-session) · [Fluxo de alocação Relay](https://docs.unity.com/en-us/mps-sdk/advanced-config/allocating-binding-joining) · [Tempos do Relay](https://docs.unity.com/en-us/relay/relay-servers) · [Perda da alocação](https://docs.unity.com/ugs/en-us/manual/relay/manual/disconnection)
