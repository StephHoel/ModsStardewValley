# 011 - Utils: compatibilidade com a API pública de localidades

**Prioridade:** P1  
**Área:** Utils  
**Implementação:** Parcialmente concluída  
**Branch:** `spec/011-utils-public-location-api`

## Contexto

A implementação anterior de `Utils/Locations.cs` dependia de tipos do namespace interno do SMAPI (`StardewModdingAPI.Framework.ModLoading.Rewriters.StardewValley_1_6`) e de detalhes de implementação de construções. APIs internas não são contratos estáveis e podem quebrar entre versões do SMAPI.

A rotina compartilhada é consumida pelo AutoWater e pelo ConfigureMachineSpeed. Uma alteração incorreta pode deixar interiores sem processamento ou fazer a mesma instância ser processada mais de uma vez.

## Decisões de implementação

- Usar exclusivamente APIs públicas de Stardew Valley 1.6 para descobrir interiores instanciados: `Game1.locations` e `GameLocation.GetInstancedBuildingInteriors()`.
- Manter `Locations.GetLocations()` como API pública do helper, sem alterar sua assinatura de retorno (`IEnumerable<GameLocation>`).
- Enumerar cada localidade raiz e, em seguida, seus interiores instanciados.
- Deduplicar por identidade de referência, não por igualdade de valor, pois o requisito é evitar processar duas vezes a mesma instância de localidade.
- Preservar localidades não instanciadas (por exemplo, interiores já presentes em `Game1.locations`) sem tentar reconstruí-las a partir de construções.
- Incluir localidades personalizadas desde que estejam carregadas e registradas em `Game1.locations`.
- Não carregar localidades sob demanda. O helper enumera apenas o estado atualmente carregado do mundo.
- Manter a enumeração lazy, sem materializar toda a coleção antes do consumo.

## Cobertura automatizada

Foram adicionados testes de unidade com doubles mínimos das classes de jogo, permitindo validar o algoritmo no runner sem exigir uma instalação local de Stardew Valley:

- localidades raiz e interiores instanciados;
- duplicidade da mesma raiz;
- interiores repetidos na mesma origem ou compartilhados entre origens;
- localidades personalizadas registradas na coleção carregada;
- exclusão de localidades não carregadas.

Os doubles verificam o comportamento do algoritmo, mas não substituem a compilação contra as assemblies reais do jogo nem o teste manual dentro de Stardew Valley.

## Comportamento e limitações

- `Game1.locations` é a fonte das localidades raiz carregadas.
- `GetInstancedBuildingInteriors()` complementa a coleção com interiores de construções instanciadas que não estejam listados separadamente.
- Interiores não instanciados são incluídos quando já aparecem em `Game1.locations`.
- Localidades personalizadas só são incluídas quando o mod que as fornece já as carregou e as registrou na coleção pública.
- Localidades não carregadas não são incluídas. Esse helper não deve ser interpretado como um catálogo de todas as localidades existentes no save.

## Validação pendente

- [x] Remover a dependência do namespace interno do SMAPI.
- [x] Preservar a assinatura de `Locations.GetLocations()`.
- [x] Deduplicar instâncias usando identidade de referência.
- [x] Adicionar testes automatizados para os cenários enumeráveis sem o jogo.
- [ ] Executar a suíte consolidada no CI e confirmar o resultado.
- [ ] Compilar os projetos dependentes contra as assemblies reais da versão suportada de Stardew Valley/SMAPI.
- [ ] Testar manualmente no jogo fazenda, interiores de galpões, estufa, construções personalizadas e localidades de mods.
- [ ] Confirmar que AutoWater e ConfigureMachineSpeed continuam processando os locais esperados sem duplicidade.

A spec só deve ser movida para `docs/specs/done/` após as validações dependentes do jogo serem concluídas.

## Changelog (English)

- Replaced the dependency on SMAPI internal location types with Stardew Valley 1.6 public location APIs.
- Included loaded instanced building interiors in the shared location enumeration.
- Prevented duplicate processing by tracking location instances by reference.
- Preserved loaded non-instanced and custom locations already registered in the game's location collection.
- Added automated coverage for location enumeration, duplicate references, custom loaded locations, and unloaded locations.
