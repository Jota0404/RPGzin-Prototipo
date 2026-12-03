# Verificação da entrega

## Escopo

Verificação documental independente de E0/E1. Nenhuma suíte Unity, build, teste de núcleo ou rede de jogo faz parte desta entrega. O validador não prova que o conteúdo corresponde ao servidor histórico.

## Comandos reproduzíveis

Na raiz do clone exclusivo:

```text
node docs/conteudo/cavernas-igneas/validar.cjs
git diff --check 85a5c654ad4c11795bf219147ea96b5cb24e983c --
git diff --name-only 85a5c654ad4c11795bf219147ea96b5cb24e983c --
git status --short --branch
```

## Critérios automatizados

- JSON válido, versão e referência provisória explícitas.
- IDs globais únicos e referências internas resolvidas, inclusive tipo de destino.
- Evidência/localizador por registro histórico; classificação distinta de reconstrução/adaptação.
- Quantidades positivas ou nulas; soma dos membros conhecidos igual ao grupo; nenhuma quantidade nula transformada em zero.
- Tipos e instâncias separados; tabelas de contagens reconciliadas com o manifesto.
- Grafo conectado, retorno macro dos chefes, direção de queda e diagrama reconciliado com arestas.
- Chefes comparados ao elenco das fontes; localização relativa e ligação de cada mecânica.
- Links locais existentes e diff limitado à pasta autorizada.
- `git diff --check` contra a base.

## Revisão histórica manual

Fonte, versão e localizador foram revisados. Páginas de guias foram abertas; a página cartográfica do guia de época foi renderizada e inspecionada. Material Classic não foi elevado a confirmação de 1.12. Comentários de versão posterior em ACID e diferenças de IDs foram preservados. Não se copiou agenda temporal de emulador. Limitações por fonte e acessos sem conteúdo aproveitável constam em REFERENCIA-E-FONTES.md.

Todos os chefes encontrados nas fontes aproveitadas foram reconciliados. Isso não certifica todos os mobs/spawns: L02–L07 permanecem impeditivos para aceite integral. Áreas têm localização macro; posições exatas, trajetos, microtopologia e aggro continuam explicitamente incertos. Os nulos significam desconhecimento.

## Resultado da execução

Execução em 03/12/2026: **PASS**. Foram conferidos 123 IDs, 354 referências internas, 14 áreas, 15 conexões, 8 tipos comuns/servos, 4 registros de spawn de chefes, 11 observações de grupo, 2 regiões de patrulha, 4 chefes e 16 mecânicas candidatas. Os 14 links locais existentes na execução passaram. O validador encontrou dez arquivos novos, todos dentro da pasta autorizada. `git diff --check` não apontou problemas.

Esses números medem o inventário documental, não cobertura completa de spawns ou trajetos históricos. Resultado histórico explícito: **NOT_PROVEN**. Não foram executados testes de E0/E1. Os downloads temporários da conferência visual foram removidos; o hash e a URL do original foram preservados.
