# Configure Machine Speed: desempenho em tempo de execução

## Objetivo

Este documento registra as medições dos caminhos de configuração executados durante o jogo. A instrumentação tem finalidade exclusivamente diagnóstica: não armazena índices de configuração em cache e não altera a frequência dos eventos, a ordem da varredura, a identificação das máquinas nem o comportamento de configuração.

Todos os tempos apresentados devem ser coletados dentro do jogo. Nenhum valor de linha de base foi preenchido antecipadamente, pois os resultados dependem do mundo, dos mods instalados, da configuração e do ambiente de execução.

## Como habilitar os registros Trace

1. Inicie Stardew Valley pelo SMAPI com Configure Machine Speed instalado.
2. No console do SMAPI, habilite o nível de registro Trace usando a configuração de nível de log compatível com a versão em execução.
3. Reproduza o cenário e mantenha o log do SMAPI.
4. Filtre as linhas pelo prefixo `[Performance]`.

A instrumentação verifica se o registro Trace está habilitado antes de iniciar os cronômetros. Quando ele está desabilitado, as medições de tempo são ignoradas e nenhum registro de desempenho é emitido.

## Medições registradas

| Registro | Medições |
| --- | --- |
| `ReadConfig<ModConfig>` | Duração, caller, sequência, identidade da instância retornada e impressão digital do conteúdo comparada à leitura anterior. |
| `BuildMachineConfigDictionaries` | Duração separada da construção do dicionário por ID qualificado e do dicionário por nome legado; quantidade de entradas configuradas e tamanho dos índices resultantes. |
| `ConfigureAllMachines` | Duração total, obtenção das localidades, custo adicional da varredura (laços e enumeradores não atribuídos à busca ou à configuração), duração acumulada das buscas e da configuração das máquinas, localidades visitadas, objetos inspecionados, correspondências encontradas e objetos encaminhados para configuração. |
| `ConfigureOneMachine` | Duração total, construção dos índices (registrada separadamente na medição anterior), duração da busca, duração da configuração e resultado da correspondência. |

Os tempos são registrados em milissegundos, com três casas decimais. Uma máquina é contabilizada como configurada quando sua rotina de configuração existente é chamada. Isso não significa necessariamente que seu temporizador ou estado tenha sido alterado, pois a rotina pode retornar antecipadamente de forma legítima.

Os tempos de busca e configuração são acumulados em torno de cada objeto inspecionado ou correspondente. Eles ajudam a identificar o custo relativo dessas etapas, mas incluem o pequeno custo das próprias leituras do cronômetro. A duração total representa o tempo de parede de todo o método e é a principal medida de ponta a ponta.

## Cenários reproduzíveis

Use o mesmo arquivo de salvamento, versão do jogo, versão do SMAPI, conjunto de mods instalados, posicionamento das máquinas e estado do jogo ao comparar as execuções.

| Cenário | Entradas na configuração | Volume do mundo | Repetições | Resultados |
| --- | ---: | --- | ---: | --- |
| A | 25 | Registrar localidades e objetos |  | Aguardando coleta dentro do jogo |
| B | 100 | Registrar localidades e objetos |  | Aguardando coleta dentro do jogo |
| C | 300 | Registrar localidades e objetos |  | Aguardando coleta dentro do jogo |

Para cada cenário:

- Registre a quantidade de entradas configuradas, incluindo quantas usam IDs qualificados e quantas usam nomes legados.
- Registre a quantidade de localidades e objetos informada pelos logs.
- Capture várias chamadas de `ConfigureAllMachines` originadas tanto em `DayStarted` quanto em `TimeChanged`, identificando o evento de origem.
- Capture separadamente as chamadas de `ConfigureOneMachine` causadas por inserções bem-sucedidas de itens e pela coleta de produtos.
- Mantenha os caminhos individual e em lote separados; não combine suas médias.
- Registre as execuções de aquecimento separadamente das execuções medidas e evite comparar execuções com conteúdos diferentes no mundo.

## Planilha de resultados

Preencha esta tabela usando os logs reais do SMAPI. Mantenha a mesma unidade (milissegundos) em todos os registros.

| Cenário | Caminho / origem | Chamadas | Tempo total médio (ms) | Tempo total máximo (ms) | Tempo médio de construção dos índices (ms) | Tempo médio de obtenção das localidades (ms) | Custo médio adicional da varredura (ms) | Tempo médio de busca (ms) | Tempo médio de configuração (ms) | Objetos inspecionados |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| A | ConfigureAllMachines / DayStarted |  |  |  |  |  |  |  |  |  |
| A | ConfigureAllMachines / TimeChanged |  |  |  |  |  |  |  |  |  |
| A | ConfigureOneMachine / inserção de item |  |  |  |  |  |  |  |  |  |
| A | ConfigureOneMachine / coleta |  |  |  |  |  |  |  |  |  |
| B | Repetir os quatro caminhos acima |  |  |  |  |  |  |  |  |  |
| C | Repetir os quatro caminhos acima |  |  |  |  |  |  |  |  |  |

Para `ConfigureAllMachines`, o tempo de construção dos índices é a soma das durações dos dicionários por ID e por nome legado registradas na medição de construção correspondente. Para `ConfigureOneMachine`, use o mesmo cálculo. Preserve os logs brutos junto com os resultados agregados.

## Comportamento de ReadConfig

O registro de `ReadConfig<ModConfig>` mede a chamada de leitura já existente, sem adicionar ou remover chamadas. A instrumentação registra se a referência retornada é a mesma da leitura instrumentada anterior e compara uma impressão digital dos campos `Machines[].Id`, `Machines[].Name` e `Machines[].Time`. Isso permite distinguir a criação de uma nova instância com conteúdo inalterado de uma alteração efetiva nos dados monitorados. A impressão digital não substitui a análise dos caminhos de alteração nem prova que propriedades não incluídas nela permaneceram iguais.

### Instrumentação adicional de leituras e alterações de configuração

Cada registro `ReadConfig<ModConfig>` agora inclui:

- `readSequence`: ordem global das leituras instrumentadas durante a sessão.
- `instanceHash`: identificador hash da instância retornada, apenas para facilitar a inspeção.
- `sameInstanceAsPreviousRead`: informa se a referência é exatamente a mesma da leitura instrumentada anterior. A primeira leitura aparece como `unknown`.
- `contentFingerprint`: impressão digital SHA-256 truncada, calculada sobre a quantidade e a sequência de entradas, incluindo `Id`, `Name` e `Time`.
- `contentChangedSincePreviousRead`: informa se o conteúdo comparado à leitura anterior mudou. A primeira leitura aparece como `unknown`.

O valor de `sameInstanceAsPreviousRead` é a comparação de referência efetiva; `instanceHash` não deve ser usado isoladamente para provar identidade. A impressão digital considera a ordem das entradas e serve para comparar leituras dentro da coleta, não para identificar configurações entre computadores ou versões.

Também são emitidos:

- `ConfigMutation`: alterações feitas pelos controles do GMCM, redefinição e etapas de normalização antes/depois do salvamento.
- `WriteConfig<ModConfig>`: gravações existentes, com caller, duração e impressão digital gravada.

A instrumentação não elimina, adia ou acrescenta leituras/gravações de configuração. Quando Trace está desabilitado, não calcula impressões digitais nem emite esses registros.

#### Como interpretar os registros

- `sameInstanceAsPreviousRead=false` com `contentChangedSincePreviousRead=false`: foi retornada outra instância, mas com o mesmo conteúdo observado.
- `sameInstanceAsPreviousRead=true` com `contentChangedSincePreviousRead=false`: a mesma instância foi retornada e o conteúdo monitorado permaneceu igual.
- `contentChangedSincePreviousRead=true`: pelo menos um dos campos monitorados mudou entre as leituras. Compare com os registros `ConfigMutation` e `WriteConfig` próximos.
- Uma impressão digital igual não prova que nenhuma outra propriedade externa à lista de máquinas mudou; atualmente, a configuração relevante do mod é representada por `Machines` e seus campos `Id`, `Name` e `Time`.

Para a próxima coleta prolongada, habilite Trace antes de iniciar o jogo e mantenha o log completo. Jogue normalmente, inclusive abrindo o GMCM se isso fizer parte do uso habitual. Não é necessário alterar a configuração deliberadamente. As chamadas são identificadas por caller, permitindo separar leituras de eventos, inserção/coleta e registro do GMCM.

## Interpretação e decisão sobre cache

Compare o tempo de construção dos índices com a duração total de cada caminho e com os custos de busca e configuração. Considere também a frequência das chamadas: um custo modesto por chamada pode ser relevante quando a operação é frequente, enquanto uma operação cara executada raramente pode ter pouco impacto.

Não introduza um cache apenas porque os dicionários são reconstruídos. A adoção de cache exige um benefício mensurável comprovado e uma estratégia de invalidação projetada separadamente para alterações feitas pelo GMCM, leituras e gravações da configuração, normalização e outros caminhos de alteração. Se a construção dos índices não representar uma parcela relevante do custo, mantenha o comportamento atual sem cache e registre essa conclusão aqui.

## Resultados coletados em 08/12/2026

### Ambiente observado

- Stardew Valley 1.6.15 (build 24356).
- SMAPI 4.5.2.
- Configure Machine Speed 2.1.11.
- Windows 10.
- GPU registrada pelo jogo: AMD Radeon(TM) Vega 8 Graphics.
- Idioma do jogo: pt-BR.
- 13 mods carregados.
- Salvamento: mundo com 87 localidades enumeradas e 1.225 objetos inspecionados pelo caminho em lote.
- Configuração do mod: 39 entradas; os índices por ID qualificado e por nome legado continham 39 entradas cada.

O arquivo analisado contém 7.115 linhas e 145 registros `[Performance]`: 49 leituras de configuração, 48 construções de índices, 43 configurações individuais e 5 configurações em lote.

### Configuração em lote

As cinco chamadas de `ConfigureAllMachines` encontraram os mesmos 315 objetos e encaminharam os 315 para a rotina de configuração. A contagem de 315 não significa que todos tiveram seus temporizadores alterados; significa que a rotina foi invocada.

| Origem | Chamadas | Tempo total (ms) | Varredura adicional (ms) | Busca (ms) | Configuração (ms) | Localidades | Objetos | Correspondências |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `DayStarted` | 1 | 15,107 | 2,083 | 0,541 | 6,923 | 87 | 1.225 | 315 |
| `TimeChanged` | 4 | 2,224–23,445 | 0,141–0,181 | 0,413–0,455 | 1,601–22,783 | 87 | 1.225 | 315 |

Quatro das cinco execuções terminaram entre 2,224 ms e 2,826 ms. Duas execuções destoaram: a primeira chamada em `DayStarted` levou 15,107 ms e uma chamada de `TimeChanged` levou 23,445 ms. Nesta última, 22,783 ms foram atribuídos à etapa de configuração. O log não contém informação suficiente para explicar a causa desses picos; portanto, não devem ser tratados como custo normal nem descartados sem investigação.

A obtenção das localidades foi registrada como 0,000 ms em todas as cinco chamadas. Isso significa que o valor ficou abaixo da precisão exibida (três casas decimais), não que a operação necessariamente não tenha custo.

A soma das etapas instrumentadas não coincide exatamente com o tempo total. Nas quatro execuções mais curtas, a diferença ficou entre aproximadamente 0,059 ms e 0,070 ms. Na primeira chamada, a diferença foi de aproximadamente 5,560 ms, uma discrepância que merece atenção em uma coleta futura. O tempo total é a medida de ponta a ponta; não some novamente as etapas ao compará-lo.

### Configuração individual

Foram registradas 43 chamadas de `ConfigureOneMachine`, todas com `matched=True`.

| Métrica | Média (ms) | Mediana (ms) | Mínimo (ms) | Máximo (ms) |
| --- | ---: | ---: | ---: | ---: |
| Tempo total | 0,095 | 0,087 | 0,074 | 0,209 |
| Busca | 0,0013 | 0,001 | 0,001 | 0,003 |
| Configuração | 0,0196 | 0,018 | 0,011 | 0,049 |

A busca representa uma fração muito pequena do tempo individual. A configuração propriamente dita consome mais que a busca, mas o caminho completo continua abaixo de 0,21 ms em todas as chamadas observadas.

### Construção dos índices

Houve 48 construções dos dicionários, todas com 39 entradas configuradas, 39 entradas no índice por ID e 39 no índice por nome legado.

| Métrica | Média (ms) | Mediana (ms) | Mínimo (ms) | Máximo (ms) |
| --- | ---: | ---: | ---: | ---: |
| Índice por ID qualificado | 0,0506 | 0,0305 | 0,024 | 0,922 |
| Índice por nome legado | 0,0326 | 0,023 | 0,020 | 0,410 |
| Soma dos dois índices | 0,0833 | 0,0535 | 0,044 | 1,332 |

Os máximos ocorreram na primeira construção observada, associada à chamada inicial de `DayStarted`. Excluindo somente essa primeira construção, a média combinada foi de aproximadamente 0,0567 ms e a mediana de 0,053 ms. Essa diferença é compatível com um efeito de aquecimento, mas uma única execução não permite afirmar a causa.

### Leituras da configuração

Foram registradas 49 chamadas de `ReadConfig<ModConfig>`.

| Caller | Chamadas | Média (ms) | Mediana (ms) | Mínimo (ms) | Máximo (ms) |
| --- | ---: | ---: | ---: | ---: | ---: |
| `GameLaunched` | 1 | 46,481 | 46,481 | 46,481 | 46,481 |
| `DayStarted` | 1 | 4,030 | 4,030 | 4,030 | 4,030 |
| `TimeChanged` | 4 | 3,163 | 3,306 | 2,535 | 3,505 |
| `ObjectDropInPatch` | 43 | 2,862 | 2,688 | 2,402 | 3,911 |

A leitura em `GameLaunched` ocorreu uma única vez e não deve ser comparada diretamente com o custo recorrente durante o jogo. O dado mais relevante para o caminho individual é que as 43 chamadas de `ObjectDropInPatch` levaram em média 2,862 ms cada. Isso é muito maior que a média de 0,095 ms de `ConfigureOneMachine` e que os aproximadamente 0,083 ms gastos para reconstruir os dois índices.

O log confirma que leitura de configuração e construção dos índices são repetidas junto às chamadas individuais. Ele não demonstra, porém, se `ReadConfig` retorna a mesma instância ou uma nova instância, nem quantas dessas chamadas correspondem a inserções efetivas distintas no jogo. Não é possível concluir a partir deste arquivo que a leitura possa ser removida ou compartilhada com segurança.

### Interpretação desta coleta

1. **A busca não é um gargalo aparente.** O lookup individual ficou em torno de 0,001 ms, e a busca em lote ficou entre 0,413 ms e 0,541 ms para 1.225 objetos.
2. **A varredura em lote é barata nas execuções estáveis observadas.** O tempo total ficou perto de 2,2–2,8 ms em quatro chamadas, apesar de percorrer 87 localidades e 1.225 objetos.
3. **A etapa de configuração explica a maior parte dos picos em lote.** Em uma chamada de `TimeChanged`, ela respondeu por 22,783 ms dos 23,445 ms totais. É necessário reproduzir e investigar esse pico antes de atribuir a causa.
4. **A leitura de configuração é o maior custo recorrente observado no caminho individual.** A média de 2,862 ms por `ObjectDropInPatch` supera em muito tanto a construção dos índices quanto a configuração individual. Vale investigar se a leitura é necessária a cada chamada e quais são as garantias de atualização da configuração.
5. **A construção dos índices, isoladamente, é muito pequena após a primeira chamada.** A média combinada de aproximadamente 0,0567 ms, excluída a primeira construção, não justifica por si só introduzir cache. O custo de leitura é um ponto de investigação separado.
6. **Não há comparação A/B nem teste de escala.** Esta coleta representa uma única configuração com 39 entradas e um único mundo. Os cenários de 25, 100 e 300 entradas ainda não foram executados.

### Próximas medições necessárias

- Repetir a coleta em sessões separadas para verificar se os picos de 15,107 ms e 23,445 ms se repetem.
- Investigar por que a etapa `configureMs` variou de 1,601 ms a 22,783 ms com as mesmas contagens de localidades, objetos e correspondências.
- Confirmar a semântica de `ReadConfig<ModConfig>` e mapear todos os caminhos que alteram a configuração antes de considerar reduzir leituras ou manter índices.
- Executar os cenários A, B e C com 25, 100 e 300 entradas, mantendo o mundo e o ambiente controlados.
- Coletar chamadas individuais de inserção e coleta em cenários identificados separadamente; o log atual registra `ObjectDropInPatch`, mas não identifica a origem de cada operação de configuração individual.

## Situação da linha de base

**Coleta inicial registrada, ainda incompleta.** Os resultados acima documentam uma sessão real, mas não substituem as repetições controladas nem os cenários de escala previstos. Não há evidência suficiente para implementar cache neste momento. A busca não aparenta justificar otimização; as prioridades de investigação são a leitura recorrente de configuração e a variação da etapa de configuração em lote.

