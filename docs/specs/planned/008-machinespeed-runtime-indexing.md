# 008 - Configure Machine Speed: indexação durante a execução

**Prioridade:** P2  
**Área:** Configure Machine Speed  
**Status:** Planejada

## Objetivo

Investigar e, somente se houver benefício mensurável, reduzir o custo da resolução das configurações de máquinas durante a execução do jogo.

A especificação trata exclusivamente do custo de obtenção e uso dos índices de configuração. Não propõe alterar quais máquinas são reconhecidas, como seus tempos são calculados ou em quais eventos a configuração é aplicada.

## Contexto

O fluxo atual cria dicionários derivados da configuração para localizar definições por ID qualificado e por nome legado. Essa construção ocorre em ConfigureAllMachines e também em chamadas individuais de ConfigureOneMachine.

Além disso, ConfigureAllMachines percorre as localidades e os objetos existentes nelas. O método é acionado em mais de um evento do jogo, enquanto ConfigureOneMachine também é utilizado por patches específicos. Portanto, não se deve presumir que a construção dos dicionários seja o principal custo: a leitura da configuração, a obtenção das localidades, a varredura dos objetos e a frequência das chamadas também precisam ser consideradas.

O projeto já possui caches em Machines.cs para dados de máquinas e resolução de nomes legados. Esses caches existentes devem ser considerados na análise, sem confundi-los com os dicionários derivados da configuração construídos em MachineConfigurator.cs. A resolução por nome legado pode envolver nomes de exibição dependentes do idioma; qualquer reutilização desses dados precisa respeitar a mudança de idioma.

## Escopo

### Incluído

- Medir o custo dos caminhos ConfigureAllMachines e ConfigureOneMachine.
- Separar, sempre que tecnicamente viável, o custo de:
  - leitura/obtenção da configuração;
  - construção dos dicionários por ID qualificado e nome legado;
  - obtenção e enumeração das localidades;
  - inspeção dos objetos encontrados nas localidades;
  - resolução e configuração das máquinas.
- Registrar quantidades que deem contexto aos tempos medidos, como chamadas, localidades visitadas, objetos inspecionados, máquinas reconhecidas e máquinas efetivamente configuradas.
- Avaliar se a reutilização dos índices derivados da configuração reduz o custo de forma relevante.
- Caso a medição justifique a otimização, definir e implementar uma estratégia de atualização ou invalidação compatível com as alterações da configuração.

### Fora do escopo

- Alterar fórmulas, limites, arredondamentos ou regras de cálculo dos tempos.
- Alterar precedência entre IDs qualificados e nomes legados, ou remover a compatibilidade com nomes legados.
- Alterar exclusões, cobertura de máquinas, ciclos especiais, persistência ou comportamento de coleta.
- Alterar eventos, patches, ciclo de vida do GMCM ou ordenação/registro de máquinas.
- Otimizar a varredura de localidades e objetos sem evidência específica de que ela seja um gargalo. Uma eventual otimização dessa varredura deve ser tratada separadamente.
- Reimplementar os objetivos das Specs 007 ou 018.

## Requisitos

### 1. Estabelecer uma linha de base

- Medir o comportamento atual dentro do jogo, em condições reproduzíveis.
- Incluir cenários com diferentes quantidades de máquinas configuradas, usando como referência 25, 100 e 300 entradas, quando aplicável.
- Variar também a quantidade de localidades e objetos presentes no mundo. A quantidade de entradas na configuração, isoladamente, não representa o volume percorrido por ConfigureAllMachines.
- Considerar a frequência real dos caminhos de execução: chamadas de ConfigureAllMachines em eventos recorrentes e chamadas individuais de ConfigureOneMachine pelos patches.
- Medir separadamente os dois caminhos. Não somar seus resultados nem extrapolar o custo de um a partir do outro.
- Investigar o custo de ReadConfig<ModConfig>() nas chamadas recorrentes. Verificar se a leitura retorna a mesma instância ou uma nova instância e se isso afeta a viabilidade de reutilizar índices.
- Registrar ambiente, cenário, quantidade de chamadas, quantidades processadas e tempos observados. Não preencher resultados com estimativas ou valores presumidos.

### 2. Instrumentar sem alterar o comportamento

- Adicionar medições de desempenho com custo baixo e sem produzir logs excessivos.
- Usar o nível de log apropriado para diagnóstico, permitindo que a coleta seja habilitada sem poluir o uso normal do mod.
- Registrar contagens e duração das etapas relevantes, evitando atribuir à construção dos dicionários o tempo gasto na varredura ou na configuração das máquinas.
- A instrumentação não deve modificar a frequência, a ordem ou os resultados das operações observadas.
- Documentar como habilitar os logs e reproduzir os cenários de medição.

### 3. Decidir se um cache é justificável

- Comparar o custo da construção dos índices com o custo total dos caminhos medidos.
- Implementar cache dos dicionários derivados da configuração somente se os resultados demonstrarem uma redução relevante no custo observado.
- Se a construção dos dicionários não representar um custo relevante, manter o fluxo sem cache e documentar a decisão. A conclusão da investigação não depende da introdução de uma otimização.
- Não introduzir cache apenas para evitar alocações sem demonstrar que isso melhora o desempenho de forma relevante no contexto real do jogo.

### 4. Garantir atualização e compatibilidade, caso haja cache

Se a medição justificar um cache dos índices derivados da configuração:

- Definir explicitamente quando os índices são criados, reutilizados e atualizados.
- Garantir que alterações feitas pelo GMCM, leitura de arquivo, normalização ou qualquer outro fluxo de atualização da configuração não deixem índices obsoletos.
- Não presumir que a identidade da instância de ModConfig seja suficiente para detectar alterações sem antes verificar o comportamento de ReadConfig<ModConfig>() e dos fluxos de gravação.
- Preservar a prioridade atual dos IDs qualificados e o fallback por nomes legados.
- Considerar a dependência de idioma dos nomes de exibição nos caches já existentes em Machines.cs. Não reutilizar nomes de exibição de um idioma anterior após uma mudança de idioma.
- Evitar estado global ou estático adicional quando uma estratégia de escopo menor atender ao requisito.
- Testar explicitamente a atualização/invalidação nos pontos de alteração relevantes.

## Critérios de aceitação

- [ ] A instrumentação permite distinguir o custo da leitura da configuração, da construção dos índices, da enumeração das localidades e da inspeção/configuração dos objetos, na medida tecnicamente possível.
- [ ] Os registros incluem contexto suficiente para interpretar os tempos, incluindo contagens de chamadas e itens processados.
- [ ] A linha de base foi coletada no jogo para cenários documentados, incluindo diferentes quantidades de entradas de configuração e volumes de objetos/localidades.
- [ ] Os caminhos ConfigureAllMachines e ConfigureOneMachine foram avaliados separadamente.
- [ ] O custo e o comportamento de ReadConfig<ModConfig>() foram investigados e considerados na decisão técnica.
- [ ] A decisão de introduzir ou não cache está documentada e fundamentada nos resultados observados.
- [ ] Se nenhum cache for introduzido, a ausência de cache está justificada pelos resultados e não bloqueia a conclusão da especificação.
- [ ] Se houver cache, testes cobrem atualização/invalidação da configuração e mudanças relevantes de idioma, quando aplicáveis.
- [ ] A resolução por ID qualificado e o fallback por nome legado mantêm a semântica atual.
- [ ] O comportamento funcional das máquinas permanece inalterado: tempos, exclusões, persistência, ciclos especiais, patches e eventos não são modificados por esta especificação.
- [ ] Os resultados antes/depois, ou a justificativa para não otimizar, estão documentados em ConfigureMachineSpeed/PERFORMANCE.md.

## Estratégia de validação

1. Executar a instrumentação sem cache e coletar a linha de base no jogo.
2. Analisar os resultados e registrar a decisão técnica antes de implementar uma otimização.
3. Se houver justificativa para cache, implementar somente a reutilização dos índices derivados da configuração e os mecanismos necessários para mantê-los atualizados.
4. Repetir os mesmos cenários e comparar os resultados com a linha de base.
5. Verificar que os caminhos de configuração individual e em lote continuam produzindo os mesmos resultados funcionais.

A validação de desempenho deve comparar cenários equivalentes. Diferenças de mundo, quantidade de objetos, configuração, frequência de chamadas ou ambiente precisam ser registradas para que não sejam interpretadas como ganho causado pela alteração.
