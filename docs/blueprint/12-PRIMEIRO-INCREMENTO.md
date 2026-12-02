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
