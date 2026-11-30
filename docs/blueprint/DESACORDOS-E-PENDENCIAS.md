# RPGzin | Desacordos e pendências

**Versão:** 2.1 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Desacordos e ajustes técnicos

1. **Item 2.4:** não tratar UI Toolkit como escolha automática ou como padrão obrigatório de Unity 6. IMGUI não é declarado incapaz de servir a um produto; comparar custos e necessidades via spike. ADR-0005 fica Proposto.
2. **Item 2.9:** gravar apenas um marcador de recompensa entregue antes do inventário pode causar perda se houver falha. A intenção durável precede exposição, mas concessão e deduplicação precisam ser atômicas ou recuperáveis. ADR-0010 explicita transação/journal e testa falhas entre operações.
3. **Itens 2.12/2.13:** GUID é identificador, não prova de propriedade. Reconexão exige autenticação/credencial de sessão e investigação do SDK; não criar promessa de segurança baseada só no GUID.
4. **Itens 1.11/3.3:** desacoplar núcleo de rede e exigir fatia em rede antes de aprofundar IA gera uma dependência mínima inevitável. Fundação headless depende de contratos E1/E2; aprofundamento E4 sucede VS, que usa E3-A, sem aguardar E3 completo. Integração aprofundada SES-06 é aceita em E5.
5. **Itens 1.3/1.10:** uma matriz com estado atual no roadmap contradiz a exigência de roadmap sem status vivo. A coluna estado aponta ao tracker; só o tracker contém estado real. Nenhum estado adicional foi inventado.
6. **Item 1.7:** preservar literalmente o bloco de decisões impede inserir etiquetas dentro de cada frase original. Etiqueta [DECIDIDO] no cabeçalho governa todo o bloco; DEC-01 a DEC-08 fornecem referências por item. As frases não foram alteradas.
7. **Item 2.3:** habilidade só por dados é verificável quando usa primitivas de efeitos já suportadas; uma mecânica inédita pode legitimamente exigir nova primitiva em código. Não prometer expressividade ilimitada sem mudanças no núcleo.
8. **Item 3.6:** risco jurídico foi promovido a requisito arquitetural, mas não se declara conclusão jurídica sobre toda forma de compartilhamento. Conteúdo original no MVP é opção dependente do idealizador, pois não pode substituir DEC-02 silenciosamente.
9. **Item 1.6:** grupo de cinco sem bots é risco de disponibilidade, não contradição lógica do modo sem mestre. As alternativas permanecem em aberto, inclusive aceitar grupo completo por escolha explícita.
10. **Item 3.9:** P/M/G/GG são novas estimativas pedidas pelo prompt, identificadas como iniciais e sem compromisso. Não são valores medidos, prazos ou nomes inventados.
11. **Item 2.14:** baseline limpa/tag, .gitignore e remoção de recuperação foram planejados sem execução. Publicar documentação não autoriza por si só remoções de código/assets. Recovery precisa de inspeção/preservação antes de remoção.

## Decisões adicionais

[DECIDIDO] DEC-09: turnos/isometria; DEC-10: estrutura/mobs/chefes completos; DEC-11: fatia integrada mantida; DEC-12: organização hierárquica da IA. Nomes/versões de masmorra, contratos finos e técnicas individuais não foram escolhidos.

## Pendências de verificação — inventário completo

| Assunto | Marcador | Local/ação |
| --- | --- | --- |
| Masmorra, versão/patch, grafo, elenco e fontes | [definir em E0] / [A VERIFICAR] | CON-06 e manifesto; não preencher como pesquisado antes de escolher |
| Contratos de turno, ameaça e conversão de habilidades | [definir em E1] | REG-02/03 e documento 08 |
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

## Perguntas para o idealizador

1. [DECIDIDO; DEC-09] Combate por turnos e visão isométrica confirmados. Pendência: semântica e conversão de habilidades em E1.
2. Confirmar grupo-alvo e escolher como lidar com participantes ausentes: múltiplos personagens por pessoa, escala de três a cinco, IA aliada ou grupo completo obrigatório?
3. Aprovar ou ajustar guerreiro/sacerdote/mago, quatro árvores e três raças do recorte? Confirmar grupos mistos de facções e duplicação de classes?
4. Escolher primeira masmorra e versão/patch/fontes? [DECIDIDO; DEC-10] Extensão estrutural e elenco completos; sugestão antiga de dois chefes substituída. Duração e números adaptados continuam pendentes.
5. Mestre será narrador, adversário com orçamento ou modos separados? Mestre remoto e espectador entram no MVP ou depois?
6. Aprovar configurações salvas, itens básicos, tempo livre na preparação, temporizador opcional e regras de troca durante aventura?
7. Definir nível/faixa, saque pessoal ou compartilhado, dificuldade, normalização, derrota, descanso/recursos e checkpoint?
8. Escolher pacote literal de referência ou conteúdo original no MVP e responsável pela análise especializada antes de distribuir?
9. Aceitar perfil local sem conta/nuvem e suas limitações de recuperação e confiança?
10. Definir responsáveis, plataforma/hardware-alvo, metas PARAM-01 a PARAM-10 e viabilidade do CI antes de iniciar?

DEC-08 permanece canônico; avaliação via BASE-01 depois do lobby funcional. A presença de um ADR Proposto ou prioridade Must não responde a nenhuma dessas perguntas por conta própria.
