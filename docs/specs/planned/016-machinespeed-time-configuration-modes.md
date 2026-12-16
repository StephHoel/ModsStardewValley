# 016 - Configure Machine Speed: modos de configuração de tempo

**Prioridade:** P2  
**Área:** Configure Machine Speed

## Contexto

A configuração atual do Configure Machine Speed apresenta um valor de tempo absoluto para cada máquina. A interface anterior também oferecia uma configuração percentual, que permitia reduzir o tempo original de processamento proporcionalmente e facilitava manter diferenças entre receitas e máquinas.

A opção percentual deve voltar sem remover a possibilidade de definir um tempo absoluto. Os dois modos precisam ter semântica explícita, ser persistidos por máquina e funcionar com os tratamentos especiais do mod.

## Objetivos

- Oferecer ao usuário a escolha entre tempo absoluto e redução percentual.
- Preservar o modo absoluto como opção disponível.
- Restaurar a configuração percentual com uma interpretação inequívoca.
- Evitar que a migração altere silenciosamente os valores existentes em `config.json`.
- Manter compatibilidade com máquinas identificadas por ID qualificado e com configurações legadas.

## Requisitos funcionais

1. Cada configuração de máquina deve permitir selecionar o modo de cálculo.
2. No modo absoluto, o valor representa o tempo-alvo em minutos, respeitando os limites e arredondamentos definidos pelo mod.
3. No modo percentual, o valor representa a porcentagem do tempo original que será mantida. Exemplo: 50% mantém metade do tempo original; 100% mantém o tempo original.
4. A interface GMCM deve exibir rótulo, descrição e limites coerentes com o modo selecionado.
5. A troca de modo deve atualizar a interpretação do valor sem alterar silenciosamente o valor salvo.
6. Configurações existentes sem campo de modo devem continuar sendo interpretadas como tempo absoluto.
7. O cálculo deve respeitar o tempo original da máquina e nunca produzir tempo inválido ou negativo.
8. Os tratamentos especiais (Casks, Crystalariums, máquinas baseadas em `DayUpdate`, chocadeiras e exclusões) devem ter comportamento explicitamente definido para ambos os modos.
9. A configuração deve ser aplicada tanto ao inserir um item quanto nos demais pontos do ciclo de vida em que o mod reaplica a velocidade.
10. Investigar se o tempo-base pode ser obtido diretamente dos dados de cada regra em `Data/Machines`, sem presumir que exista um único tempo por máquina.
11. Registrar logs diagnósticos que permitam confirmar, no jogo, quais tempos-base foram encontrados, sua origem (minutos/dias/regra) e quais regras dependem de lógica customizada (`OutputMethod`) ou não expõem um tempo direto.

## Requisitos técnicos

- Separar a representação persistida do modo de cálculo da lógica que calcula o tempo-alvo.
- Tratar `Data/Machines` como fonte candidata dos tempos-base, não como garantia de um único valor padrão por máquina.
- Inspecionar todas as regras de saída da máquina; não inferir um tempo único quando regras diferentes tiverem durações diferentes ou quando `OutputMethod` calcular a duração dinamicamente.
- Manter os logs de diagnóstico em nível `Trace` (ou equivalente detalhado), com resumo agregado e identificação da máquina/regra, sem poluir o log normal do jogador.
- Centralizar o cálculo em função testável, sem dependência direta de APIs do jogo.
- Manter compatibilidade com .NET 6 e com o sistema atual de configuração.
- Normalizar valores fora dos limites e tratar configurações ausentes ou inválidas com fallback seguro.
- Não duplicar lógica de cálculo entre GMCM, patches e configurador.

## Investigação dos tempos-base

O jogo disponibiliza os dados de máquinas por meio do asset `Data/Machines`, carregado como `Dictionary<string, MachineData>`. O mod já consulta esse asset para descobrir os IDs de máquinas, mas essa descoberta não comprova que os tempos de processamento estejam sendo lidos. A investigação desta spec deve verificar as regras de saída (`OutputRules`) de cada máquina e registrar, quando disponíveis, `MinutesUntilReady`, `DaysUntilReady` e `OutputMethod`.

Uma máquina pode ter várias regras, com tempos diferentes conforme o item inserido. Algumas regras podem não declarar duração direta e delegar o cálculo a `OutputMethod`. Portanto:

- Não assumir um único tempo-base por máquina.
- Distinguir duração explícita em minutos, duração em dias e ausência de duração explícita.
- Registrar o identificador da regra e o método de saída, quando houver.
- Não converter dias em minutos nem inferir duração para regras sem valor explícito nesta etapa diagnóstica.
- Usar os resultados observados para decidir, em etapa posterior, como o modo percentual obterá a duração de referência.
- Incluir no log um resumo de quantas máquinas/regras foram inspecionadas, quantas expuseram duração em minutos/dias e quantas dependem de `OutputMethod` ou não informam duração direta.

Os logs detalhados devem ser emitidos em nível `Trace`, para que possam ser habilitados durante a validação manual e compartilhados sem tornar o log padrão excessivamente verboso.

## Testes automatizados

- Tempo absoluto mantém o comportamento atual.
- Percentuais de 0%, valor mínimo, 50%, 100% e valor máximo.
- Arredondamento e limites para tempos originais pequenos e grandes.
- Configuração antiga sem modo explícito é carregada como absoluta.
- Trocar o modo não corrompe o valor persistido.
- IDs qualificados, nomes legados e máquinas sem configuração.
- Cálculo para máquinas especiais e garantia de que os fluxos excluídos não sejam alterados acidentalmente.

## Validação manual

- Alternar entre os dois modos no GMCM e salvar/reabrir o menu.
- Comparar o tempo observado em máquinas com tempos originais diferentes.
- Confirmar que o modo absoluto preserva os valores atuais.
- Confirmar que o modo percentual mantém a proporção esperada.
- Validar inserção de novos itens, coleta e reinício de ciclos.
- Validar Casks, Crystalariums, máquinas com processamento diário e compatibilidade com Automate.
- Confirmar que configurações existentes são migradas sem alteração inesperada.

## Critérios de aceitação

- [ ] O usuário pode escolher o modo absoluto ou percentual por máquina.
- [ ] O cálculo percentual é consistente e coberto por testes.
- [ ] Configurações existentes continuam funcionando como tempo absoluto.
- [ ] GMCM comunica claramente a unidade e a semântica do valor.
- [ ] Os fluxos especiais têm comportamento documentado, automatizado quando possível e validado no jogo.
- [ ] Os logs confirmam quais tempos-base são obtidos de `Data/Machines` e distinguem regras sem duração explícita ou com cálculo customizado.

## Plano de implementação

A implementação será feita em etapas, mantendo o escopo desta especificação separado da investigação ampliada de cobertura de máquinas prevista na Spec 018.

0. **Investigação dos tempos-base:** inspecionar `Data/Machines` e as regras de saída de cada máquina; adicionar logs diagnósticos detalhados e um resumo agregado. Validar no jogo se os valores são realmente obtidos e identificar regras sem duração explícita ou com `OutputMethod`. Essa etapa informa a decisão de implementação do modo percentual, sem ainda assumir que todos os tipos de máquina têm uma referência única.
1. **Modelo de configuração:** adicionar um modo de cálculo por máquina, com valor padrão absoluto para desserialização de configurações antigas. Preservar IDs qualificados, migração de nomes legados e valores existentes.
2. **Cálculo centralizado:** estender `MachineTimeRules` com cálculos puros para os modos absoluto e percentual. Definir limites, arredondamento, comportamento de zero e proteção contra overflow sem duplicar regras no GMCM ou no runtime.
3. **Normalização e persistência:** normalizar modo e valor de forma determinística, preservar a semântica de arquivos antigos e garantir que a troca de modo não converta nem sobrescreva silenciosamente o valor configurado.
4. **GMCM:** apresentar seletor de modo por máquina e campo de valor com unidade, descrição e limites correspondentes. Manter alterações, reset, salvamento e configuração ativa sincronizados.
5. **Integração com o runtime:** aplicar o cálculo centralizado nos pontos atuais de configuração, preservando exclusões, inicialização de temporizadores, ciclos após coleta e demais regras já implementadas.
6. **Casks:** integrar o modo percentual ao envelhecimento total até irídio, sem avançar qualidade indevidamente, reiniciar progresso ou duplicar processamento. Manter o modo absoluto compatível com sua semântica atual e documentar como o valor é aplicado por estágio.
7. **Testes automatizados:** cobrir cálculos, limites, arredondamento, migração, serialização, troca de modo, independência entre máquinas e regressões dos fluxos especiais existentes.
8. **Documentação e revisão:** atualizar o changelog e a documentação de usuário somente após a semântica final estar definida; executar build e suíte de testes antes de solicitar validação manual no jogo.

### Limites de escopo

- Não ampliar a lista de máquinas configuráveis nem investigar novos tipos de máquinas nesta implementação. Esses trabalhos pertencem à Spec 018.
- Não refazer o lifecycle do GMCM nem a indexação/runtime já cobertos por trabalhos anteriores; integrar com os mecanismos existentes.
- Não alterar `Utils/Utils.csproj`.
- Não considerar validação manual concluída sem reprodução no jogo dos dois modos, incluindo Casks, coleta, reinserção e save/load.
- A PR será direcionada a `main` e permanecerá aberta para revisão e validação manual, sem merge automático.

