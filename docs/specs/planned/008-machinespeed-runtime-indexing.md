# 008 - Configure Machine Speed: otimização da configuração em tempo de execução

**Prioridade:** P2  
**Área:** Configure Machine Speed  
**Status:** Em implementação

## Objetivo

Investigar e reduzir, com base em medições reais, o custo de obtenção e uso da configuração de máquinas durante a execução do jogo.

A coleta identificou dois custos distintos que devem ser tratados em etapas independentes:

1. O registro do GMCM está vinculado a `RenderedActiveMenu`, fazendo com que as opções sejam removidas e registradas novamente a cada renderização do menu.
2. `ReadConfig<ModConfig>()` retorna uma nova instância em cada chamada observada, embora o conteúdo monitorado tenha permanecido inalterado durante toda a sessão analisada.

A especificação mantém a otimização dos índices derivados da configuração condicionada a evidências. As medições não justificaram otimizar a construção dos dicionários nem a varredura do mundo.

## Contexto e evidências

Na coleta de 08/12/2026, com Configure Machine Speed 2.1.12, Stardew Valley 1.6.15 e SMAPI 4.5.2:

- Foram registradas 3.937 chamadas de `ReadConfig<ModConfig>()` em aproximadamente 80 segundos de tempo real.
- 2.988 chamadas vieram de `GMCM.Register`, com média de 2,810 ms por leitura e aproximadamente 8,396 segundos acumulados.
- 911 chamadas vieram de `ObjectDropInPatch`, com média de 2,819 ms.
- As chamadas observadas retornaram novas instâncias; nenhuma das comparações indicou mudança na impressão digital dos campos monitorados.
- A impressão digital permaneceu igual em todas as leituras, e não houve alteração de configuração pelo GMCM durante a sessão.
- `ConfigureOneMachine` teve duração média de 0,086 ms.
- `ConfigureAllMachines` teve duração média de 4,109 ms, com 87 localidades, 1.225 objetos inspecionados e 315 correspondências.
- A construção dos dois dicionários teve duração média combinada de aproximadamente 0,052 ms.

A repetição de `GMCM.Register` é explicada pelo evento `RenderedActiveMenu` em `ModEntry`. O custo de construção dos dicionários é pequeno em relação às leituras repetidas e não justifica, por si só, introduzir cache.

Os resultados completos, limitações da impressão digital e detalhes do ambiente devem permanecer documentados em `ConfigureMachineSpeed/PERFORMANCE.md`. A coleta cobriu aproximadamente 80 segundos de tempo real e cerca de 3h30 de tempo no jogo; não deve ser descrita como quatro horas reais.

## Escopo

### Incluído

- Corrigir o ciclo de vida do registro do GMCM para que não seja executado a cada renderização do menu.
- Preservar o registro inicial das opções e atualizá-lo quando o idioma do jogo mudar.
- Avaliar e implementar a reutilização da configuração carregada em memória, se os caminhos de atualização puderem ser mantidos consistentes.
- Preservar as alterações feitas pelo GMCM, redefinição, salvamento, normalização e gravação em arquivo.
- Investigar como lidar com alterações externas do arquivo de configuração, sem assumir que o GMCM é o único ponto de alteração.
- Remover a instrumentação temporária após concluir a comparação de desempenho.
- Manter a avaliação de custo dos caminhos `ConfigureAllMachines` e `ConfigureOneMachine`.

### Fora do escopo

- Alterar fórmulas, limites, arredondamentos ou regras de cálculo dos tempos.
- Alterar precedência entre IDs qualificados e nomes legados, ou remover a compatibilidade com nomes legados.
- Alterar exclusões, cobertura de máquinas, ciclos especiais, persistência ou comportamento de coleta.
- Alterar a frequência ou a semântica funcional dos eventos e patches que aplicam configurações às máquinas.
- Otimizar a varredura de localidades e objetos sem evidência específica de que ela seja um gargalo.
- Otimizar a construção dos dicionários derivados apenas para reduzir alocações, sem benefício mensurável.
- Reimplementar os objetivos das Specs 007 ou 018.

## Plano de implementação

As etapas devem ser implementadas em commits funcionais separados. A etapa 2 depende da conclusão da etapa 1, mas não deve ser misturada com ela.

### Etapa 1 - Corrigir o ciclo de vida do registro do GMCM

**Problema:** `ModEntry` registra o GMCM por meio de `Display.RenderedActiveMenu`. Como o evento ocorre repetidamente enquanto um menu está sendo renderizado, `GenericModConfigMenu.Register` é chamado milhares de vezes durante uma sessão, executando `Unregister`, registrando novamente todas as opções e relendo a configuração.

**Implementação:**

- Remover o registro de `GenericModConfigMenu.Register` do evento `RenderedActiveMenu`.
- Realizar o registro inicial no evento `GameLaunched`, quando as APIs dos mods já estiverem disponíveis.
- Manter o registro no evento `LocaleChanged`, para reconstruir os textos e opções quando o idioma mudar.
- Não adicionar temporizadores, flags de renderização ou verificações por frame.
- Preservar a implementação atual de `GenericModConfigMenu.Register`, incluindo a leitura da configuração, o `Unregister`, os controles, a ordenação apresentada, o reset e o save.
- Preservar o comportamento quando o GMCM não estiver instalado: a API ausente deve continuar sendo tratada sem falha.
- Não alterar a inicialização, normalização ou gravação da configuração que já ocorre em `GameLaunched`.

**Validação:**

- Confirmar que o registro inicial ocorre uma vez após o carregamento das APIs.
- Abrir e manter menus abertos por vários minutos e confirmar que não há novas chamadas de `GMCM.Register` causadas por renderização.
- Confirmar que a troca de idioma provoca novo registro e atualiza os textos.
- Confirmar que abrir o GMCM continua exibindo as mesmas opções e valores.
- Confirmar que reset e save continuam funcionando.
- Confirmar que o mod carrega normalmente sem GMCM instalado.
- Verificar nos logs que as leituras originadas por `GMCM.Register` deixam de crescer com o número de frames/renderizações.

### Etapa 2 - Reutilizar a configuração carregada em memória

**Problema:** as leituras recorrentes de `ReadConfig<ModConfig>()` retornaram instâncias diferentes, apesar de o conteúdo monitorado permanecer igual. Os caminhos de execução leem a configuração repetidamente, inclusive em patches acionados por inserção de itens.

**Implementação:**

- Introduzir uma única referência em memória para a configuração ativa, com escopo de instância do mod sempre que possível.
- Carregar e normalizar a configuração no fluxo de inicialização existente, preservando a gravação quando a normalização exigir persistência.
- Fazer os caminhos recorrentes, incluindo `DayStarted`, `TimeChanged` e patches, consumirem a configuração ativa em memória em vez de reler o arquivo a cada chamada.
- Manter os setters do GMCM apontando para a instância ativa; reset substitui a referência por uma nova configuração padrão e save normaliza e persiste a instância ativa.
- Garantir que a configuração ativa reflita a versão normalizada efetivamente gravada.
- Não implementar observador de arquivo nesta etapa. Alterações externas no JSON serão carregadas na próxima inicialização do jogo; o salvamento do GMCM e do mod continuará sendo a única escrita durante a sessão.
- Evitar manter cópias divergentes da configuração entre `ModEntry`, GMCM e patches.
- Não introduzir cache adicional dos dicionários por ID/nome nesta etapa. A evidência atual não justifica essa otimização.
- Remover a instrumentação temporária de diagnóstico após confirmar, por meio das coletas realizadas, que as leituras físicas do JSON ficam restritas à inicialização. A implementação final não deve manter contadores, fingerprints ou logs por acesso.

**Validação:**

- Testar carregamento inicial com configuração válida, ausente, inválida e que precise de normalização.
- Alterar valores pelo GMCM, salvar, fechar e reabrir o menu e confirmar que os valores persistem.
- Executar reset pelo GMCM e confirmar que os valores padrão passam a ser os valores ativos.
- Confirmar que os patches de inserção e coleta usam a configuração mais recente.
- Confirmar que alterações externas no JSON são aplicadas após reiniciar o jogo e documentar que não há recarga externa em tempo real.
- Confirmar que não há leitura repetida do arquivo nos caminhos recorrentes depois da inicialização. (Validado nas coletas 2.1.16.)
- Comparar os resultados funcionais com a linha de base, sem alterar os tempos configurados nem o comportamento das máquinas.

## Requisitos de desempenho e instrumentação

- Medir separadamente leitura/obtenção da configuração, construção dos dicionários, obtenção e enumeração das localidades, inspeção dos objetos e configuração das máquinas, na medida tecnicamente viável.
- Registrar contagens e duração das etapas relevantes, evitando atribuir à construção dos dicionários o tempo gasto na varredura ou configuração.
- Não manter logs temporários de medição no uso normal do mod; preservar apenas mensagens operacionais e de erro.
- A instrumentação não deve modificar a frequência, a ordem ou os resultados das operações observadas.
- Manter em `ConfigureMachineSpeed/PERFORMANCE.md` os resultados históricos e a metodologia das medições.
- Comparar cenários equivalentes, registrando ambiente, mundo, quantidade de entradas, localidades, objetos e frequência das chamadas.
- Manter os caminhos `ConfigureAllMachines` e `ConfigureOneMachine` separados na análise. Não somar resultados nem extrapolar o custo de um caminho a partir do outro.

## Critérios de aceitação

- [ ] O GMCM é registrado inicialmente no `GameLaunched`, sem depender de `RenderedActiveMenu`.
- [ ] Renderizações repetidas de menus não provocam novo registro do GMCM nem novas leituras da configuração.
- [ ] A mudança de idioma atualiza os textos do GMCM.
- [ ] As opções, a ordenação apresentada, reset e save do GMCM mantêm o comportamento atual.
- [ ] A ausência do GMCM não causa falha no carregamento do mod.
- [ ] A configuração ativa em memória, se implementada na etapa 2, é atualizada por todos os fluxos de alteração e normalização.
- [ ] A etapa 2 não mantém cópias divergentes da configuração entre eventos, patches e GMCM.
- [ ] Leituras recorrentes do arquivo são eliminadas dos caminhos de execução após a inicialização, se a etapa 2 for concluída.
- [ ] A estratégia de recarga externa é documentada e validada quando aplicável.
- [ ] A resolução por ID qualificado e o fallback por nome legado mantêm a semântica atual.
- [ ] Os tempos, exclusões, persistência, ciclos especiais, patches e eventos mantêm o comportamento funcional atual.
- [ ] Os resultados antes/depois e a justificativa para não introduzir cache dos dicionários estão documentados em `ConfigureMachineSpeed/PERFORMANCE.md`.

## Estratégia de validação

1. Preservar a coleta já realizada como linha de base.
2. Implementar e validar a etapa 1 isoladamente; comparar a frequência de registro do GMCM e as leituras atribuídas a ele.
3. Implementar a etapa 2 em commit(s) separados, somente após mapear os fluxos de atualização e recarga da configuração.
4. Repetir os mesmos cenários de jogo e comparar as leituras, tempos e resultados funcionais.
5. Validar manualmente o comportamento das máquinas e do GMCM antes de considerar a especificação concluída. A instrumentação temporária de desempenho deve ser removida após a coleta de evidências, mantendo apenas os resultados históricos em `PERFORMANCE.md`.

A validação de desempenho deve comparar cenários equivalentes. Diferenças de mundo, quantidade de objetos, configuração, frequência de chamadas ou ambiente precisam ser registradas para que não sejam interpretadas como ganho causado pela alteração.
