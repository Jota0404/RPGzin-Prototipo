# Chefes e mecânicas

O elenco de quatro chefes converge em F01 p. 1, F02 §4, F04 Bosses e F05 NPCs. Essa convergência reconcilia nomes; não confirma patch, posição exata ou população inteira. F02/F04 podem compartilhar redação. Fontes e localizadores por registro estão no [manifesto](manifesto.json).

| Chefe | Localização documental | Encontro | Mecânicas candidatas |
| --- | --- | --- | --- |
| B01 Oggleflint | A05 | G05 / S01 | M01 Cleave |
| B02 Taragaman the Hungerer | A10 | G11 / S02 | M02 Uppercut; M03 Fire Nova |
| B03 Jergosh the Invoker | A11 | G09 / S03 | M04 Immolate; M05 Curse of Weakness |
| B04 Bazzalan | A13 | G10 / S04 | M06 Sinister Strike; M07 Deadly Poison |

## Interpretação dos encontros

Composições relatadas, sem vínculo automático de aggro, estão em G05/G09/G10/G11. Não se assumiu que o chefe central está sozinho. A ordem entre chefes finais varia entre roteiros e não foi convertida em requisito de desbloqueio (D06).

`eligible_targets` descreve somente o que guia/tooltip permite dizer. Seleção do alvo, chance de uso, início/repetição, fases, imunidades, invocações e interações de controle permanecem nulos quando não demonstrados. Não se inferiu imunidade nem suscetibilidade por família da criatura. Recomendações de controle de acompanhantes não provam todas as regras do chefe.

## Habilidades e limites de versão

F14–F20 são destinos dos links de F04, separados da atribuição ao chefe. Tooltips sustentam semântica candidata, não rotação histórica. F15 não abriu além da proteção anti-bot: apenas o guia sustenta M02 nesta revisão.

D02/D03 preservam diferenças de IDs entre guia e ACID. Não se escolheu rank silenciosamente. Também não se importaram custos, dano, duração, alcance ou cooldown do tooltip para RPGzin. F13 configura IA própria e possui comentários de 3.3.5a: seus timers não são timers Vanilla comprovados.

M08–M17 são reconstrução auxiliar para mobs comuns. L04 bloqueia fidelidade integral de comportamento até haver fonte compatível com a referência aprovada. L06 cobre retorno/reset/respawn; campo nulo não significa inexistência.

## Evidências adicionais da revisão 0.2

As mecânicas anteriores ganharam `reconstruction_evidence`, sem substituir a evidência inicial. M17 registra um comportamento adicional configurado em F27. A nova comparação expõe um terceiro ID candidato para M01 e rastreia as auras dos templates; D02/D03 continuam abertos. Consulte as tabelas `creature_spells`, `creature_ai_events`, `creature_ai_scripts`, `creature_template` e `creature_template_addon` no [extrato auxiliar](reconstrucoes.json).

Os parâmetros crus preservam seu contexto de emulador. Probabilidade de tentativa, alvo configurado e intervalo de repetição não equivalem a um cooldown histórico, tampouco a valores em turnos. Máscaras cruas de imunidade não foram decodificadas em uma política de imunidade Vanilla aprovada. F24 acrescenta testemunho datado ao elenco, mas não à IA de cada chefe.

## Nota de revisão 0.3 — M07, D02 e D03

Preserva-se o nome/candidato anterior de M07. O11/IV07 registra que F45/F46 (Classic) mostram 3616→Poison 744; não é prova de Deadly Poison 2818 nem de associação 1.12. F43/F44 distinguem Cleave 5532 e 15584 por descritor; nenhum foi escolhido como histórico. F41 não permite ler o controle para arbitrar descrição priest mind control versus índice warlock enslave. Nenhum parâmetro foi implementado.
