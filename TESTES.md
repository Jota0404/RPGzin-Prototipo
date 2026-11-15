# Preparação e lobby — revisão 14/11/2026

O fluxo atual está no [README](README.md). A [situação do projeto](docs/SITUACAO.md) relaciona evidências e seus respectivos commits. As seções após a primeira linha divisória são históricas. No editor atual, cada jogador cria a própria ficha no lobby e o Mestre define as entradas.

- Regras: `dotnet run --project Tests/Rules/Rules.csproj` — 158 verificações aprovadas após a revisão de rotas, ante 155 na rodada do editor. Contagens registradas em execuções anteriores.
- Integração do editor: acrescentar `editor` ao fim do comando de `Tests/Integration/NetworkScenario.py`. Cobre lobby de dois convidados, permissões, tamanho 32 × 24, área de piso, porta na parede, apagar/desfazer, spawn e liberação. Executado em LOCAL no Mac.
- Verificação manual: seguir o README; checar que o jogador vê apenas o lobby enquanto o Mestre edita, que nenhum evento de pincelada surge no histórico e que o ponto de entrada corresponde ao escolhido. Capturas em EVIDENCIAS-VISUAL.

---

# Testes da masmorra — prévia 0.2.2

1. Em dois ou três computadores, use a mesma build. Mestre hospeda em Masmorra, convidados entram com o código e criam fichas diferentes. Na preparação, deixe a entrada 3 × 3 livre; coloque paredes, uma porta normal, uma trancada e monstros separados nos grupos 1, 2 e 3. Marque um monstro como manual e outro como automático.
2. Antes de criar a ficha, confira que o convidado não recebe nem enxerga o mapa do Mestre. Depois, confirme que paredes e portas fechadas ocultam o outro lado e que abrir a porta altera a visão. Compare humano com elfo ou anão. Confira também que cada pessoa controla somente sua ficha.
3. Inicie a aventura; confirme que edição e novos monstros foram bloqueados. Abra a porta comum. Na trancada, tente Destreza e Força; verifique que falhar mantém fechada e, em combate, consome a ação.
4. Inicie cada combate na ordem. Confira iniciativa com e sem surpresa, movimento, ataques, 20 e 1 naturais, CA, ataque de oportunidade, desengajar, PV e as três opções de cada classe. Teste uma Bola de Fogo atingindo vários alvos e confirme dados únicos de dano e salvamentos separados no histórico; confira dano em aliados.
5. Verifique que o automático anda até um alvo alcançável e dá preferência a caminhos sem oportunidade. Controle outro monstro manualmente. Ajuste PV como Mestre e confira o registro. Termine até três encontros.
6. Compare os estados autorizados, registre latência e faça uma sessão prolongada. Valide instalação e execução no Windows, configuração de vídeo e conexão entre redes domésticas distintas. Uma passagem entre processos no mesmo Mac não substitui estes testes. Não há salvamento ou recuperação se o host fechar.

## Conferência pela interface no Mac (0.2.1)

A mesa local foi preparada pelos botões: ficha de guerreiro, parede, porta e três goblins em grupos separados. Os três combates foram iniciados e encerrados pela interface; para abreviar esse teste de navegação, o Mestre reduziu os PV dos monstros antes de cada combate. Isso não é playtest de equilíbrio. Na tela de vídeo foram aplicados 1280 × 720 em janela e confirmados, testados 1024 × 768 com retorno automático após 15 segundos, reaberta a aplicação para verificar persistência, e restaurada a tela cheia nativa. As verificações automatizadas de rede abaixo usam comandos de teste pela sessão, não cliques na interface.

## Verificações reproduzíveis em três processos Mac

`dotnet run --project Tests/Rules/Rules.csproj` executa as regras. `dotnet run --project Tests/Playtest/Playtest.csproj` executa a simulação descrita em [PLAYTEST-MARCO2.md](PLAYTEST-MARCO2.md).

Após gerar a build Mac, execute `python3 Tests/Integration/NetworkScenario.py "$(pwd)/Builds/Mac/RPGzin.app/Contents/MacOS/RPGzin-Prototipo" LOCAL /caminho/para/pasta-vazia`. Troque LOCAL por RELAY para usar o serviço Unity. `NetworkMagic.py` usa a mesma assinatura e cobre dois magos, Escudo, Mísseis e Bola de Fogo. Os roteiros usam exclusivamente fichas e mapa fictícios e os comandos normais da sessão; o Mestre ajusta PV em pontos específicos para testar fluxos, portanto não são teste de equilíbrio. Mantenha o código de sala fora de relatórios públicos. As pastas de saída contêm logs e códigos temporários; não as publique integralmente.

Na revisão 0.2.2 passaram 104 verificações de regras, 270 partidas simuladas e cenários automatizados por Relay com três processos Mac. Os quatro desenhos foram inspecionados e o início da reprodução dos quatro sons foi verificado; a audição por uma pessoa ainda precisa ser confirmada. A campanha em rede cobriu propriedade, sigilo, paredes e portas, surpresa, oportunidade, habilidades, controle manual/automático e três encontros. A simulação não substitui participantes humanos. Windows e redes domiciliares distintas não foram executados.


---

> As instruções abaixo descrevem exclusivamente a demo histórica do Marco 1. Os números 2d6 e o mago compartilhado não se aplicam à masmorra.

# Histórico: prova online do Marco 1 (demo do mago)

## Testes de regras

`dotnet run --project Tests/Rules/Rules.csproj` (SDK .NET 11; Unity não depende desse SDK).

O executável de testes usa o mesmo `Assets/RPGzin/Core/Encounter.cs` do jogo. Verifica permissões, movimento, alcance, custo por turno, rolagem compartilhada, prevenção de comandos repetidos e antigos, ajustes do Mestre e reinício. Dados fixos nos cenários permitem afirmar o dano esperado. Também verifica os limites do gerador em 10.000 lançamentos; isso não é prova estatística de uniformidade. A uniformidade vem de `RandomNumberGenerator.GetInt32`.

## Duas instâncias no mesmo computador

1. Abra duas cópias do executável da mesma versão.
2. Na primeira, **Hospedar sala**. Na segunda, digite o código e clique em **Entrar na sala**.
3. O primeiro convidado recebe o controle do mago. O Mestre pode passar o controle pela barra superior. O segundo convidado acompanha até receber o controle.
4. No convidado, selecione o mago e mova para a casa (5,5), contando da esquerda para a direita e de cima para baixo, a partir de 1.
5. No Mestre, **Iniciar encontro**. No convidado, **Bola de Fogo**, mirando a casa (6,4).
6. Compare a posição, o turno, os dois dados e os PV. Ambos os goblins devem receber a mesma soma de 2d6. Cada dado deve ser de 1 a 6. O botão da magia fica indisponível até o próximo turno.
7. No Mestre, acrescente 1 PV ao Goblin A. O convidado deve ver o ajuste e não pode usar os botões de PV.
8. Passe o turno no convidado. Ambos devem exibir turno 2 e três casas de movimento. Ande uma casa; ambos devem exibir duas restantes.
9. Abra o histórico nas duas telas e compare os eventos. Passe o controle ao outro convidado e confira que o anterior deixa de mover o mago.
10. Feche o host. O convidado deve receber aviso de encerramento. Abra outra sala: novo código, encontro reiniciado, sem retomada.

**Teste sem internet:** marque o teste no mesmo computador e use **Hospedar teste local** / **Entrar no teste local**. A conexão usa exclusivamente `127.0.0.1:7777`, sem abrir uma sala para outras redes. Esse teste valida Netcode e os comandos, mas não valida Relay.

## Teste entre casas (pendente até execução em redes distintas)

Mestre no Mac ou Windows, convidado em Windows x64, com o ZIP totalmente extraído. Execute os passos acima por Relay. Repita com dois convidados. Registre versão, sistemas, redes, horário, resultados e erros. Não publique códigos de salas ainda abertas. Não é necessário redirecionar portas.

Verifique também: código inexistente, terceira conexão recusada, entrada depois de uma magia (estado atual sem repetir dano), saída do controlador e controle reassumido pelo Mestre, tentativa de lançar fora de alcance, dois cliques rápidos, duas horas de sessão e minimização de uma das janelas. A atualização deve continuar com a janela sem foco.

## Integração automatizada

O modo optativo `-rpgProbe host <prefixo-de-saída> LOCAL` inicia um host de teste. `-rpgProbe client <prefixo-de-saída> LOCAL` inicia o cliente. Para Relay, substitua `LOCAL` por `RELAY` no host e pelo código gerado em `<prefixo>.code` no cliente. O modo usa os mesmos comandos e permissões do menu, sem acesso especial no protocolo. Gera `.state`, `.pass` ou `.fail`. O cenário cobre movimento do convidado, início pelo Mestre, magia, dano compartilhado, ajuste de PV, avanço de turno e outro movimento. Compare os dois arquivos `.state` finais. Encerre os processos após o teste.

## Limites desta prova

Um mago compartilhado, dois goblins imóveis, regras numéricas provisórias da demo. Todo o encontro é público neste marco; ainda não há dados secretos ou visão individual. O segundo marco precisa produzir estados filtrados por jogador no host antes de adicionar segredos. Não há salvamento, migração de host nem retomada. O host pode controlar o mago a qualquer momento como Mestre. O protocolo possui versão fixa e rejeita builds incompatíveis.

## Execuções registradas em 13/11/2026

- 19 verificações das regras aprovadas com .NET 11.
- Unity 6000.3.28f1 compilou a camada de regras e a rede para Mono.
- Dois executáveis Mac, conexão 127.0.0.1: cenário de integração aprovado nos dois processos.
- Dois executáveis Mac, Relay real com DTLS e autenticação anônima distinta: cenário aprovado. Estados finais comparados e idênticos (`evidence/relay-host.json` e `evidence/relay-client.json`): revisão 8, dados 3 e 1, PV 9 e 8 após ajuste do Mestre, turno 2, posição (4,5) em coordenadas da interface, duas casas restantes.
- Módulo Windows Mono oficial instalado. O Hub o extraiu em `6000.3.28f1/PlaybackEngines`; foi necessário copiá-lo para `Unity.app/Contents/PlaybackEngines` e reiniciar o editor. A build seguinte gerou `RPGzin.exe`, `UnityPlayer.dll`, `MonoBleedingEdge` e `RPGzin_Data`.
- Testes em Windows, redes distintas, latência/perda simulada e duas horas de sessão: **não executados neste ambiente**.

- Build final: host Mac aberto pelo menu **Hospedar sala** e dois convidados simultâneos pelo Relay. Estados dos dois convidados idênticos: revisão 9, dados 2 e 5, PV 6 e 5 após ajuste, turno 2. Evidências `evidence/two-guests-controller.json` e `evidence/two-guests-observer.json`. Saída pelo botão **Sair da mesa** voltou ao menu sem erro. Teste manual local também confirmou movimento, início e magia (1+4, ambos com 7 PV).
