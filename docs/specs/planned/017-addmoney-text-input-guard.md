# 017 - AddMoney: respeitar campos de entrada de texto

**Prioridade:** P1  
**Área:** AddMoney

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

## Implementação na PR 28

- `OnButtonPressed` informa ao processador se existe um assinante de teclado e se há um menu ativo.
- `MoneyAdditionEventProcessor` ignora o evento antes de consultar o saldo quando qualquer uma dessas condições está ativa.
- O evento não é suprimido, permitindo que o menu ou mod ativo receba normalmente a tecla.

## Testes automatizados

- [x] Não processar a tecla configurada quando a entrada de texto estiver ativa.
- [x] Não processar a tecla configurada quando qualquer menu estiver aberto, mesmo sem assinante de teclado.
- [x] Não consultar o saldo do jogador nos dois cenários bloqueados.
- [x] Processar a tecla configurada quando o mundo estiver pronto e não houver menu ou entrada de texto ativa.
- [x] Não processar tecla diferente da configurada.
- [x] Não processar quando o mundo não estiver pronto.
- [x] Preservar os testes de valores inválidos e jogador indisponível.

## Validação manual

- [ ] Abrir o Item Spawner e digitar `g` em um campo de texto: o saldo não deve mudar e o caractere deve ser inserido normalmente.
- [ ] Digitar `g` em outros campos de texto de mods e menus do jogo.
- [ ] Pressionar `g` em menus de mods sem campo de texto: o saldo não deve mudar.
- [ ] Fechar o menu e pressionar a tecla configurada durante o jogo: o dinheiro deve ser adicionado normalmente.
- [ ] Alterar a tecla configurada e repetir os cenários.

## Critérios de aceitação

- [x] Digitar a tecla configurada em um campo de texto não aciona o processador de adição de dinheiro.
- [x] Menus de mods não acionam o atalho, mesmo que não registrem um assinante de teclado.
- [x] O atalho continua funcionando fora de menus e campos de texto, conforme os testes automatizados.
- [ ] A validação manual inclui o Item Spawner e outros menus de mods.
