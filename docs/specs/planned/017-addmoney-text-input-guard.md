# 017 - AddMoney: respeitar campos de entrada de texto

**Prioridade:** P1  
**Área:** AddMoney

## Contexto

O AddMoney escuta o evento global `ButtonPressed` e adiciona dinheiro quando a tecla configurada é pressionada. Como o evento também pode ocorrer enquanto outro mod mantém um campo de texto ativo, digitar a tecla configurada (por padrão, `G`) em uma interface como o Item Spawner pode acionar a adição de dinheiro involuntariamente.

O atalho deve funcionar como comando de jogo, não como interceptador de texto.

## Objetivos

- Impedir que AddMoney responda a teclas destinadas a campos de entrada de texto.
- Preservar o atalho configurado quando o jogador estiver no mundo e não estiver digitando.
- Não interferir no funcionamento do campo de texto nem suprimir a tecla para outros mods.
- Garantir o comportamento por testes automatizados e validação com interfaces de terceiros.

## Requisitos funcionais

1. O AddMoney não deve adicionar dinheiro quando o evento de tecla ocorrer enquanto o jogo tiver um assinante ativo no `Game1.keyboardDispatcher`.
2. A proteção deve funcionar com campos de texto de menus do jogo e de mods, incluindo o Item Spawner.
3. Quando não houver entrada de texto ativa, a tecla configurada deve continuar acionando a adição normalmente.
4. A proteção não deve depender do nome ou da implementação de um mod específico.
5. O AddMoney não deve suprimir a tecla nem impedir que o campo de texto receba o caractere digitado.
6. As demais proteções existentes, como mundo não carregado, tecla diferente e validação do saldo, devem continuar funcionando.

## Requisitos técnicos

- Incluir a condição de entrada de texto na decisão testável do `MoneyAdditionEventProcessor`.
- Consultar o estado do `Game1.keyboardDispatcher.Subscriber` no adaptador do evento, sem acoplar os testes à API do jogo.
- Manter o processamento sem efeitos colaterais quando a entrada de texto estiver ativa.
- Evitar heurísticas baseadas apenas no tipo ou nome do menu, pois diferentes mods podem implementar seus próprios menus.

## Testes automatizados

- Não processar a tecla configurada quando a entrada de texto estiver ativa.
- Não consultar o saldo do jogador quando a entrada de texto estiver ativa.
- Processar a tecla configurada quando o mundo estiver pronto e não houver entrada de texto ativa.
- Não processar tecla diferente da configurada.
- Não processar quando o mundo não estiver pronto.
- Preservar os testes de valores inválidos, jogador indisponível e limite de saldo.

## Validação manual

- Abrir o Item Spawner e digitar `g` em um campo de texto: o saldo não deve mudar e o caractere deve ser inserido normalmente.
- Digitar `g` em outros campos de texto de mods e menus do jogo.
- Fechar o campo de texto e pressionar a tecla configurada durante o jogo: o dinheiro deve ser adicionado normalmente.
- Alterar a tecla configurada e repetir os cenários com a nova tecla.
- Confirmar que nenhuma tecla foi suprimida ou deixou de chegar ao menu ativo.

## Critérios de aceitação

- [ ] Digitar a tecla configurada em um campo de texto não adiciona dinheiro.
- [ ] O texto digitado continua sendo recebido normalmente pelo menu.
- [ ] O atalho continua funcionando fora de campos de texto.
- [ ] Os testes automatizados cobrem os dois caminhos.
- [ ] A validação manual inclui o Item Spawner.
