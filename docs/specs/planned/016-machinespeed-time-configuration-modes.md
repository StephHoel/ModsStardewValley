# 016 - Configure Machine Speed: configuração geral e individual

**Prioridade:** P2  
**Área:** Configure Machine Speed

## Contexto

A configuração atual do Configure Machine Speed permite definir um tempo absoluto por máquina. A interface anterior também oferecia uma configuração percentual, que permitia alterar proporcionalmente o tempo original de processamento.

Esta spec define uma nova organização das configurações no GMCM. O usuário poderá escolher entre aplicar uma configuração geral a todas as máquinas ou configurar cada máquina individualmente. Em ambos os casos, o modo de processamento será sempre selecionado no nível da máquina (ou da configuração geral compartilhada), nunca por produto.

As opções de modo serão:

- **Instantâneo:** a máquina conclui o processamento instantaneamente.
- **Percentual:** o tempo configurado representa uma porcentagem do tempo-base original do produto processado.
- **Minutos:** o tempo configurado representa uma duração absoluta em minutos.

Os nomes finais apresentados ao jogador poderão ser ajustados durante a implementação, sem alterar essas semânticas.

## Objetivos

- Explicar o funcionamento do mod na página principal do GMCM.
- Permitir escolher entre configuração geral e configuração individual.
- Permitir escolher entre processamento instantâneo, percentual e tempo absoluto em minutos.
- Aplicar a configuração geral a todas as máquinas quando esse escopo estiver selecionado.
- Permitir configurações independentes por máquina quando o escopo individual estiver selecionado.
- Manter um único modo por máquina, sem criar modos diferentes por produto.
- No modo percentual, preservar a proporção relativa dos tempos originais dos diferentes produtos processados pela mesma máquina.
- Usar os tempos-base descobertos para definir valores padrão e limites adequados nos campos do GMCM.
- Preservar configurações existentes e evitar migrações silenciosas que alterem o comportamento do jogador.

## Modelo funcional da configuração

### Página principal do GMCM

A página principal deve conter:

1. Uma explicação curta e clara do funcionamento do mod e dos três modos de processamento.
2. Um seletor de escopo da configuração, com duas opções:
   - **Geral:** uma única configuração compartilhada por todas as máquinas.
   - **Individual:** cada máquina possui sua própria configuração.
3. Quando o escopo **Geral** estiver selecionado, um segundo seletor de modo com:
   - Instantâneo;
   - Percentual;
   - Minutos.
4. Um link/botão de navegação para abrir a página de configuração correspondente ao escopo selecionado.

O segundo seletor não deve aparecer na página principal quando o escopo Individual estiver selecionado, pois o modo será configurado dentro da página de cada máquina.

A página principal deve usar os recursos de navegação do GMCM (por exemplo, páginas e links de página), em vez de tentar implementar uma busca customizada nesta etapa.

### Escopo Geral

Quando Geral estiver selecionado:

- Todas as máquinas elegíveis usam o mesmo modo e o mesmo valor configurado.
- A página aberta pelo link apresenta uma única configuração compartilhada, não uma entrada por máquina.
- No modo Instantâneo, não há campo numérico de duração.
- No modo Percentual, há um único percentual compartilhado. O percentual é aplicado ao tempo-base do produto efetivamente processado, quando esse tempo puder ser determinado.
- No modo Minutos, há um único valor absoluto compartilhado em minutos.
- O valor e o modo gerais são persistidos independentemente das configurações individuais.

O modo compartilhado não significa que todos os produtos terão a mesma duração no modo Percentual: produtos com tempos-base diferentes continuam mantendo a proporção original entre si.

### Escopo Individual

Quando Individual estiver selecionado:

- A página aberta pelo link apresenta todas as máquinas configuráveis já suportadas pelo mod.
- Cada máquina possui seu próprio modo: Instantâneo, Percentual ou Minutos.
- Quando o modo for Percentual ou Minutos, a máquina apresenta o campo numérico correspondente.
- Máquinas com vários produtos continuam tendo apenas um modo e um valor configurado para a máquina. No modo Percentual, o mesmo percentual é aplicado separadamente ao tempo-base de cada produto.
- A configuração de uma máquina não altera as configurações de outras máquinas.
- A lista deve usar nomes traduzidos e identificadores estáveis, preservando a identificação por ID qualificado.

Não faz parte desta spec ampliar a lista de máquinas suportadas. A página deve apresentar as máquinas já reconhecidas pelo mecanismo existente.

### Persistência e troca de escopo

- Persistir o escopo selecionado (Geral ou Individual).
- Persistir a configuração geral separadamente das configurações individuais.
- Persistir o modo e o valor de cada configuração individual por máquina.
- Trocar o escopo não deve apagar, converter, copiar ou sobrescrever os valores do outro escopo.
- Ao voltar a um escopo anteriormente usado, suas configurações devem continuar disponíveis.
- Configurações antigas que continham valores absolutos por máquina devem ser migradas para o escopo Individual, no modo Minutos, preservando os valores existentes.
- A ausência dos novos campos em um arquivo antigo não pode fazer com que as máquinas passem inesperadamente a usar uma configuração geral diferente.
- Para novas configurações, os valores iniciais devem manter o comportamento padrão atual do mod, com fallback seguro quando não houver um tempo-base conhecido.

## Semântica dos modos

### Instantâneo

- O processamento é concluído sem aguardar o tempo normal da máquina.
- Não deve existir campo de minutos ou percentual para este modo.
- Devem ser preservadas as regras de saída, consumo de ingredientes, coleta e demais efeitos próprios de cada máquina.

### Percentual

- O valor representa a porcentagem do tempo-base original que será mantida.
- Exemplo: 50% significa metade do tempo-base; 100% mantém o tempo-base original.
- O percentual é configurado por máquina, ou uma vez na configuração Geral, e nunca por produto.
- Para máquinas que processam produtos com tempos-base diferentes, calcular o tempo-alvo usando o tempo-base correspondente ao produto/regra efetivamente selecionado.
- Não usar o maior tempo-base da máquina como referência percentual para todos os produtos.
- Se uma regra de saída for dinâmica ou não expuser um tempo-base recuperável, usar tratamento específico somente depois de identificar e documentar a origem real da duração. Não inventar nem inferir uma referência arbitrária.
- Definir limites, arredondamento, tratamento de zero e proteção contra overflow na implementação, com testes automatizados.

### Minutos

- O valor representa o tempo-alvo absoluto em minutos.
- No escopo Geral, o mesmo valor configurado é aplicado a todas as máquinas elegíveis.
- No escopo Individual, cada máquina possui seu próprio valor.
- Respeitar os limites de segurança e a semântica atual do mod, inclusive o limite baseado no tempo original quando aplicável.
- Não permitir que a configuração resulte em tempo negativo ou estado inválido.

## Tempos-base e limites do GMCM

O tempo-base é uma propriedade da regra/produto, não necessariamente uma propriedade única da máquina.

Para máquinas com várias regras de saída:

- Identificar o tempo-base de cada regra/produto quando os dados do jogo permitirem.
- O maior tempo-base conhecido entre os produtos de uma máquina deve ser usado para determinar o limite máximo apropriado do campo numérico daquela máquina no GMCM.
- Esse maior valor serve para definir o limite do campo; não deve substituir o tempo-base específico do produto no cálculo percentual.
- Para o escopo Geral, o limite do campo compartilhado deve comportar os valores aplicáveis a todas as máquinas elegíveis, respeitando os limites de segurança do mod.
- Quando o tempo-base estiver declarado em dias, considerar a semântica do jogo antes de convertê-lo para minutos. Não fazer conversões silenciosas ou assumir uma duração de dia sem validar a regra.
- Quando não houver tempo-base estático, ou quando a duração for calculada por código customizado, registrar a condição e definir o tratamento específico antes de expor um limite como se fosse conhecido.

O jogo disponibiliza dados de máquinas por meio do asset `Data/Machines`, carregado como `Dictionary<string, MachineData>`. As regras de saída (`OutputRules`) podem declarar `MinutesUntilReady`, `DaysUntilReady`, modificadores de tempo e itens de saída com `OutputMethod`. Os dados estáticos são uma fonte de investigação, mas não garantem sozinhos a duração efetiva de todos os processamentos.

### Diagnóstico dos tempos-base

A etapa diagnóstica deve:

- Inspecionar todas as regras de saída das máquinas.
- Registrar `MinutesUntilReady`, `DaysUntilReady`, identificador da regra e condições/gatilhos relevantes.
- Inspecionar os itens de saída aninhados e seus possíveis `OutputMethod`; não procurar esse método somente no objeto da regra.
- Inspecionar `ReadyTimeModifiers`, `ReadyTimeModifierMode` e dados customizados relevantes.
- Distinguir valores não declarados (incluindo sentinelas como -1) de valores explícitos iguais a zero.
- Identificar máquinas sem coleção de regras legível.
- Não executar métodos de saída customizados apenas para diagnóstico se isso puder produzir efeitos colaterais.
- Emitir detalhes em nível Trace e um resumo agregado em nível Info.

Os logs já adicionados nesta PR são uma primeira etapa de diagnóstico e não devem ser considerados prova suficiente de que todos os tempos efetivos foram descobertos. A investigação deve corrigir a leitura de valores ausentes e de `OutputMethod` aninhado antes de usar os dados para definir limites ou referências percentuais.

## Organização do GMCM

- A página principal explica o mod e contém os seletores de escopo/modo e o link para a página de configuração.
- A página de configuração Geral apresenta uma única configuração compartilhada.
- A página de configuração Individual apresenta as máquinas suportadas e suas configurações.
- Preferir páginas ou grupos de navegação do GMCM para organizar as entradas.
- A API pública do GMCM não oferece um campo de busca nativo para filtrar as configurações. Uma busca customizada não faz parte desta spec.
- A navegação deve continuar utilizável com uma lista extensa de máquinas e com os nomes traduzidos.

## Requisitos técnicos

- Representar explicitamente o escopo Geral/Individual e os três modos de processamento.
- Manter a configuração geral separada das configurações por máquina.
- Centralizar o cálculo do tempo-alvo em lógica testável, sem dependência direta de APIs do jogo.
- Não duplicar regras de cálculo entre GMCM, patches e runtime.
- Manter compatibilidade com .NET 6 e com o sistema atual de configuração.
- Preservar IDs qualificados, migração de nomes legados, exclusões e configurações existentes.
- Normalizar valores inválidos com fallback determinístico.
- Manter sincronizados os valores ativos, os valores exibidos no GMCM, reset e salvamento.
- Não alterar `Utils/Utils.csproj`.

## Testes automatizados

- Configuração antiga migra para Individual/Minutos sem alterar os valores absolutos existentes.
- Configuração Geral e configurações Individuais são persistidas separadamente.
- Alternar Geral/Individual preserva as duas configurações.
- Alternar modos preserva os valores dos outros modos/escopos e não faz conversões silenciosas.
- Modo Instantâneo não depende de campo numérico.
- Modo Minutos aplica o valor absoluto esperado.
- Modo Percentual aplica a porcentagem ao tempo-base específico de cada produto.
- Produtos diferentes da mesma máquina mantêm tempos proporcionais aos respectivos tempos-base.
- O maior tempo-base é usado para limite de campo, não como referência universal do percentual.
- Máquinas sem tempo-base estático e regras customizadas seguem fallback/tratamento explicitamente definido.
- Cobrir limites, arredondamento, zero, overflow, IDs qualificados, nomes legados e máquinas sem configuração.
- Preservar o comportamento de Casks, Crystalariums, máquinas baseadas em `DayUpdate`, chocadeiras, exclusões e demais fluxos especiais.

## Validação manual

- Confirmar a explicação e a navegação na página principal do GMCM.
- Alternar entre Geral e Individual e confirmar que a página/link correspondente muda.
- No escopo Geral, validar que existe apenas uma configuração compartilhada e que ela afeta todas as máquinas elegíveis.
- No escopo Individual, validar que todas as máquinas suportadas aparecem e podem ser configuradas separadamente.
- Confirmar que trocar o escopo não apaga nem altera configurações do outro escopo.
- Validar os três modos em máquinas comuns.
- Comparar produtos com tempos-base diferentes na mesma máquina no modo Percentual.
- Validar coleta, reinserção, ciclos seguintes, save/load e compatibilidade com Automate.
- Validar Casks, Crystalariums, máquinas com processamento diário e demais fluxos especiais.
- Confirmar a persistência e a migração de configurações antigas.

## Critérios de aceitação

- [ ] A página principal explica o funcionamento do mod e apresenta o seletor Geral/Individual.
- [ ] Quando Geral está selecionado, o seletor de modo apresenta Instantâneo, Percentual e Minutos.
- [ ] O link abre a página de configuração correspondente ao escopo selecionado.
- [ ] A configuração Geral é única e compartilhada por todas as máquinas elegíveis.
- [ ] A configuração Individual apresenta todas as máquinas já suportadas, cada uma com modo e valor próprios.
- [ ] O modo é sempre definido por máquina/configuração compartilhada, nunca por produto.
- [ ] No modo Percentual, o cálculo usa o tempo-base específico do produto processado.
- [ ] O maior tempo-base conhecido define o limite apropriado do campo, não a referência percentual universal.
- [ ] As configurações antigas são migradas para Individual/Minutos sem alteração dos valores.
- [ ] Os três modos, a persistência, os limites e os fluxos especiais estão cobertos por testes.
- [ ] O GMCM e o comportamento em jogo foram validados manualmente.

## Plano de implementação

A implementação será feita em etapas, mantendo o escopo desta spec separado da investigação ampliada de cobertura de máquinas prevista na Spec 018.

0. **Investigação dos tempos-base:** corrigir e completar os logs diagnósticos de `Data/Machines`; investigar regras com tempos ausentes, `OutputMethod`, modificadores e máquinas sem coleção de regras legível. Determinar quais durações efetivas podem ser conhecidas com segurança.
1. **Modelo de configuração e migração:** adicionar escopo Geral/Individual, modos Instantâneo/Percentual/Minutos, configuração compartilhada e configuração por máquina. Migrar arquivos antigos para Individual/Minutos preservando os valores.
2. **Regras de tempo-base e limites:** consolidar a resolução do tempo-base por regra/produto e o maior tempo-base por máquina para limites de GMCM. Definir os casos dinâmicos/especiais antes de assumir um valor.
3. **Cálculo centralizado:** implementar os três modos em lógica testável. No modo percentual, receber o tempo-base do produto/regra selecionado; no modo minutos, aplicar o valor absoluto respeitando os limites definidos.
4. **GMCM principal e navegação:** criar a página explicativa, seletor de escopo, seletor de modo geral condicional e link para a página de configuração apropriada.
5. **GMCM Geral e Individual:** implementar a única configuração compartilhada no escopo Geral e a lista de máquinas com configurações independentes no escopo Individual. Manter reset, persistência e valores ativos sincronizados.
6. **Integração com runtime:** aplicar a configuração efetiva conforme o escopo selecionado e o modo da máquina, preservando exclusões, inicialização de temporizadores, ciclos após coleta e demais regras existentes.
7. **Máquinas especiais:** integrar os modos aos Casks e aos demais fluxos especiais sem avançar qualidade indevidamente, reiniciar progresso ou duplicar processamento. Documentar exceções necessárias.
8. **Testes automatizados:** cobrir modelo, migração, escopos, modos, limites, tempos-base por produto, persistência e regressões.
9. **Documentação e revisão:** atualizar changelog e documentação do usuário após a semântica final; executar build e testes antes de solicitar validação manual no jogo.

### Limites de escopo

- Não ampliar a lista de máquinas configuráveis nem investigar novos tipos de máquinas nesta implementação. Esses trabalhos pertencem à Spec 018.
- Não refazer o lifecycle do GMCM nem a indexação/runtime já cobertos por trabalhos anteriores; integrar com os mecanismos existentes.
- Não implementar busca customizada no GMCM nesta spec.
- Não alterar `Utils/Utils.csproj`.
- Não considerar validação manual concluída sem reprodução no jogo dos três modos, ambos os escopos, Casks, coleta, reinserção e save/load.
- A PR será direcionada a `main` e permanecerá aberta para revisão e validação manual, sem merge automático.
