# RPGzin | Glossário e nomenclatura

**Versão:** 2.0 | **Data da revisão:** 30/11/2026 | **Natureza:** planejamento

## Convenção [PROPOSTA]

Português do Brasil no design e na interface; tipos/enumerações em PascalCase, membros em camelCase e IDs de conteúdo estáveis em convenção [definir em E0]. Identificadores abaixo são propostas e não afirmações sobre classes existentes. Exemplos de enumeração qualificados não são membros camelCase; o nome da propriedade permanece camelCase.

| Termo de design (português) | Identificador no código (inglês) | Texto da interface (português) |
| --- | --- | --- |
| Perfil | PlayerProfile / profileId | Perfil |
| Personagem | CharacterProfile / characterId | Personagem |
| Raça | RaceDefinition / raceId | Raça |
| Classe | ClassDefinition / classId | Classe |
| Especialização/árvore | SpecializationDefinition / specializationId | Especialização; árvores com rótulo inglês provisório |
| Função | CombatRole / combatRole | Função |
| Tanque | CombatRole.Tank | Tanque |
| Curador | CombatRole.Healer | Curador |
| Causador de dano | CombatRole.Damage | DPS (dano) |
| Configuração | LoadoutDefinition / loadoutId | Configuração |
| Habilidade | AbilityDefinition / abilityId | Habilidade |
| Efeito | EffectDefinition / effectId | Efeito |
| Modificador de atributo | StatModifier / statModifiers | Modificador de atributo |
| Item | ItemDefinition / itemId | Item |
| Ameaça | ThreatTable / threat | Ameaça |
| Provocação | TauntEffect / tauntTargetId | Provocação |
| Recarga | CooldownState / remainingRounds | Recarga |
| Pontos de vida | ActorState / health | PV |
| Masmorra | DungeonDefinition / dungeonId | Masmorra |
| Encontro | EncounterDefinition / encounterInstanceId | Encontro |
| Chefe | BossDefinition / bossId | Chefe |
| Diretor de masmorra | DungeonDirector / directorState | Condução automática |
| Autoridade | SimulationAuthority / authorityId | Hospedagem (quando pertinente) |
| Papel de sessão | Role / role | Mestre, Jogador, Espectador |
| Controlador | IController / controller | Controle |
| Hospedeiro | SessionHost / hostId | Quem hospeda |
| Prontidão | ReadyState / isReady | Pronto |
| Recompensa | RewardGrant / rewardId | Recompensa |
| Checkpoint | CheckpointState / checkpointSequence | Ponto de retomada |
| Replay | ReplayRecord / replayId | Reprodução da partida |
| Semente | IRandom / seed | Semente (diagnóstico) |
| Raide | RaidDefinition / raidId | Raide |
| Fatia vertical | VerticalSliceScenario / scenarioId | Cenário de teste |
| Registro estruturado | LogEntry / correlationId | Diagnóstico (filtrado) |

## Árvores de talento e traduções

**[PROPOSTA]** Tradução PT-BR das árvores é pendência de produto. Até definição, usar consistentemente os nomes ingleses da tabela canônica no GDD, inclusive Arms, Protection, Holy e Frost do recorte. Não alternar com traduções não aprovadas. Interface localizada definitiva depende de LOC-01/02; exceção provisória de nomenclatura deve ser removida quando o glossário for aprovado.

**[PROPOSTA]** Em prosa, usar tanque, curador, DPS, masmorra, chefe e raide; tank/healer/boss ficam somente em identificadores ou citação técnica. Host é abreviação técnica de quem hospeda, não sinônimo de mestre. Função de combate e papel de sessão são conceitos diferentes.

## Estados e etiquetas

Estados de tarefas: proposto, pronto para iniciar, em desenvolvimento, em validação, concluído, bloqueado. Definições canônicas no guia de contribuição. Status de ADR: Proposto, Aceito, Substituído. Etiquetas [DECIDIDO] e [PROPOSTA] indicam autoridade de produto; não são estados de implementação. Marcadores [A VERIFICAR], [A DEFINIR] e [definir] indicam informação pendente, nunca evidência aceita.
