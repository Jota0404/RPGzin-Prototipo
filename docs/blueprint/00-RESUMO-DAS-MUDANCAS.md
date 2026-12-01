# RPGzin | Resumo das mudanças

**Versão:** 2.4 | **Data da revisão:** 01/12/2026 | **Natureza:** planejamento

## Atualização 2.1

[DECIDIDO] Turnos/isometria, fidelidade estrutural e de elenco completos, manutenção da fatia integrada e direção hierárquica registrados. Documento 08 detalha contratos; ADR-0001/0018/0019 aceitos, ADR-0006 ainda Proposto para técnica individual. Acrescentados ARQ-16 e CON-06/07/08; a sugestão de dois chefes deixa de limitar E5. Critérios novos permanecem propostos, sem implementação aceita.

## Resumo histórico das mudanças 2.0

1. **1.1:** Narração de autoria concentrada no changelog; corpo dedicado a produto/contratos.
2. **1.2:** Seis estados de trabalho definidos no guia e aplicados ao tracker; ADR tem ciclo próprio.
3. **1.3:** IDs por área, critérios verificáveis e matriz canônica no roadmap, incluindo VS, ARQ, NF, localização e observabilidade.
4. **1.4:** Cada critério tem método, medição/responsável e estágio; PARAM-01 a PARAM-10 fixam como fechar valores em E0.
5. **1.5:** Regra de configuração em E1; persistência/UI em E2; integração VS/E5/E6 como critérios distintos sem recontagem.
6. **1.6:** RISCO-02 e ADR-0017 com opções de múltiplos personagens, escala e IA aliada, sem escolha unilateral.
7. **1.7:** Bloco de decisões preservado literalmente e mapeado em DEC-01 a DEC-08; novas normas etiquetadas PROPOSTA.
8. **1.8:** Glossário de design/código/UI com padrão de nomes e árvores inglesas provisórias até tradução aprovada.
9. **1.9:** DEC-08 como situação canônica da base; BASE-01 como proposta de avaliação após lobby funcional.
10. **1.10:** Datas somente em cabeçalho/changelog; roadmap sem status vivo, tracker externo como fonte de estado.
11. **1.11:** Fundação E4 desacoplada de E3 completo, VS mínimo antes de aprofundar e integração SES-06 em E5; equilíbrio em E5/E6.
12. **2.1:** ARQ-01/ADR-0002 separa autoridade, Role e IController e testa permissões/propriedade.
13. **2.2:** ARQ-02/ADR-0003 centraliza capacidade e distingue atores de conexões.
14. **2.3:** ARQ-03/ADR-0004 define conteúdo por dados e executor extensível por primitivas.
15. **2.4:** ARQ-04/ADR-0005 propõe spike UI Toolkit/uGUI/IMGUI antes de E2, sem tecnologia aceita por presunção.
16. **2.5:** ARQ-05/ADR-0006 nomeia hierarquia de estados e utility AI, com provocação como restrição quando aplicável.
17. **2.6:** ARQ-06/ADR-0007 injeta IRandom, versiona algoritmo e exige reprodução Mac/Windows.
18. **2.7:** ARQ-07/ADR-0008 torna isolamento do núcleo verificável por CLI/CI.
19. **2.8:** ARQ-08/ADR-0009 unifica comandos/eventos, checkpoint, diagnóstico e replay sem exigir histórico ilimitado.
20. **2.9:** ARQ-09/ADR-0010 define recompensa idempotente com transação/journal recuperável, sem janela de perda entre arquivos.
21. **2.10:** ARQ-10/ADR-0011 especifica schema estrito e validação semântica, sem confundir com anti-cheat.
22. **2.11:** ARQ-11/ADR-0012 detalha temporário, validação, troca, .bak, checksum e migração.
23. **2.12:** ARQ-12/ADR-0013 define GUID persistente e limitações de perfil local.
24. **2.13:** ARQ-13/ADR-0014 exige investigar SDK e provar propriedade para reconectar; GUID sozinho não autentica.
25. **2.14:** ARQ-14/ADR-0015 documenta baseline limpa/tag, higiene e licenças como tarefas futuras sem alterar o Git.
26. **3.1:** GDD, TDD, roadmap, testes, riscos, contribuição, glossário, changelog, tracker e ADRs em arquivos separados.
27. **3.2:** Dezessete ADRs com contexto, opções/prós/contras, decisão proposta, consequências e revisão; nenhum Aceito indevidamente.
28. **3.3:** VS-01 a VS-03 validam encontro mínimo com três personagens, perfil, IA simples, UI, rede e dois modos.
29. **3.4:** Plano de testes define pirâmide, cobertura por ID, responsável, frequência e registro de resultado.
30. **3.5:** CI-01, DoR e DoD especificam automação/revisão/evidências; ferramentas e recursos não presumidos.
31. **3.6:** Registro de riscos inclui jurídico e grupo incompleto; ARQ-15/ADR-0016 desacopla conteúdo desde E1.
32. **3.7:** REQ-NF-01 a 05 definem medição e parâmetro pendente sem inventar metas.
33. **3.8:** MoSCoW explicita escopo proposto e Won’t deste ciclo, com justificativas e ressalva de decisão.
34. **3.9:** RACI por etapa com nomes a definir e P/M/G/GG como estimativas iniciais sem datas.
35. **3.10:** OBS-01 a 03 definem logs, correlação, fontes de métricas e playtest sem expor informação oculta.
36. **3.11:** LOC-01/02 e ACC-01/02 incluem localização e acessibilidade desde E2 com Must/Could propostos.

## Atualização 2.4 — decisões consolidadas

DEC-13 a DEC-40 incorporam os questionários: mana, preparação, totens, ameaça, morte/wipe, trio guerreiro/xamã/mago, Cavernas Ígneas Vanilla e iniciativa por blocos com prazos. A ordem individual estrita anterior fica substituída, sem alterar a economia de ações. ADR-0017 agora aceita o trio; ADR-0020/0021/0022 registram as novas decisões. Documentos 09 e 10 distinguem contrato aprovado, valores experimentais e bloqueios. GDD, TDD, IA, riscos, roadmap, tracker, testes e consolidado sincronizados. Nenhuma alteração de código, configuração de jogo ou implementação aprovada.
