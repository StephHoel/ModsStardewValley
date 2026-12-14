# 008 - Configure Machine Speed: otimização da configuração em tempo de execução

**Prioridade:** P2  
**Área:** Configure Machine Speed  
**Status:** Concluída e encerramento validado/aprovado pelo usuário na PR 36  
**PR:** [#36](https://github.com/StephHoel/ModsStardewValley/pull/36)  
**Branch:** `spec/008-machinespeed-runtime-indexing`

## Objetivo

Investigar e reduzir, com base em medições reais, o custo de obtenção e uso da configuração de máquinas durante a execução do jogo.

A coleta identificou dois custos distintos:

1. O registro do GMCM estava vinculado a `RenderedActiveMenu`, fazendo com que as opções fossem removidas e registradas novamente a cada renderização do menu.
2. `ReadConfig<ModConfig>()` retornava uma nova instância em cada chamada observada, embora o conteúdo monitorado permanecesse inalterado durante a sessão analisada.

A otimização dos índices derivados da configuração foi mantida condicionada a evidências. As medições não justificaram otimizar a construção dos dicionários nem a varredura do mundo.

## Contexto e evidências

Na coleta de 08/12/2026, com Configure Machine Speed 2.1.12, Stardew Valley 1.6.15 e SMAPI 4.5.2:

- Foram registradas 3.937 chamadas de `ReadConfig<ModConfig>()` em aproximadamente 80 segundos de tempo real.
- 2.988 chamadas vieram de `GMCM.Register`, com média de 2,810 ms por leitura e aproximadamente 8,396 segundos acumulados.
- 911 chamadas vieram de `ObjectDropInPatch`, com média de 2,819 ms.
- As chamadas observadas retornaram novas instâncias; nenhuma das comparações indicou mudança na impressão digital dos campos monitorados.
- `ConfigureOneMachine` teve duração média de 0,086 ms.
- `ConfigureAllMachines` teve duração média de 4,109 ms, com 87 localidades, 1.225 objetos inspecionados e 315 correspondências.
- A construção dos dois dicionários teve duração média combinada de aproximadamente 0,052 ms.

A repetição de `GMCM.Register` era causada pelo evento `RenderedActiveMenu` em `ModEntry`. O custo de construção dos dicionários era pequeno em relação às leituras repetidas e não justificava, por si só, introduzir cache.

A coleta cobriu aproximadamente 80 segundos de tempo real e cerca de 3h30 de tempo no jogo; não deve ser descrita como quatro horas reais. Os resultados completos, limitações da impressão digital e detalhes do ambiente devem permanecer em `ConfigureMachineSpeed/PERFORMANCE.md`.

## Escopo

### Incluído

- Corrigir o ciclo de vida do registro do GMCM para que não seja executado a cada renderização do menu.
- Preservar o registro inicial das opções e atualizá-lo quando o idioma do jogo mudar.
- Reutilizar a configuração carregada em memória, mantendo consistentes os caminhos de atualização.
- Preservar as alterações feitas pelo GMCM, redefinição, salvamento, normalização e gravação em arquivo.
- Definir e documentar o comportamento para alterações externas do arquivo de configuração.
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

## Resultado efetivo da PR 36

### Etapa 1 - Ciclo de vida do GMCM

**Implementado:**

- O registro do GMCM foi removido de `RenderedActiveMenu`.
- O registro inicial passou a ocorrer em `GameLaunched`, quando as APIs dos mods já estão disponíveis.
- A troca de idioma agenda o novo registro para o próximo `UpdateTicked`. Isso permite reconstruir os nomes e a ordenação usando o idioma atual, sem registrar as opções durante o próprio evento de troca.
- A lógica existente de opções, ordenação, reset e save foi preservada.
- O tratamento para ausência da API do GMCM foi mantido.

**Observação:** a implementação não registra diretamente dentro de `LocaleChanged`; ela agenda o registro para o próximo ciclo de atualização.

### Etapa 2 - Configuração ativa em memória

**Implementado:**

- `ModEntry.ActiveConfig` passou a ser a referência da configuração ativa.
- A configuração é carregada fisicamente do JSON na inicialização.
- Os caminhos recorrentes de `DayStarted`, `TimeChanged`, `ObjectDropInPatch` e `MachineCollectPatch` consomem a configuração ativa, sem reler o JSON a cada operação.
- As alterações do GMCM atualizam a instância ativa.
- O reset substitui a referência ativa pela configuração padrão.
- O save normaliza e persiste a configuração ativa.
- Alterações feitas diretamente no JSON durante a sessão são carregadas na próxima inicialização. Não foi implementado monitoramento do arquivo externo.
- Não foi criado cache adicional dos dicionários de máquinas.

**Validação:** a implementação e o encerramento da Spec 008 foram revisados e aprovados pelo usuário. Os logs de diagnóstico serviram como evidência para a análise de desempenho e para confirmar os caminhos de leitura e reutilização da configuração observados.

### Instrumentação

- A instrumentação temporária de diagnóstico foi removida após a coleta de evidências.
- Foram removidos contadores, fingerprints, identificadores de instância, medições de duração e logs por acesso relacionados à configuração.
- A classe `RuntimeDiagnostics.cs` foi excluída.
- Foram preservados logs operacionais de erro do Harmony e o aviso de indisponibilidade da API do GMCM.
- A remoção da instrumentação não alterou a lógica da configuração ativa.

### Evidências de desempenho registradas antes da remoção dos logs

Na sessão registrada em `ConfigureMachineSpeed/SMAPI-latest-6.txt`, com a versão 2.1.16:

- Houve uma leitura física do JSON em `GameLaunched` (23,917 ms).
- Foram registradas três gravações: a inicial e duas gravações originadas pelo GMCM.
- Foram observados 320 acessos à configuração ativa: 1 em `DayStarted`, 3 em `MachineCollectPatch.OutputCollected`, 277 em `ObjectDropInPatch` e 39 em `TimeChanged`.
- Todos os acessos observados utilizaram a mesma instância.
- A troca de idioma de en para pt ocorreu sem nova leitura física do JSON.
- Não foram observados erros atribuídos ao mod nessa coleta.
- Não houve evidência de execução do reset nessa sessão.

A linha de base 2.1.14 registrava 822 leituras físicas, sendo 746 em `ObjectDropInPatch`, 72 em `TimeChanged`, 1 em `DayStarted`, 2 em `GMCM.Register` e 1 em `GameLaunched`. A comparação comprova a eliminação das leituras repetidas observadas, mas não quantifica uma redução do tempo total de uma sessão de jogo.

## O que não foi implementado nesta PR

Os itens abaixo não devem ser considerados entregues pela PR 36:

- **Cache dos dicionários de máquinas:** não implementado. A medição original indicou custo médio combinado de aproximadamente 0,052 ms, insuficiente para justificar a complexidade adicional.
- **Otimização de `ConfigureAllMachines`, `ConfigureOneMachine` ou da varredura do mundo:** não implementada. Não houve evidência suficiente para justificar alterações nesses caminhos.
- **Monitoramento em tempo real de alterações externas no JSON:** não implementado. O comportamento definido é recarregar alterações externas na próxima inicialização.
- **Nova estratégia de indexação ou cache por ID/nome:** não implementada.
- **Alterações funcionais nos tempos, fórmulas, limites, exclusões, cobertura de máquinas ou ciclos especiais:** não fazem parte da implementação da Spec 008 e não foram introduzidas como parte desta PR.

## Validação e encerramento

A implementação entregue na PR 36 e o encerramento da Spec 008 foram validados e aprovados pelo usuário. A especificação foi movida para `docs/specs/done/` após essa aprovação.

As medições registradas em `PERFORMANCE.md` e nos logs históricos documentam os resultados observados durante a investigação. Elas não são apresentadas como medição de duração total de uma sessão nem como evidência de funcionalidades que não faziam parte do escopo concluído.

## Itens originalmente planejados e situação

| Item | Situação na PR 36 |
| --- | --- |
| Remover o registro do GMCM de `RenderedActiveMenu` | Implementado |
| Registrar o GMCM em `GameLaunched` | Implementado |
| Atualizar o GMCM após troca de idioma | Implementado por agendamento em `UpdateTicked` |
| Manter uma única configuração ativa em memória | Implementado |
| Fazer eventos e patches recorrentes consumirem a configuração ativa | Implementado |
| Sincronizar GMCM, reset, normalização e save | Implementado |
| Recarregar alterações externas no mesmo ciclo de jogo | Não implementado; alterações externas são carregadas no próximo início |
| Adicionar file watcher | Não implementado e não requerido pela estratégia final |
| Adicionar cache dos dicionários derivados | Não implementado; descartado por falta de benefício mensurável |
| Otimizar varredura de localidades e objetos | Não implementado; descartado por falta de evidência |
| Remover instrumentação temporária | Implementado |
| Manter resultados históricos em PERFORMANCE.md | Mantidos como documentação das medições |
| Encerramento da implementação da Spec 008 | Validado e aprovado pelo usuário |

## Critérios de aceitação

- [x] O ciclo de vida do GMCM foi corrigido para evitar registros em `RenderedActiveMenu`.
- [x] A atualização do GMCM após troca de idioma foi implementada.
- [x] A configuração ativa em memória foi implementada e integrada aos eventos e patches recorrentes.
- [x] GMCM, reset, normalização e save foram integrados à configuração ativa.
- [x] A estratégia para alterações externas do JSON foi definida.
- [x] A instrumentação temporária foi removida após a coleta de evidências.
- [x] As otimizações adicionais sem benefício mensurável foram descartadas.
- [x] A implementação e o encerramento da spec foram validados e aprovados pelo usuário.

## Conclusão

A PR 36 implementou as duas mudanças centrais da Spec 008: corrigiu o ciclo de vida do registro do GMCM e substituiu as leituras recorrentes do JSON pelo uso de uma configuração ativa em memória. As coletas da versão 2.1.16 demonstraram uma única leitura física na inicialização e reutilização da mesma instância nos caminhos observados.

A PR não implementou cache dos dicionários, otimização da varredura do mundo ou monitoramento em tempo real do JSON externo. Esses itens foram deliberadamente deixados de fora por falta de benefício comprovado ou por não fazerem parte da estratégia adotada.

A Spec 008 foi encerrada, validada e aprovada pelo usuário, e movida para `docs/specs/done/`.
