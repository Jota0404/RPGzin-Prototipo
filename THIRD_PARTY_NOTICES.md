# Inventário de terceiros

Inventário técnico da referência local `295a870`. As entradas pendentes indicam o que ainda precisa de verificação para ARQ-14.

| Material | Evidência local | Situação |
| --- | --- | --- |
| SRD 5.2.1 | [Atribuição em REGRAS-MARCO2.md](REGRAS-MARCO2.md#atribuição) | A prévia contém adaptações. A atribuição identifica Wizards of the Coast LLC e CC BY 4.0. |
| Alegreya | Metadados de `Alegreya-Bold.ttf`, `Alegreya-Italic.ttf` e `Alegreya-Regular.ttf` e [texto OFL incluído](Assets/RPGzin/Resources/UI/OFL.txt) | © 2011 The Alegreya Project Authors. SIL Open Font License 1.1, conforme os arquivos. |
| Press Start 2P | Metadados de `Assets/RPGzin/Resources/Visual/interface/Titulo.ttf` e [texto OFL incluído](Assets/RPGzin/Resources/Visual/interface/OFL-Titulo.txt) | © 2012 The Press Start 2P Project Authors. SIL Open Font License 1.1 e nome reservado “Press Start 2P”, conforme os arquivos. |
| Bitter | Mencionada na blueprint como item a verificar. A inspeção dos quatro TTFs rastreados identificou apenas Alegreya e Press Start 2P. | Sem arquivo correspondente nesta revisão. |
| Pacotes Unity | [Dependências diretas](Packages/manifest.json), [versões resolvidas](Packages/packages-lock.json), assemblies dos dois builds e relatório Windows | Foram identificados 25 pacotes associados aos artefatos. As declarações encontradas estão abaixo. |
| Imagens legadas de elenco, cenário e amostra | Registros de [elenco](Assets/RPGzin/Resources/Visual/ORIGEM-ELENCO.md), [cenário](Assets/RPGzin/Resources/Visual/ORIGEM-CENARIO.md) e [amostra](Assets/RPGzin/Resources/VisualAmostra/ORIGEM-ARTE.md) | Os registros locais atribuem a geração às ferramentas de imagens da OpenAI. |
| Artes legadas do grimório e dos retratos | [Auditoria do grimório](docs/GRIMORIO-AUDITORIA.md) e histórico em `0e5edfc`, `50f2e6f` e `acaa0ab` | A auditoria identifica kits fornecidos ao projeto. Confirmar os créditos e termos aplicáveis junto à origem dos arquivos. |

## Pacotes identificados nos artefatos

O cruzamento comparou os assemblies nas pastas `Managed` dos builds macOS e Windows com as definições de assembly e bibliotecas pré-compiladas dos pacotes resolvidos. O [BuildReport do Unity](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/build/reporting/buildreport) Windows foi exportado numa cópia temporária, sem gerar outro build. Dos 3.433 caminhos únicos de origem listados pelo relatório, 3.338 são de 24 pacotes. Newtonsoft.Json foi identificado pelo assembly e completa o conjunto de 25. Os caminhos do relatório identificam a origem dos recursos empacotados.

| Pacotes e versões | Declarações encontradas |
| --- | --- |
| 2D Animation 13.0.6, 2D Common 12.0.4, Sprite Shape 13.0.0, Tilemap Extras 6.0.3 | Unity Companion License. Avisos adicionais nos quatro pacotes. |
| Collections 2.7.1, Input System 1.20.1, Mathematics 1.3.3, Netcode 2.14.0, Transport 2.7.4, Timeline 1.8.13 e uGUI 2.0.0 | Unity Companion License nos arquivos de licença dos pacotes. |
| Render Pipelines Core 17.3.0, Universal 17.3.0, Universal Config 17.0.3 e Shader Graph 17.3.0 | Unity Companion License. Core e Universal têm avisos adicionais. |
| Newtonsoft.Json 3.2.2 | Unity Companion License no pacote e MIT para Newtonsoft.Json no aviso adicional. |
| 2D Sprite 1.0.0, Multiplayer Center 1.0.1 e Visual Scripting 1.9.12 | Unity Package Distribution License. Visual Scripting tem avisos adicionais. 2D Sprite é embutido no editor. |
| Burst 1.8.31 | Unity Companion License para o código-fonte e Unity Package Distribution License para os demais materiais, conforme o arquivo do pacote. Avisos adicionais encontrados. Os dois builds contêm um binário nativo gerado pelo Burst. |
| Multiplayer Services 2.4.1, Authentication 3.8.1, Services Core 1.18.0, QoS 1.5.1 e Wire 1.6.2 | Unity Terms of Service nos arquivos dos pacotes. Multiplayer Services, Authentication e Wire têm avisos adicionais. |

Deployment 1.7.2 consta no lock e tem arquivo de licença e avisos adicionais no cache. O cruzamento acima ainda não identificou a sua presença no jogador.

## Avisos e proveniência que ainda precisam de conferência

- A busca nas duas árvores de saída encontrou zero avisos avulsos por nomes contendo `OFL`, `NOTICE`, `LICENSE` ou `COPYRIGHT`. No relatório Windows, os dois textos OFL e os quatro arquivos de fontes constam como recursos empacotados. O relatório também confirma os 16 arquivos do grimório, incluindo o livro e a biblioteca.
- Foram reunidas cópias locais dos 40 textos disponíveis na raiz dos 25 pacotes e nos dois OFLs do projeto, com SHA-256 conferido. O conjunto serve para revisão. Em uma futura candidata distribuível, verificar avisos internos e complementares, os termos do runtime do editor e o controle de origem do restante do conteúdo. Incluir externamente os textos e atribuições aplicáveis ao pacote preparado.
- Para o grimório, o histórico identifica o kit `rpgzin-retratos` como material fornecido ao projeto. Ainda precisamos da referência original e dos créditos ou termos correspondentes antes de usar esses recursos numa candidata distribuível.
