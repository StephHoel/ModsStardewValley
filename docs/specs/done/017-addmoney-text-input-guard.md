# 017 - AddMoney: respeitar campos de entrada de texto

**Prioridade:** P1  
**Área:** AddMoney  
**Situação:** Concluída e validada manualmente no jogo  
**Implementação:** PR [#48](https://github.com/StephHoel/ModsStardewValley/pull/48)

## Contexto

O AddMoney escuta o evento global `ButtonPressed` e adiciona dinheiro quando a tecla configurada é pressionada. Como o evento também ocorre enquanto outro mod mantém uma interface aberta, digitar a tecla configurada (por padrão, `G`) em uma interface como o Item Spawner poderia acionar a adição de dinheiro involuntariamente.

O atalho deve funcionar como comando de jogo, não como interceptador de texto ou de comandos de interface.

## Objetivos

- Impedir que AddMoney responda a teclas destinadas a campos de entrada de texto.
- Impedir que o atalho seja executado enquanto qualquer menu estiver aberto, incluindo menus de mods.
- Preservar o atalho configurado durante o jogo, sem menus ou entrada de texto ativa.
- Não interferir no funcionamento do campo de texto nem suprimir a tecla para outros mods.

## Requisitos funcionais

1. O AddMoney não deve adicionar dinheiro quando houver um assinante ativo no `Game1.keyboardDispatcher`.
2. O AddMoney não deve adicionar dinheiro enquanto `Game1.activeClickableMenu` estiver definido, mesmo que o menu não registre um assinante de teclado.
3. A proteção deve funcionar com campos de texto de menus do jogo e de mods, incluindo o Item Spawner.
4. Quando não houver menu ou entrada de texto ativa, a tecla configurada deve continuar acionando a adição normalmente.
5. A proteção não deve depender do nome ou da implementação de um mod específico.
6. O AddMoney não deve suprimir a tecla nem impedir que o campo de texto receba o caractere digitado.
7. As demais proteções existentes, como mundo não carregado, tecla diferente e validação do saldo, devem continuar funcionando.

## Requisitos técnicos

- Incluir as condições de entrada de texto e menu aberto na decisão testável do `MoneyAdditionEventProcessor`.
- Consultar `Game1.keyboardDispatcher.Subscriber` e `Game1.activeClickableMenu` no adaptador do evento, sem acoplar os testes à API do jogo.
- Retornar sem efeitos colaterais antes de consultar o saldo quando a entrada de texto ou um menu estiver ativo.
- Não suprimir o evento de entrada.

## Implementação

- `OnButtonPressed` informa ao processador se existe um assinante de teclado (`Game1.keyboardDispatcher.Subscriber`) e se há um menu ativo (`Game1.activeClickableMenu`).
- `MoneyAdditionEventProcessor` ignora o evento antes de consultar o saldo quando qualquer uma dessas condições está ativa.
- O evento não é suprimido, permitindo que o menu ou mod ativo receba normalmente a tecla.
- A decisão permanece desacoplada das APIs do jogo e é coberta por testes unitários.

## Testes automatizados

- [x] Cobrir a tabela-verdade completa das quatro condições de entrada: mundo pronto, tecla configurada, entrada de texto ativa e menu aberto (16 combinações).
- [x] Confirmar que o evento só é processado quando o mundo está pronto, a tecla corresponde à configuração e não há entrada de texto nem menu aberto.
- [x] Confirmar que o saldo só é consultado uma vez no cenário permitido e nunca nos cenários bloqueados.
- [x] Confirmar que entrada de texto ativa bloqueia o processamento mesmo sem menu aberto.
- [x] Confirmar que menu aberto bloqueia o processamento mesmo sem assinante de teclado.
- [x] Confirmar que as proteções de menu e entrada de texto retornam antes até da validação do callback de consulta do saldo.
- [x] Confirmar que o callback nulo lança exceção quando todas as condições permitem o processamento.
- [x] Preservar a cobertura de valores inválidos, saldo insuficiente para adição integral, limite máximo e jogador indisponível.

## Validação manual

- [x] Abrir o Item Spawner e digitar `g` em um campo de texto: o saldo não deve mudar e o caractere deve ser inserido normalmente.
- [x] Digitar `g` em outros campos de texto de mods e menus do jogo.
- [x] Pressionar `g` em menus de mods sem campo de texto: o saldo não deve mudar.
- [x] Fechar o menu e pressionar a tecla configurada durante o jogo: o dinheiro deve ser adicionado normalmente.
- [x] Alterar a tecla configurada e repetir os cenários.

## Critérios de aceitação

- [x] Digitar a tecla configurada em um campo de texto não aciona o processador de adição de dinheiro.
- [x] Menus de mods não acionam o atalho, mesmo que não registrem um assinante de teclado.
- [x] O atalho continua funcionando fora de menus e campos de texto.
- [x] A validação manual inclui o Item Spawner e outros menus de mods.

## Encerramento

A implementação, a cobertura automatizada e a validação manual foram concluídas e aprovadas. A Spec 017 está encerrada.
