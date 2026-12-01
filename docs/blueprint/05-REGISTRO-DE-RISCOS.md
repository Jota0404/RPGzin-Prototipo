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
