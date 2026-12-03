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

## Requisitos técnicos

- Separar a representação persistida do modo de cálculo da lógica que calcula o tempo-alvo.
- Centralizar o cálculo em função testável, sem dependência direta de APIs do jogo.
- Manter compatibilidade com .NET 6 e com o sistema atual de configuração.
- Normalizar valores fora dos limites e tratar configurações ausentes ou inválidas com fallback seguro.
- Não duplicar lógica de cálculo entre GMCM, patches e configurador.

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
