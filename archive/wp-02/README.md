# Arquivo histórico do WP-02

Os materiais abaixo foram movidos sem alteração de conteúdo a partir de `f93a74d35fba4a9438998a2c53cb07667acf0070`. Os arquivos `.meta` acompanham os originais. Esta pasta fica fora da importação do Unity.

| Caminho na revisão de origem | Destino |
| --- | --- |
| `Assets/RPGzin/Online/AmostraVisual.cs` | [amostra-visual/AmostraVisual.cs](amostra-visual/AmostraVisual.cs) |
| `Assets/RPGzin/Resources/VisualAmostra/` | [amostra-visual/VisualAmostra/](amostra-visual/VisualAmostra/), incluindo a [origem da folha de personagens](amostra-visual/VisualAmostra/ORIGEM-ARTE.md) |
| `Assets/RPGzin/Resources/Visual/cenario-origem.png`, `ORIGEM-CENARIO.md` e `cenario/` | [cenario/](cenario/), incluindo a [origem do cenário](cenario/ORIGEM-CENARIO.md) e os quatro recortes |
| `Assets/RPGzin/Resources/Visual/Grimorio/{faixa,madeira}.png` | [interface/](interface/) |
| `Assets/RPGzin/Resources/Visual/interface/mapa-menu.png` e `docs/capturas/grimorio.png` | [interface/](interface/) |

A busca de referências serializadas por GUID e de carregamentos por `Resources` confirmou que o cenário e as imagens de interface listadas estavam sem uso. A folha `VisualAmostra/personagens-origem` era carregada apenas por `AmostraVisual`. O menu consultava o estado da amostra, mas nenhuma cena, componente ou chamada iniciava esse modo na revisão de origem.

Para restaurar um asset no Unity, recoloque-o com o `.meta` correspondente nos caminhos da tabela. Restaurar a amostra como modo jogável também exige reintroduzir sua ligação com a sessão e uma entrada no menu. O inventário de terceiros e a auditoria visual continuam no repositório. [Inventário de terceiros](../../THIRD_PARTY_NOTICES.md) · [Auditoria do grimório](../../docs/GRIMORIO-AUDITORIA.md)
