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
| Artes legadas do grimório e dos retratos | [Auditoria do grimório](docs/GRIMORIO-AUDITORIA.md), originais locais da pasta `rpgzin-retratos` e o ZIP homônimo | Verificação por C2PA, recorte de pixels e SHA-256 descrita abaixo. |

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

## Proveniência do grimório e dos retratos

Na pasta local `rpgzin-retratos`, dez PNGs de interface retornaram `Trusted` no C2PA Tool 0.29.0 com a lista oficial de confiança da C2PA. Os manifestos identificam **OpenAI OpCo, LLC** como emissor e `trainedAlgorithmicMedia` como origem digital. A verificação foi local. Esse resultado documenta a proveniência dos arquivos assinados e seus recortes conferidos. Os direitos de uso da candidata são uma verificação própria. [C2PA Tool e lista de confiança](https://github.com/contentauth/c2patool/blob/main/docs/usage.md#using-the-official-c2pa-trust-list) · [Proveniência de imagens OpenAI](https://help.openai.com/en/articles/8912793-provenance-signals-in-content-processed-by-openai-tools)

| Arquivos do grimório em `295a870` | Resultado |
| --- | --- |
| `livro.png`, `madeira.png` | SHA-256 idêntico a **Moldura de Livro Encantado.png** e **Parede de Tábuas de Madeira Rústica.png**, respectivamente. |
| `botao0.png`, `botao1.png`, `botao2.png` | Recortes com pixels idênticos aos de **Kit de Botões Fantasia em Madeira e Ouro.png**. |
| `bestiario.png`, `info.png`, `notas.png`, `regras.png`, `tutorial.png` | Recortes com pixels idênticos aos de **Ícones RPG em Medalhões Dourados.png**. |
| `engrenagem.png`, `espadas.png` | Recortes com pixels idênticos aos de **Grade de Ícones Fantasia para RPG.png**. |
| `faixa.png`, `pergaminho.png` | Recortes com pixels idênticos aos de **Elementos de Interface Fantasia RPG.png**. |
| `brasao.png` | Correspondência parcial com **Menu de RPG em Livro Encantado.png**. Na área alinhada, 214 de 220 amostras de pixels coincidiram. A transformação completa segue pendente de confirmação. |
| `biblioteca.jpg` | Registrado desde `acaa0ab`. O arquivo original independente, a atribuição e a licença ainda precisam de confirmação. SHA-256 `2e9a7dbc8af6938c5530c3b27e060cf2fd3e84f3f819668db648e69a122fdb2e`. |

Os recortes foram verificados pela igualdade dos pixels decodificados em RGBA/sRGB na região correspondente do original. Os nove retratos no ZIP são idênticos aos nove arquivos históricos de `7c008cd`. Esses retratos avulsos ficaram fora do relatório de empacotamento Windows de `295a870`. O [atlas empacotado](Assets/RPGzin/Resources/Visual/ORIGEM-ELENCO.md) tem registro de origem próprio.

## Revisão de uma candidata

- A busca nas duas árvores de saída encontrou zero avisos avulsos por nomes contendo `OFL`, `NOTICE`, `LICENSE` ou `COPYRIGHT`. No relatório Windows, os dois textos OFL e os quatro arquivos de fontes constam como recursos empacotados. O relatório também confirma os 16 arquivos do grimório, incluindo o livro e a biblioteca.
- O relatório Windows registra caminhos dos componentes **LibTessDotNet** e **Math Noise**. Foram reunidos os avisos internos correspondentes, SGI Free Software License B 2.0 e o texto permissivo com créditos de Ashima Arts e Stefan Gustavson, respectivamente.
- As bibliotecas nativas confirmam Unity Player com Mono nos dois artefatos. Os avisos oficiais informam Player, plataforma, Mono, versão 6000.3.28f1 e revisão de editor `8f082d2fe476`. [Avisos do Player macOS](https://storage.googleapis.com/live-platform-resources-prd/templates/assets/Player_mac_OS_Mono_6000_3_28f1_f2e5080932/Player_mac_OS_Mono_6000_3_28f1_f2e5080932.pdf) · [Avisos do Player Windows](https://storage.googleapis.com/live-platform-resources-prd/templates/assets/Player_Windows_Mono_6000_3_28f1_9682ce9d2b/Player_Windows_Mono_6000_3_28f1_9682ce9d2b.pdf)
- O [manifesto SHA-256](docs/evidence/arq14-295a870-notices.sha256) registra os 45 arquivos da pasta local de revisão. São os 40 textos da primeira coleta, dois avisos internos, dois PDFs de runtime e a atribuição do SRD no arquivo de regras. A pasta foi preparada separadamente dos builds.
- Para uma candidata, conferir seu próprio relatório e a lista de binários contra as versões resolvidas, incluir os avisos e as atribuições aplicáveis como arquivos acessíveis e rever o conteúdo com origem pendente. Confirmar a procedência de `biblioteca.jpg` e a transformação de `brasao.png` se forem usados. Para uma candidata com o menu futuro, verificar os assets realmente incluídos nela e registrar a origem das substituições.
