# Inventário de terceiros

Inventário técnico da referência local `295a870`. As entradas pendentes indicam o que ainda precisa de verificação para ARQ-14.

| Material | Evidência local | Situação |
| --- | --- | --- |
| SRD 5.2.1 | [Atribuição em REGRAS-MARCO2.md](REGRAS-MARCO2.md#atribuição) | A prévia contém adaptações. A atribuição identifica Wizards of the Coast LLC e CC BY 4.0. |
| Alegreya | Metadados de `Alegreya-Bold.ttf`, `Alegreya-Italic.ttf` e `Alegreya-Regular.ttf` e [texto OFL incluído](Assets/RPGzin/Resources/UI/OFL.txt) | © 2011 The Alegreya Project Authors. SIL Open Font License 1.1, conforme os arquivos. |
| Press Start 2P | Metadados de `Assets/RPGzin/Resources/Visual/interface/Titulo.ttf` e [texto OFL incluído](Assets/RPGzin/Resources/Visual/interface/OFL-Titulo.txt) | © 2012 The Press Start 2P Project Authors. SIL Open Font License 1.1 e nome reservado “Press Start 2P”, conforme os arquivos. |
| Bitter | Mencionada na blueprint como item a verificar. A inspeção dos quatro TTFs rastreados identificou apenas Alegreya e Press Start 2P. | Sem arquivo correspondente nesta revisão. |
| Pacotes Unity | [Dependências diretas](Packages/manifest.json) e [versões resolvidas](Packages/packages-lock.json) | Os pacotes de rede inspecionados estão listados abaixo. Ainda falta cruzar o conteúdo de cada build distribuível com seus respectivos avisos. |
| Imagens legadas de elenco, cenário e amostra | Registros de [elenco](Assets/RPGzin/Resources/Visual/ORIGEM-ELENCO.md), [cenário](Assets/RPGzin/Resources/Visual/ORIGEM-CENARIO.md) e [amostra](Assets/RPGzin/Resources/VisualAmostra/ORIGEM-ARTE.md) | Os registros locais atribuem a geração às ferramentas de imagens da OpenAI. |
| Artes legadas do grimório e dos retratos | [Auditoria do grimório](docs/GRIMORIO-AUDITORIA.md) e histórico em `0e5edfc`, `50f2e6f` e `acaa0ab` | A auditoria identifica kits fornecidos ao projeto. Confirmar os créditos e termos aplicáveis junto à origem dos arquivos. |

## Pacotes de rede examinados

As declarações abaixo vêm dos arquivos `LICENSE.md` das versões correspondentes no cache local da Unity.

| Pacotes e versões | Termos indicados | Arquivos de aviso encontrados |
| --- | --- | --- |
| Netcode for GameObjects 2.14.0 e Transport 2.7.4 | Unity Companion License | `LICENSE.md` em ambos |
| Multiplayer Services 2.4.1, Authentication 3.8.1, Deployment 1.7.2 e Wire 1.6.2 | Unity Terms of Service | `LICENSE.md` e `Third Party Notices.md` em cada pacote |
| Services Core 1.18.0 e QoS 1.5.1 | Unity Terms of Service | `LICENSE.md` em ambos |

Nos artefatos macOS e Windows de `295a870`, a inspeção dos arquivos `.dll` confirmou assemblies de Netcode, Transport, Multiplayer Services, Authentication, Services Core, QoS e Wire. O inventário inclui Deployment por ser uma dependência resolvida. A busca nos dois artefatos por nomes de arquivo com `OFL`, `NOTICE` e `LICENSE` encontrou zero arquivos avulsos correspondentes. O resultado é limitado aos nomes de arquivo inspecionados. Antes de preparar um pacote distribuível, conferir os avisos associados a todo o conteúdo empacotado, fornecer os textos aplicáveis em arquivos acessíveis e completar a origem dos kits do grimório.
