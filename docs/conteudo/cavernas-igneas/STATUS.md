# Estado vigente — revisão espacial 0.4

Retomada de `9d4580256945686d20fd6805ece4daea47b0cef6`, na branch `docs/cavernas-igneas-inventario`, HEAD coincidente e checkout limpo. Nenhuma alteração posterior local a preservar; registros anteriores e dados crus foram mantidos.

## Decisões aprovadas

- DS01: **Vanilla 1.12 é a referência histórica desejada**. L01/IV01 encerram somente a decisão de referência.
- DS02: **RD02/vMaNGOS é a base para posições e patrulhas**, snapshot F27/52896ed, com divergências explícitas. Comparação entre bases como seleção: **encerrada**. RD01/RD03 permanecem evidências auxiliares separadas.
- Adoção não certifica fidelidade, nem aprova aggro, mecânicas, timers ou geometria. Correções melhores serão justificadas, registradas e versionadas. [Registro integral](DECISOES.md).

## Entrega espacial

PL02: contornos relativos SF01–SF22, oito regiões RG01–RG08, cinco camadas descritivas e 17 ligações físicas descritas sem dimensões inventadas. Dados independentes do runtime em [espaco-descritivo.json](espaco-descritivo.json); [vínculos RD02](vinculos-espaciais-rd02.json) preservam coordenadas e mostram projeção/ensaio explicitamente.

A09/A10 têm melhor suporte de forma relativa (pontes/plataforma/lava); A11/A13 têm relação de níveis documentada. Isso não equivale a prontidão métrica: nenhuma região possui todo o piso, colisão e LoS levantados. A04/A05, laço A07/A08, A14 e percurso completo de A12 permanecem especialmente limitados. [Detalhes e prontidão](ESPECIFICACAO-ESPACIAL.md).

L02–L07 continuam impeditivas por evidência; L08 continua aberta. D15/IV13 delimitam registro geométrico e sobreposição de níveis. F49/F50 são fontes posteriores identificadas; nenhuma geometria de cliente 1.12 autenticada foi obtida nesta rodada. Não reabrir patch/base como pendência.

## Decisões ainda necessárias para futura conversão

Somente AD05 (envelopes F42 como referência geométrica provisória), AD06 (adiar quedas C15/C17) e AD07 (hipótese de reunião do laço) caso se escolha avançar com adaptação antes de nova evidência. Alternativa para cada uma: manter o item pendente e levantar geometria. Nenhuma proposta foi aplicada ou aprovada. Não há decisão de escala/casas nesta entrega.

Aceite desta entrega espacial: **aguardando idealizador**. E5/CON-06/07/08 não concluídos. Somente a pasta deste dossiê alterada; sem E0/E1, documentos compartilhados, push ou merge. Verificação e commit local em VERIFICACAO.md / `git log -1`.

## Registros históricos das rodadas anteriores

As menções de patch/base pendentes abaixo descrevem o estado anterior e foram expressamente superadas por DS01/DS02. Não são tarefas vigentes.

---

# Status exclusivo deste bloco

## Base e isolamento

- Repositório: Jota0404/RPGzin-Prototipo.
- Checkout exclusivo: `C:/Users/joão.barcelos/Documents/ChatGPT/RPGzin/cavernas-igneas-inventario`.
- Branch: `docs/cavernas-igneas-inventario`, criada da main publicada.
- SHA da base/documentação: `85a5c654ad4c11795bf219147ea96b5cb24e983c`.
- Main e origin/main coincidiram no clone novo; nenhuma alteração preexistente. Branch documental não existia nos refs clonados.
- HEAD de entrega: consultar `git log -1` nesta branch; não inserir no próprio commit um SHA autorreferente.
- AGENTS.md lido. As instruções específicas do idealizador para isolamento, escrita e acompanhamento deste bloco prevalecem sobre as orientações de E1 da raiz.

## Subentregas

| Subentrega | Estado | Evidência | Lacuna / próxima ação |
| --- | --- | --- | --- |
| Ambiente e leitura vigente | Verificados | Base e escopo em REFERENCIA-E-FONTES.md | Relê-los ao integrar, sem alterar E0/E1 |
| Referência histórica | Provisória | CON-06 no acompanhamento publicado; L01 | Idealizador confirmar patch |
| Fontes e divergências | Ampliadas para revisão | F01–F36; D01–D14 | Proveniência compartilhada e patches posteriores explícitos |
| Estrutura espacial | Grafo ampliado; integral bloqueada | A00–A14; C01–C17; O03 | L05: geometria, alturas, colisão e LoS |
| População e distribuição | Posições de reconstrução extraídas; história bloqueada | T01–T08; S01–S04; G01–G11; RD01–RD03 | L02: atribuição de versão, regiões e variantes |
| Patrulhas e retorno | Caminhos/vínculos de reconstrução extraídos | P01/P02; O01–O08; tabelas auxiliares | L03/L06: equivalência histórica, aggro, reset e respawn efetivo |
| Elenco de chefes | Reconciliado entre fontes consultadas | B01–B04 | Não certifica patch nem spawns acompanhantes |
| Mecânicas | Candidatas ampliadas; fidelidade bloqueada | M01–M17; F27/F33/F34 | L04: confirmar versão, rank e comportamento |
| Objetivos e interativos | Parcial | I01–I03; Q01–Q06 | L07: objetos condicionais/coleta/baús |
| Adaptações | Propostas delimitadas | AD01–AD04 | Regras e parâmetros futuros; L08 |
| Validação estrutural | Consultar VERIFICACAO.md | validar.cjs | Não certifica história |

## Estado de entrega e aceite

**Em revisão documental parcial; aceite integral bloqueado por L01–L07.** Não se presume aceite das limitações. Aceite do idealizador: **pendente**. Nenhum CON-06/07/08 ou estágio foi marcado concluído.

Próxima ação do idealizador: revisar o roteiro do README, confirmar o patch e dizer se aceita o dossiê parcial com bloqueios explícitos. Próxima ação de pesquisa: obter fontes primárias datáveis, comparar microtopologia, inventariar spawns e observar patrulhas completas; não substituir falta de evidência por configuração de emulador.

## Continuação 0.2

Retomada de `a7c2e6f78a7f7a0eaa7cea6e9c7a03c1e3356945`; branch/HEAD e limpeza conferidos antes da escrita. Não havia alterações posteriores locais. O [aprofundamento](APROFUNDAMENTO.md) registra a rodada sem refazer o levantamento inicial: extratos de posições, waypoints, vínculos, eventos e retorno/respawn, além das tentativas sem conteúdo aproveitável.

RD01/RD02/RD03 são reconstruções separadas, não três censos originais. Foram preservados os dados anteriores, com alternativas em G05/D08 e novo candidato em D02. Nenhum desconhecido histórico foi preenchido com configuração crua. Os caminhos de pesquisa acessíveis identificados chegaram aos limites registrados; não se presume exaustão universal nem evidência suficiente para conclusão.

Estado: **revisão documental ampliada; aceite integral continua bloqueado por L01–L07**. Não se presume aceite anterior ou atual. Próximo avanço depende de fonte original datável/cliente identificado e validação expressa das limitações; não de repetir guias ou adicionar outra base derivada.

## Continuidade operacional

Ao retomar: conferir branch, `git status`, HEAD e este arquivo. Preservar o commit documental e os IDs; acrescentar evidência por registro. Não reiniciar por outra base nem misturar trabalho local de E0/E1. Validações deste bloco usam somente biblioteca padrão e Git; nenhuma suíte de E0/E1, Unity, build ou rede de jogo.

Commits são locais e limitados à pasta autorizada. Sem push, merge, PR ou publicação. O acompanhamento canônico deverá ser atualizado pelo responsável pela integração após revisão e aceite.

## Continuação 0.3 — planta e bloqueios verificáveis

HEAD de entrada conferido: `dff0c422cce7641f73137975abc24402f1f8a3a0`; branch correta, sem alterações posteriores locais. Checkout isolado preservado. Busca de decisão expressa não encontrou aprovação; 1.12 continua provisório.

- Fontes ampliadas a F48; observações a O12; IV01–IV12 cobrem todas as lacunas e divergências com hipóteses e ações.
- Resolvidas somente subquestões documentais: marcador 1 não fixa Oggleflint; numeração não prova ordem; nomes de spells não autorizam normalização (3616→744 no dado Classic consultado). Isso não encerra L01–L07.
- [PL01](PLANTA-DOCUMENTAL.svg) entregue como planta documental não métrica, com camadas relativas e painel RD02 separado; [conversão técnica](PLANTA-E-MAPA-TECNICO.md) ainda bloqueada por registro espacial, superfícies/colisão/LoS e decisões de referência/base.
- Fontes acessíveis desta rodada deixaram de discriminar as hipóteses restantes: pacote 2006 indisponível, mapas sem calibração, vídeos sem build legível/ciclos completos. Não prolongadas tentativas equivalentes. Fontes futuras podem reabrir testes.
- Próximas decisões mínimas: referência histórica expressa; manter prova pendente ou selecionar RD01/CMaNGOS ou RD02/vMaNGOS como base identificada. Adaptações pontuais exigem aprovação separada e não estão implícitas.

Aceite integral continua bloqueado por L01–L07 e pelo aceite do idealizador. L08 aberta. CON-06/07/08 e E5 não encerrados. Sem mapa técnico, cena, implementação, testes E0/E1, push ou merge. Validação desta rodada: VERIFICACAO.md.
