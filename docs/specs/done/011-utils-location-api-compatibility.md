# 011 - Utils: compatibilidade com a API pública de localidades

**Prioridade:** P1  
**Área:** Utils  
**Implementação:** Concluída e validada  
**Branch:** `spec/011-utils-public-location-api`

## Contexto

A implementação anterior de `Utils/Locations.cs` dependia de tipos do namespace interno do SMAPI (`StardewModdingAPI.Framework.ModLoading.Rewriters.StardewValley_1_6`) e de detalhes de implementação de construções. APIs internas não são contratos estáveis e podem quebrar entre versões do SMAPI.

A rotina compartilhada é consumida pelo AutoWater e pelo ConfigureMachineSpeed. Uma alteração incorreta pode deixar interiores sem processamento ou fazer a mesma instância ser processada mais de uma vez.

## Plano de implementação

1. **Substituir a API interna:** enumerar as localidades raiz em `Game1.locations` e complementar a coleção com `GameLocation.GetInstancedBuildingInteriors()`.
2. **Preservar a identidade das instâncias:** deduplicar por referência, mantendo a enumeração lazy e a assinatura existente.
3. **Integrar os consumidores:** remover deduplicação por igualdade padrão em consumidores que já recebem a coleção única do helper.
4. **Cobrir os cenários:** testar localidades raiz, interiores de construções vanilla e personalizadas, localidades personalizadas carregadas, referências repetidas e instâncias distintas que comparam como iguais.
5. **Executar validações:** rodar a suíte automatizada, verificar os consumidores e compilar/testar com as assemblies reais do jogo.
6. **Documentar limites:** registrar o que é considerado carregado, o comportamento em multiplayer e os limites dos testes sem o jogo.

## Decisões de implementação

- Usar exclusivamente APIs públicas de Stardew Valley 1.6 para descobrir interiores instanciados: `Game1.locations` e `GameLocation.GetInstancedBuildingInteriors()`.
- Manter `Locations.GetLocations()` como API pública do helper, sem alterar sua assinatura de retorno (`IEnumerable<GameLocation>`).
- Enumerar cada localidade raiz e, em seguida, os interiores instanciados expostos por ela.
- Deduplicar por identidade de referência, não por igualdade de valor. Duas instâncias diferentes devem continuar presentes mesmo que `Equals` retorne `true`.
- Preservar localidades não instanciadas (por exemplo, interiores já presentes em `Game1.locations`) sem tentar reconstruí-las a partir de construções.
- Incluir localidades personalizadas desde que estejam carregadas e registradas em `Game1.locations`.
- Não carregar localidades sob demanda. O helper enumera apenas o estado atualmente carregado do mundo.
- Manter a enumeração lazy, sem materializar toda a coleção antes do consumo.
- Os consumidores desta rotina só devem aplicar uma segunda deduplicação se ela também usar identidade de referência. O ConfigureMachineSpeed agora consome diretamente o resultado já único do helper.
- Como a biblioteca Utils é compartilhada, a versão do AutoWater foi incrementada de 1.4.6 para 1.4.7 e a do ConfigureMachineSpeed de 2.1.6 para 2.1.7.

## Cobertura automatizada

Os testes usam doubles mínimos de `Game1` e `GameLocation` para validar o algoritmo no runner sem exigir uma instalação local de Stardew Valley:

- localidades raiz e interiores instanciados;
- interiores de construções vanilla e personalizadas;
- duplicidade da mesma raiz;
- interiores repetidos na mesma origem ou compartilhados entre origens;
- duas instâncias distintas que retornam igualdade por valor;
- localidades personalizadas registradas na coleção carregada;
- exclusão de localidades não carregadas;
- confirmação de que os interiores não são consultados antes do início da enumeração.

Os doubles verificam o algoritmo e o contrato esperado, mas não provam isoladamente que a API existe nas assemblies instaladas nem substituem a compilação contra as assemblies reais do jogo.

## Comportamento e limitações

- `Game1.locations` fornece as localidades raiz carregadas.
- `GetInstancedBuildingInteriors()` fornece os interiores de construções instanciados que não estão listados separadamente em `Game1.locations`.
- Interiores não instanciados são incluídos quando já aparecem em `Game1.locations`.
- Localidades personalizadas só são incluídas quando o mod que as fornece já as carregou e as registrou na coleção pública.
- Localidades não carregadas não são incluídas. Esse helper não é um catálogo de todas as localidades existentes no save.
- A documentação de modding do jogo alerta que jogadores não anfitriões em multiplayer podem não ter todas as localidades em `Game1.locations`; nesse cenário, a API de localidades ativas do SMAPI pode ser necessária. Os consumidores atuais executam a operação apenas para o jogador principal, então esta spec não altera a semântica multiplayer.
- A ordem é determinística em relação à ordem da coleção raiz: cada raiz é retornada seguida pelos interiores que a API expõe, antes da próxima raiz.

## Validação concluída

- [x] Remover a dependência do namespace interno do SMAPI.
- [x] Preservar a assinatura de `Locations.GetLocations()`.
- [x] Enumerar localidades raiz e interiores instanciados com a API pública.
- [x] Deduplicar por identidade de referência.
- [x] Manter localidades personalizadas já carregadas.
- [x] Remover `.Distinct()` com igualdade padrão do consumidor ConfigureMachineSpeed.
- [x] Adicionar testes para interiores vanilla e personalizados, referências duplicadas, igualdade por valor e enumeração lazy.
- [x] Configurar o workflow de testes para executar quando `Utils/**` for alterado.
- [x] Incrementar as versões dos dois mods consumidores devido à alteração da biblioteca compartilhada.
- [x] Confirmar CI: suíte consolidada (.NET 6), validação estrutural, manifestos, ferramenta de traduções, chaves de tradução e validadores de versão dos dois mods.
- [x] Compilar `Utils`, AutoWater e ConfigureMachineSpeed contra as assemblies reais da versão suportada de Stardew Valley/SMAPI.
- [x] Testar manualmente no jogo fazenda, interiores de galpões, estufa, construções personalizadas e localidades de mods.
- [x] Confirmar que AutoWater e ConfigureMachineSpeed continuam processando os locais esperados sem duplicidade.
- [x] Registrar a limitação de cobertura de localidades em multiplayer para farmhands e a possibilidade de avaliar uma fonte de localidades ativas caso esse cenário passe a ser suportado.

A implementação, a validação automatizada e a validação no jogo foram concluídas. A spec foi encerrada e movida para `docs/specs/done/`.

## Changelog (English)

- Replaced the dependency on SMAPI internal location types with Stardew Valley 1.6 public location APIs.
- Included loaded instanced building interiors in the shared location enumeration.
- Prevented duplicate processing by tracking location instances by reference.
- Preserved distinct location instances even when their value equality considers them equal.
- Preserved loaded non-instanced and custom locations already registered in the game's location collection.
- Removed the default equality-based `Distinct()` call from ConfigureMachineSpeed because the shared helper already returns unique instances.
- Added automated coverage for vanilla and custom building interiors, duplicate references, custom loaded locations, unloaded locations, reference identity, and lazy enumeration.
- Updated the test workflow to run when shared utility files change.
- Bumped AutoWater to 1.4.7 and ConfigureMachineSpeed to 2.1.7 for the shared utility update.
- Verified the implementation against the supported Stardew Valley/SMAPI assemblies and tested the affected location-processing behavior in-game.
