# Checklist visual — situação em 14/11/2026

A [matriz atual de requisitos e evidências](docs/SITUACAO.md#requisitos-implementação-e-evidência) consolida as rodadas abaixo. O checkout auditado tem editor e lobby, câmera de acompanhamento, terreno lembrado, alcance/impacto com legenda e barra redesenhada. A última rodada visual ainda precisa conferir a mira antes do clique, arraste manual, parede em mais geometrias, tooltip/legenda após a correção e várias resoluções. A build do editor passou em loopback no Mac; Windows real e Relay da versão integrada seguem pendentes.

## Histórico das rodadas

Os estados abaixo descrevem a cobertura ou as pendências no momento de cada rodada. A seção de rota antecede a implementação de câmera e HUD registrada na seção seguinte.

| Item | Estado e evidência |
|---|---|
| Nove combinações e monstros | PNGs 32 × 32 integrados à mesa e à prévia de classe/espécie. Originais e pedidos registrados em `Assets/RPGzin/Resources/Visual/`. Os quadros foram derivados de imagens maiores; ainda falta avaliação humana individual de legibilidade e ajustes de pixel. |
| Perspectiva e interface | Mapa isométrico integrado; iniciativa acima, ações abaixo e painéis recolhíveis à direita. Captura real em `EVIDENCIAS-VISUAL/mesa-previsao.png`. Falta verificar responsividade e acessibilidade em resoluções diversas. |
| Seleção e confirmação | Movimento de múltiplas casas com rota e custo, troca de destino e confirmação por segundo clique. Testado no Unity; cancelamento e ações sem alvo cobertos por testes da máquina de prévia. Ainda falta exercitar todas as habilidades pela interface e em rede. |
| Segurança da prévia e da visão | Host revalida passos, custo, paredes e casas conhecidas; testes de rota forjada e célula oculta. PV/CA exatos do inimigo não são enviados ao jogador; estado aproximado e danos visíveis são calculados e filtrados no host. Ajustes de PV de monstros foram removidos do histórico do jogador. Não substitui auditoria de segurança. |
| Cenário e oclusão | Piso, parede e portas integrados; transparência baseada somente em peças visíveis. Pintura por arraste contínuo, apagar, desfazer e os três estados de porta foram verificados na build Mac. O ícone revisado da porta trancada e a oclusão em configurações variadas ainda precisam de revisão visual. |
| Câmera | Zoom exercitado no editor. Deslocamento por botão do meio implementado; falta exercício completo e verificação em resoluções diferentes. |
| Efeitos e movimento | Repouso, deslocamento interpolado, avanço de ataque, impacto e queda procedurais; efeitos distintos de espada, flecha, fogo, mísseis, escudo e cura. Dano flutuante observado na interface. Não há quadros de animação desenhados nem teste visual completo de todas as combinações; a animação de percursos longos segue uma rota calculada pelas casas conhecidas e ainda precisa de verificação visual com obstáculos. |
| Testes de regras | 132 verificações aprovadas e 270 simulações executadas após as mudanças de regras. Não equivalem a playtest humano ou validação de equilíbrio. |
| Rede local | A build interna passou o teste de três processos Mac antes dos últimos ajustes de apresentação, incluindo caminho de múltiplas casas, ficha, porta, iniciativa, magia e filtragem de PV/CA. Relay externo e casas diferentes ainda não foram verificados nesta etapa. |
| Builds | Mac e Windows internos atuais gerados em `Builds/Visual-Interna`. A build Mac abriu e exibiu a mesa; Windows precisa de execução em Windows real. Nenhuma versão visual final foi publicada. |
| Validação externa | Windows real, pessoas jogando, sessão prolongada, redes distintas, audição humana, acessibilidade e calibração continuam pendentes. |

## Verificação adicional — build interna atual

- O enquadramento da mesa ativa foi ampliado e centralizado; a seleção de ação ganhou marcador e o turno ativo recebeu destaque. Os textos da mesa usam tamanho maior. A preparação mantém a escala anterior. Essas alterações compilaram, mas ainda exigem avaliação na mesa em execução.
- As nove imagens individuais foram inspecionadas: as classes são distinguíveis por cor e equipamento; algumas diferenças entre espécies são discretas em 32 × 32 e precisam de avaliação na interface. Nenhum sprite foi alterado.
- O Unity gerou novamente as builds Mac e Windows. A build Mac abriu no menu em tela cheia; a ferramenta de controle deixou de reconhecer a janela ao tentar clicar, portanto a mesa, os cliques, câmera e resoluções não foram verificados nesta build. Windows não foi executado.
- Na verificação anterior, 132 testes de regras passaram, incluindo confirmação, cancelamento, rotas e sigilo. Não substituem a validação da interface.
- Para abrir no Mac: execute `Builds/Visual-Interna/Mac/RPGzin.app` e escolha **Jogar localmente**. A build Windows está em `Builds/Visual-Interna/Windows/RPGzin.exe`. São builds internas, não uma versão visual final.
- Permanecem pendentes: teste real da mesa em janela e tela cheia, nove combinações na seleção, editor, movimento com obstáculos, zoom, câmera, habilidades e visibilidade; execução em Windows e redes externas. Não houve commit nem publicação nesta continuação.

## Correções solicitadas em 14/11/2026 — preparação separada

- Implementados editor 32 × 24 vazio, pisos por área e pincel, estruturas/entidades/sessão em abas, borracha contínua com atalhos e desfazer de arraste/entidades/áreas. A preparação não gera histórico de combate nem consome turnos.
- Mestre e jogador têm visões separadas. No modo local, alternância explícita pela barra; em rede, permissões dependem do remetente no host. Fichas aguardam no lobby, sem mapa; entradas são escolhidas pelo Mestre e aplicadas somente ao iniciar.
- Portas exigem parede no host e preservam o bloco de alvenaria na apresentação. Entidades exigem piso livre; grade, casa sob cursor e prévia encaixada indicam destino. A base de uma peça tem o tamanho de uma casa: a casa de maior sobreposição é obtida no plano da grade, com desempate determinístico.
- **155 verificações de regras aprovadas** (23 casos novos de editor, lobby, permissões, entradas, desfazer e largura do mapa). Teste de três processos Mac em rede local aprovado com duas fichas: lobby privado, mapa 32 × 24, porta sobre parede, borracha/desfazer, liberação em dois pontos distintos, movimentação e bloqueio de edição depois do início.
- Na interface Mac 1024 × 768, observados: seleção no lobby, ausência de mapa antes/depois da preparação, criação de sala por arraste, parede por arraste, rejeição de porta no piso, porta embutida, colocação de goblin/lobo, atalho E para excluir entidade, desfazer, entrada do Mestre e liberação do jogador no local definido. Capturas: `EVIDENCIAS-VISUAL/lobby-corrigido.png`, `editor-corrigido.png`, `entrada-corrigida.png`.
- Builds Mac/Windows atualizadas em `Builds/Visual-Interna`. Windows foi compilado, não executado. O teste de rede desta rodada usou loopback no mesmo Mac; não comprova uso entre casas diferentes. As pendências de arte/animacões e acessibilidade gerais permanecem, sem alegação de conclusão visual total.

Reprodução do cenário novo: `python3 Tests/Integration/NetworkScenario.py Builds/Visual-Interna/Mac/RPGzin.app/Contents/MacOS/RPGzin-Prototipo LOCAL /tmp/rpg-editor-teste-novo editor` (use uma pasta vazia). Sem o último argumento, o roteiro anterior continua disponível como regressão legada.

## Continuação — rota e contraste em andamento

- A prévia escolhe menor quantidade de passos e, nos empates, menos mudanças de direção; depois prefere menos diagonais. Cada casa adjacente custa um passo, inclusive diagonal, e cantos bloqueados ou desconhecidos não são atravessados. Adaptação das [regras oficiais de jogo em grade](https://www.dndbeyond.com/sources/dnd/br-2024/playing-the-game): a grade isométrica altera apenas a apresentação. A IA mantém o mesmo custo por passo, com prioridade tática para evitar ataques de oportunidade.
- 158 verificações de regras aprovadas, incluindo rota reta, desvio e bloqueio de canto desconhecido.
- Contraste das cores e opacidade de oclusão foram ajustados inicialmente, sem inspeção visual nesta rodada. Ainda faltam câmera com memória de terreno e retorno ao personagem, diagnóstico e comparação das paredes, redesenho da barra, contornos e legenda dos alcances, prévia da área ao mirar, e validação visual em janela. Estes itens não estão concluídos.

## Continuação — câmera e áreas de ação

- Câmera do jogador acompanha sua peça; arrastar com o botão do meio libera a navegação pelo terreno já visto e F/Seguir retoma o acompanhamento. Memória local conserva somente o último terreno recebido para cada jogador; as peças continuam dependendo da visão atual do host. O Mestre mantém navegação livre.
- Movimento usa preenchimento verde e contorno, alcance azul e impacto vermelho; símbolos e legenda distinguem os três. A Bola de Fogo mostra a área ao apontar antes de confirmar, incluindo aliados. A barra recebeu molduras e botões redesenhados; requer avaliação visual humana frente à referência.
- Na build Mac em janela foram observados seleção, realce verde, primeiro clique com rota/custo, segundo clique, acompanhamento após deslocamento e terreno escurecido fora da visão. A inspeção revelou sobreposição de tooltip e legenda, corrigida depois dessa observação; esta última correção precisa de nova inspeção. Uma parede foi observada antes e depois de aproximar o personagem: permaneceu representada, com transparência quando sobreposta à peça. Não foram salvas capturas dessa comparação; foram vistos alcance azul e impacto vermelho no primeiro clique, sem gasto de Bola de Fogo; a indicação sobre a casa selecionada foi corrigida depois dessa inspeção. A mira antes do clique, o arraste manual e diferentes resoluções ainda não foram validados visualmente.
- Windows real e redes externas permanecem não verificados.

## Rotação de câmera — verificação inicial

- Durante a aventura, Q/E alternam quatro direções da grade; Espaço e o botão Seguir retomam a câmera do jogador. No editor, E continua sendo a borracha.
- As 164 verificações de regras passaram, incluindo transformação e inversa nas quatro direções. Na build Mac foram observados giros em ambos os sentidos, profundidade de parede, personagem frontal e prévia/confirmação de movimento após girar. O retorno por Espaço após deslocamento manual e diferentes resoluções ainda precisam de verificação interativa.
- A geometria visual usa as mesmas artes 2D de cenário; não são novas vistas tridimensionais das paredes. Windows real não foi executado.

- A troca entre direções recebeu transição deslizante. Na build Mac foram observados quadros intermediários em Q e E e o recorte ao limite do tabuleiro; os marcadores da grade retornam ao fim da transição.

- O arraste manual também aceita Shift + clique e arraste, além do botão do meio. A compilação foi solicitada; o gesto em trackpad físico ainda precisa ser verificado. A substituição da transição deslizante por rotação ao redor da cena está aguardando confirmação da proposta.

## Câmera orbital em passos de 45°

- A projeção do piso gira continuamente; Q/E param em oito direções. Peças continuam com os sprites frontais e a seleção das casas acompanha a projeção. Shift + arrastar e Espaço continuam disponíveis para navegação e foco.
- 169 verificações de regras aprovadas, incluindo projeção e inversa nas oito direções e num ângulo intermediário. Na build Mac foram observados giro de 45°, personagem frontal, seleção e confirmação de movimento após girar. A arte 2D das paredes continua voltada para a tela e pode parecer empilhada em alguns ângulos; ainda requer ajuste visual. O gesto em trackpad físico segue pendente.

- O giro deslizante anterior foi substituído por interpolação contínua da projeção; a arte do piso foi ajustada para usar sua face superior. As builds Mac e Windows compilaram; Windows real não foi executado.
