# RPGzin | Blueprint — entrega integral

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

Cópia derivada; fontes editáveis nos arquivos separados.

<!-- fonte: 00-RESUMO-DAS-MUDANCAS.md -->

# RPGzin | Resumo das mudanças

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Atualização 2.1

[DECIDIDO] Turnos/isometria, fidelidade estrutural e de elenco completos, manutenção da fatia integrada e direção hierárquica registrados. Documento 08 detalha contratos; ADR-0001/0018/0019 aceitos, ADR-0006 ainda Proposto para técnica individual. Acrescentados ARQ-16 e CON-06/07/08; a sugestão de dois chefes deixa de limitar E5. Critérios novos permanecem propostos, sem implementação aceita.

## Resumo histórico das mudanças 2.0

1. **1.1:** Narração de autoria concentrada no changelog; corpo dedicado a produto/contratos.
2. **1.2:** Seis estados de trabalho definidos no guia e aplicados ao tracker; ADR tem ciclo próprio.
3. **1.3:** IDs por área, critérios verificáveis e matriz canônica no roadmap, incluindo VS, ARQ, NF, localização e observabilidade.
4. **1.4:** Cada critério tem método, medição/responsável e estágio; PARAM-01 a PARAM-10 fixam como fechar valores em E0.
5. **1.5:** Regra de configuração em E1; persistência/UI em E2; integração VS/E5/E6 como critérios distintos sem recontagem.
6. **1.6:** RISCO-02 e ADR-0017 com opções de múltiplos personagens, escala e IA aliada, sem escolha unilateral.
7. **1.7:** Bloco de decisões preservado literalmente e mapeado em DEC-01 a DEC-08; novas normas etiquetadas PROPOSTA.
8. **1.8:** Glossário de design/código/UI com padrão de nomes e árvores inglesas provisórias até tradução aprovada.
9. **1.9:** DEC-08 como situação canônica da base; BASE-01 como proposta de avaliação após lobby funcional.
10. **1.10:** Datas somente em cabeçalho/changelog; roadmap sem status vivo, tracker externo como fonte de estado.
11. **1.11:** Fundação E4 desacoplada de E3 completo, VS mínimo antes de aprofundar e integração SES-06 em E5; equilíbrio em E5/E6.
12. **2.1:** ARQ-01/ADR-0002 separa autoridade, Role e IController e testa permissões/propriedade.
13. **2.2:** ARQ-02/ADR-0003 centraliza capacidade e distingue atores de conexões.
14. **2.3:** ARQ-03/ADR-0004 define conteúdo por dados e executor extensível por primitivas.
15. **2.4:** ARQ-04/ADR-0005 propõe spike UI Toolkit/uGUI/IMGUI antes de E2, sem tecnologia aceita por presunção.
16. **2.5:** ARQ-05/ADR-0006 nomeia hierarquia de estados e utility AI, com provocação como restrição quando aplicável.
17. **2.6:** ARQ-06/ADR-0007 injeta IRandom, versiona algoritmo e exige reprodução Mac/Windows.
18. **2.7:** ARQ-07/ADR-0008 torna isolamento do núcleo verificável por CLI/CI.
19. **2.8:** ARQ-08/ADR-0009 unifica comandos/eventos, checkpoint, diagnóstico e replay sem exigir histórico ilimitado.
20. **2.9:** ARQ-09/ADR-0010 define recompensa idempotente com transação/journal recuperável, sem janela de perda entre arquivos.
21. **2.10:** ARQ-10/ADR-0011 especifica schema estrito e validação semântica, sem confundir com anti-cheat.
22. **2.11:** ARQ-11/ADR-0012 detalha temporário, validação, troca, .bak, checksum e migração.
23. **2.12:** ARQ-12/ADR-0013 define GUID persistente e limitações de perfil local.
24. **2.13:** ARQ-13/ADR-0014 exige investigar SDK e provar propriedade para reconectar; GUID sozinho não autentica.
25. **2.14:** ARQ-14/ADR-0015 documenta baseline limpa/tag, higiene e licenças como tarefas futuras sem alterar o Git.
26. **3.1:** GDD, TDD, roadmap, testes, riscos, contribuição, glossário, changelog, tracker e ADRs em arquivos separados.
27. **3.2:** Dezessete ADRs com contexto, opções/prós/contras, decisão proposta, consequências e revisão; nenhum Aceito indevidamente.
28. **3.3:** VS-01 a VS-03 validam encontro mínimo com três personagens, perfil, IA simples, UI, rede e dois modos.
29. **3.4:** Plano de testes define pirâmide, cobertura por ID, responsável, frequência e registro de resultado.
30. **3.5:** CI-01, DoR e DoD especificam automação/revisão/evidências; ferramentas e recursos não presumidos.
31. **3.6:** Registro de riscos inclui jurídico e grupo incompleto; ARQ-15/ADR-0016 desacopla conteúdo desde E1.
32. **3.7:** REQ-NF-01 a 05 definem medição e parâmetro pendente sem inventar metas.
33. **3.8:** MoSCoW explicita escopo proposto e Won’t deste ciclo, com justificativas e ressalva de decisão.
34. **3.9:** RACI por etapa com nomes a definir e P/M/G/GG como estimativas iniciais sem datas.
35. **3.10:** OBS-01 a 03 definem logs, correlação, fontes de métricas e playtest sem expor informação oculta.
36. **3.11:** LOC-01/02 e ACC-01/02 incluem localização e acessibilidade desde E2 com Must/Could propostos.

## Atualização 2.4 — decisões consolidadas

DEC-13 a DEC-40 incorporam os questionários: mana, preparação, totens, ameaça, morte/wipe, trio guerreiro/xamã/mago, Cavernas Ígneas Vanilla e iniciativa por blocos com prazos. A ordem individual estrita anterior fica substituída, sem alterar a economia de ações. ADR-0017 agora aceita o trio; ADR-0020/0021/0022 registram as novas decisões. Documentos 09 e 10 distinguem contrato aprovado, valores experimentais e bloqueios. GDD, TDD, IA, riscos, roadmap, tracker, testes e consolidado sincronizados. Nenhuma alteração de código, configuração de jogo ou implementação aprovada.

---

<!-- fonte: README.md -->

# RPGzin | Blueprint — índice

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

**[DECIDIDO]** Pilares e decisões DEC-01 a DEC-55 no GDD, incluindo trio, mana, Cavernas Ígneas e iniciativa por blocos. **[PROPOSTA]** Detalhes técnicos e critérios aguardam especificação/implementação. Documentação não comprova funcionalidade nova.

1. [Regras recentes e kits](11-REGRAS-EXPLORACAO-E-KITS.md): resolução, exploração, quatro classes e catálogo.
2. [Primeiro incremento](12-PRIMEIRO-INCREMENTO.md): proposta técnica e bloqueios.
3. [Resumo das mudanças](00-RESUMO-DAS-MUDANCAS.md): resposta item a item ao pedido de revisão.
4. [GDD](01-GDD.md): produto, ciclo, identidade, MVP e catálogo Classic.
5. [TDD](02-TDD.md): arquitetura, dados, rede, IA e persistência.
6. [Roadmap](03-ROADMAP.md): estágios, fatia vertical, critérios, matriz e RACI.
7. [Testes](04-PLANO-DE-TESTES.md): pirâmide, frequência, cobertura e evidências.
8. [Riscos](05-REGISTRO-DE-RISCOS.md): produto, operação, jurídico e mitigação.
9. [Contribuição](06-GUIA-DE-CONTRIBUICAO.md): estados, DoR/DoD e sugestões.
10. [Glossário](07-GLOSSARIO.md): design, código e interface.
11. [Arquitetura da IA](08-ARQUITETURA-IA.md): hierarquia, contratos, laboratório e fidelidade da masmorra.
12. [Contrato de combate](09-CONTRATO-COMBATE-E1.md): regras aprovadas, cronômetros e lacunas técnicas.
13. [Prontidão e pendências](10-PRONTIDAO-E-PENDENCIAS.md): diagnóstico por estágio e próximos bloqueios.
14. [Tracker](TRACKER-MODELO.md): estado vivo e campos para a equipe preencher.
15. [Changelog](CHANGELOG-DO-DOCUMENTO.md): histórico, fontes e limites.
16. [Desacordos e pendências](DESACORDOS-E-PENDENCIAS.md): ajustes técnicos e escolhas do idealizador.

ADRs (status em cada arquivo; ADR-0001/0017/0018/0019/0020/0021/0022 aceitos como direção, não como implementação):

- [ADR-0001: Turnos ou tempo real](adr/ADR-0001-turnos-ou-tempo-real.md)
- [ADR-0002: Autoridade, papel e controlador](adr/ADR-0002-autoridade-papel-e-controlador.md)
- [ADR-0003: Capacidade centralizada](adr/ADR-0003-capacidade-centralizada.md)
- [ADR-0004: Conteúdo orientado a dados](adr/ADR-0004-conteudo-orientado-a-dados.md)
- [ADR-0005: Interface do produto](adr/ADR-0005-interface-do-produto.md)
- [ADR-0006: Padrões de decisão da IA](adr/ADR-0006-padroes-de-decisao-da-ia.md)
- [ADR-0007: Aleatoriedade injetável e determinismo](adr/ADR-0007-aleatoriedade-injetavel-e-determinismo.md)
- [ADR-0008: Núcleo independente de Unity](adr/ADR-0008-nucleo-independente-de-unity.md)
- [ADR-0009: Comandos, eventos e estado](adr/ADR-0009-comandos-eventos-e-estado.md)
- [ADR-0010: Recompensas idempotentes](adr/ADR-0010-recompensas-idempotentes.md)
- [ADR-0011: Validação de entradas](adr/ADR-0011-validacao-de-entradas.md)
- [ADR-0012: Persistência versionada e recuperável](adr/ADR-0012-persistencia-versionada-e-recuperavel.md)
- [ADR-0013: Identidade local persistente](adr/ADR-0013-identidade-local-persistente.md)
- [ADR-0014: Reconexão e prova de propriedade](adr/ADR-0014-reconexao-e-prova-de-propriedade.md)
- [ADR-0015: Linha de base e higiene do repositório](adr/ADR-0015-linha-de-base-e-higiene-do-repositorio.md)
- [ADR-0016: Conteúdo desacoplado e substituível](adr/ADR-0016-conteudo-desacoplado-e-substituivel.md)
- [ADR-0017: Tamanho de grupo e participantes ausentes](adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md)

- [ADR-0018: Fidelidade estrutural](adr/ADR-0018-fidelidade-estrutural-da-masmorra.md)
- [ADR-0019: Hierarquia da IA](adr/ADR-0019-hierarquia-de-responsabilidades-da-ia.md)

- [ADR-0020: Modelo de mana](adr/ADR-0020-modelo-de-mana.md)
- [ADR-0021: Recorte e regras iniciais](adr/ADR-0021-recorte-e-regras-iniciais.md)
- [ADR-0022: Iniciativa por blocos](adr/ADR-0022-iniciativa-por-blocos.md)

O arquivo ENTREGA-COMPLETA.md reúne integralmente os documentos na ordem: resumo, arquivos técnicos e ADRs, desacordos e pendências. Os arquivos separados são a fonte editável; não editar somente a cópia consolidada para evitar divergência.

---

<!-- fonte: 01-GDD.md -->

# RPGzin | Documento de design do jogo

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Autoridade das decisões

Etiquetas se aplicam a requisitos e afirmações normativas: **[DECIDIDO]** identifica escolha já estabelecida pelo idealizador; **[PROPOSTA]** identifica recomendação sem aprovação. Prioridade MoSCoW não é aprovação. Descrições do protótipo são fatos históricos do documento-base, não requisitos aceitos da nova versão.

### [DECIDIDO] Decisões já estabelecidas pelo idealizador

- Raças, classes e especializações devem partir do Classic; conteúdo de expansões fica para depois.
- Existirão masmorras pré-prontas baseadas nas originais de WoW.
- Existirão modo com mestre e modo cooperativo conduzido pela máquina.
- O personagem ficará salvo no perfil, preservando sua identidade visual e evolução.
- Antes da aventura, será possível escolher uma função compatível com a classe e ajustar habilidades, barra de ações e equipamentos.
- A IA de masmorra deve ser central, equilibrada e agradável, com estágio dedicado de desenvolvimento.
- Haverá progressão entre sessões.
- Uma base explorável entre aventuras permanece em avaliação; não é requisito confirmado.

| ID | Decisão canônica |
| --- | --- |
| DEC-01 | Primeiro item do bloco acima: referência Classic e expansões posteriores |
| DEC-02 | Segundo item: masmorras pré-prontas baseadas nas originais |
| DEC-03 | Terceiro item: dois modos de condução |
| DEC-04 | Quarto item: identidade visual e evolução no perfil |
| DEC-05 | Quinto item: preparação de função e configuração |
| DEC-06 | Sexto item: IA central com estágio dedicado |
| DEC-07 | Sétimo item: progressão entre sessões |
| DEC-08 | Oitavo item: base explorável em avaliação |
| DEC-09 | [DECIDIDO] Manter combate por turnos e apresentação isométrica |
| DEC-10 | [DECIDIDO] Masmorra completa com estrutura, mobs e chefes da referência escolhida, com adaptação tática |
| DEC-11 | [DECIDIDO] Manter a fatia jogável antes do aprofundamento da IA |
| DEC-12 | [DECIDIDO] Organizar o planejamento da IA por hierarquia de responsabilidades |
| DEC-13 | [DECIDIDO] Mana como recurso compartilhado entre habilidades, combinada com ações e recargas seletivas; recuperação controlada, sem espaços de magia. |
| DEC-14 | [DECIDIDO] Três personagens por grupo; catálogo/composição ampliados por DEC-51/52/53. |
| DEC-15 | [DECIDIDO] Movimento, uma ação principal e uma ação bônus compartilhada por turno regular. A iniciativa individual antes escolhida foi substituída por DEC-24; a economia de ações permanece. |
| DEC-16 | [DECIDIDO] Pequena regeneração natural de mana no início do próprio turno regular, inclusive após conjurar; bebidas/preparação fora de combate; vitória não restaura tudo automaticamente. |
| DEC-17 | [DECIDIDO] Habilidades imediatas ou preparadas. Preparar consome ação principal e mana no início válido; conclui no início do próximo turno regular do autor, sem consumir a nova ação principal; uma preparação pendente por autor. |
| DEC-18 | [DECIDIDO] Totens de terra, fogo, água e ar: um ativo por elemento; novo totem substitui o anterior do mesmo elemento. Colocação custa mana e ação bônus; fixos, destrutíveis, com alcance/duração. Pulsos periódicos no início do turno regular do xamã. |
| DEC-19 | [DECIDIDO] Ameaça acumulada; provocação eleva ao topo quando necessário e força o alvo temporariamente. Cura gera ameaça somente sobre PV efetivamente restaurados, excluindo sobrecura. Coeficientes e durações ainda pendentes. |
| DEC-20 | [DECIDIDO] Preparação interrompível, sem reembolso após início válido. Constituição foi adaptada para Vigor (DEC-41/50); demais restrições preservadas. |
| DEC-21 | [DECIDIDO] A zero PV, personagem morto; cura comum não ressuscita. Ressurreição apropriada ou recuperação após derrota total. Wipe retorna ao último checkpoint, preserva encontros concluídos e reinicia os inacabados, sem duplicar recompensas. |
| DEC-22 | [DECIDIDO] Primeira masmorra: Cavernas Ígneas / Ragefire Chasm, do Vanilla original anterior a The Burning Crusade. Patch histórico exato e manifesto de fontes ainda precisam ser fixados. |
| DEC-23 | [DECIDIDO] Áreas ofensivas comuns sem fogo amigo; configurações ampliadas por DEC-51. |
| DEC-24 | [DECIDIDO] Iniciativa sorteada uma vez com atributo, mantida no combate. Aliados consecutivos formam blocos; execução individual, sem planejamento simultâneo automático. Substitui a ordenação individual estrita de DEC-15. |
| DEC-25 | [DECIDIDO] Após cada turno, escolher o próximo elegível do bloco. Um turno regular por personagem por rodada; cada turno termina antes de outro começar. |
| DEC-26 | [DECIDIDO] Prazo para escolher e prazo individual para jogar, configuráveis. Sem escolha confirmada, começa o próximo elegível da fila original. Ao expirar o turno, encerra o restante sem desfazer o executado nem jogar automaticamente pelo personagem. |
| DEC-27 | [DECIDIDO] Mortos saem da fila; uma morte não une blocos durante a rodada. Recalcular os blocos apenas na próxima rodada, sem ressorteio dos sobreviventes. |
| DEC-28 | [DECIDIDO] Controlador humano ou máquina escolhe o próximo inimigo elegível do bloco, respeitando ameaça, provocação e percepção autorizada. |
| DEC-29 | [DECIDIDO] Interface mostra fila/blocos dos participantes conhecidos; não revela inimigos ocultos nem suas ações futuras. |
| DEC-30 | [DECIDIDO] Adiar somente dentro do bloco. Antes de encerrá-lo, o personagem realiza ou perde seu turno; não transfere a vez para depois de um bloco inimigo. |
| DEC-31 | [DECIDIDO] Deslocamento forçado também cancela preparação, sem reembolso da mana gasta. |
| DEC-32 | [DECIDIDO] Na conclusão, alvo morto, fora de alcance ou inválido faz a magia preparada falhar e encerrar, sem redirecionamento/reembolso; nova ação principal preservada. |
| DEC-33 | [DECIDIDO] Novo participante entra no cenário imediatamente, mas recebe primeiro turno regular na próxima rodada; sorteia iniciativa e então integra os blocos. Invocações podem ter regras próprias explícitas. |
| DEC-34 | [DECIDIDO] Desconexão de jogador concede pausa automática limitada para reconexão; retorno ou fim da tolerância retoma os prazos. Não concede controle automático do personagem à máquina. |
| DEC-35 | [DECIDIDO] Cronômetro individual cobra tempo de decisão; pausa durante execução obrigatória, animações e resolução de efeitos e retoma quando o jogador pode agir. |
| DEC-36 | [DECIDIDO] Qualquer aliado indica o próximo personagem elegível; seu jogador aceita para começar. Sem aceite no prazo, aplica a fila original. |
| DEC-37 | [DECIDIDO] Mestre humano segue os mesmos prazos de escolha e execução nos turnos inimigos. Máquina tem limite técnico de processamento separado e não espera o cronômetro humano. |
| DEC-38 | [DECIDIDO] Inimigo visível preparando magia revela habilidade e conclusão prevista. Alvo/área aparecem somente conforme aviso explícito da habilidade; não revela decisões futuras não iniciadas. |
| DEC-39 | [DECIDIDO] Empate no resultado de iniciativa compara atributo de iniciativa; persistindo, sorteio adicional registrado fixa a ordem, sem preferência automática por lado. |
| DEC-40 | [DECIDIDO] Parâmetros iniciais de teste: 10 s para escolha; 60 s por turno; orçamento de pausa de reconexão de 60 s por jogador por combate, compartilhado pelas desconexões repetidas desse jogador e sem renovação. Configuráveis e não validados por playtest. |
| DEC-41 | [DECIDIDO] Atributos Vanilla: Força, Agilidade, Vigor, Intelecto e Espírito. Vigor fundamenta o antigo teste de Constituição; Espírito influencia regeneração. Conversões numéricas pendentes. |
| DEC-42 | [DECIDIDO] Acerto percentual, dano/cura em faixa pequena variável e armadura em redução percentual física. Críticos em efeitos diretos elegíveis, periódicos só por exceção; cura válida sem teste de acerto. |
| DEC-43 | [DECIDIDO] D20 automático em iniciativa/testes, animação curta opcional, sem clique extra. Agilidade fundamenta iniciativa. Testes comparam total com dificuldade, sem 1/20 automáticos. |
| DEC-44 | [DECIDIDO] Diagonal custa como passo reto, sem cortar quinas; alcance pela mesma contagem direta. Movimento divisível, atravessa aliados sem terminar na mesma casa; inimigos bloqueiam. Atores não bloqueiam visão; obstáculos opacos/portas fechadas bloqueiam. |
| DEC-45 | [DECIDIDO] Ação hostil válida ou detecção por hostil iniciam combate; entrar na sala não basta. Preparação hostil inicia combate ao começar. Puxadas ativam vínculos/alertas do encontro, não toda a sala automaticamente. |
| DEC-46 | [DECIDIDO] Parar exploração livre e incluir grupo nas posições reais, sem teleporte. Abertura por habilidade concede primeiro turno excepcional ao iniciador, consumindo ação exigida, sem outro turno regular na rodada. Segunda rodada segue iniciativa normal; detecção não concede prioridade. |
| DEC-47 | [DECIDIDO] Limite de separação fora de combate: aviso e bloqueio do afastamento adicional, permitindo retorno. Prontidão informativa solicitada por jogador, sem bloquear/iniciar combate. Cálculo e distância ainda pendentes. |
| DEC-48 | [DECIDIDO] Interface reduzida na exploração e completa em combate. Visão tática individual opcional na exploração, sem pausa; prévias sem executar habilidades, mesmos cálculos reais e percepção filtrada. Aggro calculável com incertezas explícitas. |
| DEC-49 | [DECIDIDO] Início regular: periódicos devidos e consequências, conclusão válida de preparação, recuperação de mana e recargas. Turno impedido/expirado processa relógios uma vez. Duração comum conta próximos turnos regulares do alvo e expira no fim, sem contar aplicação em turno já em andamento. |
| DEC-50 | [DECIDIDO] Um teste de Vigor por evento real de dano enquanto houver preparação; números visuais não são eventos. Dificuldade min(30,max(10,floor(dano/2))) preservada. Controles/exceções por habilidade pendentes. |
| DEC-51 | [DECIDIDO] Três personagens por grupo; quatro classes/cinco configurações: paladino Protection, xamã Restoration, mago Frost, guerreiro Arms/Protection. Padrão paladino/xamã/mago, pronto e editável. Substitui composição de DEC-14/23. |
| DEC-52 | [DECIDIDO] Oito raças e combinações Vanilla. Facções mistas permitidas por padrão, desativáveis na sala. Sem paladino tauren nem xamã anão. |
| DEC-53 | [DECIDIDO] Kit técnico mínimo por função, sem fixar níveis de desbloqueio final. Catálogo de 32 habilidades no documento 11. Paladino mantém kit Vanilla sem provocação acrescentada. |
| DEC-54 | [DECIDIDO] Básico complementar opcional, no máximo um por turno regular e separado da ação bônus. Botão direito com alvo explícito válido no alcance; sem busca de outro alvo, proximidade automática ou ataque por timeout. Sem básico durante preparação; compatibilidade por habilidade. Golpe Heroico aprimora o básico sem golpe duplicado. |
| DEC-55 | [DECIDIDO] Raiva por básico com dano, dano sofrido e geradores explícitos; gastos não geram de volta automaticamente. Zero ao entrar/sair do combate no laboratório. Batalha/Defesa trocáveis por ação bônus. Defesa bem-sucedida libera um uso de Revanche até fim do próximo turno regular; renova sem acumular. |

**[DECIDIDO] DEC-08 é a única definição de situação da base explorável. [PROPOSTA] BASE-01:** decidir somente depois de testar o lobby funcional; avaliar utilidade, custo e impacto no MVP. Os demais documentos referenciam esses IDs, sem criar outra decisão.

## Visão e fronteiras

**[DECIDIDO; DEC-01/03/06]** RPG tático cooperativo de masmorras inspirado em WoW Classic/Vanilla; modo sem mestre como pilar. Projeto entre amigos, sem finalidade comercial por enquanto. A experiência busca coordenação de personagens, encontros com identidade e continuidade entre sessões.

**[DECIDIDO; DEC-09; ADR-0001]** Manter combate por turnos e projeção isométrica. **[PROPOSTA]** Preservar a grade e adaptar regras na base Unity/C#. Regras do protótipo derivadas de SRD serão adaptadas gradualmente; trocar nomes não constitui migração de regras. Não se propõe trocar de motor.

**[DECIDIDO; DEC-01]** Classic/Vanilla significa o jogo original. Não incorpora automaticamente Burning Crusade, expansões seguintes, Season of Discovery ou recursos do WoW moderno. A cobertura do catálogo é incremental.

## Ciclo principal [DECIDIDO; DEC-02 a DEC-07]

1. Abrir o grimório e selecionar ou criar personagem salvo.
2. Hospedar ou entrar em sala e escolher a forma de condução.
3. Selecionar masmorra e preparar o grupo.
4. Escolher função compatível, habilidades, equipamentos e barra.
5. Confirmar preparação, explorar, enfrentar encontros e chefes.
6. Obter progressão entre sessões e reutilizar personagens.

**[PROPOSTA]** A escolha de dificuldade ocorre antes do encontro; prontidão, checkpoints, saque pessoal e parâmetros de recuperação seguem os critérios abaixo. O ciclo não depende de uma base explorável (DEC-08).

## Identidade, função e configuração

| Camada | Exemplo | Natureza e contrato |
| --- | --- | --- |
| Identidade | Orc guerreiro com nome/aparência | [DECIDIDO; DEC-04] Preservada entre sessões |
| Evolução | Experiência, itens e desbloqueios | [DECIDIDO; DEC-07] Trocar função não reinicia evolução |
| Função | Tanque ou causador de dano | [DECIDIDO; DEC-05] Compatível com a classe |
| Configuração | Proteção, espada/escudo e habilidades defensivas | [PROPOSTA; PER-02] Salvar/carregar por função |
| Barra | Ordem de botões e atalhos | [DECIDIDO; DEC-05] Configurável; [PROPOSTA] não executar rotação automaticamente |
| Estado da aventura | PV, recursos, posição e chefes derrotados | [PROPOSTA; ARQ-08/11] Separado da identidade e do conteúdo estático |

**[DECIDIDO; DEC-04/05]** O mesmo orc guerreiro usado como DPS pode entrar como tanque em outra sessão sem perder aparência ou evolução. **[PROPOSTA; REG-01, PER-02/04]** Carregar configuração de Proteção, revisar espada/escudo e habilidades, reorganizar a barra e apontar requisitos ausentes. Selecionar função não concede equipamento nem torna qualquer classe elegível.

### Preparação [PROPOSTA; PER-02 a PER-04, REG-05]

- Trocas de função, talentos e equipamento antes do início; troca durante a masmorra, pontos seguros e custo de reespecialização ficam pendentes.
- Tempo livre até todos confirmarem; temporizador opcional configurável/visível somente se escolhido.
- Mudança após prontidão invalida confirmação. Host revalida propriedade e requisitos e inicia com configuração imutável validada.
- Conjuntos básicos para funções liberadas são recomendação sujeita ao recorte; itens superiores continuam vinculados à evolução.
- Possível normalização de poder é exibida antes de entrar, sem apagar conquistas permanentes.

## Recorte do MVP e priorização

Linhas sem etiqueta [DECIDIDO] são **[PROPOSTA]**. DEC-14/22/23 fixam grupo, classes, configurações e primeira masmorra; Must/Should/Could/Won't não aprovam os itens restantes por associação.

| Item | Recorte sugerido | Prioridade | Justificativa |
| --- | --- | --- | --- |
| Dois modos | [DECIDIDO; DEC-03] Mesmas regras/conteúdo, com mestre ou automático | Must | Pilar da experiência |
| Personagem e preparação | [DECIDIDO; DEC-04/05/07] Identidade, função e progressão persistentes | Must | Continuidade entre sessões |
| IA de masmorra | [DECIDIDO; DEC-06] Etapa exclusiva e aventura sem intervenção de mestre | Must | Centro do produto |
| Grupo-alvo | [DECIDIDO; DEC-51] Três personagens; padrão paladino/xamã/mago | Must | Quatro classes disponíveis, não quatro vagas |
| Fatia vertical | [DECIDIDO; DEC-11] Manter o marco integrado; [PROPOSTA] três personagens, um encontro, UI mínima, rede e um personagem salvo | Must | Descobrir incompatibilidades cedo |
| Classes | [DECIDIDO; DEC-51] Paladino, xamã, mago e guerreiro | Must | Catálogo no documento 11 |
| Especializações | [DECIDIDO; DEC-51] Paladino Protection; xamã Restoration; mago Frost; guerreiro Arms/Protection | Must | Cinco configurações iniciais |
| Raças | [DECIDIDO; DEC-52] Oito raças Vanilla | Must | Matriz no documento 11 |
| Combinações | [DECIDIDO; DEC-52] Combinações Vanilla | Must | Mistura de facção não libera novas combinações |
| Personalização | Nome, retrato e opções visuais limitadas | Must | Identidade persistente com custo contido |
| Masmorra | [DECIDIDO; DEC-10] Uma masmorra Classic completa com estrutura, mobs e chefes da referência escolhida, adaptada a turnos/isometria | Must | Cavernas Ígneas Vanilla escolhida (DEC-22); fontes/patch ainda em E0; entrega incremental sem limitar chefes |
| Progressão | Faixa curta, equipamento e pelo menos uma escolha de melhoria | Must | Validar continuidade sem reproduzir níveis 1 a 60 |
| Combate | Turnos, ameaça, provocação, dano, cura, recargas, controle e recursos | Must | Contratos necessários aos encontros |
| Salvamento | Perfil local e checkpoint, sem conta/nuvem | Must | Reutilização e recuperação com infraestrutura limitada |
| Localização | PT-BR e chaves externalizadas | Must | Evitar acoplamento de texto às regras/widgets |
| Localização adicional | EN | Could | Alvo opcional sem bloquear recorte PT-BR |
| Acessibilidade básica | Fonte ajustável, contraste/foco e sinais além da cor | Must | Legibilidade desde E2 |
| Temporizador de preparação | Tempo configurável | Could | Conveniência; não necessário ao ciclo |
| Saque pessoal | Recompensa pessoal; regra compartilhada posterior | Should | Reduz conflito no teste de progressão |
| Grupo misto de facções | [DECIDIDO; DEC-52] Permitido por padrão, desativável | Must | Cura e suporte entre aliados |
| Companheiros automáticos | Exclusão inicial sob revisão: RISCO-02 | Won't, provisório | Evitar custo de IA aliada até decidir grupo incompleto |
| Outros sistemas | Mundo aberto, economia, leilão, PvP, raides, profissões completas, procedural, temporadas | Won't | Não necessários à primeira masmorra cooperativa |
| Infraestrutura posterior | Contas, nuvem, migração automática de host | Won't | Custo e responsabilidade além do recorte |
| Expansões | Conteúdo posterior ao Classic | Won't | [DECIDIDO; DEC-01] Primeiro ciclo Vanilla |
| Base explorável | DEC-08 / BASE-01 | Could, sem compromisso | Avaliação de produto depois do lobby funcional |

**[PROPOSTA]** Repetir classes para compor o grupo é permitido no recorte. Caçador é próxima adição candidata, não escolha aprovada: ajudante exige IA, comandos e balanceamento específicos. O ranger atual não equivale a Caçador Classic implementado.

### Grupo do MVP [DECIDIDO; DEC-14]

Três personagens no recorte inicial. Não se presume escala automática para outros tamanhos nem IA aliada para preencher ausências. Política de sessão com menos de três personagens, múltiplos personagens por pessoa e composições alternativas continuam pendentes; [ADR-0017](adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md).

## Catálogo Classic de referência [DECIDIDO; DEC-01]

Raças: humanos, anões, gnomos, elfos noturnos, orcs, trolls, taurens e mortos-vivos. O elfo genérico existente não é uma entrega pronta de elfo noturno. Identidade, arte e regras continuam exigindo adaptação.

| Classe | Árvores de referência |
| --- | --- |
| Guerreiro | Arms, Fury, Protection |
| Mago | Arcane, Fire, Frost |
| Sacerdote | Discipline, Holy, Shadow |
| Ladino | Assassination, Combat, Subtlety |
| Caçador | Beast Mastery, Marksmanship, Survival |
| Bruxo | Affliction, Demonology, Destruction |
| Druida | Balance, Feral, Restoration |
| Paladino | Holy, Protection, Retribution |
| Xamã | Elemental, Enhancement, Restoration |

**[PROPOSTA]** Usar estes nomes ingleses como rótulos provisórios das árvores em todos os documentos até padronizar tradução PT-BR (07-GLOSSARIO). Árvores de talentos e função não são equivalentes; Feral pode sustentar configurações distintas. Não se promete reproduzir todos os talentos ou o equilíbrio original.

## Regras de design [PROPOSTA; REG-01 a REG-05]

Tanque administra ameaça/proteção; curador escolhe recuperação/prevenção; DPS combina dano, controle, interrupção e sobrevivência. Cada função precisa ter efeito verificável, sem exigir igualdade numérica de contribuição. Chefes devem exigir colaboração além de PV maior.

[DECIDIDO; DEC-15 a DEC-20, DEC-24 a DEC-40] Iniciativa por blocos, economia de ações e relógios seguem o [contrato de combate](09-CONTRATO-COMBATE-E1.md). Mana, recargas e pulsos avançam no início do próprio turno regular, não no fim global da rodada nem pelo tempo real. Durações específicas e distâncias em casas ainda exigem parâmetros. Mana/raiva entram primeiro; outros recursos acompanham suas classes. Cada habilidade informa custo, alcance, alvo, recarga, efeitos, ameaça e interação com visão. Provocação tem condições/duração explícitas. Controle/imunidades são legíveis e não produzem bloqueio permanente não anunciado.

**[PROPOSTA; IA-02/05/06/09/10]** Selecionar dificuldade antes do encontro, sem ajuste oculto de dano/PV/probabilidades no MVP. IA não lê comandos não confirmados nem dados fora da percepção; exceções de chefe são declaradas e sinalizadas. Taxa de vitória e duração são definidas por método e amostra, não inventadas. Simulação não comprova diversão.

## Progressão e modos

**[DECIDIDO; DEC-07]** Evolução continua entre sessões. **[PROPOSTA; PER-01, MVP-02]** Salvar experiência, faixa/nível, desbloqueios, inventário e configurações; recompensas pessoais e faixa curta inicialmente. Morte/wipe e recuperação básica seguem DEC-21. Quantidades recuperadas, ressurreição, fuga e descanso detalhado continuam pendentes e não dependem de ajuste manual de PV pelo mestre.

**[DECIDIDO; DEC-03]** Há condução humana e automática. **[PROPOSTA; SES-01]** Host pode ser jogador no automático; modo com mestre preserva editor/condução manual. Mestre remoto independente do host pode vir depois. Competição mestre x jogadores requer orçamento, restrições e vitória próprios: permissões administrativas ilimitadas não definem disputa equilibrada. Ser narrador ou adversário permanece decisão do idealizador.

## Rastreabilidade e distribuição

Critérios verificáveis estão em [03-ROADMAP.md](03-ROADMAP.md); arquitetura em [02-TDD.md](02-TDD.md). **[PROPOSTA; ARQ-15]** Separar conteúdo e motor desde E1 e avaliar pacote original no MVP. Essa opção não revoga DEC-02 silenciosamente: depende de decisão do idealizador sobre uso literal ou inspiração de design. Riscos e análise especializada estão em [05-REGISTRO-DE-RISCOS.md](05-REGISTRO-DE-RISCOS.md).

## Arquitetura da IA e fidelidade

[08-ARQUITETURA-IA.md](08-ARQUITETURA-IA.md) detalha DEC-10/12 e contratos propostos. A hierarquia e a fidelidade estão decididas; Cavernas Ígneas Vanilla e trio do MVP estão escolhidos (DEC-14/22). Manifesto/fontes/patch exato, valores de combate e técnica individual continuam pendentes. Contrato consolidado em [09-CONTRATO-COMBATE-E1.md](09-CONTRATO-COMBATE-E1.md); prontidão e bloqueios em [10-PRONTIDAO-E-PENDENCIAS.md](10-PRONTIDAO-E-PENDENCIAS.md).


## Contrato ampliado

[Documento 11](11-REGRAS-EXPLORACAO-E-KITS.md) detalha DEC-41 a DEC-55; [documento 12](12-PRIMEIRO-INCREMENTO.md) separa infraestrutura iniciável de parâmetros e contratos ainda impeditivos.

---

<!-- fonte: 02-TDD.md -->

# RPGzin | Documento de design técnico

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Convenções e limites

Soluções técnicas novas são **[PROPOSTA]** salvo decisões explicitamente aceitas. Pilares DEC-01 a DEC-40 seguem o GDD e o contrato 09; ARQ-05 mantém técnica detalhada proposta apesar da hierarquia aceita em ADR-0019. Nomes de tipos/membros são modelos propostos, não declaração de código existente. A existência de uma pasta Core não comprova isolamento de assembly, CI ou execução headless.

## Base descrita pelo documento de origem

| Área | Informação disponível | Limite |
| --- | --- | --- |
| Plataforma | Unity 6.3 LTS 6000.3.28f1, C#, URP 2D | Nenhum mínimo de sistema operacional estabelecido |
| Rede | Netcode for GameObjects 2.14.0; Multiplayer Services 2.4.1; Relay | Reconexão/limites reais do SDK [A VERIFICAR na documentação da versão usada] |
| Regras | Core C# em Assets/RPGzin/Core, adaptação parcial SRD 5.2.1 | Assemblies e CI [A VERIFICAR] |
| Estado | DungeonGame, DungeonActor, DungeonCommand; estado em memória | Sem persistência/retomada completa |
| Conteúdo atual | Guerreiro/mago/ranger; humano/anão/elfo | Não equivale a elenco Classic |
| Mesa | Editor 32 x 24, portas, entradas, visão, câmera e prévias | Importação/exportação de masmorra é proposta |
| Autoridade | TableSession.Master associa mestre ao host | Separação por papel/controlador não implementada |
| Capacidade | Duas fichas, três participantes e duas conexões convidadas Relay | Centralização é proposta |
| IA atual | Planejamento corpo a corpo, caminhos, risco de oportunidade e desempate por alvo | Não constitui diretor de masmorra completo |
| UI | IMGUI e grimório com navegação/animação | Tecnologia de UI do produto ainda não escolhida |
| Identidade | Perfil anônimo com nome novo na inicialização | Não equivale a identidade permanente |
| Validação | Testes/simulações documentados da base anterior | Não comprovam comportamento da nova direção |

## Fronteiras de arquitetura [PROPOSTA; ARQ-01/07/08]

Núcleo contém estado, validação, resolução de efeitos e decisões. Adaptadores contêm rede, autoria Unity, armazenamento, relógio e apresentação. Comandos de HumanController, RemoteController e AutomaticController passam pelo mesmo validador; eventos resolvidos atualizam estado e projeções filtradas. A apresentação observa uma projeção autorizada e nunca usa widgets como fonte autoritativa.

A autoridade executa simulação; Role concede permissões; IController fornece intenções. O automático recebe capacidade interna explícita para condução e monstros. Role.Spectator não implica funcionalidade de espectador já incluída no MVP. Matriz de comandos enumera editar mapa, iniciar, comandar próprio ator, comandar monstro e ler visões; host-jogador usa as mesmas permissões de qualquer Player. Controle do computador host não é protegido contra inspeção local de memória.

SessionConfig separa capacidade de conexões, jogadores, atores por jogador, mestres e espectadores conforme ADR-0017. Propriedade de ator usa identidade lógica, não somente ID da conexão.

## Requisitos de arquitetura e ADRs [PROPOSTA]

| ID / estágio | Requisito e critério de aceite | ADR |
| --- | --- | --- |
| ARQ-01 / E3 | Separar servidor autoritativo, Role = Master / Player / Spectator e IController com HumanController, RemoteController e AutomaticController. Propriedade e permissões validam DungeonCommand; ser host não concede comandos de mestre. A IA recebe capacidade explícita sobre monstros, sem fingir ser jogador. **Aceite:** SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional. | [Autoridade, papel e controlador](adr/ADR-0002-autoridade-papel-e-controlador.md) |
| ARQ-02 / E3 | Propor SessionConfig com maxPlayers, maxSpectators, maxMasters e capacidade total derivada. Validar uma vez, propagar para núcleo, lobby, entradas, aprovação e adaptador Relay. Capacidade de serviço é investigada, não presumida. **Aceite:** Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores. | [Capacidade centralizada](adr/ADR-0003-capacidade-centralizada.md) |
| ARQ-03 / E1 | Propor AbilityDefinition, EffectDefinition, StatModifier, ItemDefinition e ClassDefinition, IDs estáveis e executor genérico de efeitos/modificadores. Núcleo não contém ramos específicos para nomes de classes; dados estáticos não se confundem com estado mutável. **Aceite:** Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste. | [Conteúdo orientado a dados](adr/ADR-0004-conteudo-orientado-a-dados.md) |
| ARQ-04 / E0 | Avaliar UI Toolkit e uGUI para UI do produto e MVP/MVVM para separar apresentação. Planejar antes de E2; manter grimório IMGUI como protótipo é alternativa com dívida registrada. Nenhum framework é considerado escolhido. **Aceite:** Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2. | [Interface do produto](adr/ADR-0005-interface-do-produto.md) |
| ARQ-05 / E4 | Propor máquina de estados hierárquica para diretor e fases de chefe; utility AI para pontuar ações comuns por ameaça, distância, risco e recursos. Provocação é restrição obrigatória quando aplicável, não um peso finito que outro termo possa vencer. Exceções de chefe constam de dados e sinais. **Aceite:** IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente. | [Padrões de decisão da IA](adr/ADR-0006-padroes-de-decisao-da-ia.md) |
| ARQ-06 / E1 | Propor IRandom injetada, SeededRandom para testes e ProductionRandom para produção. Nenhum acesso direto a System.Random ou UnityEngine.Random dentro do núcleo. Preferir inteiros/ponto fixo, ordem estável de coleções e regras de empate. Algoritmo e versão do gerador constam do registro. **Aceite:** Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais. | [Aleatoriedade injetável e determinismo](adr/ADR-0007-aleatoriedade-injetavel-e-determinismo.md) |
| ARQ-07 / E1 | Propor Assembly Definition com No Engine References ou biblioteca .NET e projeto de testes próprio. Adaptadores Unity, rede, armazenamento e apresentação ficam fora do núcleo. **Aceite:** Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR]. | [Núcleo independente de Unity](adr/ADR-0008-nucleo-independente-de-unity.md) |
| ARQ-08 / E1 | Propor comandos validados que geram eventos imutáveis e um redutor que atualiza o estado. Log contém comandos aceitos e eventos resolvidos, semente, versões e ordem. Checkpoint contém estado serializado e posição do log; log sozinho não é checkpoint. **Aceite:** Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4. | [Comandos, eventos e estado](adr/ADR-0009-comandos-eventos-e-estado.md) |
| ARQ-09 / E2 | Propor rewardId derivado de instanceId, encounterInstanceId, playerId e rewardDefinitionId. Registrar intenção durável antes de exibir entrega; deduplicação, atualização de inventário e marca de conclusão precisam de transação única ou journal recuperável. Não tratar marca isolada anterior como concessão final. **Aceite:** Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente. | [Recompensas idempotentes](adr/ADR-0010-recompensas-idempotentes.md) |
| ARQ-10 / E3 | Propor schema estrito antes de aceitar perfil/configuração/comando: campos obrigatórios, tipos, faixas, limites de listas/tamanho, IDs conhecidos, campos desconhecidos rejeitados na versão declarada. Verificar propriedade, revisão e permissões após validação estrutural. **Aceite:** Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário. | [Validação de entradas](adr/ADR-0011-validacao-de-entradas.md) |
| ARQ-11 / E2 | Propor armazenamento no adaptador Unity em Application.persistentDataPath. Escrever temporário no mesmo volume, validar schema/checksum, manter .bak e substituir pelo mecanismo atômico compatível com a plataforma. schemaVersion, checksum e migrações testadas fazem parte do formato. **Aceite:** Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR]. | [Persistência versionada e recuperável](adr/ADR-0012-persistencia-versionada-e-recuperavel.md) |
| ARQ-12 / E2 | Propor GUID de perfil gerado uma vez e armazenado localmente; personagem tem GUID próprio. Mapear identidade lógica a conexão transitória. Perder arquivo/backup pode perder identidade; não há conta nem nuvem no recorte proposto. GUID é identificação, não segredo de autenticação. **Aceite:** Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13. | [Identidade local persistente](adr/ADR-0013-identidade-local-persistente.md) |
| ARQ-13 / E3 | Investigar em E0/E3 suporte real de Multiplayer Services/Netcode usados: [A VERIFICAR na documentação da versão usada]. Mapear identidade estável ao GUID local e avaliar sessão/token secreto emitido pelo host ou mecanismo autenticado do SDK; não confiar no GUID enviado livremente. **Aceite:** Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio. | [Reconexão e prova de propriedade](adr/ADR-0014-reconexao-e-prova-de-propriedade.md) |
| ARQ-14 / E0 | Propor referência limpa com tag após preservar alterações do grimório em commit/branch próprios; branches curtas, integração frequente e revisão por pares. Inspecionar Assets/_Recovery, preservar conteúdo útil, removê-lo do versionamento se aplicável e ignorar artefatos recuperáveis. Criar THIRD_PARTY_NOTICES com licenças verificadas. **Aceite:** Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem. | [Linha de base e higiene do repositório](adr/ADR-0015-linha-de-base-e-higiene-do-repositorio.md) |
| ARQ-15 / E1 | Propor separar motor de nomes, arte, narrativa, mapas e definições por pacotes de dados. Catalogar origem/licença e permitir pacote original. Essa separação facilita substituição; não concede direito de distribuir conteúdo de terceiros. **Aceite:** Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador. | [Conteúdo desacoplado e substituível](adr/ADR-0016-conteudo-desacoplado-e-substituivel.md) |
| ARQ-16 / E4 | [DECIDIDO; DEC-12] Hierarquia de responsabilidades. [PROPOSTA] Validar diretor/encontro/chefe/ator com executor comum e percepção restrita; mesma suíte headless e integração sem mutação de regras pela política. | [Hierarquia da IA](adr/ADR-0019-hierarquia-de-responsabilidades-da-ia.md) |

As propostas de UI e baseline são decisões de E0; a migração/implementação se desdobra em E2 e em trabalhos de repositório explicitamente autorizados. Não se afirma UI Toolkit como padrão universal ou como única opção adequada do Unity 6; suporte específico precisa ser verificado no spike ARQ-04.

## Dados e autoria [PROPOSTA; ARQ-03/08/11/15]

[PROPOSTA; CON-06/07] DungeonReferenceManifest fixa masmorra/versão e mapeia salas, conexões, mobs e chefes aos IDs de conteúdo. Conversões para grade/turnos têm justificativa e fonte; a topologia do original não é reduzida para caber no mapa atual.

| Modelo | Conteúdo mínimo e separação |
| --- | --- |
| PlayerProfile | profileId, schemaVersion, personagens e preferências |
| CharacterProfile | characterId, identidade, aparência, classId, raceId e evolução |
| LoadoutDefinition | Função, specializationId, habilidades, talentos, equipmentIds e barra |
| AbilityDefinition / EffectDefinition | Primitivas e parâmetros de custo/alcance/recarga/efeito/ameaça |
| StatModifier / ItemDefinition / ClassDefinition | Modificadores, requisitos, combinações e referências por ID |
| DungeonDefinition | contentVersion, mapa, entradas, encounters, objetivos e recompensas |
| EncounterDefinition | Área, inimigos, percepção/alerta, reinício e dependências |
| BossDefinition | Estados/fases, transições, habilidades, sinais e exceções |
| AdventureState | Atores, recursos, objetivos, recompensas e checkpoint da instância |
| ReplayRecord | Semente/algoritmo, versões, configurações, comandos e eventos resolvidos |

**[PROPOSTA]** Escolher formato serializado estrito e versionado em ADR-0004; JSON é candidato, não decisão. ScriptableObjects podem servir à autoria Unity e ser exportados para dados sem dependência de Unity. O editor existente pode evoluir para importar/exportar e validar conteúdo, não para manter mapa codificado na UI. Um pacote original de teste deve usar o mesmo contrato.

### Comandos, eventos, checkpoint e log

**[PROPOSTA; ARQ-08]** Cada envelope contém schemaVersion, buildVersion, contentVersion/hash, sessionId, instanceId, sequence, commandId, actorId, identidade do remetente validada pelo transporte, payload e revisão esperada. Ações aceitas geram eventos imutáveis com eventId, sequence e resultados resolvidos. Aleatoriedade relevante entra no evento resolvido; informação temporal de diagnóstico não participa de hash determinístico.

O cabeçalho do registro inclui configuração, regra de ordenação, semente, algoritmo/versão de IRandom e estado inicial. Não registrar tokens de retorno. Reconstrução por eventos usa resultados gravados; ressimulação por comandos usa IRandom e versões idênticas. Esses dois modos são comparados, sem lançar dados de novo ao reaplicar evento.

Checkpoint é o estado serializado em uma sequência confirmada, com versão/checksum e posição do log. Log é sequência ordenada de comandos/eventos; não substitui snapshot nem dispensa retenção das versões de conteúdo. A retomada carrega checkpoint e aplica somente eventos posteriores, deduplicados. Histórico completo desde sempre não é requisito proposto: compactação e retenção são PARAM-10.

### Salvamento e recompensas

**[PROPOSTA; ARQ-09/11]** Adaptador Unity resolve Application.persistentDataPath; núcleo recebe armazenamento por interface. Validar temporário antes da troca final, manter .bak e oferecer restauração quando leitura falha. Checksum detecta corrupção; não autentica inventário. Versão futura é recusada de forma não destrutiva. Migração é sequencial por schemaVersion e tem fixture própria.

Intenção de recompensa durável precede exposição ao jogador. Marcar ID como concluído antes de atualizar inventário em outro arquivo pode perder a recompensa; usar registro transacional único ou journal com estado Pending/Committed recuperável. Uma repetição do mesmo rewardId retorna o mesmo resultado. Um novo replay/reinício não gera novo encounterInstanceId premiável sem regra explícita. Estados internos do journal não são estados de tarefas do tracker.

## IA de masmorra [DECIDIDO; DEC-06/12; detalhamento técnico PROPOSTA]

Hierarquia e contratos: [08-ARQUITETURA-IA.md](08-ARQUITETURA-IA.md). Diretor, encontro, mecânica de chefe e comportamento individual têm responsabilidades distintas; apenas o núcleo aplica efeitos. Fidelidade fixa por DEC-10 impede gerar população/layout diferentes para adaptar a partida.

IA significa decisão programada, verificável e executável sem rede no laboratório. Não requer modelo de linguagem, serviço pago por jogada ou aprendizado de máquina. Não implementar pipelines concorrentes antes de provar um encontro. A fatia integrada anterior ao aprofundamento está mantida por DEC-11.

| Camada [PROPOSTA] | Responsabilidade | Limite/critério |
| --- | --- | --- |
| Núcleo de regras | Resolver recursos, efeitos, ações, visão e turnos | Mesmo executor para humano/remoto/automático; IA-04 |
| Percepção e memória | Produzir observação autorizada e memória limitada | Sem onisciência; IA-05 |
| Decisão individual | Utility AI sobre ações legais | Ameaça/provocação antes de desempate por PV; IA-02 |
| Coordenação | Alertas, patrulhas, reserva de destinos e reforços previstos | Não ativar encontros indevidos; IA-03/07 |
| Chefe | Máquina de estados hierárquica com sinais e fases | Resposta legal e exceções declaradas; IA-06 |
| Diretor | Hierarquia de estados para objetivos, encontros, vitória/derrota/checkpoint | Ciclo completo sem mestre; IA-01/07 |
| Diagnóstico | Motivos de decisão, replay e simulação | Não publicar segredos ao jogador; IA-08/11, OBS-01/02 |

Fluxo: diretor ativa encontro válido; percepção restringe informação; política pontua alternativas legais; núcleo revalida e gera eventos; projeções/diretor atualizam. Pontuação considera ameaça, distância, risco e recursos com pesos de conteúdo versionados; provocação aplicável restringe o conjunto de alvos. Exceções de chefe são regras anunciadas, não efeitos escondidos de peso.

**[PROPOSTA]** Cobrir inimigo corpo a corpo, à distância e conjurador; obstáculos e ausência de alvo; perda de percepção/retorno à área; efeitos periódicos, interrupção/controle; cooperação de destinos; sinais e fases; fuga, derrota e reinício. Turno sem ação legal encerra com motivo, não com repetição indefinida.

### Fundação versus equilíbrio contínuo

**[PROPOSTA]** E4 aceita IA-01 a IA-08 e IA-11 no laboratório sintético, com contratos e watchdogs. IA-09 pertence a E5 e IA-10 a E6: calibrar conteúdo e experiência humana não reabre automaticamente a fundação. CON-03 aplica os contratos de laboratório à masmorra real. Uma regressão concreta gera correção rastreada, não uma etapa eternamente aberta.

A rede não é dependência da fundação headless. A fatia vertical valida integração mínima antes do aprofundamento E4; a integração completa IA/rede, SES-06, depende de E3 e E4 e pertence exclusivamente a E5.

## Rede, identidade e desconexão [PROPOSTA; ARQ-01/02/10/12/13]

Host executa simulação tanto no modo automático quanto humano; host e mestre não são sinônimos. Mestre remoto completo pode ser incrementado depois. GUID estável identifica, mas não prova propriedade. Investigar identidade/reconexão reais do SDK antes de escolher token próprio; compatibilidade com as versões informadas é [A VERIFICAR na documentação da versão usada].

[DECIDIDO; DEC-34/40] Perda de jogador pausa dentro do saldo inicial de 60 s por jogador por combate; retorno ou esgotamento retoma os prazos, sem renovar o saldo. Retorno exige prova de propriedade; a janela técnica do SDK ainda precisa de investigação e não é comprovada pela política de pausa. Perda do host encerra de maneira controlada; retomada parte do último checkpoint válido. Migração automática de host permanece proposta de exclusão do MVP. Validação de schema/permissão não constitui anti-cheat; perfis locais e host malicioso continuam limitações de confiança.

## Requisitos não funcionais [PROPOSTA]

| ID | Objeto | Método | Parâmetro/aceite |
| --- | --- | --- | --- |
| REQ-NF-01 | Tempo de decisão da IA | Benchmark headless com sementes e mapas de referência; medir distribuição, percentil escolhido e pior caso no equipamento especificado. | PARAM-02: [definir em E0]; aceite E4 |
| REQ-NF-02 | Latência em rede doméstica | Medir RTT e tempo entre comando e confirmação visível; emular perda/jitter e confirmar em redes domésticas distintas. | PARAM-07: [definir em E0]; aceite E6 |
| REQ-NF-03 | Plataformas e versões mínimas | Definir sistemas, arquiteturas e hardware; instalar e executar os roteiros em Mac/Windows mínimos selecionados. Não inferir mínimo pela versão do motor. | PARAM-08: [definir em E0]; aceite E6 |
| REQ-NF-04 | Tamanho de build | Medir pacote comprimido e instalação descomprimida por plataforma, com conteúdo incluído e símbolos discriminados. | PARAM-08: [definir em E0]; aceite E6 |
| REQ-NF-05 | Taxa de quadros e estabilidade visual | Capturar tempos de quadro e percentil escolhido em lobby e combate com cena representativa, resolução e escala definidas. | PARAM-08: [definir em E0]; aceite E6 |

Nenhum sistema mínimo, tamanho, latência, FPS ou prazo de IA está fixado. Engenharia da área propõe valores por benchmark inicial, idealizador aprova o nível de experiência em E0 e o tracker registra evidência. Sem fixação, o critério fica bloqueado, não automaticamente aceito.

## Observabilidade, localização e acessibilidade [PROPOSTA]

- **OBS-01:** registros estruturados candidatos JSON Lines, níveis Debug/Info/Warning/Error, IDs de correlação e código de motivo, versões e sequência. Formato final e retenção definidos em E0. Evitar dados pessoais e credenciais.
- **OBS-02:** métricas de início/conclusão, desconexão/reconexão e falhas de permissão; logs de desenvolvimento não aparecem na visão do jogador. Dados completos da simulação ficam restritos ao ambiente de diagnóstico.
- **OBS-03:** formulário de playtest ligado a código/conteúdo, sessão, função e incidente. Coleta não pressupõe telemetria externa ou consentimento para enviar dados a terceiros.
- **LOC-01/02:** textos novos externalizados, PT-BR Must, EN Could e [PROPOSTA]. IDs de código não são rótulos de UI. Testar fallback/pseudolocalização.
- **ACC-01/02:** fonte ajustável, foco, contraste mensurável, sinais por forma/ícone/texto além da cor, Must [PROPOSTA]. Valores e critérios são PARAM-09 [definir em E0]; não inventar conformidade com padrão de acessibilidade.

## Referências e implantação

O modelo de habilidades considera padrões de sistemas de habilidades orientados a dados, inclusive Gameplay Ability System como referência de design, sem copiar API nem afirmar implementação compatível. Documentação técnica das versões, licenças, suporte de plataformas/SDK e práticas de UI específicas: [A VERIFICAR]. Nenhuma implementação de CI, assembly, migração, reconexão, eventos ou nova UI é declarada existente. ADRs trazem alternativas, consequências e condição de revisão.

## Contrato de combate e agendador

**[DECIDIDO]** Semântica de jogo no [documento 09](09-CONTRATO-COMBATE-E1.md). **[PROPOSTA TÉCNICA]** Separar TurnScheduler (fila estável, blocos por rodada, elegibilidade e ator ativo), ResourceState, PendingCast e CombatClock (relógio real injetável), todos sem depender da tela. Estes nomes não indicam tipos implementados. Estado autoritativo registra ordem sorteada, desempates, atores que já jogaram, preparação, saldos de pausa e configurações. Projeção ao cliente filtra atores ocultos.

Clock de decisão e relógio ficcional são distintos; ação extra, animação, troca de ordem e reconexão não concedem regeneração/recarga adicional. Comandos rejeitados não alteram recursos. Início válido e gasto devem formar transição atômica; cancelamento posterior segue contrato sem reembolso. Autoridade resolve expiração e deduplica comandos. Fronteira do prazo, simultaneidade de efeitos e snapshots de pausa são PEND-04/07, não comportamento já aprovado por inferência.

Antes de implementar o agendador definitivo, especificar as transições ainda abertas no documento 10. Seed/IRandom e eventos resolvidos preservam replay com acaso; não se adota combate sem acaso por sugestão externa.

---

<!-- fonte: 03-ROADMAP.md -->

# RPGzin | Roadmap e rastreabilidade

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Leitura e governança

**[DECIDIDO]** Os pilares DEC-01 a DEC-12 estão no GDD. Turnos, fidelidade estrutural, fatia integrada e direção hierárquica estão definidos. **[PROPOSTA]** Detalhes técnicos e critérios de implementação abaixo continuam sujeitos à especificação e validação. Requisito decidido não significa implementação concluída. Nenhum requisito novo tem evidência de execução aceita.

O roadmap não contém status vivo. O estado por item fica exclusivamente no [TRACKER-MODELO.md](TRACKER-MODELO.md) ou na ferramenta escolhida que o substitua. Na matriz, a coluna de estado é um apontador ao tracker, não um estado adicional.

## Estágios e dependências [PROPOSTA]

| Etapa | Entrega | Depende de | Faixa relativa |
| --- | --- | --- | --- |
| E0 | Alinhamento e pré-requisitos | Revisão do idealizador/equipe | P [estimativa inicial, não compromisso] |
| E1 | Regras e catálogo inicial | E0 | G [estimativa inicial, não compromisso] |
| E2 | Perfil e preparação | Contratos de E1; decisão de UI ARQ-04 em E0 | G [estimativa inicial, não compromisso] |
| E3 | Sessão, papéis e grupo | Contratos de E1 e identidade mínima E2 | G [estimativa inicial, não compromisso] |
| VS | Fatia vertical (Vertical Slice) | E1 mínimo + E2 mínimo + E3-A | M [estimativa inicial, não compromisso] |
| E4 | Fundação da IA de masmorra | E1 + configurações mínimas E2; aprofundamento após VS | GG [estimativa inicial, não compromisso] |
| E5 | Primeira masmorra pronta e integração | Contratos E1/E2 + E3 + fundação E4 | G [estimativa inicial, não compromisso] |
| E6 | MVP integrado e validação | E2, E3, E4 e E5 aceitos | G [estimativa inicial, não compromisso] |
| E7 | Classic ampliado | MVP aceito | GG [estimativa inicial, não compromisso] |
| E8 | Expansões e opcionais | Estabilidade e demanda após base Classic | GG [estimativa inicial, não compromisso] |

P/M/G/GG são estimativas iniciais para discussão, sem conversão em dias. Dividir GG em subentregas antes de iniciar; esforço/risco não é porcentagem concluída. E0 não está concluído por existir documentação.

### Fronteiras entre entregas

**[PROPOSTA]** E1 verifica elegibilidade e efeitos por dados no núcleo. E2 verifica gravação/carregamento e interface; usa REG-01 como dependência, não o contabiliza outra vez. E3 verifica transporte, papel, capacidade e reconexão. VS verifica composição desses módulos com IA simples. E4 aceita a fundação de decisão e condução no laboratório sem dependência da rede completa. E5 verifica autoria real e integração aprofundada IA/rede. E6 verifica a jornada final, não soma novamente os testes unitários como novas funcionalidades.

[DECIDIDO; DEC-11] A manutenção de VS antes do aprofundamento E4 introduz dependência do adaptador mínimo E3-A, não da conclusão de E3. A fundação do núcleo pode ser construída em paralelo à rede; o marco impede aprofundar toda a IA sem provar integração mínima. Essa distinção evita tanto acoplamento ao SDK quanto uma integração tardia.

### Pré-requisitos de repositório em E0 [PROPOSTA; E0-02, ARQ-14, CI-01]

- Preservar trabalho do grimório em commit/branch própria antes de escolher referência limpa e tag (nome de exemplo: baseline-0.1; nome real [definir]).
- Preferir branches curtas e integração frequente com revisão por pares.
- Inspecionar Assets/_Recovery; salvar o que for útil e propor ignorar/remover artefatos de recuperação. Não apagar trabalho desconhecido.
- Preparar THIRD_PARTY_NOTICES para SRD 5.2.1 com atribuição aplicável, Bitter com licença real [A VERIFICAR], demais fontes/assets e pacotes Unity com termos [A VERIFICAR]. Licença de pacote não se presume por ser Unity.
- Definir CI de núcleo/testes e build de projeto Mac/Windows em commit/PR; runners, licença de editor e ferramenta [A DEFINIR]. Verificar execução real em plataformas separadamente da compilação.

[PROPOSTA] Referência de produto, permissões para mudanças de infraestrutura e preservação de trabalho são pré-condições do fluxo de E0.

## Parâmetros sem números inventados [PROPOSTA]

| ID | O que fixar | Método e responsável | Quando | Consumidores |
| --- | --- | --- | --- | --- |
| PARAM-01 | Amostra de simulação | Regras/IA propõe N sementes, composições, mapas e casos adversos; equipe aprova matriz antes de rodar. N não preenchido. | E0 | IA-01/03/09 |
| PARAM-02 | Decisão da IA | Regras/IA mede baseline no equipamento de referência; escolhe percentil, orçamento por decisão e limite de watchdog com idealizador. | E0 | IA-03/11, REQ-NF-01 |
| PARAM-03 | Terminação e fallback | Regras/IA define teto de operações, turnos sem progresso e tentativas; separa espera legítima de travamento, com fixture para cada caso. | E0 | IA-03/04 |
| PARAM-04 | Equilíbrio e duração | Design e playtest definem dificuldade, composição, política de recursos e faixas de duração/resultado; rever apenas por decisão registrada, nunca para esconder falha. | E0; instanciar cenário em E5 | REG-04, IA-09 |
| PARAM-05 | Playtest | Playtest e idealizador escolhem amostra, diversidade, questionário e escala antes da coleta; manter ao menos duas rodadas da v1. | E0 | IA-10, OBS-03 |
| PARAM-06 | Reconexão | Pausa de UX aprovada: 60 s por jogador por combate, saldo não renovável; rede/persistência verifica suporte SDK, janela técnica e prova de propriedade sem confundir com essa tolerância. | E0; verificar SDK em E3 | SES-04/05, ARQ-13 |
| PARAM-07 | Rede e entrada | Rede define redes-alvo, RTT/jitter/perda, confirmação visível, tamanho e limites de envelopes/listas, faixa N e custos Relay. | E0 | SES-02, ARQ-10, REQ-NF-02 |
| PARAM-08 | Plataformas/build/renderização | Interface/engenharia mede builds e quadros; escolhe SO/arquiteturas/hardware, resolução, percentis, limites de tamanho e FPS com idealizador. | E0 | REQ-NF-03/04/05 |
| PARAM-09 | Legibilidade/acessibilidade | Interface/arte e playtest escolhem contraste, intervalo de fontes, escala e casos de foco com referência registrada; medir e testar sem cor. | E0 | ACC-01/02 |
| PARAM-10 | Observabilidade e retenção | Engenharia e idealizador definem schema, exportação local, retenção, nível padrão e tratamento de dados pessoais/ocultos. | E0 | OBS-01/02/03, ARQ-08 |

Todo valor acima está **[definir em E0]**. Onde uma instância depende do conteúdo de E5, E0 fixa método, responsável, limites e seleção de amostra; E5 instancia o roteiro sem retroajustar o limite para aprovar o resultado.

## Critérios canônicos e métodos

Cada ID abaixo é requisito e critério de aceite correspondente; decomposições futuras usam sufixos sem perder o vínculo. Arquitetura tem justificativa no TDD/ADR, mas aceite formal só nesta lista. Evidências são ligadas por ID no tracker.

### E0 — Alinhamento e pré-requisitos

**[PROPOSTA] Objetivo:** Fechar recorte e parâmetros, escolher referência de produto, registrar decisões, responsáveis e infraestrutura de validação.

#### E0-01 [PROPOSTA]

**Enunciado verificável:** Registrar recorte de conteúdo, tamanho do grupo, modo de combate, facções e papel do mestre, distinguindo decisões de propostas.

**Método:** Revisão documental. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Idealizador e equipe decidem em E0; nenhuma lacuna estrutural pode ser tratada como aprovada.

#### E0-02 [PROPOSTA]

**Enunciado verificável:** Identificar uma referência limpa, uma tag e roteiro reproduzível da base, preservando trabalho existente.

**Método:** Inspeção + execução manual. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Equipe de engenharia registra commit/tag, build e resultados; operações Git dependem de autorização específica.

#### E0-03 [PROPOSTA]

**Enunciado verificável:** Registrar parâmetros de aceite e equipamento de referência antes de medir resultados.

**Método:** Revisão documental. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Responsáveis e idealizador fixam em E0 os parâmetros PARAM-01 a PARAM-10, ou registram um bloqueio; nenhum limite presumido.

#### ARQ-04 [PROPOSTA]

**Enunciado verificável:** Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2.

**Método:** Spike comparativo + revisão. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-14 [PROPOSTA]

**Enunciado verificável:** Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem.

**Método:** Inspeção documental + inspeção Git. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### CI-01 [PROPOSTA]

**Enunciado verificável:** Definir pipeline de núcleo, testes e builds Mac/Windows por commit/PR, com revisão antes de integração.

**Método:** Revisão de configuração + execução futura. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Ferramentas, runners, licenças e artefatos [A DEFINIR]; logs e execução real registrados antes de alegar CI operacional.

#### CON-06 [PROPOSTA]

**Enunciado verificável:** Fixar a masmorra e a versão/patch de referência, com fontes para topologia, população e chefes.

**Método:** Revisão de referência e inventário. **Estágio de aceite:** E0.

**Medição, limite e responsável:** Cavernas Ígneas Vanilla já escolhida (DEC-22); conteúdo e regras fixam patch/fontes e registram manifesto. Referências faltantes ficam [A VERIFICAR]; E0 não encerra com a escolha em branco.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E1 — Regras e catálogo inicial

**[PROPOSTA] Objetivo:** Definir turno, efeitos, ameaça, percepção e contratos de dados/eventos. Provar funções e configurações no núcleo; não salvar nem manipular widgets.

#### REG-01 [PROPOSTA]

**Enunciado verificável:** Aceitar configurações compatíveis e rejeitar incompatíveis de raça, classe, função, habilidades e equipamentos no núcleo.

**Método:** Teste unitário. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Cobrir tabela de combinações aprovada em E0, incluindo guerreiro DPS/tanque; zero combinações inválidas aceitas na suíte.

#### REG-02 [PROPOSTA]

**Enunciado verificável:** Resolver ação, recurso, recarga, efeito periódico, distância e visão conforme convenção documentada.

**Método:** Teste unitário. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Casos de fronteira de início/fim de turno, duração e alcance enumerados pelo responsável de regras em E1; zero divergências com o contrato.

#### REG-03 [PROPOSTA]

**Enunciado verificável:** Resolver ameaça de dano/cura, provocação, expiração, interrupções, controle e imunidades por regras explícitas.

**Método:** Teste unitário. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Tabela de resultados esperados aprovada por regras em E1; pesos, durações e exceções constam dos dados versionados.

#### REG-04 [PROPOSTA]

**Enunciado verificável:** Demonstrar efeitos distintos de proteção, cura e dano no encontro de laboratório.

**Método:** Simulação controlada. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Comparar scripts com/sem uso de cada função, dano recebido, recuperação, recursos e conclusão; equipe fixa cenário e faixas em E0/E1 antes da medição. Não exigir identidade de DPS.

#### REG-05 [PROPOSTA]

**Enunciado verificável:** Impedir mudança de ficha ativa por alteração do arquivo local após início da aventura.

**Método:** Teste unitário + integração. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Mutar configuração enviada e arquivo local; estado autoritativo conserva a configuração validada, salvo comando explicitamente permitido.

#### ARQ-03 [PROPOSTA]

**Enunciado verificável:** Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste.

**Método:** Teste de extensão por dados. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-06 [PROPOSTA]

**Enunciado verificável:** Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais.

**Método:** Análise estática + replay multiplataforma. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-07 [PROPOSTA]

**Enunciado verificável:** Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR].

**Método:** Build CLI + CI. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-08 [PROPOSTA]

**Enunciado verificável:** Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4.

**Método:** Integração de replay/checkpoint. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-15 [PROPOSTA]

**Enunciado verificável:** Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador.

**Método:** Integração de substituição de conteúdo. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### OBS-01 [PROPOSTA]

**Enunciado verificável:** Registrar logs estruturados com nível, versão, sequence, sessionId, encounterInstanceId, actorId e código de decisão/erro.

**Método:** Teste de contrato + inspeção. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Schema e política de retenção PARAM-10 definidos em E0; sem segredos, tokens ou perfil completo nos logs.

#### REG-06 [PROPOSTA]

**Enunciado verificável:** Resolver iniciativa estável, desempates, blocos por rodada, seleção elegível e entrada tardia conforme contrato 09.

**Método:** Teste unitário + simulação de turnos. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Cobrir ordem interna, adiamento limitado ao bloco, uma ativação regular por rodada, morte sem fusão imediata e entrada só na próxima rodada; zero ativações indevidas. Responsável de implementação/aceite: [definir antes de iniciar].

#### REG-07 [PROPOSTA]

**Enunciado verificável:** Resolver mana, preparação e totens segundo os relógios e cancelamentos aprovados.

**Método:** Teste unitário + replay. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Cobrir início válido/gasto único, Constituição, movimento voluntário/forçado, alvo inválido sem reembolso, ação principal nova preservada, substituição por elemento e ausência de avanço em ações extras; fechar PEND-03/04 antes do aceite. Responsável de implementação/aceite: [definir antes de iniciar].

#### REG-08 [PROPOSTA]

**Enunciado verificável:** Resolver morte a zero PV e contrato de wipe/checkpoint sem cura comum ressuscitar nem recompensa duplicada.

**Método:** Teste unitário + simulação de derrota. **Estágio de aceite:** E1.

**Medição, limite e responsável:** Concluir PEND-06; cenário com encontro concluído e outro inacabado preserva/reinicia corretamente; recompensa aplicada uma única vez, inclusive ao repetir eventos. Responsável de implementação/aceite: [definir antes de iniciar].

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E2 — Perfil e preparação

**[PROPOSTA] Objetivo:** Implementar persistência e interface de identidade/configuração. Provar salvar/carregar e trocar função pela tela; não repetir o aceite da regra de elegibilidade REG-01.

#### PER-01 [PROPOSTA]

**Enunciado verificável:** Salvar e recarregar identidade, aparência, evolução, inventário e configurações do personagem.

**Método:** Integração de persistência. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Comparação de campos persistentes antes/depois de fechar e reabrir o processo; nenhuma perda ou troca de identidade na suíte.

#### PER-02 [PROPOSTA]

**Enunciado verificável:** Trocar DPS/tanque pela interface de preparação, carregar configuração salva e reorganizar a barra.

**Método:** Teste manual + integração. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Mesmo GUID de personagem antes/depois; habilidades/equipamento configurados são preservados após reinício; regra de compatibilidade pertence a REG-01.

#### PER-03 [PROPOSTA]

**Enunciado verificável:** Cancelar prontidão ao mudar configuração e impedir início com ficha inválida.

**Método:** Integração de interface. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Exercitar cada campo editável e mudança concorrente; versão confirmada coincide com a configuração iniciada.

#### PER-04 [PROPOSTA]

**Enunciado verificável:** Informar itens/habilidades ausentes e apresentar o conjunto básico proposto somente se autorizado no escopo.

**Método:** Teste manual + integração. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Conferir requisitos e origem dos itens; zero concessões implícitas por selecionar função. Catálogo básico: [definir em E0].

#### ARQ-09 [PROPOSTA]

**Enunciado verificável:** Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente.

**Método:** Injeção de falha + repetição. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-11 [PROPOSTA]

**Enunciado verificável:** Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR].

**Método:** Falha de I/O + migração + teste manual. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-12 [PROPOSTA]

**Enunciado verificável:** Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13.

**Método:** Integração de persistência. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### LOC-01 [PROPOSTA]

**Enunciado verificável:** Externalizar todos os textos novos de UI em chaves de localização e separar IDs de conteúdo dos rótulos.

**Método:** Análise estática + teste de fallback. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Nenhuma string nova de produto fixa em widget/regra; exceções técnicas e diagnósticas inventariadas.

#### LOC-02 [PROPOSTA]

**Enunciado verificável:** Disponibilizar textos PT-BR do recorte e avaliar EN como alvo opcional.

**Método:** Teste manual + pseudolocalização. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Cobrir chaves da fatia UI, fallback e expansão de texto; EN só é aceite se incluído no escopo aprovado.

#### ACC-01 [PROPOSTA]

**Enunciado verificável:** Permitir tamanho de fonte ajustável, foco perceptível e contraste legível.

**Método:** Teste manual + medição. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Escala/contraste PARAM-09 fixados em E0 com referência apropriada e equipamento-alvo; sem limite presumido.

#### ACC-02 [PROPOSTA]

**Enunciado verificável:** Expressar sinais de combate por texto/forma/ícone além de cor.

**Método:** Teste manual sem cor. **Estágio de aceite:** E2.

**Medição, limite e responsável:** Roteiro distingue alcance, ameaça e perigo sem depender exclusivamente de cor.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E3 — Sessão, papéis e grupo

**[PROPOSTA] Objetivo:** Separar autoridade e papéis; validar capacidade, propriedade, schema e reconexão. E3-A fornece rede mínima para a fatia; restante amplia robustez/grupo-alvo.

#### SES-01 [PROPOSTA]

**Enunciado verificável:** Hospedar como jogador sem acesso aos comandos de mestre; impedir controle do personagem de outro cliente.

**Método:** Integração/rede. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Matriz de papel, propriedade e comando; zero comandos indevidos aceitos. Inclui interface do host e envio direto de comando.

#### SES-02 [PROPOSTA]

**Enunciado verificável:** Propagar a capacidade configurada ao núcleo, lobby, entradas, aprovação de conexões e Relay.

**Método:** Integração com adaptador + teste real. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Variar N em faixa suportada [definir em E0], testar N e excedente; repetir com serviço real após verificar limites.

#### SES-03 [PROPOSTA]

**Enunciado verificável:** Publicar somente visão e informações permitidas por papel, inclusive para a interface do host-jogador.

**Método:** Integração/rede. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Inspecionar snapshots de preparação e aventura; zero campos ocultos indevidos nas respostas testadas; sem promessa contra inspeção da memória do host.

#### SES-04 [PROPOSTA]

**Enunciado verificável:** Concluir investigação de reconexão da versão usada e validar recuperação do mesmo personagem sem apropriação por outro cliente.

**Método:** Investigação documental + integração/rede. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Documentar suporte real e credencial de retorno; janela [definir em E0]. GUID declarado sozinho não autentica propriedade.

#### SES-05 [PROPOSTA]

**Enunciado verificável:** Tratar perda de cliente/host com mensagem clara, pausa/retorno conforme política e abertura do checkpoint quando disponível.

**Método:** Injeção de falha + teste manual. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Roteiro de desconexão em preparação, combate e recompensa; política fixada em E0. Encerramento seguro não implica migração de host.

#### ARQ-01 [PROPOSTA]

**Enunciado verificável:** SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional.

**Método:** Integração de permissões. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-02 [PROPOSTA]

**Enunciado verificável:** Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores.

**Método:** Teste parametrizado + serviço real. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-10 [PROPOSTA]

**Enunciado verificável:** Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário.

**Método:** Teste de entradas malformadas. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### ARQ-13 [PROPOSTA]

**Enunciado verificável:** Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio.

**Método:** Investigação + teste de reconexão adversarial. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### OBS-02 [PROPOSTA]

**Enunciado verificável:** Restringir logs/snapshots da interface por papel e emitir métricas de sessão e reconexão.

**Método:** Integração de filtragem. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Nenhuma informação oculta de desenvolvimento aparece na interface do jogador; inspeção com papéis diferentes.

#### SES-07 [PROPOSTA]

**Enunciado verificável:** Aplicar escolha confirmada, prazos, pausa limitada e projeção da iniciativa sem vantagem por duplicação de comandos ou vazamento de ocultos.

**Método:** Integração/rede + relógio simulado. **Estágio de aceite:** E3.

**Medição, limite e responsável:** Cobrir 10/60/60 s configuráveis, aceite/fallback, execução fora do prazo, pausa de animações, desconexões repetidas/sobrepostas e autenticação de retorno. Mestre usa mesmos prazos; máquina orçamento separado. Fechar PEND-05/07 antes do aceite. Responsável de implementação/aceite: [definir antes de iniciar].

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### VS — Fatia vertical (Vertical Slice)

**[PROPOSTA] Objetivo:** Um encontro pequeno, três personagens, um personagem salvo, IA simples, UI mínima, rede e dois modos. Aceite de integração, sem duplicar entregas dos módulos.

#### VS-01 [PROPOSTA]

**Enunciado verificável:** Executar um encontro pequeno em rede com três personagens, UI mínima e ambos os modos de condução.

**Método:** Integração/rede + teste manual. **Estágio de aceite:** VS.

**Medição, limite e responsável:** Mesmo encontro concluído com mestre e com IA simples; cenário e sequência registrados; sem ferramentas de mestre no automático.

#### VS-02 [PROPOSTA]

**Enunciado verificável:** Persistir pelo menos um personagem e reutilizá-lo na sessão em rede da fatia vertical.

**Método:** Integração ponta a ponta. **Estágio de aceite:** VS.

**Medição, limite e responsável:** Fechar/reabrir o jogo, carregar personagem e entrar; resultado comprova composição dos módulos, sem recontar PER-01.

#### VS-03 [PROPOSTA]

**Enunciado verificável:** Registrar problemas de integração e revisar a decisão de aprofundar a IA.

**Método:** Revisão de marco. **Estágio de aceite:** VS.

**Medição, limite e responsável:** Equipe aceita roteiro e evidências VS-01/02; bloqueios de integração resolvidos ou excluídos por decisão explícita antes do aprofundamento.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E4 — Fundação da IA de masmorra

**[PROPOSTA] Objetivo:** Percepção/contratos, ameaça e inimigos, coordenação, chefes, diretor, checkpoints lógicos e laboratório. Não depende da conclusão de E3.

**[DECIDIDO; DEC-06]** Estágio exclusivo e central de IA. **[PROPOSTA]** Subentregas E4-A percepção; E4-B ameaça/inimigos; E4-C coordenação; E4-D chefes; E4-E diretor/derrota/checkpoint; E4-F laboratório/replay/performance. Aceitar fundação por IA-01 a IA-08, IA-11 e ARQ-05. IA-09/10 não bloqueiam a saída de E4; pertencem ao equilíbrio do conteúdo real E5/E6. Laboratório sintético não equivale à masmorra pronta.

#### IA-01 [PROPOSTA]

**Enunciado verificável:** Conduzir a masmorra sintética de teste do início ao fim sem mestre, incluindo iniciativa, objetivos e encerramento.

**Método:** Simulação headless. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Execuções com comandos exclusivamente de personagens; cenários e sementes PARAM-01; zero comandos humanos de mestre e zero bloqueios.

#### IA-02 [PROPOSTA]

**Enunciado verificável:** Selecionar alvos conforme ameaça/provocação, expiração e exceções declaradas.

**Método:** Teste unitário + simulação. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Comparar decisões aos oráculos REG-03; zero desvios na suíte. Empates têm regra estável documentada.

#### IA-03 [PROPOSTA]

**Enunciado verificável:** Evitar travessia de obstáculos, loops e paralisação por falta de alvo/caminho.

**Método:** Simulação adversarial + watchdog. **Estágio de aceite:** E4.

**Medição, limite e responsável:** N sementes PARAM-01; zero travamentos e zero passos ilegais; limites de operações/decisão PARAM-02/03 fixados em E0, antes de rodar.

#### IA-04 [PROPOSTA]

**Enunciado verificável:** Submeter ações da IA ao executor comum e aplicar alternativa segura quando rejeitadas.

**Método:** Teste unitário + injeção de ação inválida. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Matriz de motivos de rejeição; zero ações inválidas aplicadas e nenhum retry infinito; limite de tentativas PARAM-03.

#### IA-05 [PROPOSTA]

**Enunciado verificável:** Restringir decisão à percepção/memória autorizada, sem ler intenção não confirmada ou informação oculta indevida.

**Método:** Teste de invariância + simulação. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Alterar dados ocultos mantendo percepção idêntica; decisão idêntica, salvo exceção explícita e anunciada.

#### IA-06 [PROPOSTA]

**Enunciado verificável:** Executar fases de chefe, interrupções e sinais com oportunidade legal de reação.

**Método:** Teste unitário + simulação roteirizada. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Cada sinal tem pelo menos uma resposta legal antes da resolução no roteiro de referência; casos de controle, transição e derrota constam do contrato.

#### IA-07 [PROPOSTA]

**Enunciado verificável:** Resolver fuga, derrota e reinício sem duplicar atores, objetivos, recompensas ou progresso.

**Método:** Integração do núcleo + repetição de eventos. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Comparar IDs e totais após sequências repetidas; zero duplicatas e zero perdas; usa o mecanismo ARQ-09 já verificado em E2.

#### IA-08 [PROPOSTA]

**Enunciado verificável:** Reproduzir eventos com versão, configuração, conteúdo, semente e comandos idênticos.

**Método:** Replay determinístico Mac/Windows. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Hashes canônicos dos eventos iguais entre as duas plataformas; sem timestamps/IDs aleatórios não normalizados no cálculo.

#### IA-11 [PROPOSTA]

**Enunciado verificável:** Medir orçamento de tempo de decisão no equipamento de referência.

**Método:** Benchmark headless. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Registrar distribuição e percentil escolhido, pior caso e limite PARAM-02. Responsável de IA e idealizador fixam equipamento/meta em E0; sem valor presumido.

#### ARQ-05 [PROPOSTA]

**Enunciado verificável:** IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente.

**Método:** Teste unitário + simulação. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Responsável de arquitetura e área executam no estágio indicado; parâmetros referenciados são fechados em E0.

#### REQ-NF-01 [PROPOSTA]

**Enunciado verificável:** Tempo de decisão da IA

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Benchmark headless com sementes e mapas de referência; medir distribuição, percentil escolhido e pior caso no equipamento especificado. Limite e equipamento PARAM-02: [definir em E0] por engenharia e idealizador.

#### ARQ-16 [PROPOSTA]

**Enunciado verificável:** Implementar responsabilidades distintas de diretor, encontro, chefe e ator sobre um executor autoritativo comum.

**Método:** Teste unitário + simulação headless + integração. **Estágio de aceite:** E4.

**Medição, limite e responsável:** Injetar observação, eventos e comandos em cada módulo; política não altera HP/posição/objetivos diretamente, percepção não vaza segredos e execução não depende da UI. Oráculos IA-01/04/05/06/08 e orçamento PARAM-02/03.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E5 — Primeira masmorra pronta e integração

**[PROPOSTA] Objetivo:** Criar mapa, objetivos, inimigos, chefes, recompensas e checkpoints; integrar IA/rede em SES-06; revalidar contratos no conteúdo real e medir equilíbrio.

**[DECIDIDO; DEC-10]** E5 visa a masmorra completa, com estrutura, mobs e chefes da referência escolhida. **[DECIDIDO; DEC-22]** Cavernas Ígneas Vanilla é a primeira masmorra. Patch/fontes e manifesto são CON-06 em E0. A entrega pode ser incremental, mas dois chefes não limitam o aceite final. Fidelidade e condução fixa são CON-07/08; sinais e equilíbrio, CON-03/IA-09.

#### IA-09 [PROPOSTA]

**Enunciado verificável:** Avaliar equilíbrio da masmorra real em composições suportadas e situações adversas.

**Método:** Simulação headless do conteúdo real. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Matriz de composições, N sementes, duração, recursos, vitórias e causas de derrota PARAM-01/04. Engenharia e design fixam parâmetros em E0 e conteúdo em E5, sem ajustar limites após ver resultados.

#### CON-01 [PROPOSTA]

**Enunciado verificável:** Carregar masmorra versionada por dados com entradas, caminhos, encontros, objetivos e recompensas válidos.

**Método:** Validador + integração de conteúdo. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Zero referências quebradas; validação de conectividade e sequência em todos os pontos obrigatórios; incompatibilidades geram erro legível.

#### CON-02 [PROPOSTA]

**Enunciado verificável:** Concluir a masmorra real nos dois modos com objetivos e chefes aprovados no recorte.

**Método:** Integração + teste manual. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Roteiros completos nos dois modos, sem edição corretiva e com todos os chefes, mobs e caminhos da referência definida em CON-06/07. IA de laboratório ou trecho parcial não substitui este teste.

#### CON-03 [PROPOSTA]

**Enunciado verificável:** Revalidar na masmorra real os contratos aceitos em IA-01 a IA-08 e IA-11.

**Método:** Regressão de conteúdo + benchmark. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Mesmos oráculos sobre obstáculos, percepção, fases, derrota e replay; orçamento de decisão também no conteúdo real. Aceite novo é da aplicação do conteúdo, não recontagem da fundação.

#### SES-06 [PROPOSTA]

**Enunciado verificável:** Integrar diretor e políticas de IA aprofundadas ao transporte real, mantendo papéis e projeções filtradas.

**Método:** Integração/rede. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Depende de E3 e fundação E4; clientes não executam simulações autoritativas concorrentes, modo automático progride sem UI de mestre. Não compõe aceite headless E4.

#### CON-07 [PROPOSTA]

**Enunciado verificável:** Cobrir a estrutura, mobs e chefes da referência completa, com cada adaptação de representação/combate documentada.

**Método:** Comparação de grafo/manifesto + teste manual e integração. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Confrontar elementos esperados/implementados por ID e conexão; nenhuma sala, grupo ou chefe previsto pode ser omitido/substituído sem decisão registrada. Medir cobertura contra manifesto CON-06; não inventar quantidades.

#### CON-08 [PROPOSTA]

**Enunciado verificável:** Preservar população, chefes e estrutura da referência durante a condução automática.

**Método:** Simulação + auditoria de eventos. **Estágio de aceite:** E5.

**Medição, limite e responsável:** Executar sequências diversas de jogadores com manifesto fixo; nenhum spawn/substituição/alteração de layout novo fora de regra documentada. Variação original documentada não é variação adaptativa nova; amostra PARAM-01 definida em E0.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E6 — MVP integrado e validação

**[PROPOSTA] Objetivo:** Sessão real, progressão entre sessões, retomada, textos essenciais, Mac/Windows e redes distintas; playtest e correções impeditivas.

**[PROPOSTA]** Incluir orientações de funções e textos essenciais do grimório; corrigir falhas impeditivas segundo definição em E0. Um protótipo local sem mestre não é o MVP integrado.

#### IA-10 [PROPOSTA]

**Enunciado verificável:** Avaliar clareza, justiça e diversão em playtest humano e revisar problemas encontrados.

**Método:** Playtest estruturado. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Ao menos duas rodadas, preservando o mínimo da v1; amostra, perfis e escala PARAM-05 definidos em E0, após cada rodada plano de correções. Sem usar média como prova universal de diversão.

#### MVP-01 [PROPOSTA]

**Enunciado verificável:** Concluir sessão do grupo-alvo sem mestre e repetir roteiro no modo com mestre.

**Método:** Playtest + integração/rede. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Capacidade escolhida em E0; todos entram, concluem e saem sem ferramenta de desenvolvimento; zero falhas impeditivas no roteiro de aceite.

#### MVP-02 [PROPOSTA]

**Enunciado verificável:** Receber recompensas, salvar e reutilizar personagens em uma nova sessão após encerrar o jogo.

**Método:** Integração ponta a ponta. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Confrontar IDs e inventário entre sessões, incluindo retorno do checkpoint e eventos repetidos; testa integração, não refaz o aceite unitário ARQ-09.

#### MVP-03 [PROPOSTA]

**Enunciado verificável:** Executar builds reais Mac e Windows em redes domésticas distintas.

**Método:** Teste manual + integração/rede. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Resultados por versão, sistema, equipamento e cenário; atender REQ-NF-01 a 05; gerar binário não comprova execução.

#### MVP-04 [PROPOSTA]

**Enunciado verificável:** Distribuir uma candidata de teste com documentação, instruções e limitações conhecidas.

**Método:** Revisão de release. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Sem falhas impeditivas conforme definição fixada em E0; licenças e riscos de distribuição revisados; nenhuma publicação automática autorizada.

#### OBS-03 [PROPOSTA]

**Enunciado verificável:** Vincular playtest estruturado, incidentes e métricas às versões de código/conteúdo.

**Método:** Revisão de evidências. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Formulários PARAM-05 e IDs de sessão permitem investigar cada ocorrência; informação pessoal minimizada.

#### REQ-NF-02 [PROPOSTA]

**Enunciado verificável:** Latência em rede doméstica

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Medir RTT e tempo entre comando e confirmação visível; emular perda/jitter e confirmar em redes domésticas distintas. Limite e equipamento PARAM-07: [definir em E0] por engenharia e idealizador.

#### REQ-NF-03 [PROPOSTA]

**Enunciado verificável:** Plataformas e versões mínimas

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Definir sistemas, arquiteturas e hardware; instalar e executar os roteiros em Mac/Windows mínimos selecionados. Não inferir mínimo pela versão do motor. Limite e equipamento PARAM-08: [definir em E0] por engenharia e idealizador.

#### REQ-NF-04 [PROPOSTA]

**Enunciado verificável:** Tamanho de build

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Medir pacote comprimido e instalação descomprimida por plataforma, com conteúdo incluído e símbolos discriminados. Limite e equipamento PARAM-08: [definir em E0] por engenharia e idealizador.

#### REQ-NF-05 [PROPOSTA]

**Enunciado verificável:** Taxa de quadros e estabilidade visual

**Método:** Benchmark + teste em plataforma real. **Estágio de aceite:** E6.

**Medição, limite e responsável:** Capturar tempos de quadro e percentil escolhido em lobby e combate com cena representativa, resolução e escala definidas. Limite e equipamento PARAM-08: [definir em E0] por engenharia e idealizador.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E7 — Classic ampliado

**[PROPOSTA] Objetivo:** Pacotes incrementais de raças, classes, árvores, masmorras e itens. Ajudantes, invocações, furtividade e formas entram com testes próprios; totens mínimos do xamã já fazem parte do recorte E1/VS.

#### CON-04 [PROPOSTA]

**Enunciado verificável:** Aceitar cada pacote Classic com regras, salvamentos e suporte nos dois modos.

**Método:** Regressão + playtest por pacote. **Estágio de aceite:** E7.

**Medição, limite e responsável:** Catálogo versionado, migração testada e nenhuma dependência de expansão para conteúdo Vanilla; casos específicos por classe registrados.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

### E8 — Expansões e opcionais

**[PROPOSTA] Objetivo:** Pacotes de expansões e avaliação de profissões, desafios e autoria; DEC-08/BASE-01 para base explorável. Rever escopo se houver antecipação.

#### CON-05 [PROPOSTA]

**Enunciado verificável:** Avaliar cada expansão/opcional com compatibilidade e justificativa de produto.

**Método:** Revisão de escopo + regressão. **Estágio de aceite:** E8.

**Medição, limite e responsável:** Entrada depende de estabilidade do catálogo e demanda registradas; base explorável remete exclusivamente a DEC-08 e BASE-01.

#### BASE-01 [PROPOSTA]

**Enunciado verificável:** Avaliar base explorável somente depois de testar o lobby funcional; manter fora do requisito confirmado.

**Método:** Revisão de produto. **Estágio de aceite:** E8.

**Medição, limite e responsável:** Idealizador compara utilidade observada no lobby, custo e efeito no MVP; registrar decisão sem presumir aprovação.

**[PROPOSTA] Saída da etapa:** critérios desta subseção com evidência aceita e DoD do guia satisfeita; pendências impeditivas não equivalem a aprovação por silêncio. Para E7/E8, o aceite ocorre por pacote e não promete catálogo completo de uma vez.

## Matriz de rastreabilidade

[PROPOSTA] Estado é fonte externa; decisões de produto e aceite de implementação são eixos distintos.

| ID | Estágio | Método de teste | Estado (fonte externa) |
| --- | --- | --- | --- |
| E0-01 | E0 | Revisão documental | [tracker](TRACKER-MODELO.md) |
| E0-02 | E0 | Inspeção + execução manual | [tracker](TRACKER-MODELO.md) |
| E0-03 | E0 | Revisão documental | [tracker](TRACKER-MODELO.md) |
| REG-01 | E1 | Teste unitário | [tracker](TRACKER-MODELO.md) |
| REG-02 | E1 | Teste unitário | [tracker](TRACKER-MODELO.md) |
| REG-03 | E1 | Teste unitário | [tracker](TRACKER-MODELO.md) |
| REG-04 | E1 | Simulação controlada | [tracker](TRACKER-MODELO.md) |
| REG-05 | E1 | Teste unitário + integração | [tracker](TRACKER-MODELO.md) |
| PER-01 | E2 | Integração de persistência | [tracker](TRACKER-MODELO.md) |
| PER-02 | E2 | Teste manual + integração | [tracker](TRACKER-MODELO.md) |
| PER-03 | E2 | Integração de interface | [tracker](TRACKER-MODELO.md) |
| PER-04 | E2 | Teste manual + integração | [tracker](TRACKER-MODELO.md) |
| SES-01 | E3 | Integração/rede | [tracker](TRACKER-MODELO.md) |
| SES-02 | E3 | Integração com adaptador + teste real | [tracker](TRACKER-MODELO.md) |
| SES-03 | E3 | Integração/rede | [tracker](TRACKER-MODELO.md) |
| SES-04 | E3 | Investigação documental + integração/rede | [tracker](TRACKER-MODELO.md) |
| SES-05 | E3 | Injeção de falha + teste manual | [tracker](TRACKER-MODELO.md) |
| VS-01 | VS | Integração/rede + teste manual | [tracker](TRACKER-MODELO.md) |
| VS-02 | VS | Integração ponta a ponta | [tracker](TRACKER-MODELO.md) |
| VS-03 | VS | Revisão de marco | [tracker](TRACKER-MODELO.md) |
| IA-01 | E4 | Simulação headless | [tracker](TRACKER-MODELO.md) |
| IA-02 | E4 | Teste unitário + simulação | [tracker](TRACKER-MODELO.md) |
| IA-03 | E4 | Simulação adversarial + watchdog | [tracker](TRACKER-MODELO.md) |
| IA-04 | E4 | Teste unitário + injeção de ação inválida | [tracker](TRACKER-MODELO.md) |
| IA-05 | E4 | Teste de invariância + simulação | [tracker](TRACKER-MODELO.md) |
| IA-06 | E4 | Teste unitário + simulação roteirizada | [tracker](TRACKER-MODELO.md) |
| IA-07 | E4 | Integração do núcleo + repetição de eventos | [tracker](TRACKER-MODELO.md) |
| IA-08 | E4 | Replay determinístico Mac/Windows | [tracker](TRACKER-MODELO.md) |
| IA-09 | E5 | Simulação headless do conteúdo real | [tracker](TRACKER-MODELO.md) |
| IA-10 | E6 | Playtest estruturado | [tracker](TRACKER-MODELO.md) |
| IA-11 | E4 | Benchmark headless | [tracker](TRACKER-MODELO.md) |
| CON-01 | E5 | Validador + integração de conteúdo | [tracker](TRACKER-MODELO.md) |
| CON-02 | E5 | Integração + teste manual | [tracker](TRACKER-MODELO.md) |
| CON-03 | E5 | Regressão de conteúdo + benchmark | [tracker](TRACKER-MODELO.md) |
| CON-04 | E7 | Regressão + playtest por pacote | [tracker](TRACKER-MODELO.md) |
| CON-05 | E8 | Revisão de escopo + regressão | [tracker](TRACKER-MODELO.md) |
| MVP-01 | E6 | Playtest + integração/rede | [tracker](TRACKER-MODELO.md) |
| MVP-02 | E6 | Integração ponta a ponta | [tracker](TRACKER-MODELO.md) |
| MVP-03 | E6 | Teste manual + integração/rede | [tracker](TRACKER-MODELO.md) |
| MVP-04 | E6 | Revisão de release | [tracker](TRACKER-MODELO.md) |
| BASE-01 | E8 | Revisão de produto | [tracker](TRACKER-MODELO.md) |
| ARQ-01 | E3 | Integração de permissões | [tracker](TRACKER-MODELO.md) |
| ARQ-02 | E3 | Teste parametrizado + serviço real | [tracker](TRACKER-MODELO.md) |
| ARQ-03 | E1 | Teste de extensão por dados | [tracker](TRACKER-MODELO.md) |
| ARQ-04 | E0 | Spike comparativo + revisão | [tracker](TRACKER-MODELO.md) |
| ARQ-05 | E4 | Teste unitário + simulação | [tracker](TRACKER-MODELO.md) |
| ARQ-06 | E1 | Análise estática + replay multiplataforma | [tracker](TRACKER-MODELO.md) |
| ARQ-07 | E1 | Build CLI + CI | [tracker](TRACKER-MODELO.md) |
| ARQ-08 | E1 | Integração de replay/checkpoint | [tracker](TRACKER-MODELO.md) |
| ARQ-09 | E2 | Injeção de falha + repetição | [tracker](TRACKER-MODELO.md) |
| ARQ-10 | E3 | Teste de entradas malformadas | [tracker](TRACKER-MODELO.md) |
| ARQ-11 | E2 | Falha de I/O + migração + teste manual | [tracker](TRACKER-MODELO.md) |
| ARQ-12 | E2 | Integração de persistência | [tracker](TRACKER-MODELO.md) |
| ARQ-13 | E3 | Investigação + teste de reconexão adversarial | [tracker](TRACKER-MODELO.md) |
| ARQ-14 | E0 | Inspeção documental + inspeção Git | [tracker](TRACKER-MODELO.md) |
| ARQ-15 | E1 | Integração de substituição de conteúdo | [tracker](TRACKER-MODELO.md) |
| OBS-01 | E1 | Teste de contrato + inspeção | [tracker](TRACKER-MODELO.md) |
| OBS-02 | E3 | Integração de filtragem | [tracker](TRACKER-MODELO.md) |
| OBS-03 | E6 | Revisão de evidências | [tracker](TRACKER-MODELO.md) |
| LOC-01 | E2 | Análise estática + teste de fallback | [tracker](TRACKER-MODELO.md) |
| LOC-02 | E2 | Teste manual + pseudolocalização | [tracker](TRACKER-MODELO.md) |
| ACC-01 | E2 | Teste manual + medição | [tracker](TRACKER-MODELO.md) |
| ACC-02 | E2 | Teste manual sem cor | [tracker](TRACKER-MODELO.md) |
| CI-01 | E0 | Revisão de configuração + execução futura | [tracker](TRACKER-MODELO.md) |
| REQ-NF-01 | E4 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-02 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-03 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-04 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| REQ-NF-05 | E6 | Benchmark + teste em plataforma real | [tracker](TRACKER-MODELO.md) |
| SES-06 | E5 | Integração/rede | [tracker](TRACKER-MODELO.md) |
| CON-06 | E0 | Revisão de referência e inventário | [tracker](TRACKER-MODELO.md) |
| CON-07 | E5 | Comparação de grafo/manifesto + teste manual e integração | [tracker](TRACKER-MODELO.md) |
| CON-08 | E5 | Simulação + auditoria de eventos | [tracker](TRACKER-MODELO.md) |
| ARQ-16 | E4 | Teste unitário + simulação headless + integração | [tracker](TRACKER-MODELO.md) |
| REG-06 | E1 | Teste unitário + simulação de turnos | [tracker](TRACKER-MODELO.md) |
| REG-07 | E1 | Teste unitário + replay | [tracker](TRACKER-MODELO.md) |
| REG-08 | E1 | Teste unitário + simulação de derrota | [tracker](TRACKER-MODELO.md) |
| SES-07 | E3 | Integração/rede + relógio simulado | [tracker](TRACKER-MODELO.md) |

### Vínculo dos pilares [DECIDIDO]

| Decisão | Critérios de implementação relacionados |
| --- | --- |
| DEC-01 | E0-01; REG-01; CON-04/05 |
| DEC-02 | CON-01/02/04 |
| DEC-03 | SES-01/06; VS-01; MVP-01 |
| DEC-04 | PER-01; ARQ-12 |
| DEC-05 | REG-01/05; PER-02/03/04 |
| DEC-06 | IA-01 a IA-11; ARQ-05; E4 |
| DEC-07 | PER-01; ARQ-09/11; MVP-02 |
| DEC-08 | BASE-01 |
| DEC-09 | REG-02/03; ADR-0001 |
| DEC-10 | CON-06/07/08; CON-02; ADR-0018 |
| DEC-11 | VS-01/02/03 |
| DEC-12 | ARQ-16; IA-01/04/05/06/08; ADR-0019 |
| DEC-13 a DEC-23 | REG-01/02/03/04/07/08; CON-06/07; ADR-0017/0020/0021 |
| DEC-24 a DEC-40 | REG-06/07; SES-07; VS-01; IA-10; ADR-0022 |
| DEC-41 a DEC-44; DEC-49/50 | REG-02/03/06/07; documento 11 |
| DEC-45 a DEC-48 | REG-06; SES-07; PER-03; IA-05; documento 11 |
| DEC-51 a DEC-55 | REG-01/02/03/04/07; PER-02; IA-09/10; documento 11 |

## RACI por etapa [PROPOSTA]

R = executa; A = responde pelo aceite (um por linha); C = consultado; I = informado. Todos os nomes são [definir]; preencher antes de iniciar. O idealizador confirma decisões de produto mesmo quando a aceitação técnica tem outro A.

| Etapa | Idealizador | Regras/IA | Rede/persistência | Conteúdo | Interface/arte | Playtest |
| --- | --- | --- | --- | --- | --- | --- |
| E0 | A [definir] | R [definir] | R [definir] | C [definir] | C [definir] | C [definir] |
| E1 | C [definir] | A/R [definir] | C [definir] | R [definir] | C [definir] | C [definir] |
| E2 | C [definir] | C [definir] | A/R [definir] | C [definir] | R [definir] | C [definir] |
| E3 | C [definir] | C [definir] | A/R [definir] | I [definir] | R [definir] | R [definir] |
| VS | A [definir] | R [definir] | R [definir] | R [definir] | R [definir] | R [definir] |
| E4 | C [definir] | A/R [definir] | C [definir] | R [definir] | C [definir] | R [definir] |
| E5 | C [definir] | R [definir] | R [definir] | A/R [definir] | R [definir] | R [definir] |
| E6 | A [definir] | R [definir] | R [definir] | R [definir] | R [definir] | R [definir] |
| E7 | A [definir] | R [definir] | C [definir] | R [definir] | R [definir] | R [definir] |
| E8 | A [definir] | C [definir] | C [definir] | R [definir] | C [definir] | R [definir] |

---

<!-- fonte: 04-PLANO-DE-TESTES.md -->

# RPGzin | Plano de testes

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Estratégia [PROPOSTA]

Pirâmide: base com testes unitários rápidos do núcleo; meio com simulação headless, persistência e integração/rede; topo com execução manual e playtest. A aprovação de um nível não substitui o seguinte. **Simulação não comprova diversão.** [DECIDIDO; DEC-11] A fatia jogável integrada é mantida antes do aprofundamento da IA. Ferramentas e provedores de CI são [A DEFINIR]. Ninguém é nomeado sem confirmação; os papéis abaixo recebem nomes no tracker.

| Nível | O que verificar | Quem executa | Quando | Evidência |
| --- | --- | --- | --- | --- |
| Unitário do núcleo | Compatibilidade, turno, recurso, efeitos, ameaça, controle, percepção e redução de eventos | Autor da mudança + CI; revisor técnico | A cada commit/PR | Relatório de testes, código/conteúdo e IDs cobertos |
| Simulação headless | Cenários, comportamento adverso, replay, terminação e benchmark | Regras/IA + CI | Suíte curta a cada commit/PR; matriz ampliada noturna e por marco | Semente, configuração, hashes, métricas, logs e relatório |
| Persistência/integração | Configurações, arquivos corrompidos, journal de recompensa e migrações | Rede/persistência + CI | A cada commit/PR da área e por marco | Fixtures, fault points, resultado de recuperação |
| Rede/integração | Permissões, capacidade, snapshots, entrada, reconexão e transporte real | Rede/persistência + CI quando disponível | Adaptadores em cada commit/PR; serviços reais conforme credenciais/custo aprovados e por marco | IDs de sessão, mensagens filtradas, RTT e resultado |
| Manual multiplataforma | UI, foco, fonte, sinais, instalação e jornada | Interface/arte + playtest | VS e E2/E3/E5/E6; regressões após mudanças relevantes | Roteiro e versão executados em Mac/Windows |
| Playtest humano | Leitura de função/chefe, justiça, diversão e composição | Playtest + idealizador | VS inicial; E5 no conteúdo real; E6 com ao menos duas rodadas; por pacote | Formulário estruturado, incidentes e ações |

## Mapa de cobertura por nível [PROPOSTA]

| Nível | IDs de critério |
| --- | --- |
| Núcleo/unitário | REG-01 a REG-05; IA-02/04/05/06; ARQ-03/05/06/07/08 |
| Simulação/benchmark | REG-04; IA-01 a IA-09 e IA-11; CON-03; REQ-NF-01 |
| Persistência/entrada | PER-01; ARQ-09/10/11/12; IA-07; MVP-02 |
| Integração/rede | SES-01 a SES-06; ARQ-01/02/10/13; OBS-02; VS-01/02; MVP-01/03; REQ-NF-02 |
| Manual/UI/plataformas | PER-02/03/04; ARQ-04; LOC-01/02; ACC-01/02; CON-01/02; REQ-NF-03/04/05 |
| Playtest | IA-10; OBS-03; VS-03; MVP-01/04; CON-04/05; BASE-01 |
| Revisão documental/infra | E0-01/02/03; ARQ-14/15; CI-01; OBS-01; RACI/DoR/DoD |

## Laboratório e conteúdo real [PROPOSTA]

E1 usa encontro sintético para oráculos de regras; VS compõe UI/rede/perfil com IA simples. E4 usa mapas controlados e cenários de corpo a corpo, distância, conjurador, parede/corredor, ausência de caminho/alvo, provocação, controle, chefe e derrota. N sementes e limites seguem PARAM-01/02/03. Não completar um cenário dentro do watchdog é falha, não vitória/derrota normal.

E5 repete contratos na masmorra real por CON-03 e executa IA-09 com matriz suportada; não herda automaticamente números de laboratório. E6 usa IA-10 para leitura e diversão, incluindo jogadores menos familiarizados e funções diferentes conforme PARAM-05. Amostra limitada é registrada, não generalizada.

## Fixtures mínimas [PROPOSTA]

- Configuração válida/inválida de guerreiro DPS/tanque, classe incompatível e requisitos de equipamento.
- Dano, cura, recurso insuficiente, expiração, múltiplos efeitos e desempate de ameaça/ordem.
- Provocação obrigatória versus exceção declarada de chefe; evento oculto com percepção inalterada.
- Obstáculo fechado, canto, destino ocupado, corredor bloqueado, sem alvo e retorno à área.
- Chefe com sinal e resposta legal na ordem de turnos; interrupção e transição de fase.
- Ação inválida de IA com fallback e limite de tentativas; zero avanço de estado indevido.
- Host-jogador tentando editar mapa/comandar monstro; cliente controlando ator alheio; snapshots sem dados ocultos.
- Capacidade N/excedente, desconexão em cada fase e retorno indevido com apenas GUID copiado.
- Arquivo truncado, checksum errado, versão futura, migrações e falha em cada ponto de gravação.
- Recompensa repetida, reinício/fuga, interrupção entre intenção/inventário/commit e retomada.
- Replay Mac/Windows com mesmos dados/algoritmo, ordenação e resultados resolvidos.
- UI com fonte maior, teclado/foco, contraste medido, sem cor e expansão de texto.

## Fidelidade e hierarquia [PROPOSTA]

ARQ-16 exige testes por responsabilidade de diretor/encontro/chefe/ator; políticas e scripts só emitem intenções. CON-06 fixa referência/patch/fontes. CON-07 compara grafo de conexões e IDs do manifesto com estrutura, mobs e chefes implementados. CON-08 audita eventos para impedir população ou layout adaptativos não previstos. Trechos/chefes de laboratório são marcos intermediários, não aceite da masmorra completa.

## Metas, execução e registro [PROPOSTA]

O roadmap contém método/responsável/estágio de cada critério; PARAM-01 a PARAM-10 ficam [definir em E0]. Taxas de vitória, duração, FPS e percentis não são fixados por este plano. O executor registra condição, valor medido, limite aprovado, resultado e versão; falta de limite não permite marcar concluído.

Template de execução: testRunId, criterionId, buildVersion/commit, contentVersion/hash, sistema/arquitetura, hardware, modo/papéis, parâmetros, semente quando aplicável, passos/comandos, resultado esperado/observado, anexos e responsável [definir]. Armazenar artefatos em destino de CI/controle de trabalho [A DEFINIR] ligado ao tracker. Tokens e dados pessoais não entram em anexos compartilhados.

## CI e promoção [PROPOSTA; CI-01]

Cada commit/PR proposto executa build/testes do núcleo e builds do projeto Mac/Windows com ferramentas [A DEFINIR]. Escolher runners, licença Unity, caches e credenciais em E0; se inviável, registrar bloqueio e nova decisão de estratégia antes de declarar integração autorizada. Suítes que requerem serviços reais têm custo/credenciais controlados e cobertura explícita por marco. Nenhuma falha é omitida por não caber no runner.

Critérios DoD exigem revisão por pares e testes verdes pertinentes. Compilação cruzada não substitui execução real em Mac/Windows.

## Suíte do contrato consolidado [PROPOSTA; sem execução nesta revisão]

| Cenário | Oráculo esperado | Critério/etapa |
| --- | --- | --- |
| Sorteio e empate | Mesma semente/regras reproduzem fila; atributo e sorteio adicional resolvem empate sem preferência por lado | REG-06 / E1 |
| Escolha dentro de bloco | Apenas elegíveis escolhem; turno completo individual, sem duplicação ou adiamento para fora | REG-06 / E1 |
| Morte separando aliados | Remove morto sem juntar blocos; nova rodada recalcula sem ressorteio geral | REG-06 / E1 |
| Entrada tardia | Entra no cenário, sem turno até a próxima rodada; sem ativação retroativa | REG-06 / E1 |
| Troca de ordem entre rodadas | Nenhuma regeneração/recarga/pulso extra; medir intervalo de preparação e expiração | REG-06/07 / E1 |
| Preparação e interrupção | Gasto único no início válido; Constituição por dano, movimento voluntário/forçado e controle compatível; sem reembolso após cancelamento | REG-07 / E1 |
| Alvo inválido na conclusão | Falha e encerra sem redirecionar; ação principal do novo turno disponível | REG-07 / E1 |
| Totens | Um por elemento; substituição, ação bônus compartilhada, alcance/destruição e pulsos no turno do xamã | REG-07 / E1 |
| Ameaça e cura | Sobrecura não gera ameaça; provocação restringe alvo; desempate por menor PV não contorna contrato | REG-03 / E1 |
| Morte e wipe | Zero PV não aceita cura comum como ressurreição; preserva concluídos, reinicia inacabados e não duplica recompensa | REG-08 / E1; integração E3/E5 |
| Escolha e expiração | Indicação/aceite; sem escolha, fila original; expiração termina restante sem desfazer ação executada ou gerar ataque automático | SES-07 / E3 |
| Tempo sem decisão | Animação/execução obrigatória não consome prazo nem produz recursos; relógio injetável permite fronteiras exatas | SES-07 / E3 |
| Reconexões repetidas | Saldo 60 s por jogador/combate não renova; retorno retoma com propriedade validada; pausas sobrepostas seguem especificação fechada | SES-04/05/07 / E3 |
| Informações ocultas | Fila/blocos não denunciam ocultos; conjuração revela apenas habilidade, conclusão e avisos previstos | SES-07 / E3; IA-05 / E4 |
| Mestre e máquina | Mestre usa prazos humanos iguais; máquina usa orçamento técnico, respeita percepção/ameaça e não assume jogador desconectado | SES-07 / E3; IA-02/11 / E4 |

PEND-04/05/07 exigem especificação das fronteiras antes de converter cenários em resultados esperados completos. Fixtures numéricas são dados de teste, não valores oficiais de habilidades. Em VS/E6, medir espera, estouros de prazo, clareza, concentração de ataques e relevância das funções; não adotar as estimativas de tempo ou limites de aprovação do texto do Claude como medições.


## Regressões da revisão 2.5 [PROPOSTA; não executadas]

| Caso | Oráculo | Critério relacionado |
| --- | --- | --- |
| Oito raças/quatro classes | Aceitar matriz Vanilla e rejeitar paladino tauren/xamã anão; grupo misto ativo por padrão | REG-01; PER-02 |
| Abertura por skill/detecção | Consumo único, sem turno duplicado; ordem normal na segunda rodada; detecção sem prioridade | REG-06; SES-07 |
| Básico/raiva | Uma oportunidade; alvo explícito; sem golpe por timeout, sem básico extra por skill/alvo; Golpe Heroico não duplica | REG-02/07 |
| Posturas/Revanche | Troca usa bônus; requisitos respeitados; defesa libera um uso, renovação sem acumular | REG-03/07 |
| Relógios | Periódicos antes da preparação, um teste por dano, expiração no fim do turno alvo, sem duplicar início | REG-02/07 |
| Prontidão/visão tática | Não pausa/inicia/bloqueia combate; prévia não executa ação nem revela ocultos | PER-03; SES-07; IA-05 |
| Recursos e comandos | Gasto atômico, rejeição sem mutação e reenvio idempotente; fixtures aritméticas do documento 12 | REG-02; ARQ-08 |

Antes de completar oráculos, fechar as fronteiras indicadas em 12-PRIMEIRO-INCREMENTO.md. As fixtures não são parâmetros balanceados das 32 habilidades.

---

<!-- fonte: 05-REGISTRO-DE-RISCOS.md -->

# RPGzin | Registro de riscos

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Método [PROPOSTA]

Probabilidade/impacto são avaliações pendentes, não medições estabelecidas. Em E0, equipe define escala e responsáveis e avalia cada linha com evidência; não inventar pontuações. Revisar quando o gatilho ocorrer e por marco. Riscos aceitos exigem decisão identificada do idealizador.

| ID | Risco | Probabilidade | Impacto | Mitigação proposta | Responsável | Gatilho |
| --- | --- | --- | --- | --- | --- | --- |
| RISCO-01 | Propriedade intelectual: distribuição de nomes, arte, narrativa ou mapas adaptados de Warcraft | [A AVALIAR em E0] | [A AVALIAR; potencial impeditivo] | ARQ-15 desde E1; inventário/licenças, pacote original candidato e análise especializada antes de qualquer distribuição. | Idealizador [definir] | Preparar compartilhamento de build ou conteúdo; decisão sobre pacote literal/original. |
| RISCO-02 | Ausência de participantes pode impedir reunir o trio aprovado do MVP | [A AVALIAR em E0] | [A AVALIAR em E0] | Trio escolhido em DEC-14/ADR-0017; política abaixo de três, múltipla propriedade e IA aliada continuam pendentes; não ampliar escopo automaticamente. | Idealizador [definir] | Falta de participantes no VS ou agenda recorrente impede sessões. |
| RISCO-03 | Host único encerra a sessão ao cair e pode inspecionar memória | [A AVALIAR em E0] | [A AVALIAR em E0] | Checkpoint/journal, identidade autenticada e encerramento claro; confiança no host explicitada; migração fora do recorte proposto. | Rede/persistência [definir] | Queda do host, retorno indevido ou expectativas de sigilo contra host. |
| RISCO-04 | Custo, capacidade, quota ou disponibilidade Relay | [A AVALIAR em E0] | [A AVALIAR em E0] | Investigar termos/limites da conta e versões; testar capacidade, monitorar uso e definir orçamento antes de ampliar. | Rede/persistência [definir] | Aumento de participantes, quota/custo excedido ou falha de alocação. |
| RISCO-05 | Dívida de IMGUI aumenta custo de UI, foco, acessibilidade e localização | [A AVALIAR em E0] | [A AVALIAR em E0] | ARQ-04 antes de E2; spike comparativo e camadas MVP/MVVM preservando arte do grimório. | Interface/arte [definir] | UI de preparação cresce ou critérios LOC/ACC não são atendidos. |
| RISCO-06 | Catálogo Classic amplo impede terminar MVP | [A AVALIAR em E0] | [A AVALIAR em E0] | Recorte MoSCoW de classes, VS e pacotes E7; masmorra completa/fiel por DEC-10 exige inventário, levantamento de geometria e refinamento do esforço de E5; não cortar elenco para cumprir estimativa antiga. | Idealizador/conteúdo [definir] | Nova classe/mecânica entra sem retirar ou estimar trabalho. |
| RISCO-07 | Equilíbrio sem dados e dificuldade sem critério | [A AVALIAR em E0] | [A AVALIAR em E0] | PARAM-04, IA-09/10, métricas de recursos/derrota e política sem ajuste oculto. | Regras/IA [definir] | Vitórias triviais, derrotas sem resposta ou uma função irrelevante. |
| RISCO-08 | Viés de playtest com amigos experientes e poucos testadores | [A AVALIAR em E0] | [A AVALIAR em E0] | PARAM-05; variar perfis, funções e familiaridade; registrar amostra e separar relato de evidência geral. | Playtest [definir] | Resultados positivos contradizem compreensão de participantes novos. |
| RISCO-09 | Falha de salvamento duplica ou perde itens/progresso | [A AVALIAR em E0] | [A AVALIAR em E0] | ARQ-09/11; transação/journal, backup, falhas injetadas e migrações. | Rede/persistência [definir] | Fechamento abrupto, escrita parcial, eventos repetidos ou versão incompatível. |
| RISCO-10 | Integração tardia entre núcleo, UI, rede e IA | [A AVALIAR em E0] | [A AVALIAR em E0] | VS antes de aprofundar E4; contratos independentes, integração frequente e critérios separados. | Engenharia [definir] | Módulos isolados passam, mas encontro não progride em rede. |
| RISCO-11 | GUID tratado como autenticação permite tomar outro personagem | [A AVALIAR em E0] | [A AVALIAR em E0] | ARQ-13: investigar SDK, prova de propriedade e testes adversariais; não confiar em ID declarado. | Rede/persistência [definir] | Outro cliente envia mesmo profileId/characterId em retorno. |
| RISCO-12 | CI multiplataforma depende de licença, runners e credenciais ainda não definidos | [A AVALIAR em E0] | [A AVALIAR em E0] | CI-01: prova de execução e custo, bloqueio explícito se indisponível, não presumir testes operacionais. | Engenharia [definir] | PR não consegue produzir/testar artefatos previstos. |

## Propriedade intelectual e distribuição [PROPOSTA; RISCO-01, ARQ-15]

Gratuidade e grupo privado não são autorização de uso/distribuição de propriedade intelectual. Compartilhar builds com conteúdo de terceiros pode expor o projeto a questões de obra derivada e direitos; classificação e permissões concretas precisam de análise especializada. Este documento não emite parecer jurídico nem declara licenciamento da Blizzard.

ARQ-15 propõe desacoplar conteúdo desde E1, rastrear proveniência e permitir substituição por universo/nomes/arte/mapas originais. Separação de motor não elimina risco do conteúdo distribuído. Uma opção é usar conteúdo original já no MVP e Classic somente como referência de design. Essa opção depende do idealizador e não substitui DEC-02 sem decisão explícita. Qualquer distribuição, inclusive entre amigos, precisa de avaliação do conteúdo/direitos por pessoa habilitada; nenhuma autorização é presumida aqui.

Se houver comercialização, reavaliar licenças, identidade visual, narrativa e mapas, a autoridade da progressão e a confiança em perfis locais. Preservar atribuições SRD e demais licenças do material efetivamente mantido, com verificação em ARQ-14. Licença de uma fonte/pacote não cobre marcas ou arte de Warcraft.

## Restrição de mapa e fidelidade [PROPOSTA]

DEC-10 exige preservar topologia e elenco completos; o tamanho de mapa descrito na base pode não bastar. ARQ-16 e CON-06/07 orientam investigar múltiplos níveis/setores ou mapa maior antes de produzir a instância real. Dimensões/quantidades da referência são [A VERIFICAR] após escolha.

## Opções de grupo incompleto [PROPOSTA; RISCO-02]

Comparação canônica no GDD e ADR-0017. Escolha muda custo de UX, propriedade de atores, escala de dificuldade ou IA aliada; não resolver o risco significa aceitar explicitamente a necessidade de reunir o número de pessoas definido. Dispensar mestre continua sendo válido, mas não garante flexibilidade de tamanho do grupo.

## Riscos do combate por blocos [PROPOSTA de acompanhamento]

- RISCO-11: blocos longos permitem foco de ataques antes da resposta; medir mortes antes de agir, contribuição das funções e oportunidade de resposta, sem impedir artificialmente eliminar alvos fracos.
- RISCO-12: troca de ordem encurta/estende intervalos entre turnos; testar preparação, recargas, efeitos periódicos e expiração sem avançar relógios extras.
- RISCO-13: prazos, latência, pausas repetidas e animações podem causar perda indevida de ações; relógio autoritativo testável, fronteiras e reprodução em rede.
- RISCO-14: interface da iniciativa pode denunciar inimigos ocultos por retratos, lacunas ou blocos; testar projeção autorizada.

Probabilidade/impacto e responsáveis continuam [A AVALIAR]/[definir]; não são falhas observadas nem riscos já medidos.

---

<!-- fonte: 06-GUIA-DE-CONTRIBUICAO.md -->

# RPGzin | Guia de contribuição

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Decisões e responsabilidades [PROPOSTA]

Preservar DEC-01 a DEC-12; mudança de pilar pede decisão explícita do idealizador. Recomendações e ADRs Proposto não autorizam implementação como escolha aprovada. RACI e tamanho relativo estão no roadmap; nomes e estimativas refinadas são preenchidos no tracker antes de iniciar.

## Estados oficiais do trabalho

| Estado | Definição |
| --- | --- |
| proposto | Registrado para avaliação, sem aprovação para iniciar nem evidência de aceite |
| pronto para iniciar | Escopo priorizado e DoR satisfeito |
| em desenvolvimento | Implementação iniciada pelo responsável |
| em validação | Implementação apresentada para critérios, testes e revisão |
| concluído | Critério aceito e DoD satisfeito com evidências |
| bloqueado | Impedimento registrado impede avançar; causa e condição de desbloqueio identificadas |

**[PROPOSTA]** Usar apenas esses estados para tarefas. ADR tem ciclo próprio Proposto/Aceito/Substituído; rótulo DECIDIDO/PROPOSTA é autoridade de produto, não status de tarefa. Pendência, fase do jogo e estado transacional não são estados do tracker. Status vivo fica no tracker/ferramenta escolhida, não no roadmap.

## Definition of Ready — DoR [PROPOSTA]

Uma subentrega entra em pronto para iniciar somente com ID, critério verificável, método/limite de aceite definido quando necessário, dependências resolvidas, responsável nomeado e estimativa. ADR que afeta a implementação precisa de decisão ou escopo explícito de investigação, com saída verificável. Para GG, decompor antes de executar.

## Definition of Done — DoD [PROPOSTA]

Uma subentrega entra em concluído somente com critério aceito, versão de código/conteúdo registrada, evidência anexada, testes automatizados pertinentes, revisão por pares, documentação atualizada e ausência de impedimento de aceite. Registrar exceção quando teste não é aplicável; sem testes/evidência não usar linguagem de conclusão. Documento existente não comprova implementação.

Um componente aceito e uma integração posterior são entregas distintas somente quando têm critérios diferentes. Não repetir contagem do mesmo trabalho em E1/E2/VS/E6. Métricas de avanço usam itens mutuamente exclusivos e pesos acordados após decomposição; alterações de escopo alteram o denominador de forma registrada. Nenhuma porcentagem global é calculada antes disso.

## Formulário de sugestão

- **ID / autor / data:** [definir]
- **Problema ou oportunidade:** [definir]
- **Comportamento proposto e exemplo de uso:** [definir]
- **Etiqueta:** [DECIDIDO] existente por referência ou [PROPOSTA] nova.
- **Estágio afetado / requisitos relacionados:** [definir]
- **Entra no MVP ou depois? Por quê? MoSCoW:** [definir]
- **Dependências e impacto em regras, IA, rede, dados ou arte:** [definir]
- **Critério verificável, método, limite e fonte de evidência:** [definir]
- **Riscos e alternativa mais simples:** [definir]
- **ADR novo/alterado:** [definir]
- **Decisão da equipe/idealizador, responsável e estimativa:** [definir]

## Revisão e integração [PROPOSTA; ARQ-14, CI-01]

Preferir branches curtas com revisão por pares e integração frequente. CI de núcleo e builds Mac/Windows a cada commit/PR, ferramentas [A DEFINIR], deve fornecer relatórios e bloquear integração quando checagens pertinentes falharem. Execução em sistema-alvo é evidência diferente de compilação. Não presumir CI existente.

[PROPOSTA; ARQ-14] Preservar mudanças em andamento; inspecionar e preservar conteúdo útil de Assets/_Recovery antes de qualquer proposta de remoção.

## Primeira revisão em grupo

1. [DECIDIDO; DEC-09] Turnos e isometria confirmados; fechar os contratos de ação, recarga e efeitos antes de ampliar habilidades (ADR-0001).
2. Confirmar tamanho do grupo, classes/raças/árvores e alternativa para grupo incompleto (ADR-0017).
3. Escolher masmorra e versão de referência (CON-06); estrutura, mobs e chefes completos já estão definidos por DEC-10. Fixar duração-alvo, dificuldade e composição sem reduzir o elenco por suposição.
4. Definir mestre narrador, adversário com orçamento ou modos distintos.
5. Confirmar configuração livre na preparação, itens básicos, facções mistas, temporizador e trocas internas.
6. Definir derrota, recursos, checkpoints, progressão, política de saque e eventual normalização.
7. Distribuir responsáveis, revisar RACI e refinar P/M/G/GG sem converter em datas.
8. Referenciar DEC-08/BASE-01 para avaliação da base explorável.
9. Decidir tecnologia UI e política de migração antes de E2.
10. Fixar PARAM-01 a PARAM-10, investigar SDK/CI/licenças e decidir conteúdo literal/original e revisão jurídica.

## Fontes dos indicadores [PROPOSTA]

| Indicador | Fonte de dados | Critérios |
| --- | --- | --- |
| Entrega por estágio | Itens aceitos/evidência no tracker; sem duplicar pesos de requisitos e componentes | DoD, E0-01 |
| Bloqueios | Campo impedimento com responsável e condição de saída | DoR/DoD |
| IA | Logs de decisão/rejeição, watchdog, simulador, benchmark e replay | OBS-01, IA-01 a IA-11 |
| Sessão | Eventos de início/fim/desconexão/retorno e medições de transporte | OBS-02, SES-04/05, REQ-NF-02 |
| Progressão | Journal de recompensa, validação/checksum e fixtures de salvamento | ARQ-09/11, MVP-02 |
| Experiência humana | Formulários por sessão/função e incidentes correlacionados | IA-10, OBS-03 |

Dados privados e informação oculta de combate não são publicados na interface nem em evidência compartilhada sem filtragem. Fonte ausente significa indicador indisponível, não valor zero.

---

<!-- fonte: 07-GLOSSARIO.md -->

# RPGzin | Glossário e nomenclatura

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Convenção [PROPOSTA]

Português do Brasil no design e na interface; tipos/enumerações em PascalCase, membros em camelCase e IDs de conteúdo estáveis em convenção [definir em E0]. Identificadores abaixo são propostas e não afirmações sobre classes existentes. Exemplos de enumeração qualificados não são membros camelCase; o nome da propriedade permanece camelCase.

| Termo de design (português) | Identificador no código (inglês) | Texto da interface (português) |
| --- | --- | --- |
| Perfil | PlayerProfile / profileId | Perfil |
| Personagem | CharacterProfile / characterId | Personagem |
| Raça | RaceDefinition / raceId | Raça |
| Classe | ClassDefinition / classId | Classe |
| Especialização/árvore | SpecializationDefinition / specializationId | Especialização; árvores com rótulo inglês provisório |
| Função | CombatRole / combatRole | Função |
| Tanque | CombatRole.Tank | Tanque |
| Curador | CombatRole.Healer | Curador |
| Causador de dano | CombatRole.Damage | DPS (dano) |
| Configuração | LoadoutDefinition / loadoutId | Configuração |
| Habilidade | AbilityDefinition / abilityId | Habilidade |
| Efeito | EffectDefinition / effectId | Efeito |
| Modificador de atributo | StatModifier / statModifiers | Modificador de atributo |
| Item | ItemDefinition / itemId | Item |
| Ameaça | ThreatTable / threat | Ameaça |
| Provocação | TauntEffect / tauntTargetId | Provocação |
| Recarga | CooldownState / remainingRounds | Recarga |
| Pontos de vida | ActorState / health | PV |
| Masmorra | DungeonDefinition / dungeonId | Masmorra |
| Encontro | EncounterDefinition / encounterInstanceId | Encontro |
| Chefe | BossDefinition / bossId | Chefe |
| Diretor de masmorra | DungeonDirector / directorState | Condução automática |
| Autoridade | SimulationAuthority / authorityId | Hospedagem (quando pertinente) |
| Papel de sessão | Role / role | Mestre, Jogador, Espectador |
| Controlador | IController / controller | Controle |
| Hospedeiro | SessionHost / hostId | Quem hospeda |
| Prontidão | ReadyState / isReady | Pronto |
| Recompensa | RewardGrant / rewardId | Recompensa |
| Checkpoint | CheckpointState / checkpointSequence | Ponto de retomada |
| Replay | ReplayRecord / replayId | Reprodução da partida |
| Semente | IRandom / seed | Semente (diagnóstico) |
| Raide | RaidDefinition / raidId | Raide |
| Fatia vertical | VerticalSliceScenario / scenarioId | Cenário de teste |
| Registro estruturado | LogEntry / correlationId | Diagnóstico (filtrado) |

## Árvores de talento e traduções

**[PROPOSTA]** Tradução PT-BR das árvores é pendência de produto. Até definição, usar consistentemente os nomes ingleses da tabela canônica no GDD, inclusive Arms, Protection, Holy e Frost do recorte. Não alternar com traduções não aprovadas. Interface localizada definitiva depende de LOC-01/02; exceção provisória de nomenclatura deve ser removida quando o glossário for aprovado.

**[PROPOSTA]** Em prosa, usar tanque, curador, DPS, masmorra, chefe e raide; tank/healer/boss ficam somente em identificadores ou citação técnica. Host é abreviação técnica de quem hospeda, não sinônimo de mestre. Função de combate e papel de sessão são conceitos diferentes.

## Estados e etiquetas

Estados de tarefas: proposto, pronto para iniciar, em desenvolvimento, em validação, concluído, bloqueado. Definições canônicas no guia de contribuição. Status de ADR: Proposto, Aceito, Substituído. Etiquetas [DECIDIDO] e [PROPOSTA] indicam autoridade de produto; não são estados de implementação. Marcadores [A VERIFICAR], [A DEFINIR] e [definir] indicam informação pendente, nunca evidência aceita.

---

<!-- fonte: 08-ARQUITETURA-IA.md -->

# RPGzin | Arquitetura e planejamento da IA

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Decisões e limite de aceite

**[DECIDIDO; DEC-09/10/11/12]** Combate por turnos com visão isométrica; masmorra com estrutura, mobs e chefes da referência WoW escolhida; manutenção da fatia jogável antes de aprofundar a IA; organização hierárquica para condução e comportamento. Essas escolhas não aprovam automaticamente todos os detalhes técnicos abaixo nem demonstram implementação.

**[PROPOSTA]** O detalhamento usa os contratos de ARQ-01/03/05/06/07/08 e IA-01 a IA-11. Tipos e métodos abaixo são modelos de contrato, não classes declaradas existentes. Utility AI permanece candidata em ADR-0006; a hierarquia de responsabilidades está aceita em ADR-0019. A máquina não precisa de IA generativa para conduzir o jogo.

## Hierarquia de responsabilidades

| Camada | Módulo conceitual | Decide | Não decide |
| --- | --- | --- | --- |
| Condução da aventura | DungeonDirector | Quais objetivos/encontros definidos estão habilitados; exploração, vitória, derrota e retomada | Não cria mobs, chefes ou salas extras para ajustar dificuldade |
| Condução do encontro | EncounterController | Ativação, participantes, patrulha/alerta previstos, combate, retorno e reinício | Não altera dano, recursos ou concessões fora do núcleo |
| Mecânica de chefe | BossEncounterScript | Fase, gatilhos, sequência e restrições específicas do chefe | Não aplica efeitos por acesso direto ao estado nem inventa fases não previstas |
| Comportamento individual | ActorPolicy + PerceptionModel | Ação, alvo e deslocamento conforme observação, ameaça e mecânica | Não conhece automaticamente todos os personagens ou suas intenções privadas |
| Planejamento espacial | ActionPlanner + NavigationQuery | Caminho e candidatos de posição legal, risco e alcance | Não move o ator nem ignora ocupação, cantos, visão ou custo |
| Execução de regras | CommandValidator + RuleExecutor | Legalidade, custo, efeitos, aleatoriedade e eventos resolvidos | Não escolhe estratégia por ser mestre, jogador ou IA |

O executor é a fronteira autoritativa comum, não uma IA superior. A hierarquia coordena responsabilidades; não é uma cadeia de permissões irrestritas. O script de chefe especializa o encontro e limita políticas individuais quando a mecânica exige, sem criar outro executor de combate.

```mermaid
flowchart TD
    D["Diretor da masmorra"] --> E["Controlador de encontro"]
    E --> B["Mecânica de chefe"]
    E --> A["Política do ator e planejamento"]
    B --> A
    P["Percepção e memória permitidas"] --> A
    A --> V["Validação e execução de regras"]
    V --> R["Eventos resolvidos"]
    R --> D
    R --> E
    R --> P
```

**[PROPOSTA]** Diretor e fases usam máquinas de estados hierárquicas com guardas/transições explícitas. Encontros comuns e chefes compartilham o ciclo-base. Políticas individuais podem começar com prioridades legíveis no laboratório e evoluir para pontuação de ações após comparação de comportamento. Não construir, simultaneamente, múltiplos frameworks de decisão para a mesma responsabilidade.

## Estados propostos, sem status de implementação

| Responsável | Estados de domínio candidatos | Exemplos de transição a testar |
| --- | --- | --- |
| Diretor | Preparation, Exploring, ResolvingEncounter, Completed, Defeated, Restoring | Pré-condições satisfeitas habilitam encontro; objetivo terminal emite conclusão; retomada restaura sequência confirmada |
| Encontro | Dormant, Patrolling, Alerted, Engaged, Resetting, Cleared | Percepção/ativador válido inicia; perda de combate segue política de retorno; morte/objetivo satisfaz Cleared |
| Chefe | Estados/fases definidos no conteúdo, com subestados Telegraphing/Resolving quando aplicáveis | Gatilho de fase, sinal, oportunidade de resposta, resolução ou interrupção |
| Ator | Idle, AcquiringTarget, Acting, Disabled, Returning, Dead | Sem alvo escolhe fallback; controle impede ação; retorno não permite atravessar geometria |

**[PROPOSTA]** Os nomes exatos e a presença de cada estado dependem dos comportamentos necessários; um mob sem patrulha não precisa percorrer Patrolling. Pausa de conexão é estado da sessão e não deve reexecutar uma fase do chefe. Limiar de fase, distância de alerta e condições de retorno são dados de referência/adaptação, não números inventados neste plano.

## Contratos que precisamos fechar junto das regras

| Contrato proposto | Entrada mínima | Saída e responsabilidade | Critérios existentes |
| --- | --- | --- | --- |
| PerceptionModel.Observe | Ator, revisão e acesso controlado ao mundo | ActorObservation: células/atores percebidos, memória autorizada e ameaça permitida | IA-05; REG-02 |
| RuleQuery.GetLegalActions | Observação, ator, recursos e turno | Ações/alvos/casas legais; sem gastar recurso | REG-01/02/03; IA-04 |
| ActorPolicy.Decide | Observação, ações legais, restrições de mecânica e IRandom quando necessário | ActionIntent com motivo, alvo, caminho e revisão esperada | IA-02/04/08 |
| NavigationQuery.FindPath | Origem, destino, custo/ocupação e geometria permitida | Caminho ou motivo de ausência de caminho; sem mutação | IA-03 |
| EncounterController.React | Eventos autorizados, definição e estado de encontro | Solicitações de transição/intenção para o núcleo | IA-01/06/07 |
| RuleExecutor.Apply | Comando com origem/permissão, ator e revisão | Eventos resolvidos ou rejeição sem mutação parcial | ARQ-01/08; IA-04 |
| CheckpointStore.Restore | Identidade da instância, versão e sequência | Estado e eventos posteriores deduplicados | ARQ-09/11; IA-07/08 |

Uma query de legalidade não pode vazar informação oculta indiretamente: não devolver IDs, coordenadas ou razões que revelem atores fora da observação permitida. Navegação usa conhecimento permitido ao ator; uma exceção de conhecimento do ambiente precisa estar declarada na política. O diretor pode conhecer objetivos globais para condução, mas não transfere essa onisciência ao seletor de alvo.

### Contrato mínimo do combate [PROPOSTA; REG-02/03]

Antes de implementar a decisão individual, especificar início/fim de turno, movimento/ação/reação, momento de renovação de recurso/recarga, aplicação de efeito periódico, resolução de controle, transições de fase e encerramento do encontro. A ordem precisa ser única e testável. Essa ordem ainda não está aprovada; será saída de E1, usando as regras atuais apenas como referência de migração.

Definir também: métrica de distância, custo de diagonal, linha de visão, ocupação, alcance, ameaça de dano/cura, troca de alvo, provocação e suas imunidades/exceções, morte, fuga, retorno e reinício. Parâmetros de WoW em tempo real precisam de tradução explícita para rodadas. Não escolher valores de habilidade, duração ou pesos sem o contrato e evidência da referência.

## Um turno automático, ponta a ponta [PROPOSTA]

1. Scheduler autoritativo confirma ator ativo, revisão e estado da sessão; é independente da tela aberta.
2. Núcleo aplica a ordem de início de turno aprovada e publica eventos correspondentes.
3. Observação e memória do ator são atualizadas; restrições de fase/provocação são consideradas.
4. Consultas enumeram ações e trajetos permitidos sem alterar estado.
5. Política produz intenção determinística para aquela observação; o resultado inclui motivo de decisão para diagnóstico.
6. Comando é revalidado por papel/capacidade interna, propriedade, recursos, turno, alcance, geometria e revisão.
7. Executor resolve a ação com IRandom e emite eventos; encontro/diretor/persistência consomem esses eventos.
8. Rejeição ou ausência de ação segue fallback limitado por PARAM-03. Revisão obsoleta exige nova observação; não gastar ação em rejeição nem repetir indefinidamente.
9. Scheduler encerra ou continua a ação conforme economia de turno aprovada. Clientes apenas recebem projeções filtradas.

**[PROPOSTA]** Ordem de empate, memória, algoritmo aleatório e versões fazem parte do registro reprodutível. IA não lê comando humano ainda não confirmado e não depende de frame, relógio de UI ou UnityEngine.Random para decisão do núcleo.

## Alvo, ameaça e decisões individuais [PROPOSTA]

Primeiro vêm as restrições: ator pode agir? ação é legal? há provocação aplicável? a habilidade possui exceção explícita de alvo? Só então uma política compara alternativas. Provocação não é peso que uma cura ou um alvo com pouco PV possa superar.

O alvo de um ataque comum segue o contrato de ameaça/troca de alvo de REG-03. Utility AI, se adotada, compara ações e posições dentro do conjunto permitido; não pode contornar o contrato de ameaça para perseguir o curador por conveniência. Habilidade que ataca alvo diferente pode fazê-lo quando essa regra estiver declarada na definição do encontro/habilidade.

Arbitragem sugerida: regra de chefe obrigatória e válida; restrição de alvo/controle; ação legal de prioridade ou maior utilidade; desempate estável; fallback seguro. A utilidade pode considerar alcance, recurso, risco e contribuição tática, mas normalização/pesos/limites ficam pendentes do laboratório. HP pode informar uma habilidade específica, não substituir ameaça como heurística universal.

## Fidelidade da masmorra [DECIDIDO; DEC-10; ADR-0018]

A primeira masmorra de conteúdo real será completa e estruturalmente equivalente à versão WoW escolhida. O cenário sintético e um trecho inicial continuam válidos como marcos intermediários, mas não contam como entrega da masmorra completa. A sugestão antiga de limitar a entrega final a dois chefes está substituída.

| Aspecto preservado | Evidência a registrar antes da implementação real | Adaptação permitida, com justificativa |
| --- | --- | --- |
| Topologia | Salas, corredores, conexões, entradas/saídas e transições de nível | Projeção e discretização em grade preservando adjacências e caminhos relevantes |
| População | Identidade e posições/grupos dos mobs; patrulhas e variações da versão de referência | Coordenadas na grade e comportamento traduzido para turnos; não substituir espécies para simplificar |
| Chefes | Mesmo elenco, locais e ordem/requisitos quando existirem | Tradução de sinais, recargas e efeitos para o sistema tático |
| Estrutura dos encontros | Ativadores, portas, dependências, eventos e objetivos da referência | Implementação por contratos de dados e mecanismos do núcleo |
| Comportamento característico | Habilidades, padrões e exceções identificados por fonte | Números, duração e escala conforme adaptação documentada; não afirmar identidade numérica de sistemas diferentes |

**[PROPOSTA; CON-06/07]** Criar DungeonReferenceManifest com dungeonId, versão/patch, fontes e inventário de elementos. Para cada elemento: referenceId, sourceLocation, runtimeDefinitionId, implementationEvidence e adaptationNote. Informação sem fonte é [A VERIFICAR], nunca preenchida como fiel por suposição. Conferência por cobertura e grafo de conexões, não apenas por parecer visualmente semelhante.

**[PROPOSTA; CON-08]** Modo de fidelidade fixa não cria hordas extras, troca chefes, muda população ou altera layout para compensar desempenho. O diretor gerencia as regras da instância. Aleatoriedade já prevista na referência pode existir se documentada; variação adaptativa nova é outro modo futuro e não integra o aceite de fidelidade.

[DECIDIDO; DEC-22] Cavernas Ígneas Vanilla foi escolhida. Versão/patch exato e manifesto de fontes continuam pendentes. Não assumir que Classic Era, Vanilla de um patch específico, Hardcore e versões refeitas têm conteúdo idêntico. Nenhum inventário de mobs/chefes foi validado ainda.

### Geometria e capacidade

**[PROPOSTA]** O mapa 32 x 24 descrito na base é uma restrição técnica existente, não autorização para cortar salas da referência. Depois do levantamento, comparar mapa maior, setores conectados e múltiplos níveis. O contrato deve preservar identidade da instância, objetivos e encontros ao cruzar setores. Escolher representação só após conhecer a topologia; não prometer suporte já implementado.

## Ordem de trabalho e entregas

| Entrega | Conteúdo | Aceite e estágio |
| --- | --- | --- |
| Arquitetura e contratos | Hierarquia, permissões de leitura, transições e regra de fidelidade | ADR-0018/19 aceitam direção; detalhamento técnico continua proposta de E0/E1 |
| Regras mínimas | Tanque/cura/dano, turno, ameaça, provocação e efeitos | REG-01 a REG-05 em E1 |
| Fatia jogável preservada | Encontro pequeno, três personagens, perfil salvo, UI mínima, rede e dois modos | VS-01 a VS-03; nenhum pedido de masmorra completa antes deste marco |
| IA aprofundada | Políticas, percepção, coordenação, chefe sintético, diretor, replay e terminação | E4; IA-01 a IA-08, IA-11 e ARQ-16 |
| Masmorra real incremental | Trechos e encontros da referência até cobrir a instância completa | E5; CON-01/02/03/07/08; integração SES-06 |
| Validação da experiência | Equilíbrio, progressão, redes reais e modos | IA-09 em E5; IA-10/MVP em E6 |
| Acabamento | Arte, animação, áudio e apresentação final | [PROPOSTA] Após comprovar o ciclo; sinais/UI funcionais já existem nos marcos anteriores |

Nenhuma classe/raça, quantidade final de jogadores ou primeira masmorra foi escolhida por este plano. Arte aprovada do grimório pode ser preservada enquanto usamos elementos provisórios legíveis na mesa.

## Cenários de laboratório [PROPOSTA]

| Cenário | Oráculo de verificação | Critérios |
| --- | --- | --- |
| Tanque gera ameaça e provoca | Alvo respeita contrato; expiração restaura regra prevista | REG-03; IA-02 |
| Curador fora da percepção | Decisão não muda só por alterar informação oculta | IA-05 |
| Porta/corredor bloqueado | Nenhum passo ilegal; ausência de caminho encerra decisão no limite | IA-03/04 |
| Conjurador sem recurso | Política escolhe alternativa válida ou encerra; não aplica efeito parcial | REG-02; IA-04 |
| Chefe sinaliza habilidade | Há resposta legal; interrupção e transição obedecem ordem | IA-06 |
| Grupo derrotado e reinício | Atores/objetivos retornam ao estado previsto sem prêmio duplicado | IA-07; ARQ-09 |
| Mesma partida reproduzida | Mesmos eventos canônicos por versão, conteúdo, semente e comandos | IA-08 |
| Chefes/mobs fixos | Diretor não muda manifesto ou spawn fora de regra da referência | CON-07/08 |

Cada execução usa parâmetros aprovados em PARAM-01 a PARAM-10. Zero violações de contrato na suíte; amostra, equipamento e limites de tempo ainda [definir em E0]. Simulação não comprova diversão.

## Referências profissionais e aplicação ao projeto

- [Michael Booth, Valve — The AI Systems of Left 4 Dead](https://cdn.fastly.steamstatic.com/apps/valve/2009/ai_systems_of_l4d_mike_booth.pdf): referência de comportamento hierárquico, percepção e separação de sistemas de condução. Sua população procedural e adaptação de ritmo não são adotadas para a masmorra fiel.
- [Kevin Dill e Dave Mark — Embracing the Dark Art of Mathematical Modeling in AI, GDC](https://gdcvault.com/play/1015683/Embracing-the-Dark-Art-of): referência para comparação de ações por utilidade, ainda candidata do laboratório.
- [Greg Donovan, Volition — The Vertical Slice Challenge, GDC](https://www.gdcvault.com/play/1022329/Inside-Unity-5-Engine-Architecture): referência de integração antes de ampliar produção; não significa que todos os estúdios usem um processo idêntico.

Hierarquia, contratos, etapas e critérios acima são aplicação de engenharia ao RPGzin, não uma alegação de que Valve ou Volition usam este desenho exato, nem de que a IA interna de WoW funciona desta forma.

## Integração com o combate aprovado

DEC-24/28: o controlador escolhe o próximo ator elegível dentro do bloco, não reordena livremente a fila global. Políticas respeitam ameaça/provocação e percepção. DEC-29/38: fila pública filtrada e avisos de conjuração não autorizam vazamento de inimigos ocultos nem decisões futuras. DEC-37: orçamento de CPU é separado dos prazos humanos. Contrato canônico no [documento 09](09-CONTRATO-COMBATE-E1.md); restrições temporais devem ser testadas antes de pontuar ações em E4.

---

<!-- fonte: 09-CONTRATO-COMBATE-E1.md -->

# RPGzin | Contrato de combate para E1

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Autoridade e situação

**[DECIDIDO]** Consolidação das respostas expressas do idealizador nesta conversa; IDs canônicos no GDD, DEC-13 a DEC-55. Aprovação de design não comprova implementação, equilíbrio nem término de E0. O novo combate por blocos substitui somente a ordenação individual estrita anterior; mantém economia de ações e demais regras aprovadas.

Propostas externas só podem complementar lacunas. Qualquer proposta do Claude que contradiga decisões expressamente aprovadas é descartada. Intenções inimigas totalmente reveladas, tokens de reação, velocidade por habilidade e execução simultânea automática não foram aprovados. Os números do encontro do Claude não são dados oficiais do projeto.

## Recorte e referência [DEC-14/22/23]

- Três personagens por grupo; catálogo de paladino Protection, xamã Restoration, mago Frost e guerreiro Arms/Protection. Padrão paladino/xamã/mago (DEC-51).
- Primeira masmorra: Cavernas Ígneas / Ragefire Chasm, Vanilla original pré-The Burning Crusade, com estrutura, mobs e chefes completos adaptados à grade e aos turnos.
- Classic Era pode auxiliar pesquisa; não equivale à escolha de um patch histórico exato. Manifesto de fontes, divergências e versão ainda não foi validado. Não há inventário de mobs/chefes declarado pronto.
- Oito raças/combinações Vanilla, facções mistas por padrão e catálogo de 32 habilidades escolhidos; níveis finais, itens e valores ainda pendentes. Área ofensiva comum atinge inimigos, sem fogo amigo.

## Iniciativa, blocos e rodada [DEC-24/25/27/28/30/33/39]

1. No início do combate, sortear iniciativa com atributo. Maior resultado joga antes; empate compara atributo e depois sorteio adicional registrado. A fila dos sobreviventes permanece durante o combate.
2. Participantes aliados consecutivos formam blocos. Não é uma fase única de todos os jogadores nem planejamento simultâneo de comandos.
3. No bloco de jogadores, escolher um personagem elegível. Qualquer aliado indica; o dono aceita. Ele completa seu turno antes de outro começar.
4. Após o turno, escolher o próximo entre os que ainda não jogaram no bloco. Cada personagem recebe apenas um turno regular por rodada. Não pode adiar para depois de um bloco inimigo.
5. No bloco inimigo, mestre ou máquina escolhe o próximo elegível, respeitando as regras e a percepção autorizada. Escolher a ordem não permite ignorar ameaça/provocação.
6. Morte remove o participante da fila, mas não une blocos nesta rodada. Recalcular blocos na próxima rodada, sem ressorteio geral. Todos os aliados podem ficar juntos se a iniciativa assim resultar; ataques concentrados continuam possíveis e exigem playtest.
7. Novo participante entra no cenário imediatamente, porém recebe o primeiro turno regular apenas na próxima rodada, quando sua iniciativa é sorteada e ele integra os blocos. Invocações podem ter regras próprias explícitas; não há regra genérica de turno gratuito aprovada.

Exemplo: guerreiro e xamã / inimigo A / mago / inimigo B. A ordem guerreiro-xamã pode ser invertida; o mago não atravessa o inimigo A para entrar no primeiro bloco.

## Economia e relógio de jogo [DEC-15/16/17/18]

- Turno regular: movimento, uma ação principal e uma ação bônus compartilhada pelas habilidades que a utilizam. Totem usa ação bônus; não permite colocar quatro livremente no mesmo turno.
- Mana natural, avanço de recargas e pulsos periódicos dos totens acontecem no início do próprio turno regular. Ações extras não avançam esses relógios.
- O autor de magia preparada conclui no início do seu próximo turno regular, sem gastar a nova ação principal. Trocar a ordem dentro do bloco não cria turnos extras.
- A duração não avança enquanto alguém pensa, confirma ordem, assiste animação ou reconecta. O cronômetro real limita decisões e não mede tempo ficcional.
- Ordem macro: periódicos e consequências, conclusão válida, mana/recargas (DEC-49). Ordem fina concorrente ainda precisa de contrato técnico. Variação do intervalo entre turnos ao trocar a ordem exige testes, sem deslocar silenciosamente efeitos para o fim global da rodada.
- Turno perdido processa relógios uma vez; duração comum expira no fim dos próximos turnos regulares do alvo (DEC-49). Entrada tardia e fronteiras ainda exigem tabela.

## Mana e preparação [DEC-13/16/17/20/31/32]

Mana é recurso compartilhado entre habilidades, sem espaços de magia. Ações e recargas seletivas limitam uso; valores e lista de habilidades estão pendentes. Regeneração natural pequena ocorre inclusive ao conjurar. Bebidas/preparação são fora de combate; vencer não restaura automaticamente todos os recursos.

Habilidade imediata resolve no turno. Preparada gasta mana e ação principal no início válido, mantém no máximo uma preparação por autor e tenta concluir no início do próximo turno regular. O novo turno mantém sua ação principal.

Preparação cancela por movimento voluntário após iniciar, deslocamento forçado, morte e interrupção/controle compatíveis. Pode mover antes de começar. Dano exige teste de Vigor; a fórmula escolhida para a dificuldade é `min(30, max(10, floor(danoRecebido / 2)))`, uma adaptação tática, não uma regra de WoW. D20 + bônus derivado de Vigor contra dificuldade, sem 1/20 automáticos; um teste por evento real de dano enquanto prepara (DEC-43/50). Conversão do bônus e controles compatíveis pendentes.

Ao concluir, revalidar vida do alvo, alcance e requisitos da habilidade. Alvo inválido faz falhar e encerrar, sem redirecionamento e sem reembolso de mana. Não gasta a nova ação principal. Entrada inválida antes de iniciar deve ser distinguida de uma magia validamente iniciada e depois interrompida.

Essa concentração pertence à preparação pendente; não torna totens ou buffs já aplicados dependentes de concentração contínua.

## Totens e ameaça [DEC-18/19]

Um totem ativo por elemento: terra, fogo, água e ar. Recolocar o mesmo elemento substitui o anterior; não há bloqueio de colocação até o antigo desaparecer. Colocação custa mana e a ação bônus. Totens são fixos, destrutíveis e têm alcance e duração próprios; pulsos periódicos ocorrem no início do turno regular do xamã. Vida, custos, raios, duração e primeiro pulso ainda precisam de dados.

Cada inimigo acumula ameaça conforme regras de dano e cura. Cura considera PV efetivamente restaurados, sem sobrecura. Provocação eleva ao topo se necessário e força o alvo temporariamente; ao terminar, volta a regra normal de ameaça. Valores, margem de troca, divisão da ameaça de cura, duração, imunidades e exceções explícitas permanecem pendentes. Menor PV não substitui universalmente ameaça.

## Morte, derrota e retorno [DEC-21]

A zero PV, o personagem está morto; cura comum não ressuscita. Retorno depende de ressurreição apropriada ou recuperação após derrota total. Wipe retorna ao último checkpoint, preservando encontros concluídos, reiniciando os inacabados e impedindo recompensa duplicada. Recursos recuperados, posição exata de retorno, condições/custos da ressurreição, efeitos sobre preparação/totens e regras de fuga ainda precisam de especificação.

## Cronômetros e desconexão [DEC-26/34/35/36/37/40]

| Parâmetro aprovado para teste | Valor inicial | Regra |
| --- | --- | --- |
| Escolha do próximo ator | 10 s | Sem aceite, começa o próximo elegível da fila original |
| Execução individual | 60 s | Ao expirar, encerra o restante; mantém o que já foi executado |
| Pausa de reconexão | 60 s por jogador por combate | Desconexões repetidas consomem o saldo restante; reconectar encerra a pausa sem renovar saldo |

Valores configuráveis na sala, experimentais e não validados por playtest. O cronômetro individual pausa durante execução obrigatória, animações e resolução de efeitos; retoma quando se pode decidir. Não há ataque, uso de item ou controle pela máquina como substituto automático de jogador ausente.

O mestre humano usa os mesmos prazos para escolher/executar os turnos inimigos. A máquina usa orçamento técnico próprio (PARAM-02/03), sem aguardar o prazo humano. Não se confunde watchdog com tempo disponível ao jogador.

Desconexão pausa o combate dentro da tolerância. Retorno ou esgotamento retoma os prazos normais. Essa política de UX não comprova suporte de reconexão do SDK nem autentica propriedade. Perda do host e retomada de instância continuam nos contratos E3; migração automática não foi aprovada. Pausas sobrepostas precisam de especificação para impedir renovação indevida.

## Informação e autoridade [DEC-29/38]

Fila e blocos mostram somente participantes conhecidos. Inimigos ocultos não podem ser denunciados por retratos ou agrupamentos da interface; representação filtrada precisa de teste. Inimigo visível conjurando revela habilidade e conclusão prevista; alvo/área somente se a habilidade tiver aviso explícito. Isso não aprova antecipar todas as decisões inimigas.

**[PROPOSTA TÉCNICA]** Agendador autoritativo valida ator, bloco, rodada, elegibilidade, remetente, revisão e prazo. Comandos/eventos e aleatoriedade com semente permitem replay; determinismo não exige eliminar dados. Rede, relógio monotônico injetável, fronteira do prazo, comandos em trânsito, atomicidade de execução e pause/resume exigem especificação e testes antes de implementação final.

## Verificação e pendências

Critérios canônicos de aceite: REG-02/03/04/06/07/08 e SES-04/05/07 no [roadmap](03-ROADMAP.md). Casos executáveis propostos no [plano de testes](04-PLANO-DE-TESTES.md). Bloqueios reais em [10-PRONTIDAO-E-PENDENCIAS.md](10-PRONTIDAO-E-PENDENCIAS.md). Nenhum teste novo foi executado para aprovar este contrato.


## Extensão vigente

[Documento 11](11-REGRAS-EXPLORACAO-E-KITS.md) acrescenta básico complementar, raiva/posturas, resolução, exploração e abertura excepcional. Fila estável tem exceção da primeira rodada iniciada por habilidade, sem ativação duplicada nem ressorteio. A economia anterior recebe a oportunidade complementar de básico aprovada, sem consumir ação bônus.

---

<!-- fonte: 10-PRONTIDAO-E-PENDENCIAS.md -->

# RPGzin | Prontidão e pendências para desenvolvimento

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Diagnóstico documental

Pilares, hierarquia da IA, trio inicial, primeira masmorra e contrato de iniciativa/recursos estão decididos. Esta revisão consolida o design; não fecha E0, não comprova implementação e não atribui porcentagem sem evidência. O histórico do protótipo no TDD não foi reauditado nesta atualização.

| Estágio | Entrega planejada | Situação demonstrável nesta revisão |
| --- | --- | --- |
| E0 — alinhamento e linha de base | Decisões, parâmetros, responsáveis e referência | Decisões ampliadas; manifesto, parâmetros e responsáveis ainda pendentes |
| E1 — núcleo de regras | Catálogo, recursos, ações, turnos e eventos verificáveis | Contrato definido parcialmente; nenhuma implementação nova aceita |
| E2 — personagens e preparação | Perfil persistente e configurações | Planejado; sem aceite novo |
| E3 — sessão e autoridade | Papéis, capacidade, rede e reconexão | Política de pausa definida; viabilidade técnica pendente |
| VS — encontro integrado mínimo | Três personagens, perfil, IA básica, UI/rede e dois modos | Planejado antes do aprofundamento E4 |
| E4 — IA dedicada | Diretor, encontro, chefe, ator e laboratório headless | Hierarquia escolhida; técnicas individuais e aceite pendentes |
| E5 — masmorra completa | Cavernas Ígneas e integração aprofundada | Referência escolhida; conteúdo/manifesto ainda não entregues |
| E6 — MVP validado | Sessões reais Mac/Windows, progressão e playtest | Sem validação do novo combate |
| E7/E8 — catálogo e expansões | Pacotes incrementais e opcionais | Posteriores ao MVP |

E4 mantém estágio exclusivo. Planejar sua arquitetura primeiro não dispensa E1 nem a fatia VS; visual final não bloqueia o laboratório. Estado de execução por critério pertence ao tracker, não a esta tabela de diagnóstico documental.

## Pendências sem reabrir decisões fechadas

| ID | Falta definir/verificar | Bloqueia | Ação e responsável |
| --- | --- | --- | --- |
| PEND-01 | Raças, facções e kit de quatro classes definidos; faltam faixa final, equipamentos, consumíveis e contratos por habilidade | Catálogo jogável E1 / preparação E2 | Idealizador + regras; propor recorte sem repetir o questionário de iniciativa |
| PEND-02 | Modelos e grade definidos; faltam conversões numéricas, defesas, orçamento e dados de resolução | Encontro verificável E1 | Regras especifica tabela de resolução e fixtures; números não viram balanceamento aprovado por conveniência |
| PEND-03 | Custos, regeneração, recargas seletivas, ameaça/taunt e parâmetros dos totens | Recursos/combate E1 e equilíbrio E5 | Regras propõe dados experimentais versionados e critérios de avaliação |
| PEND-04 | Ordem macro, duração comum e testes por dano definidos; faltam concorrência fina, abertura e exceções | Agendador definitivo E1 | Engenharia/regras propõe tabela de transições compatível com os relógios aceitos; idealizador decide consequências de produto |
| PEND-05 | Entrada tardia antes da primeira ativação, saída/retorno de participantes, invocações e visibilidade filtrada dos blocos | E1/E3 | Especificar vida útil e informação autorizada sem turno extra nem vazamento |
| PEND-06 | Ressurreição, recuperação de recursos, fuga e estado de totens/efeitos no wipe | Derrota/retomada E1/E3/E5 | Regras + persistência, preservando encontros concluídos e deduplicação |
| PEND-07 | Comandos na borda do prazo, pausa sobreposta, autenticação, retorno e perda do host; suporte real SDK | Robustez E3 | Rede verifica versões e escreve cenários; 60 s de pausa não é garantia técnica de reconexão |
| PEND-08 | Manifesto completo de Cavernas Ígneas, patch/fontes e adaptações topológicas/de mecânicas | CON-06 e conteúdo E5 | Conteúdo pesquisa fonte original e registra divergências; nenhum inventário validado nesta revisão |
| PEND-09 | Técnica individual de IA, dados de percepção, contratos implementáveis e métricas PARAM-01/02/03 | Aprofundamento E4 | Regras/IA detalha proposta existente em ADR-0006 sem presumir aprovação de pesos/HSM/utility |
| PEND-10 | Responsáveis, referência técnica atual, CI, plataformas mínimas e demais PARAM; política de faltas e de mestre | Encerramento E0 / aceite de marcos | Equipe registra decisões/evidências; não marcar critérios concluídos por aprovação do design |

## Próximo incremento recomendado [PROPOSTA]

Preparar E1-A: estado/recursos, comando validado, início atômico de habilidade e eventos, com fixture mínima explicitamente experimental. Pode avançar em partes independentes enquanto PEND-01 a PEND-04 são fechadas; o encontro completo e o agendador definitivo dependem delas. Não começar por IA completa nem migração visual abrangente.

Antes de iniciar cada tarefa: cumprir DoR, registrar critério e responsável no tracker; antes de concluir: evidência e DoD. Não há código/build/teste funcional novo nesta revisão documental.


## Revisão 2.5

Decisões recentes no [documento 11](11-REGRAS-EXPLORACAO-E-KITS.md); [documento 12](12-PRIMEIRO-INCREMENTO.md) especifica E1-A com fixtures e bloqueios do encontro completo. Nenhuma implementação aceita por esta revisão.

---

<!-- fonte: 11-REGRAS-EXPLORACAO-E-KITS.md -->

# RPGzin | Regras recentes, exploração e kits

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Autoridade e substituições

[DECIDIDO] Respostas expressas posteriores à v2.4, IDs DEC-41 a DEC-55 no GDD. Decisão de design não significa implementação, equilíbrio ou fidelidade histórica validada. Substituem seis atributos SRD, trio limitado a guerreiro/xamã/mago, seis raças e exclusão de guerreiro Protection. Mantêm grupo com três personagens. Propostas de paladino tauren e xamã anão foram descartadas em favor das combinações Vanilla.

## Resolução, grade e relógios

Cinco atributos: Força, Agilidade, Vigor, Intelecto, Espírito. Vigor fundamenta resistência da preparação com d20 e dificuldade preservada; falta conversão atributo→bônus. Espírito influencia regeneração, sem mudar o início regular. Agilidade fundamenta iniciativa. Rolagens automáticas, animação opcional curta, histórico de dado/bônus/total, sem confirmação extra; 1/20 não decidem testes automaticamente.

Acerto percentual, armadura reduz dano físico percentualmente; dano/cura com faixa pequena variável. Críticos para efeitos diretos elegíveis; periódicos somente por exceção. Cura válida sem acerto. Fórmulas, limites, multiplicadores, resistências e arredondamento pendentes.

Passos retos/diagonais com mesmo custo, sem cortar quinas. Alcance direto pela mesma métrica, separado de caminho e visão. Movimento divisível, sem ampliar orçamento; mover após iniciar preparação cancela. Atravessa aliados sem terminar ocupado; inimigos bloqueiam. Atores não bloqueiam visão; obstáculos opacos e portas fechadas bloqueiam.

Início regular: periódicos devidos, consequências e testes de Vigor por evento real de dano; conclusão válida da preparação; depois mana e recargas. Pulsos de totens continuam no início regular do xamã. Turnos sem ação processam relógios uma vez. Duração comum conta próximos turnos regulares do alvo e expira ao final; aplicação no turno em andamento não o conta. Ordem entre dois periódicos concorrentes e mortes simultâneas ainda exige contrato.

## Exploração e detecção

[DECIDIDO] Limite de separação fora do combate: aviso e bloqueio de afastamento adicional, permitindo retorno. [PROPOSTA] Usar maior distância por caminho caminhável entre participantes em vez de centro móvel. Valor, mortos/desconectados, portas e recuperação de separação já existente ainda precisam de especificação. Não há distância em casas aprovada.

[PROPOSTA DE CONTROLE] WASD contínuo por casas e clique alternativo, com personagem próprio selecionado. A ideia foi discutida, mas a aprovação da visão tática não fixou todos os detalhes da entrada; confirmar esquema definitivo antes de implementação. Não autoriza deslocamento em tempo real durante combate.

Entrar na sala não inicia combate. Ação hostil válida, inclusive provocação sem dano quando disponível, ou detecção por hostil disparam combate. Preparação hostil inicia combate ao começar, com custo normal e conclusão no próximo turno regular. Aggro, níveis, furtividade/percepção e vínculos de mobs precisam de dados da referência; sem raio numérico validado. Alertas/patrulhas podem juntar outros mobs, sem ativar a sala inteira por conveniência.

Parar exploração livre na transição e preservar posições reais do grupo, sem teleporte. Personagens já presentes entram na abertura, não são ingresso tardio DEC-33. Iniciador por habilidade tem primeiro turno excepcional, gasto da ação apropriada e nenhuma segunda ativação na primeira rodada; depois segue fila normal. Não promove aliados do bloco junto. Detecção usa fila normal. Ainda especificar término da abertura, blocos excepcionais, comandos concorrentes, habilidade bônus como abertura e efeitos de início; não conceder ataque gratuito pela interface.

## Prontidão e visão tática

Qualquer jogador solicita prontidão, colegas sinalizam. Todas as confirmações não iniciam combate e ausência de confirmação não o impede. Não protege contra detecção. Regras de limpar sinalização após mudanças de estado ainda pendentes.

Exploração com interface reduzida e grade discreta; combate com apresentação tática completa. Visão tática opcional e individual na exploração sem pausa no mundo. Exibe grade, distâncias, áreas, auras conhecidas e obstáculos; consultar não executa habilidade nem gasta recurso. Mesmos cálculos do núcleo e informações autorizadas, sem revelar ocultos. Aggro calculável com incertezas, sem garantia contra patrulhas. Ângulo/zoom/atalho não escolhidos.

## Raças e classes

Três personagens por grupo. Catálogo: paladino Protection; xamã Restoration; mago Frost; guerreiro Arms ou Protection. Padrão paladino/xamã/mago, pronto e editável. Alternativas não significam quatro vagas nem qualquer composição equilibrada.

| Facção | Raça | Paladino | Xamã | Mago | Guerreiro |
| --- | --- | --- | --- | --- | --- |
| Aliança | Humano | Sim | Não | Sim | Sim |
| Aliança | Anão | Sim | Não | Não | Sim |
| Aliança | Gnomo | Não | Não | Sim | Sim |
| Aliança | Elfo noturno | Não | Não | Não | Sim |
| Horda | Orc | Não | Sim | Não | Sim |
| Horda | Tauren | Não | Sim | Não | Sim |
| Horda | Troll | Não | Sim | Sim | Sim |
| Horda | Renegado | Não | Não | Sim | Sim |

Grupos mistos ativos por padrão, desativáveis na sala; cura/suporte entre aliados normalmente. Isso não libera combinações adicionais de raça/classe.

## Catálogo aprovado para laboratório

Seleção por função, sem fixar níveis/ranks/desbloqueios definitivos nem toda a árvore de talentos. Configurações podem compartilhar habilidades respeitando requisitos. Cada definição histórica ainda precisa de validação de versão, efeitos e requisitos antes de implementação.

| Classe | Habilidades | Quantidade |
| --- | --- | --- |
| Paladino | Aura de Devoção; Fúria Íntegra; Selo da Retidão; Julgamento; Consagração; Escudo Sagrado; Martelo da Justiça; Luz Sagrada | 8 |
| Xamã | Onda Curativa; Raio; Choque Terreno; Totem Pele de Pedra; Totem Calcinante; Totem Fonte de Cura; Totem Graça do Ar | 7 |
| Mago | Seta de Gelo; Nova Congelante; Polimorfia; Contrafeitiço; Armadura Gélida; Explosão Arcana | 6 |
| Guerreiro, catálogo compartilhado | Golpe Heroico; Dilacerar; Cortar Tendão; Investida; Grito de Batalha; Provocar; Fender Armadura; Bloqueio com Escudo; Pancada com Escudo; Revanche; Grito Desmoralizador | 11 |

32 habilidades mais sistema comum de básico. Paladino sem provocação importada/adaptada; aumentar ameaça não equivale a forçar alvo. Selos/Julgamento, bloqueio, alvos/ameaça de totens e requisitos de postura ainda precisam de contrato. Manual antigo pode conter descrições de fases anteriores de Vanilla; não substitui manifesto do patch.

## Básico, raiva e posturas

Básico complementar opcional, no máximo um por turno regular, independente de ação bônus. Botão direito no inimigo válido dentro do alcance da arma comanda o ataque no próprio turno, sem caminhar automaticamente. Não acrescentar um básico por skill, alvo de área ou bônus. Sem skill disponível, pode usar somente básico, sem segundo golpe. Habilidade que incorpora/substitui golpe não ganha básico duplicado. Enquanto prepara magia, sem básico; instantânea por si só não o impede. Compatibilidade por arma/ação, sem bônus universal a todas as classes.

Alvo explícito e revalidado, sem escolher outro por proximidade. Ao terminar turno voluntariamente, só atacar se intenção/alvo tiverem sido armados explicitamente. Timeout não dispara ataque nem substitui jogador ausente. Definir momento da oportunidade, erro/esquiva, cancelamento e movimento. Golpe Heroico aprimora oportunidade única; geração de raiva desse golpe ainda precisa de decisão.

Raiva por básico com dano, dano sofrido e geradores explícitos; gastos não geram automaticamente de volta. Quantidades pendentes. Laboratório começa cada combate em zero e descarta saldo ao sair: simplificação própria, não cópia do decaimento Vanilla.

Batalha/Defesa trocáveis pela única ação bônus; requisitos por habilidade/equipamento. Retenção/perda de raiva e modificadores das posturas pendentes. Bloquear/esquivar/aparar libera uma oportunidade de Revanche até fim do próximo turno regular; novos gatilhos renovam sem acumular.

## Verificação e limites

Fonte de aprovação: respostas do idealizador nesta conversa. Referências auxiliares: [matriz oficial](https://news.blizzard.com/en-us/article/23090134/wow-classic-primer-for-new-players) e [manual](https://us.media.blizzard.com/manuals/wow/wow-classic-manual-enUS.pdf). Sem nova validação histórica integral das 32 habilidades ou medição de equilíbrio nesta consolidação.

Critérios relacionados: REG-01/02/03/06/07/08, SES-07, PER-02/03 e IA-02/05/09/10, conforme etapas do roadmap. Próximo incremento e bloqueios no [documento 12](12-PRIMEIRO-INCREMENTO.md).

---

<!-- fonte: 12-PRIMEIRO-INCREMENTO.md -->

# RPGzin | Primeiro incremento e lacunas impeditivas

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Objetivo [PROPOSTA TÉCNICA]

E1-A: núcleo pequeno de recursos, comando validado, início atômico de habilidade e eventos. Não implementar 32 habilidades simultaneamente nem esperar equilíbrio final para construir infraestrutura. Essa entrega não equivale a encontro jogável ou IA completa. E4 e fatia VS mantidos.

## Contrato mínimo proposto

1. Recurso com atual, máximo e tipo; invariantes 0 ≤ atual ≤ máximo.
2. Comando com ID, autor, habilidade, alvo, revisão e identidade validável. Separar validações de formato, permissão, turno, requisitos, alcance e saldo. Rejeição não altera estado, ações ou recursos.
3. Início válido consome recurso e orçamento atomicamente, produzindo evento resolvido; não aplicar meio comando.
4. Repetir commandId não cobra novamente nem duplica efeito/evento. Distinguir início, conclusão e cancelamento.
5. Executor comum a humano e máquina, sem UI/rede no teste de regras. Inspecionar base antes de escolher biblioteca ou mudar assemblies.
6. Aleatoriedade/relógio injetáveis; reaplicar evento não sorteia novamente. Fixtures não são balanceamento.

## Fixtures aritméticas ilustrativas [PROPOSTA]

| Caso | Entrada | Resultado esperado |
| --- | --- | --- |
| Gasto válido | Mana 10/10, custo 3 | Mana 7 e um início |
| Sem saldo | Mana 2/10, custo 3 | Rejeição sem gasto ou início |
| Reenvio do ID válido | Mesmo comando já processado | Continua 7, sem cobrança nova |
| Alvo inválido no início | Mana 10, custo 3 | Sem início, ações preservadas e mana 10 |
| Cancelar após início válido | Iniciar por 3 e cancelar | Continua 7, sem reembolso |

Números não pertencem a classe/habilidade real. Testar comportamento observável, não espelhar implementação.

## Bloqueios do encontro completo

| Área | Pendência |
| --- | --- |
| Matemática | Conversões de atributos, acerto/crítico, mitigação/resistências, bloqueio/esquiva/aparo, dano/cura e orçamento de movimento |
| Ações | Custo de cada habilidade, oportunidade do básico/Golpe Heroico, raiva na mudança de postura |
| Mecânicas | Selos/Julgamento, escudos, controles/imunidades, alvos/ameaça de totens, Consagração e efeitos concorrentes |
| Exploração | Raio de aggro, cálculo do limite de separação, mortes/desconexões, controles e transição da abertura |
| Conteúdo | Manifesto/patch/fontes da masmorra e das habilidades; equipamentos, consumíveis e níveis finais |
| Rede/operação | Credencial, retorno, fronteira do prazo, pausas sobrepostas e perda do host; responsáveis/CI |
| Recuperação | Ressurreição, valores pós-wipe, fuga e estado de efeitos/totens |

Propostas técnicas podem avançar independentemente; consequências de produto ainda abertas precisam de decisão antes de virar regra.

## Calibração proposta

Medir dano total por turno (skill + básico + periódicos/procs), sobrevivência, recursos, ameaça, espera e ações disponíveis. Comparar paladino/guerreiro tanque nas mesmas condições, sem exigir kits idênticos. Cobrir erros, recursos baixos, múltiplos inimigos, controle e preparação interrompida. Avaliar normalização por velocidade da arma para não favorecer injustamente golpe lento por turno; fórmula ainda não aprovada. Guardar versões e parâmetros. Simulações não provam diversão; playtest avalia clareza e experiência.

## Situação

Proposta documental: sem implementação, testes funcionais ou CI executados nesta revisão. Fixar responsável e evidência antes de marcar tarefas prontas/concluídas.

---

<!-- fonte: TRACKER-MODELO.md -->

# RPGzin | Modelo de acompanhamento

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Modelo de uso [PROPOSTA]

Copiar para GitHub Projects ou ferramenta equivalente [A DEFINIR]. Esta é a única fonte de estado vivo sugerida; manter links de evidência e versão junto do item. Estado inicial proposto significa que ainda não há aceite de implementação, mesmo para um pilar [DECIDIDO]. Campos de nomes e estimativas não são preenchidos por inferência.

Estados permitidos e definições: [06-GUIA-DE-CONTRIBUICAO.md](06-GUIA-DE-CONTRIBUICAO.md). Dependências específicas são refinadas da tabela do roadmap antes de passar por DoR. Não somar peso do critério arquitetural e funcional que usam a mesma implementação sem decompor trabalho exclusivo.

| ID | Responsável | Dependência | Tamanho estimado | Critério | Estado | Referência da implementação | Evidência | Impedimento |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| E0-01 | [definir] | [definir conforme roadmap] | [definir] | Registrar recorte de conteúdo, tamanho do grupo, modo de combate, facções e papel do mestre, distinguindo decisões de propostas. | proposto |  |  |  |
| E0-02 | [definir] | [definir conforme roadmap] | [definir] | Identificar uma referência limpa, uma tag e roteiro reproduzível da base, preservando trabalho existente. | proposto |  |  |  |
| E0-03 | [definir] | [definir conforme roadmap] | [definir] | Registrar parâmetros de aceite e equipamento de referência antes de medir resultados. | proposto |  |  |  |
| REG-01 | [definir] | [definir conforme roadmap] | [definir] | Aceitar configurações compatíveis e rejeitar incompatíveis de raça, classe, função, habilidades e equipamentos no núcleo. | proposto |  |  |  |
| REG-02 | [definir] | [definir conforme roadmap] | [definir] | Resolver ação, recurso, recarga, efeito periódico, distância e visão conforme convenção documentada. | proposto |  |  |  |
| REG-03 | [definir] | [definir conforme roadmap] | [definir] | Resolver ameaça de dano/cura, provocação, expiração, interrupções, controle e imunidades por regras explícitas. | proposto |  |  |  |
| REG-04 | [definir] | [definir conforme roadmap] | [definir] | Demonstrar efeitos distintos de proteção, cura e dano no encontro de laboratório. | proposto |  |  |  |
| REG-05 | [definir] | [definir conforme roadmap] | [definir] | Impedir mudança de ficha ativa por alteração do arquivo local após início da aventura. | proposto |  |  |  |
| PER-01 | [definir] | [definir conforme roadmap] | [definir] | Salvar e recarregar identidade, aparência, evolução, inventário e configurações do personagem. | proposto |  |  |  |
| PER-02 | [definir] | [definir conforme roadmap] | [definir] | Trocar DPS/tanque pela interface de preparação, carregar configuração salva e reorganizar a barra. | proposto |  |  |  |
| PER-03 | [definir] | [definir conforme roadmap] | [definir] | Cancelar prontidão ao mudar configuração e impedir início com ficha inválida. | proposto |  |  |  |
| PER-04 | [definir] | [definir conforme roadmap] | [definir] | Informar itens/habilidades ausentes e apresentar o conjunto básico proposto somente se autorizado no escopo. | proposto |  |  |  |
| SES-01 | [definir] | [definir conforme roadmap] | [definir] | Hospedar como jogador sem acesso aos comandos de mestre; impedir controle do personagem de outro cliente. | proposto |  |  |  |
| SES-02 | [definir] | [definir conforme roadmap] | [definir] | Propagar a capacidade configurada ao núcleo, lobby, entradas, aprovação de conexões e Relay. | proposto |  |  |  |
| SES-03 | [definir] | [definir conforme roadmap] | [definir] | Publicar somente visão e informações permitidas por papel, inclusive para a interface do host-jogador. | proposto |  |  |  |
| SES-04 | [definir] | [definir conforme roadmap] | [definir] | Concluir investigação de reconexão da versão usada e validar recuperação do mesmo personagem sem apropriação por outro cliente. | proposto |  |  |  |
| SES-05 | [definir] | [definir conforme roadmap] | [definir] | Tratar perda de cliente/host com mensagem clara, pausa/retorno conforme política e abertura do checkpoint quando disponível. | proposto |  |  |  |
| VS-01 | [definir] | [definir conforme roadmap] | [definir] | Executar um encontro pequeno em rede com três personagens, UI mínima e ambos os modos de condução. | proposto |  |  |  |
| VS-02 | [definir] | [definir conforme roadmap] | [definir] | Persistir pelo menos um personagem e reutilizá-lo na sessão em rede da fatia vertical. | proposto |  |  |  |
| VS-03 | [definir] | [definir conforme roadmap] | [definir] | Registrar problemas de integração e revisar a decisão de aprofundar a IA. | proposto |  |  |  |
| IA-01 | [definir] | [definir conforme roadmap] | [definir] | Conduzir a masmorra sintética de teste do início ao fim sem mestre, incluindo iniciativa, objetivos e encerramento. | proposto |  |  |  |
| IA-02 | [definir] | [definir conforme roadmap] | [definir] | Selecionar alvos conforme ameaça/provocação, expiração e exceções declaradas. | proposto |  |  |  |
| IA-03 | [definir] | [definir conforme roadmap] | [definir] | Evitar travessia de obstáculos, loops e paralisação por falta de alvo/caminho. | proposto |  |  |  |
| IA-04 | [definir] | [definir conforme roadmap] | [definir] | Submeter ações da IA ao executor comum e aplicar alternativa segura quando rejeitadas. | proposto |  |  |  |
| IA-05 | [definir] | [definir conforme roadmap] | [definir] | Restringir decisão à percepção/memória autorizada, sem ler intenção não confirmada ou informação oculta indevida. | proposto |  |  |  |
| IA-06 | [definir] | [definir conforme roadmap] | [definir] | Executar fases de chefe, interrupções e sinais com oportunidade legal de reação. | proposto |  |  |  |
| IA-07 | [definir] | [definir conforme roadmap] | [definir] | Resolver fuga, derrota e reinício sem duplicar atores, objetivos, recompensas ou progresso. | proposto |  |  |  |
| IA-08 | [definir] | [definir conforme roadmap] | [definir] | Reproduzir eventos com versão, configuração, conteúdo, semente e comandos idênticos. | proposto |  |  |  |
| IA-09 | [definir] | [definir conforme roadmap] | [definir] | Avaliar equilíbrio da masmorra real em composições suportadas e situações adversas. | proposto |  |  |  |
| IA-10 | [definir] | [definir conforme roadmap] | [definir] | Avaliar clareza, justiça e diversão em playtest humano e revisar problemas encontrados. | proposto |  |  |  |
| IA-11 | [definir] | [definir conforme roadmap] | [definir] | Medir orçamento de tempo de decisão no equipamento de referência. | proposto |  |  |  |
| CON-01 | [definir] | [definir conforme roadmap] | [definir] | Carregar masmorra versionada por dados com entradas, caminhos, encontros, objetivos e recompensas válidos. | proposto |  |  |  |
| CON-02 | [definir] | [definir conforme roadmap] | [definir] | Concluir a masmorra completa nos dois modos com estrutura, mobs e chefes da referência definida em CON-06/07. | proposto |  |  |  |
| CON-03 | [definir] | [definir conforme roadmap] | [definir] | Revalidar na masmorra real os contratos aceitos em IA-01 a IA-08 e IA-11. | proposto |  |  |  |
| CON-04 | [definir] | [definir conforme roadmap] | [definir] | Aceitar cada pacote Classic com regras, salvamentos e suporte nos dois modos. | proposto |  |  |  |
| CON-05 | [definir] | [definir conforme roadmap] | [definir] | Avaliar cada expansão/opcional com compatibilidade e justificativa de produto. | proposto |  |  |  |
| MVP-01 | [definir] | [definir conforme roadmap] | [definir] | Concluir sessão do grupo-alvo sem mestre e repetir roteiro no modo com mestre. | proposto |  |  |  |
| MVP-02 | [definir] | [definir conforme roadmap] | [definir] | Receber recompensas, salvar e reutilizar personagens em uma nova sessão após encerrar o jogo. | proposto |  |  |  |
| MVP-03 | [definir] | [definir conforme roadmap] | [definir] | Executar builds reais Mac e Windows em redes domésticas distintas. | proposto |  |  |  |
| MVP-04 | [definir] | [definir conforme roadmap] | [definir] | Distribuir uma candidata de teste com documentação, instruções e limitações conhecidas. | proposto |  |  |  |
| BASE-01 | [definir] | [definir conforme roadmap] | [definir] | Avaliar base explorável somente depois de testar o lobby funcional; manter fora do requisito confirmado. | proposto |  |  |  |
| ARQ-01 | [definir] | [definir conforme roadmap] | [definir] | SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional. | proposto |  |  |  |
| ARQ-02 | [definir] | [definir conforme roadmap] | [definir] | Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores. | proposto |  |  |  |
| ARQ-03 | [definir] | [definir conforme roadmap] | [definir] | Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste. | proposto |  |  |  |
| ARQ-04 | [definir] | [definir conforme roadmap] | [definir] | Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2. | proposto |  |  |  |
| ARQ-05 | [definir] | [definir conforme roadmap] | [definir] | IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente. | proposto |  |  |  |
| ARQ-06 | [definir] | [definir conforme roadmap] | [definir] | Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais. | proposto |  |  |  |
| ARQ-07 | [definir] | [definir conforme roadmap] | [definir] | Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR]. | proposto |  |  |  |
| ARQ-08 | [definir] | [definir conforme roadmap] | [definir] | Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4. | proposto |  |  |  |
| ARQ-09 | [definir] | [definir conforme roadmap] | [definir] | Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente. | proposto |  |  |  |
| ARQ-10 | [definir] | [definir conforme roadmap] | [definir] | Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário. | proposto |  |  |  |
| ARQ-11 | [definir] | [definir conforme roadmap] | [definir] | Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR]. | proposto |  |  |  |
| ARQ-12 | [definir] | [definir conforme roadmap] | [definir] | Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13. | proposto |  |  |  |
| ARQ-13 | [definir] | [definir conforme roadmap] | [definir] | Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio. | proposto |  |  |  |
| ARQ-14 | [definir] | [definir conforme roadmap] | [definir] | Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem. | proposto |  |  |  |
| ARQ-15 | [definir] | [definir conforme roadmap] | [definir] | Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador. | proposto |  |  |  |
| OBS-01 | [definir] | [definir conforme roadmap] | [definir] | Registrar logs estruturados com nível, versão, sequence, sessionId, encounterInstanceId, actorId e código de decisão/erro. | proposto |  |  |  |
| OBS-02 | [definir] | [definir conforme roadmap] | [definir] | Restringir logs/snapshots da interface por papel e emitir métricas de sessão e reconexão. | proposto |  |  |  |
| OBS-03 | [definir] | [definir conforme roadmap] | [definir] | Vincular playtest estruturado, incidentes e métricas às versões de código/conteúdo. | proposto |  |  |  |
| LOC-01 | [definir] | [definir conforme roadmap] | [definir] | Externalizar todos os textos novos de UI em chaves de localização e separar IDs de conteúdo dos rótulos. | proposto |  |  |  |
| LOC-02 | [definir] | [definir conforme roadmap] | [definir] | Disponibilizar textos PT-BR do recorte e avaliar EN como alvo opcional. | proposto |  |  |  |
| ACC-01 | [definir] | [definir conforme roadmap] | [definir] | Permitir tamanho de fonte ajustável, foco perceptível e contraste legível. | proposto |  |  |  |
| ACC-02 | [definir] | [definir conforme roadmap] | [definir] | Expressar sinais de combate por texto/forma/ícone além de cor. | proposto |  |  |  |
| CI-01 | [definir] | [definir conforme roadmap] | [definir] | Definir pipeline de núcleo, testes e builds Mac/Windows por commit/PR, com revisão antes de integração. | proposto |  |  |  |
| REQ-NF-01 | [definir] | [definir conforme roadmap] | [definir] | Tempo de decisão da IA | proposto |  |  |  |
| REQ-NF-02 | [definir] | [definir conforme roadmap] | [definir] | Latência em rede doméstica | proposto |  |  |  |
| REQ-NF-03 | [definir] | [definir conforme roadmap] | [definir] | Plataformas e versões mínimas | proposto |  |  |  |
| REQ-NF-04 | [definir] | [definir conforme roadmap] | [definir] | Tamanho de build | proposto |  |  |  |
| REQ-NF-05 | [definir] | [definir conforme roadmap] | [definir] | Taxa de quadros e estabilidade visual | proposto |  |  |  |
| SES-06 | [definir] | [definir conforme roadmap] | [definir] | Integrar diretor e políticas de IA aprofundadas ao transporte real, mantendo papéis e projeções filtradas. | proposto |  |  |  |
| CON-06 | [definir] | [definir conforme roadmap] | [definir] | Completar manifesto/patch/fontes de Cavernas Ígneas Vanilla já escolhida, cobrindo topologia, população e chefes. | proposto |  |  |  |
| CON-07 | [definir] | [definir conforme roadmap] | [definir] | Cobrir a estrutura, mobs e chefes da referência completa, com cada adaptação de representação/combate documentada. | proposto |  |  |  |
| CON-08 | [definir] | [definir conforme roadmap] | [definir] | Preservar população, chefes e estrutura da referência durante a condução automática. | proposto |  |  |  |
| ARQ-16 | [definir] | [definir conforme roadmap] | [definir] | Implementar responsabilidades distintas de diretor, encontro, chefe e ator sobre um executor autoritativo comum. | proposto |  |  |  |
| REG-06 | [definir] | [definir conforme roadmap] | [definir] | Resolver iniciativa estável, desempates, blocos por rodada, seleção elegível e entrada tardia conforme contrato 09. | proposto |  |  |  |
| REG-07 | [definir] | [definir conforme roadmap] | [definir] | Resolver mana, preparação e totens segundo os relógios e cancelamentos aprovados. | proposto |  |  |  |
| REG-08 | [definir] | [definir conforme roadmap] | [definir] | Resolver morte a zero PV e contrato de wipe/checkpoint sem cura comum ressuscitar nem recompensa duplicada. | proposto |  |  |  |
| SES-07 | [definir] | [definir conforme roadmap] | [definir] | Aplicar escolha confirmada, prazos, pausa limitada e projeção da iniciativa sem vantagem por duplicação de comandos ou vazamento de ocultos. | proposto |  |  |  |

## Registro de parâmetros [PROPOSTA]

| ID | Valor/limite | Responsável nominal | Método/ADR | Evidência da definição |
| --- | --- | --- | --- | --- |
| PARAM-01 | [definir em E0] | [definir] | Regras/IA propõe N sementes, composições, mapas e casos adversos; equipe aprova matriz antes de rodar. N não preenchido. |  |
| PARAM-02 | [definir em E0] | [definir] | Regras/IA mede baseline no equipamento de referência; escolhe percentil, orçamento por decisão e limite de watchdog com idealizador. |  |
| PARAM-03 | [definir em E0] | [definir] | Regras/IA define teto de operações, turnos sem progresso e tentativas; separa espera legítima de travamento, com fixture para cada caso. |  |
| PARAM-04 | [definir em E0] | [definir] | Design e playtest definem dificuldade, composição, política de recursos e faixas de duração/resultado; rever apenas por decisão registrada, nunca para esconder falha. |  |
| PARAM-05 | [definir em E0] | [definir] | Playtest e idealizador escolhem amostra, diversidade, questionário e escala antes da coleta; manter ao menos duas rodadas da v1. |  |
| PARAM-06 | Pausa: 60 s/jogador/combate; janela técnica pendente | [definir] | Pausa de UX aprovada: 60 s por jogador por combate, saldo não renovável; rede/persistência verifica suporte SDK, janela técnica e prova de propriedade. |  |
| PARAM-07 | [definir em E0] | [definir] | Rede define redes-alvo, RTT/jitter/perda, confirmação visível, tamanho e limites de envelopes/listas, faixa N e custos Relay. |  |
| PARAM-08 | [definir em E0] | [definir] | Interface/engenharia mede builds e quadros; escolhe SO/arquiteturas/hardware, resolução, percentis, limites de tamanho e FPS com idealizador. |  |
| PARAM-09 | [definir em E0] | [definir] | Interface/arte e playtest escolhem contraste, intervalo de fontes, escala e casos de foco com referência registrada; medir e testar sem cor. |  |
| PARAM-10 | [definir em E0] | [definir] | Engenharia e idealizador definem schema, exportação local, retenção, nível padrão e tratamento de dados pessoais/ocultos. |  |

## Modelo de subentrega

ID com sufixo; ID pai; responsável; dependências; estimativa; critério; estado; implementação; evidência; impedimento. Escolhas de produto e aceite de ADR são registrados à parte, sem marcar tarefa concluída por decisão textual.


## Recorte vigente 2.5

DEC-41 a DEC-55 e documentos 11/12 atualizam o recorte sem marcar tarefas concluídas. E1-A proposto: recursos, validação, gasto atômico e eventos, vinculado a REG-02/ARQ-08. Responsável, implementação e evidência ainda não preenchidos. Não confundir catálogo de quatro classes com capacidade de quatro personagens.

---

<!-- fonte: CHANGELOG-DO-DOCUMENTO.md -->

# RPGzin | Changelog da documentação

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Versão 2.5 — data da revisão: 01/12/2026

Consolida DEC-41 a DEC-55 após PR #13: atributos Vanilla, resolução, grade, exploração/aggro/abertura, prontidão/visão tática, relógios, oito raças, facções mistas por padrão, quatro classes/cinco configurações, 32 habilidades e básico/raiva/posturas. Guerreiro Protection retorna; paladino sem provocação adicionada. Documentos 11/12 separam decisões, propostas e fixtures de valores balanceados. Sem código, assets, testes executáveis ou configuração; sem aceite funcional novo.

## Versão 2.4 — data da revisão: 01/12/2026

Consolidação única sobre a versão 2.1 publicada: decisões de mana, recorte e questionários de combate. As revisões intermediárias de planejamento 2.2/2.3 não constam como versões publicadas no remoto inspecionado; seu conteúdo aprovado é incorporado aqui. Fonte de aprovação: respostas expressas do idealizador nesta conversa. O texto externo do Claude serve como proposta analisada, não fonte de autoridade; mudanças contraditórias foram descartadas.

Incluídos DEC-13 a DEC-40, contrato 09, diagnóstico 10 e ADR-0020/0021/0022. ADR-0017 aceita o trio. Registrada substituição da ordenação individual estrita pela iniciativa por blocos. Corrigidos recorte com sacerdote/cinco personagens, primeira masmorra ainda indefinida e relógios globais por rodada. Casos ainda não definidos permanecem pendentes; números 10/60/60 s são parâmetros iniciais de teste, não resultados medidos.

Revisão documental baseada no main `3b55cab066ae1e9c95ccc6a1508c19506bea6516`. Sem nova auditoria funcional da Unity, builds ou testes do motor. Progresso documental não fecha E0/E1. Publicação em branch/PR de documentação, sem mesclar automaticamente e sem alterar código/assets/configuração.

## Versão 2.1 — data da revisão: 30/11/2026

Registradas as confirmações do idealizador: turnos/isometria, fidelidade estrutural e de mobs/chefes completos, manutenção da fatia integrada e direção hierárquica. Acrescentados documento 08, ADR-0018/0019 e requisitos ARQ-16/CON-06/07/08. ADR-0001 aceito; ADR-0006 permanece proposta de detalhamento. Corrigidas referências atuais a masmorra curta/dois chefes; consolidado sincronizado. Nenhuma implementação nova foi aceita por esta atualização.

Arquivos de planejamento são preparados para revisão documental em branch própria, preservando as alterações locais do jogo. O PR anterior da blueprint foi mesclado; a direção nova não implica que E0 ou qualquer implementação esteja concluída.

## Versão 2.0 — data da revisão: 30/11/2026

Reorganização da blueprint 1.0 em documentos de função única; decisões do idealizador preservadas literalmente; recorte e arquitetura continuam propostas. Adicionados rastreabilidade, métodos/parametrização, ADRs, fatia vertical, testes, riscos, RACI, CI/DoR/DoD, observabilidade, localização e acessibilidade. Resumo item a item em 00-RESUMO-DAS-MUDANCAS.md.

A reescrita usa como base o documento RPGzin-Blueprint-WoW-Revisao.md e o pedido PROMPT-GPT-RPGzin-Blueprint-v2.md. Não houve nova auditoria técnica do jogo. Fatos do repositório não foram ampliados além da fonte original. Arquitetura/SDK/licenças sem informação ficam [A VERIFICAR]; metas e pessoas ficam [definir].

Referência histórica da v1: checkout local Jota0404/RPGzin-Prototipo, feature/grimoire-menu-lobby, commit 90186ba, com alterações locais em GrimoireMenu.cs, SessionMenu.cs, fontes Bitter e Assets/_Recovery. A origem registrou leitura de código/documentação sem execução de jogo/testes/builds e sem verificar coincidência com remoto. Números históricos de testes referem-se às versões antigas, não à nova proposta.

A fonte consolidava README, docs/SITUACAO.md, docs/RETOMADA.md, docs/GRIMORIO-AUDITORIA.md e regras do protótipo; a situação histórica citada era anterior à revisão. Não havia blueprint independente localizado. Esses relatos de autoria foram retirados do corpo dos documentos.

As propostas v2 foram produzidas em diretório de planejamento separado. Nenhuma alteração do código do jogo, commit, push, tag, branch, PR, .gitignore, licença ou CI foi executada para este pacote. Alterações locais anteriores permanecem trabalho preexistente. Isso não equivale a garantir que outros processos não modifiquem o checkout.

### Mapa de fontes herdadas

- README.md, docs/SITUACAO.md e docs/RETOMADA.md: visão, restrições e resultados históricos.
- docs/GRIMORIO-AUDITORIA.md, GrimoireMenu.cs e SessionMenu.cs: interface/menu; GrimoireMotion.cs foi apenas identificado no inventário original, sem auditoria detalhada.
- DungeonGame.cs e MonsterPlanning.cs: estado, comandos, regras e planejamento corpo a corpo descritos na origem.
- TableSession.cs: associação host/mestre, protocolo, Relay e identidade transitória.
- DungeonView.cs: identificadores e apresentação de classe/raça.
- REGRAS-MARCO2.md, Packages/manifest.json e ProjectSettings/ProjectVersion.txt: regras anteriores, dependências e motor.

### Referências externas presentes na origem

- [Taking Your First Steps in World of Warcraft Classic](https://news.blizzard.com/en-us/article/23317716/taking-your-first-steps-in-world-of-warcraft-classic).
- [WoW Classic Primer for New Players](https://news.blizzard.com/en-gb/article/23090134/wow-classic-primer-for-new-players).
- [Blizzard End User License Agreement](https://www.blizzard.com/en-us/legal/2c72a35c-bf1b-4ae6-99ec-80624e1b429c/blizzard-end-user-license-agreement).

São referências herdadas, não parecer jurídico nem nova verificação de documentação de SDK. Reconexão, UI, licenças e garantias de filesystem exigem investigação específica nas versões usadas. Nenhuma alegação de implementação, desempenho, correção ou segurança da nova direção é feita.

## Versão 1.0 — data da revisão: 30/11/2026

Proposta inicial de mudança do RPGzin para masmorras cooperativas inspiradas em Classic, com nove estágios, personagens persistentes e IA central. Sem implementação ou aceite de funcionalidades novas; referência conceitual preservada pela versão 2.0.

---

<!-- fonte: adr/ADR-0001-turnos-ou-tempo-real.md -->

# ADR-0001 | Turnos ou tempo real

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O idealizador confirmou a adaptação da masmorra para visão isométrica e combate por turnos do RPGzin. A base anterior possui turnos; a tradução de mecânicas WoW continua exigindo contrato explícito.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Turnos sobre a base atual | Reaproveita regras, favorece leitura tática e diagnóstico | Exige converter recargas/tempo real para rodadas |
| Tempo real | Aproxima o ritmo do MMO de referência | Amplia sincronização, UX, IA e custo; precisa de investigação própria |

## Decisão

[DECIDIDO; DEC-09] Manter combate por turnos e apresentação isométrica no primeiro ciclo.

Direção aceita pelo idealizador em 30/11/2026. Semântica aprovada ampliada por DEC-13 a DEC-40, ADR-0020/0021/0022 e contrato 09. Fórmulas e casos ainda abertos seguem documento 10; não há aceite de implementação.

## Consequências

[DECIDIDO] Mecânicas em tempo real precisam de adaptação para o formato tático. [PROPOSTA] Critérios REG-02/03 verificarão ordem de turno, recargas e efeitos; UI funcional e testes acompanham a integração.

## Critério de aceite e estágio

[PROPOSTA] E0-01, REG-02. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever por decisão explícita do idealizador se evidências de teste indicarem que o formato impede a experiência desejada ou torna a adaptação inviável.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0002-autoridade-papel-e-controlador.md -->

# ADR-0002 | Autoridade, papel e controlador

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-01. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Autoridade = mestre | Modelo atual simples de explicar | Impede host-jogador sem privilégio e mistura permissões |
| Autoridade, Role e IController separados | Suporta condução automática e host-jogador com validação comum | Mais contratos e testes; diferença entre transporte remoto e intenção humana deve ser explícita |

## Decisão

[PROPOSTA] Separar servidor autoritativo, Role = Master / Player / Spectator e IController com HumanController, RemoteController e AutomaticController. Propriedade e permissões validam DungeonCommand; ser host não concede comandos de mestre. A IA recebe capacidade explícita sobre monstros, sem fingir ser jogador.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-01; aceite em E3 por Integração de permissões. SES-01 e SES-03 passam na matriz de papéis e propriedade. Spectator é modelo de permissões; habilitá-lo no MVP é proposta opcional. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0003-capacidade-centralizada.md -->

# ADR-0003 | Capacidade centralizada

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-02. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Limites distribuídos | Pouca mudança inicial | Deriva de capacidade entre núcleo/lobby/Relay |
| SessionConfig central validada | Um contrato para limites e capacidades | Precisa mapear restrições do serviço e distinguir atores/conexões |

## Decisão

[PROPOSTA] Propor SessionConfig com maxPlayers, maxSpectators, maxMasters e capacidade total derivada. Validar uma vez, propagar para núcleo, lobby, entradas, aprovação e adaptador Relay. Capacidade de serviço é investigada, não presumida.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-02; aceite em E3 por Teste parametrizado + serviço real. Alterar N sem editar outros pontos de código; SES-02 passa. Um jogador com múltiplos personagens exige limites distintos de conexões e atores. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0004-conteudo-orientado-a-dados.md -->

# ADR-0004 | Conteúdo orientado a dados

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-03. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Classes/habilidades em ramificações de código | Simples para catálogo muito pequeno | Toda expansão altera núcleo e testes de classes |
| Definições serializadas e primitivas de efeitos | Conteúdo cresce sem ramos por nome de classe | Validador e executor ganham custo; primitiva inédita ainda exige código |
| ScriptableObjects de autoria com exportação | Conveniência no editor e runtime independente | Exige pipeline de exportação/versionamento; formato final a escolher |

## Decisão

[PROPOSTA] Propor AbilityDefinition, EffectDefinition, StatModifier, ItemDefinition e ClassDefinition, IDs estáveis e executor genérico de efeitos/modificadores. Núcleo não contém ramos específicos para nomes de classes; dados estáticos não se confundem com estado mutável.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-03; aceite em E1 por Teste de extensão por dados. Adicionar habilidade de teste composta por primitivas existentes somente por arquivo, sem recompilar o núcleo; habilidade com primitiva inédita pode exigir código e novo teste. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0005-interface-do-produto.md -->

# ADR-0005 | Interface do produto

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-04. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| UI Toolkit | Candidata para estilos/layout e separação de apresentação | Compatibilidade de runtime, entrada, recursos gráficos e acessibilidade do projeto [A VERIFICAR] |
| uGUI | Alternativa candidata para UI runtime e fluxo de prefabs | Manutenção de hierarquias, layout e atualização precisa de avaliação |
| Manter IMGUI | Preserva protótipo e menor custo imediato | Custo contínuo de foco/layout/localização/acessibilidade; não presumir que seja impossível fazer produto |

## Decisão

[PROPOSTA] Avaliar UI Toolkit e uGUI para UI do produto e MVP/MVVM para separar apresentação. Planejar antes de E2; manter grimório IMGUI como protótipo é alternativa com dívida registrada. Nenhum framework é considerado escolhido.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Preservar arte, escala e navegação aprovadas; migração tecnológica não autoriza redesenho visual sem critério.

## Critério de aceite e estágio

[PROPOSTA] ARQ-04; aceite em E0 por Spike comparativo + revisão. Demonstrar grimório, foco, navegação, escala e atualização de estado em alternativas; registrar decisão, custo de migração e suporte exigido antes de iniciar UI de E2. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0006-padroes-de-decisao-da-ia.md -->

# ADR-0006 | Padrões de decisão da IA

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

A hierarquia de responsabilidades está aceita em ADR-0019. Este ADR continua Proposto para a escolha detalhada de máquinas de estados, utility AI e critérios de arbitragem; aprovação da hierarquia não aprova automaticamente técnica ou pesos. Não há evidência de implementação.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Menor PV como alvo geral | Heurística simples já descrita na base | Não respeita intenção de tanque/ameaça |
| Hierarquia de estados + utility AI | Fluxo explícito e pontuação testável | Pesos/empates precisam de contrato e percepção restrita |
| Árvore de comportamento alternativa | Autoria visual pode ajudar se necessária | Introduz outro sistema; só avaliar após encontro completo |

## Decisão

[PROPOSTA] Propor máquina de estados hierárquica para diretor e fases de chefe; utility AI para pontuar ações comuns por ameaça, distância, risco e recursos. Provocação é restrição obrigatória quando aplicável, não um peso finito que outro termo possa vencer. Exceções de chefe constam de dados e sinais.

A direção hierárquica é DEC-12; a opção técnica completa deste ADR ainda não está aceita. O laboratório e os contratos de regras orientarão a decisão.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-05; aceite em E4 por Teste unitário + simulação. IA-02/04/06 passam; pesos versionados; alvo por menor PV deixa de ser regra geral. Um único pipeline é provado antes de avaliar outro sistema concorrente. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0007-aleatoriedade-injetavel-e-determinismo.md -->

# ADR-0007 | Aleatoriedade injetável e determinismo

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-06. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Geração aleatória sem injeção | Pouca mudança imediata | Não oferece controle/replay determinístico |
| IRandom injetável + inteiro/ponto fixo + ordem estável | Reprodução e simulação entre plataformas | É preciso versionar algoritmo e evitar fontes de não determinismo |
| Somente registrar resultados | Reprodução de histórico sem sortear de novo | Não permite ressimular decisões por mesma semente; usar como complemento |

## Decisão

[PROPOSTA] Propor IRandom injetada, SeededRandom para testes e ProductionRandom para produção. Nenhum acesso direto a System.Random ou UnityEngine.Random dentro do núcleo. Preferir inteiros/ponto fixo, ordem estável de coleções e regras de empate. Algoritmo e versão do gerador constam do registro.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-06; aceite em E1 por Análise estática + replay multiplataforma. Fixture determinística produz eventos idênticos Mac/Windows em E1; IA-08 usa depois o mesmo contrato com a IA aprofundada. Testes de produção não presumem previsibilidade ou segurança adicionais. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0008-nucleo-independente-de-unity.md -->

# ADR-0008 | Núcleo independente de Unity

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-07. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Separação apenas por pasta | Estrutura familiar | Não impede dependência de engine |
| Assembly Definition sem engine | Integração direta com projeto Unity | Provar build CLI/testes e configuração de referências |
| Biblioteca .NET própria | Fronteira e ferramentas independentes | Exportação/compatibilidade com Unity precisam de adaptação |

## Decisão

[PROPOSTA] Propor Assembly Definition com No Engine References ou biblioteca .NET e projeto de testes próprio. Adaptadores Unity, rede, armazenamento e apresentação ficam fora do núcleo.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-07; aceite em E1 por Build CLI + CI. Compilar e executar testes sem abrir o editor, com bloqueio de dependência de UnityEngine/UnityEditor e resultado publicado no CI. Implementação atual de assemblies: [A VERIFICAR]. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0009-comandos-eventos-e-estado.md -->

# ADR-0009 | Comandos, eventos e estado

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-08. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Mutação livre + snapshots ocasionais | Menor infraestrutura inicial | Quatro mecanismos separados para replay/retomada/diagnóstico |
| Comandos/eventos + checkpoints versionados | Um contrato para replay, estado e integração | Redutor, ordenação, compatibilidade e retenção têm custo |
| Event sourcing integral de todo histórico permanente | Auditoria detalhada | Custo possivelmente excessivo; não é requisito da solução mínima proposta |

## Decisão

[PROPOSTA] Propor comandos validados que geram eventos imutáveis e um redutor que atualiza o estado. Log contém comandos aceitos e eventos resolvidos, semente, versões e ordem. Checkpoint contém estado serializado e posição do log; log sozinho não é checkpoint.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Checkpoint conserva estado e posição do log; retenção/compactação limitam custo. Eventos resolvidos e ressimulação por comandos têm papéis distintos.

## Critério de aceite e estágio

[PROPOSTA] ARQ-08; aceite em E1 por Integração de replay/checkpoint. Reconstituir estado inicial + eventos e checkpoint + eventos posteriores com o mesmo hash. Entregue o contrato em E1; armazenamento resiliente é ARQ-11, orquestração de masmorra é E4. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0010-recompensas-idempotentes.md -->

# ADR-0010 | Recompensas idempotentes

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-09. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Marcar entregue antes de gravar inventário em separado | Deduplicação parece simples | Falha entre arquivos perde recompensa |
| Transação única de inventário + deduplicação | Atomicidade lógica com registro único | Formato/granularidade e sincronização precisam ser definidos |
| Journal Pending/Committed recuperável | Permite recuperar múltiplas gravações | Recovery e testes de fault points são obrigatórios |

## Decisão

[PROPOSTA] Propor rewardId derivado de instanceId, encounterInstanceId, playerId e rewardDefinitionId. Registrar intenção durável antes de exibir entrega; deduplicação, atualização de inventário e marca de conclusão precisam de transação única ou journal recuperável. Não tratar marca isolada anterior como concessão final.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Marcar somente a deduplicação antes do inventário não é solução suficiente: crash pode causar perda definitiva; a recuperação precisa completar ou reverter a operação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-09; aceite em E2 por Injeção de falha + repetição. Desconectar, repetir evento e interromper entre cada gravação; recuperação entrega exatamente uma vez, sem duplicação e sem perda. Repetir derrota do mesmo encontro não cria nova instância premiável por acidente. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0011-validacao-de-entradas.md -->

# ADR-0011 | Validação de entradas

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-10. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Desserializar e aceitar campos conhecidos | Menor validador | Entrada malformada/extra pode passar silenciosamente |
| Schema estrito + validação semântica | Limites e compatibilidade explícitos | Migração por versão e mensagens precisam de manutenção |

## Decisão

[PROPOSTA] Propor schema estrito antes de aceitar perfil/configuração/comando: campos obrigatórios, tipos, faixas, limites de listas/tamanho, IDs conhecidos, campos desconhecidos rejeitados na versão declarada. Verificar propriedade, revisão e permissões após validação estrutural.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-10; aceite em E3 por Teste de entradas malformadas. Corpus de campos ausentes, inesperados, valores fora de faixa, excesso e IDs inválidos rejeitado sem mutação do estado; limites [definir em E0]. Validação não prova origem legítima do inventário. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0012-persistencia-versionada-e-recuperavel.md -->

# ADR-0012 | Persistência versionada e recuperável

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-11. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Sobrescrever arquivo diretamente | Implementação curta | Escrita interrompida destrói versão íntegra |
| Temporário + validação + troca + backup | Recuperação e migração controladas | Garantias de filesystem/durabilidade por plataforma precisam de prova |
| Banco transacional local | Transações podem simplificar certos casos | Dependência, migrações e custo extra; avaliar se justificado |

## Decisão

[PROPOSTA] Propor armazenamento no adaptador Unity em Application.persistentDataPath. Escrever temporário no mesmo volume, validar schema/checksum, manter .bak e substituir pelo mecanismo atômico compatível com a plataforma. schemaVersion, checksum e migrações testadas fazem parte do formato.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-11; aceite em E2 por Falha de I/O + migração + teste manual. Arquivo truncado, versão futura e checksum inválido não sobrescrevem original; oferecer recuperação explícita. Falhas entre operações e restauração de .bak verificadas em Mac/Windows; primitivas de troca/durabilidade [A VERIFICAR]. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0013-identidade-local-persistente.md -->

# ADR-0013 | Identidade local persistente

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-12. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Identidade transitória de conexão | Já associada ao transporte | Não preserva perfil ao reiniciar |
| GUID local permanente + characterId | Simples para grupo de confiança e sem conta | Perda de arquivo e cópia de identidade; GUID não autentica |
| Conta permanente e nuvem | Recuperação entre dispositivos | Infraestrutura fora do MVP proposto |

## Decisão

[PROPOSTA] Propor GUID de perfil gerado uma vez e armazenado localmente; personagem tem GUID próprio. Mapear identidade lógica a conexão transitória. Perder arquivo/backup pode perder identidade; não há conta nem nuvem no recorte proposto. GUID é identificação, não segredo de autenticação.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-12; aceite em E2 por Integração de persistência. Reinícios preservam GUID; personagens distintos não colidem na suíte; alterar connectionId não recria identidade. Restituição de controle exige ARQ-13. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0014-reconexao-e-prova-de-propriedade.md -->

# ADR-0014 | Reconexão e prova de propriedade

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-13. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Recursos do SDK investigados primeiro | Pode reaproveitar identidade/sessão suportadas | Suporte e limites nas versões usadas [A VERIFICAR] |
| Token de retorno próprio após investigação | Controle de propriedade do host local | Protocolo, expiração, segurança e armazenamento adicionais |
| GUID declarado como prova | Implementação simples | Inadequado: permite apropriação; não é opção recomendada |

## Decisão

[PROPOSTA] Investigar em E0/E3 suporte real de Multiplayer Services/Netcode usados: [A VERIFICAR na documentação da versão usada]. Mapear identidade estável ao GUID local e avaliar sessão/token secreto emitido pelo host ou mecanismo autenticado do SDK; não confiar no GUID enviado livremente.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Nunca enviar segredo em log ou interface de jogador; identidade lógica e credencial de retorno são separados.

## Critério de aceite e estágio

[PROPOSTA] ARQ-13; aceite em E3 por Investigação + teste de reconexão adversarial. Cliente legítimo recupera o mesmo ator na janela PARAM-06; outro cliente que copia apenas GUID não o assume. Se SDK não atender, comparar fallback e registrar ADR antes de implementar protocolo próprio. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0015-linha-de-base-e-higiene-do-repositorio.md -->

# ADR-0015 | Linha de base e higiene do repositório

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-14. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Branch longa e referência suja | Preserva fluxo atual sem organização | Base ambígua e integração difícil |
| Baseline limpa/tag + branches curtas | Reprodução, revisão e atribuição de resultados | Exige preservar trabalho e autorização para operações Git |
| Apagar recuperação sem inspecionar | Reduz arquivos imediatamente | Pode perder trabalho; não recomendado |

## Decisão

[PROPOSTA] Propor referência limpa com tag após preservar alterações do grimório em commit/branch próprios; branches curtas, integração frequente e revisão por pares. Inspecionar Assets/_Recovery, preservar conteúdo útil, removê-lo do versionamento se aplicável e ignorar artefatos recuperáveis. Criar THIRD_PARTY_NOTICES com licenças verificadas.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação.

## Critério de aceite e estágio

[PROPOSTA] ARQ-14; aceite em E0 por Inspeção documental + inspeção Git. Comprovar referência limpa/tag e preservação do trabalho anterior; regras de recuperação/ignore, política de integração e inventário de licenças registrados, com verificações pendentes explícitas. Implementação de CI é CI-01, sem dupla contagem. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0016-conteudo-desacoplado-e-substituivel.md -->

# ADR-0016 | Conteúdo desacoplado e substituível

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Proposto

## Contexto

O documento-base descreve uma lacuna ou acoplamento pertinente a ARQ-15. Não há evidência de implementação da solução nova.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Conteúdo acoplado ao código/motor | Atalho inicial | Substituir universo exige retrabalho e não rastreia proveniência |
| Pacotes desacoplados e origem/licença por item | Permite conteúdo original e troca sem mudar núcleo | Autoria/validação adicionais; não equivale a licença |
| Nomes e arte originais desde o MVP | Reduz dependência de material específico de terceiros | Pode alterar intenção literal DEC-02; escolha do idealizador |

## Decisão

[PROPOSTA] Propor separar motor de nomes, arte, narrativa, mapas e definições por pacotes de dados. Catalogar origem/licença e permitir pacote original. Essa separação facilita substituição; não concede direito de distribuir conteúdo de terceiros.

Nenhuma opção está aceita. A decisão efetiva precisa registrar autor e fundamento no momento de aprovação.

## Consequências

[PROPOSTA] Aceitar a opção requer atualizar critérios, testes, documentação e dependências, sem transformar recomendação de produto em decisão aprovada. Custos e riscos da opção escolhida são acompanhados no tracker; o aceite depende de evidência de implementação. Conteúdo desacoplado não concede direitos. Adoção de pacote original é decisão de produto pendente, não revogação automática de DEC-02.

## Critério de aceite e estágio

[PROPOSTA] ARQ-15; aceite em E1 por Integração de substituição de conteúdo. Carregar pacote mínimo original e pacote de teste por mesmo contrato sem alterar núcleo; proveniência registrada. Escolher conteúdo original no MVP continua dependente do idealizador. Critérios canônicos e medição no [roadmap](03-ROADMAP.md). Parâmetros sem valor são [definir em E0].

## Critério de revisão

Rever antes de iniciar a implementação dependente, se o spike contradizer premissas, se a versão do SDK/plataforma mudar ou se o critério falhar com custo excessivo.

Status possíveis: Proposto, Aceito e Substituído. Se substituído, apontar ADR sucessor; não apagar justificativa anterior.

---

<!-- fonte: adr/ADR-0017-tamanho-de-grupo-e-participantes-ausentes.md -->

# ADR-0017 | Tamanho de grupo e participantes ausentes

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

A proposta antiga de cinco personagens não é o recorte escolhido.

## Opções consideradas

| Opção | Benefício | Custo |
| --- | --- | --- |
| Cinco personagens | Composição de referência mais ampla | Mais conteúdo e participantes |
| Três personagens no MVP | Escopo inicial menor | Exige adaptação e teste de funções |
| Escala variável ou companheiros IA | Flexibilidade | Novo trabalho de balanceamento/IA |

## Decisão

[DECIDIDO; DEC-14] Três personagens no MVP: guerreiro, xamã e mago. Escala variável, IA aliada, múltiplos personagens por pessoa e política para sessão com menos de três continuam pendentes; aceitar o trio não aprova essas alternativas.

Aceite de design pelo idealizador nesta conversa; consolidação em 01/12/2026. Não representa implementação aceita.

## Consequências

Capacidade de personagens não equivale a conexões: mestre é papel separado. Preservar risco de ausência de participantes sem exigir cinco por premissa.

## Critério de aceite e estágio

[PROPOSTA] E0-01; SES-02; VS-01; IA-09. Critérios canônicos no [roadmap](03-ROADMAP.md); detalhes no [contrato](09-CONTRATO-COMBATE-E1.md).

## Critério de revisão

Rever quando a composição mínima não estiver disponível ou testes indicarem funções inviáveis.

---

<!-- fonte: adr/ADR-0018-fidelidade-estrutural-da-masmorra.md -->

# ADR-0018 | Fidelidade estrutural da masmorra

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O idealizador esclareceu que a masmorra deve preservar estrutura, mobs e chefes de WoW, adaptando visão isométrica e combate por turnos. Uma instância curta com elenco reduzido não atende à entrega completa, embora continue útil como marco intermediário.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Adaptação livre e curta | Menor custo inicial | Não atende ao requisito esclarecido |
| Estrutura/elenco completos com adaptação tática | Preserva referência reconhecível e cabe no formato RPGzin | Exige levantamento, suporte de geometria e maior produção/validação |
| Reprodução literal de apresentação e tempo real | Aproxima representação do original | Conflita com turnos/isometria escolhidos |

## Decisão

**[DECIDIDO; DEC-10]** Preservar estrutura, população de mobs e elenco de chefes da masmorra e versão WoW escolhidas. Traduzir representação e combate para isometria/turnos, documentando adaptações de escala, duração e números. A entrega final inclui a masmorra completa; marcos de laboratório/trechos não são apresentados como completa.

Aceite da direção pelo idealizador em 30/11/2026. Escolha da masmorra e versão ainda pendente. Esta decisão não comprova implementação nem concede licença de conteúdo.

## Consequências

CON-06 registra referência/versão/fontes; CON-07 verifica cobertura estrutural/elenco; CON-08 impede variações novas que descaracterizem a referência. A sugestão anterior de dois chefes para a entrega final é substituída pelo elenco completo da referência. E5 cresce conforme o levantamento; estimativas precisam ser refinadas. VS permanece anterior ao aprofundamento.

## Critério de aceite e estágio

Direção de produto aceita em E0. Implementação só é aceita por CON-06 em E0 e CON-02/07/08 em E5, com manifesto, grafo e roteiros. Nenhum desses critérios está concluído por existir este ADR.

## Critério de revisão

Rever por decisão explícita do idealizador se custo, restrições técnicas ou estratégia de conteúdo inviabilizarem fidelidade. Não substituir/eliminar mobs, chefes ou salas silenciosamente.

---

<!-- fonte: adr/ADR-0019-hierarquia-de-responsabilidades-da-ia.md -->

# ADR-0019 | Hierarquia de responsabilidades da IA

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O idealizador aprovou organizar primeiro arquitetura/planejamento da IA por hierarquia e manter a fatia integrada anterior ao aprofundamento. A IA precisa conduzir a instância sem confundir decisão estratégica, ação individual e execução de regra.

## Opções consideradas

| Opção | Prós | Contras |
| --- | --- | --- |
| Controlador único com todas as decisões | Poucos módulos iniciais | Acoplamento de mapa, chefe, alvo, regra e rede |
| Hierarquia por responsabilidade com executor comum | Permite teste isolado e integração incremental | Requer contratos claros e prevenção de múltiplas autoridades |
| Framework diferente para cada inimigo/chefe | Liberdade local de autoria | Duplica execução e dificulta consistência/replay |

## Decisão

**[DECIDIDO; DEC-12]** Organizar IA em condução de masmorra, condução de encontro, mecânica específica de chefe e comportamento individual, com planejamento espacial e executor de regras compartilhados. Começar pelo planejamento e contratos mínimos; manter a fatia integrada antes de aprofundar o conjunto.

Aceite da direção pelo idealizador em 30/11/2026. Nomes de tipos, grafos exatos de estado, pontuações, pesos e técnica de decisão individual continuam propostas; não interpretar aprovação da hierarquia como aceite de todo o ADR-0006.

## Consequências

Diretor não modifica arbitrariamente população fiel; chefes especializam o encontro; políticas de ator usam percepção limitada; apenas o núcleo valida/aplica efeitos. IA pode ser testada sem rede. Utility AI e máquinas de estados detalhadas serão avaliadas como especificado em ADR-0006 e no documento de arquitetura.

## Critério de aceite e estágio

Direção aceita em E0; contratos são detalhados em E1 e exercitados na VS. Implementação da hierarquia é ARQ-16 em E4, junto de IA-01/04/05/06/08. Uma decisão documental não encerra esses itens.

## Critério de revisão

Rever se testes mostrarem autoridade duplicada, vazamento de percepção, contratos difíceis de simular ou custo injustificado. Alterar a técnica interna por novo ADR sem retirar os pilares de experiência por presunção.

---

<!-- fonte: adr/ADR-0020-modelo-de-mana.md -->

# ADR-0020 | Mana e relógios de recurso

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O volume de habilidades desejado pede um recurso comum sem espaços de magia.

## Opções consideradas

| Opção | Benefício | Custo |
| --- | --- | --- |
| Espaços de magia | Limite discreto | Não atende ao uso frequente desejado |
| Mana com ações e recargas seletivas | Escolha de gasto compartilhado | Exige calibrar custos e recuperação |

## Decisão

[DECIDIDO; DEC-13/16/17/18/20] Mana, regeneração no início do próprio turno regular, preparação e totens conforme contrato. Sem restauração total automática na vitória ou reembolso após início válido.

Aceite de design pelo idealizador nesta conversa; consolidação em 01/12/2026. Não representa implementação aceita.

## Consequências

Valores pendentes. Tempo real de cronômetro não produz recurso. Preparação não impõe concentração contínua a efeitos já aplicados.

## Critério de aceite e estágio

[PROPOSTA] REG-02/07 em E1; IA-09 em E5. Critérios canônicos no [roadmap](03-ROADMAP.md); detalhes no [contrato](09-CONTRATO-COMBATE-E1.md).

## Critério de revisão

Rever parâmetros por playtest; mudar o modelo exige decisão explícita.

---

<!-- fonte: adr/ADR-0021-recorte-e-regras-iniciais.md -->

# ADR-0021 | Recorte e regras iniciais do questionário

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

O questionário anterior fechou decisões ainda ausentes da versão 2.1 publicada.

## Opções consideradas

| Opção | Benefício | Custo |
| --- | --- | --- |
| Cinco personagens e sacerdote sugeridos | Composição ampla | Maior escopo inicial |
| Trio com xamã | Recorte aprovado e teste de totens | Requer suporte aos quatro elementos |

## Decisão

[DECIDIDO; DEC-14 a DEC-23] Trio guerreiro/xamã/mago, configurações iniciais, ameaça/taunt, conjuração, morte/wipe, áreas sem fogo amigo e Cavernas Ígneas Vanilla. A ordem individual estrita inicialmente escolhida foi substituída por ADR-0022 / DEC-24; economia de ações preservada.

Aceite de design pelo idealizador nesta conversa; consolidação em 01/12/2026. Não representa implementação aceita.

## Consequências

Não escolhe raças/níveis/itens, um patch exato nem todos os coeficientes. Aprovação não valida fidelidade do conteúdo.

## Critério de aceite e estágio

[PROPOSTA] E0-01; REG-01/03/07/08 em E1; CON-06 em E0 e CON-07 em E5. Critérios canônicos no [roadmap](03-ROADMAP.md); detalhes no [contrato](09-CONTRATO-COMBATE-E1.md).

## Critério de revisão

Rever por decisão expressa; parâmetros e lacunas no documento 10.

---

<!-- fonte: adr/ADR-0022-iniciativa-por-blocos.md -->

# ADR-0022 | Iniciativa por blocos e cronômetros

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Status

Aceito

## Contexto

Busca-se coordenação sem uma fase obrigatória de todos os jogadores antes dos inimigos, preservando execução legível.

## Opções consideradas

| Opção | Benefício | Custo |
| --- | --- | --- |
| Iniciativa individual estrita | Ordem simples | Pouca escolha entre aliados |
| Equipe inteira antes dos inimigos | Coordenação livre | Concentra ações sem resposta |
| Planejamento simultâneo | Escolha em paralelo | Planos inválidos e resolução complexa |
| Blocos de iniciativa | Coordenação entre aliados consecutivos | Pode concentrar aliados e variar intervalo entre turnos |

## Decisão

[DECIDIDO; DEC-24 a DEC-40] Adotar blocos com turnos individuais e escolha do próximo elegível. Fila sorteada uma vez; recomposição na próxima rodada. Prazos, confirmação, visibilidade, preparação, ingresso e pausa conforme contrato. Substitui a ordenação individual estrita antes registrada em DEC-15, mantendo suas demais regras. ADR-0001 permanece Aceito para turnos/isometria.

Aceite de design pelo idealizador nesta conversa; consolidação em 01/12/2026. Não representa implementação aceita.

## Consequências

Prazos iniciais 10/60 s e pausa 60 s são configuráveis para teste. Não elimina foco de ataques nem comprova redução da espera. Máquina e mestre escolhem ordem inimiga sob mesmas regras; implementação autoritativa proposta, relógio testável e regras de fronteira ainda a especificar.

## Critério de aceite e estágio

[PROPOSTA] REG-06/07 em E1; SES-07 em E3; playtest VS/E6. Critérios canônicos no [roadmap](03-ROADMAP.md); detalhes no [contrato](09-CONTRATO-COMBATE-E1.md).

## Critério de revisão

Rever se testes mostrarem espera excessiva, baixa clareza, abuso de relógios ou concentração dominante. Não substituir por preferência externa sem decisão do idealizador.

---

<!-- fonte: DESACORDOS-E-PENDENCIAS.md -->

# RPGzin | Desacordos e pendências

**Versão:** 2.5 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Desacordos e ajustes técnicos

1. **Item 2.4:** não tratar UI Toolkit como escolha automática ou como padrão obrigatório de Unity 6. IMGUI não é declarado incapaz de servir a um produto; comparar custos e necessidades via spike. ADR-0005 fica Proposto.
2. **Item 2.9:** gravar apenas um marcador de recompensa entregue antes do inventário pode causar perda se houver falha. A intenção durável precede exposição, mas concessão e deduplicação precisam ser atômicas ou recuperáveis. ADR-0010 explicita transação/journal e testa falhas entre operações.
3. **Itens 2.12/2.13:** GUID é identificador, não prova de propriedade. Reconexão exige autenticação/credencial de sessão e investigação do SDK; não criar promessa de segurança baseada só no GUID.
4. **Itens 1.11/3.3:** desacoplar núcleo de rede e exigir fatia em rede antes de aprofundar IA gera uma dependência mínima inevitável. Fundação headless depende de contratos E1/E2; aprofundamento E4 sucede VS, que usa E3-A, sem aguardar E3 completo. Integração aprofundada SES-06 é aceita em E5.
5. **Itens 1.3/1.10:** uma matriz com estado atual no roadmap contradiz a exigência de roadmap sem status vivo. A coluna estado aponta ao tracker; só o tracker contém estado real. Nenhum estado adicional foi inventado.
6. **Item 1.7:** preservar literalmente o bloco de decisões impede inserir etiquetas dentro de cada frase original. Etiqueta [DECIDIDO] no cabeçalho governa todo o bloco; DEC-01 a DEC-08 fornecem referências por item. As frases não foram alteradas.
7. **Item 2.3:** habilidade só por dados é verificável quando usa primitivas de efeitos já suportadas; uma mecânica inédita pode legitimamente exigir nova primitiva em código. Não prometer expressividade ilimitada sem mudanças no núcleo.
8. **Item 3.6:** risco jurídico foi promovido a requisito arquitetural, mas não se declara conclusão jurídica sobre toda forma de compartilhamento. Conteúdo original no MVP é opção dependente do idealizador, pois não pode substituir DEC-02 silenciosamente.
9. **Item 1.6:** grupo de cinco sem bots é risco de disponibilidade, não contradição lógica do modo sem mestre. DEC-14/ADR-0017 escolhem três personagens; alternativas para ausências continuam pendentes.
10. **Item 3.9:** P/M/G/GG são novas estimativas pedidas pelo prompt, identificadas como iniciais e sem compromisso. Não são valores medidos, prazos ou nomes inventados.
11. **Item 2.14:** baseline limpa/tag, .gitignore e remoção de recuperação foram planejados sem execução. Publicar documentação não autoriza por si só remoções de código/assets. Recovery precisa de inspeção/preservação antes de remoção.

## Decisões adicionais

[DECIDIDO] DEC-09: turnos/isometria; DEC-10: estrutura/mobs/chefes completos; DEC-11: fatia integrada mantida; DEC-12: organização hierárquica da IA. DEC-13 a DEC-40 no GDD e contrato 09 incorporam decisões posteriores; Cavernas Ígneas Vanilla e trio escolhidos. Contratos finos, manifesto/patch e técnicas individuais continuam pendentes.

## Pendências de verificação — inventário completo

| Assunto | Marcador | Local/ação |
| --- | --- | --- |
| Cavernas Ígneas Vanilla escolhida; falta patch, grafo, elenco e fontes | [A VERIFICAR] | CON-06 e manifesto; não declarar conteúdo pesquisado por ter escolhido o nome |
| Blocos e recursos aprovados; faltam fórmulas, dados e casos temporais | [definir em E1] | Contrato 09; PEND-01 a PEND-07 no documento 10 |
| Pontuação individual, pesos e detalhes de estados | [PROPOSTA] | ADR-0006; hierarquia aceita não equivale a técnica aceita |
| Documentação real de reconexão/identidade no Multiplayer Services 2.4.1 e Netcode 2.14.0 | [A VERIFICAR na documentação da versão usada] | ARQ-13 / ADR-0014, investigação E0/E3 |
| Capacidade/quota/custo Relay e limites da conta | [A VERIFICAR] | ARQ-02 e RISCO-04; verificar antes de definir N |
| Assembly Definitions, No Engine References e CI atuais | [A VERIFICAR] | ARQ-07 / ADR-0008; não presumir existência |
| UI Toolkit/uGUI runtime, entrada e necessidades do projeto | [A VERIFICAR] | ARQ-04 / ADR-0005; spike em E0 |
| Troca atômica/durabilidade do arquivo em Mac/Windows e efeitos de falha | [A VERIFICAR] | ARQ-11 / ADR-0012; prova por plataforma |
| Licença real Bitter, outras fontes/assets e termos dos pacotes Unity/SRD mantidos | [A VERIFICAR] | ARQ-14 / THIRD_PARTY_NOTICES futuro |
| Plataforma mínima/arquiteturas e hardware | [definir em E0] | PARAM-08; não inferir do motor |
| Metas e amostras de IA, equilíbrio, rede, build, FPS, fontes/contraste e logs | [definir em E0] | PARAM-01 a PARAM-10 no roadmap/tracker |
| Ferramenta CI, runners, licenças Unity, credenciais e destino de artefatos | [A DEFINIR] | CI-01; avaliar custo/viabilidade e registrar bloqueio |
| Formato final de conteúdo, efeitos e schema; IDs de conteúdo | [definir em E0] | ADR-0004 e glossário |
| Nomes dos responsáveis/revisores e pesos/estimativas refinadas | [definir] | RACI e tracker, antes de DoR |
| Nome/commit/tag da baseline e política de branches | [definir] | E0-02/ARQ-14, somente quando autorizado |
| Ferramenta de acompanhamento, referência da implementação e evidência | [A DEFINIR] ou campos vazios | Tracker; não preencher com resultados inexistentes |
| Tradução PT-BR das árvores e nomes finais de UI | [definir] | Glossário / LOC-02 |
| Probabilidade/impacto e escala de riscos | [A AVALIAR em E0] | Registro de riscos; nenhuma pontuação simulada |

## Questões ainda abertas

O inventário operacional canônico está em [10-PRONTIDAO-E-PENDENCIAS.md](10-PRONTIDAO-E-PENDENCIAS.md), PEND-01 a PEND-10. Não repetir perguntas já respondidas sobre trio, masmorra, iniciativa, mana, totens, preparação, prazos ou pausa limitada.

Permanecem decisões de produto: raças/facções/níveis e kit mínimo; política abaixo de três personagens; papel do mestre como narrador/adversário, mestre remoto/espectador; regras de troca de configuração durante aventura; saque/dificuldade/normalização; detalhe de recuperação/ressurreição; formato de distribuição e limitações do perfil local. Técnicas e valores experimentais não viram decisões por prioridade Must.

DEC-08 permanece canônico para base explorável. A existência de proposta externa ou ADR Proposto não revoga decisões aceitas. Uma contradição requer decisão explícita antes de alterar o contrato.


## Revisão vigente 2.5

Raças/facções, atributos, grade, duração comum e catálogo têm decisão em DEC-41 a DEC-55. Perguntas antigas respondidas não permanecem abertas. Pendências revisadas nos documentos [10](10-PRONTIDAO-E-PENDENCIAS.md) e [12](12-PRIMEIRO-INCREMENTO.md). Cálculo do limite de separação e detalhes WASD continuam propostas.
