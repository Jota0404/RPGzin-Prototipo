# ARQ-08 · Estado autoritativo de E1

O diário de comandos serve à ressimulação. A reconstrução de autoridade usa outro registro, opt-in, produzido depois que cada recepção termina sob a trava do núcleo e que o agendador fixa seus prazos. Cada evento resolvido contém somente as seções de estado alteradas e seus valores finais. O redutor verifica a cadeia e substitui as seções. Nenhum comando, callback de regra ou dado é executado durante a restauração.

## Formato v3

- Checkpoints começam com `RGPC` e eventos com `RGPE`, seguidos da versão inteira. Inteiros usam little-endian e strings usam UTF-8 sem BOM com comprimento. Coleções ordenadas conservam sua ordem. Mapas e conjuntos usam ordem lexicográfica dos bytes canônicos das chaves. Registros compostos usam campos de instância em ordem ordinal e efeitos têm discriminadores fixos. O código define a ordem das seções e os tipos que podem ser reconstruídos. Alterar o esquema requer nova versão. A v3 acrescenta a memória dos inimigos automáticos em uma seção ao fim da v2. O formato local v1 antecede a instalação do perfil de ameaça no estado e é rejeitado.
- A configuração fixa modo, limites e orçamento dos relógios, ID e impressão digital do perfil numérico e SHA-256 do manifesto de conteúdo informado pelo host. Valores de ficha, equipamento e efeitos já instalados são preservados nas seções. O host fornece o perfil e o SHA-256 esperados. O carregamento falha se houver divergência.
- O checkpoint contém configuração, sequência, instante lógico, hash do último evento, hash do estado e todas as seções. Cada evento leva impressão da configuração, sequência consecutiva, instante de resolução, hash do evento anterior, hash do estado resultante e substituições em ordem crescente de índice. Um evento pode registrar apenas o avanço do relógio até a captura de um checkpoint.
- O hash canônico é SHA-256 da versão, configuração, instante e seções completas. Cada envelope também tem SHA-256 próprio no final. Sequência e cadeia encadeiam o registro, sem fazer parte da identidade do estado. Duplicata byte a byte no intervalo apresentado ou na fronteira do checkpoint é idempotente. Duplicata conflitante, prefixo anterior à fronteira, lacuna, ordem errada, tipo/versão desconhecidos ou corrupção falham antes de devolver uma autoridade. Se houver um hash final publicado pela origem, passe `expectedStateHash` para exigir a extremidade exata, inclusive contra falta do último evento.
- A autoridade grava a grade, o editor pendente, atores, referências da iniciativa por ID, orçamento e relógios lógicos, recursos, preparações, efeitos, recargas, ameaça, totens, raiva, posturas, derrota, checkpoint do encontro, recompensas e as chaves de deduplicação. O contador de sorteios pode ser usado para posicionar uma fonte determinística para **novos** comandos. A restauração recebe uma nova fonte de tempo monotônico, cuja origem é alinhada ao instante registrado. Tempo desligado entre captura e restauração não consome saldo.
- Apresentação, históricos exibidos, resultados para diagnóstico, conexões, filas em trânsito, serviços e o diário de comandos ficam fora do estado. A visão de jogador continua passando pelo filtro de percepção. O formato completo contém dados privados de autoridade e só deve circular entre componentes confiáveis. SHA-256 detecta corrupção e divergência, sem autenticar a origem.

Cada entrada de memória guarda o ID do inimigo, o ID do foco e suas últimas coordenadas observadas. A cadeia de eventos registra mudanças nessa seção como nas demais. A memória termina com o encontro e é descartada na troca ou perda do foco. A retomada de um combate a partir de um checkpoint de autoridade conserva a memória. O retorno após derrota ou fuga reinicia o encontro a partir do checkpoint de recuperação, com memória vazia.

Checkpoints e sequências v2 são verificados no formato original, inclusive contra `expectedStateHash`. Depois da validação, a retomada parte do mesmo instante lógico em uma cadeia v3 com sequência zero e memória vazia. A próxima exportação usa o hash da v3. Sequências de eventos devem ser da mesma versão do checkpoint correspondente. A leitura e a migração dispensam execução de comandos, decisões e sorteios.

O contrato de E1 opera em memória, com envelopes de até 16 MiB. Ele é habilitado explicitamente e não retém automaticamente um arquivo ou aplica política de retenção de produção. Persistência resiliente pertence a ARQ-11.

## Reprodução

Execute a suíte de regras. Ela compara execução normal, estado inicial mais eventos e checkpoint mais sufixo. A prova usa um dado que falha se chamado durante a restauração e também prossegue com entradas novas, conferindo custo, prazo, preparação, relógios e consequências esperadas. A opção abaixo grava a fixture sintética, incluindo os dois checkpoints e a cadeia, para inspeção e comparação byte a byte entre plataformas.

```sh
dotnet run --project Tests/Rules/Rules.csproj --configuration Release --disable-build-servers -- --arq-08 arq-08.bin
```

Para conferir a migração, gere a fixture `arq-08-v2.bin` com `--arq-08` na revisão `32fa4ad89f86ff1dcc01fbda90e23ebb9ed84a7d`. Execute a suíte atual com `-- --verify-arq-08-v2 arq-08-v2.bin`. O SHA-256 histórico do arquivo é `bbc3e778a9e945f58ddd74cd94b862cc8b8fa992453f3e8fc6c9b5ea62f15cf3`.
