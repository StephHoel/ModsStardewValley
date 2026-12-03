# 009 - Configure Machine Speed: isolamento de estado dos patches

**Prioridade:** P1  
**Área:** Configure Machine Speed

## Contexto

O patch `MachineCollectPatch` utilizava campos estáticos (`wasReady` e `previousHeld`) para comparar o estado de um Cask antes e depois de `Object.checkForAction`. Como esses valores eram compartilhados, chamadas intercaladas em máquinas diferentes podiam sobrescrever o snapshot umas das outras.

Neste contexto, `previousHeld` representa o objeto armazenado em `Cask.heldObject`, não o estado de uma tecla ou botão de entrada.

## Requisitos

- Identificar o ciclo de vida do patch Harmony e o escopo adequado para o estado.
- Substituir o estado mutável compartilhado por estado associado à chamada Harmony.
- Garantir que a lógica não dependa da ordem de execução de outros patches.
- Manter a aplicação dos patches idempotente e informar claramente falhas de aplicação.
- Cobrir por testes as transições relevantes de prontidão e presença do objeto retido.

## Implementação na PR 28

- Criada a estrutura imutável `CaskActionState`, capturada no `Prefix` e recebida pelo `Postfix` via Harmony `__state`.
- O snapshot registra se a instância é um Cask, se estava pronto para coleta e se possuía um objeto retido antes da ação.
- O reset ocorre somente quando a chamada transforma um Cask pronto e com objeto retido em um Cask não pronto e sem objeto retido, preservando a condição da implementação original.
- Removidos os campos estáticos compartilhados do patch.
- A aplicação dos patches em `ModEntry` é protegida por sincronização, evita uma segunda aplicação e tenta reverter patches parcialmente aplicados quando ocorre uma falha.
- Criado o projeto `ConfigureMachineSpeed.Tests`, integrado à solução e ao workflow de validação.
- Os testes cobrem snapshots intercalados, independência entre duas máquinas, instâncias que não são Casks e a matriz completa das 16 combinações de estado anterior/posterior de prontidão e objeto retido.

## Critérios de aceitação

- [x] Testes cobrem operações intercaladas em várias máquinas.
- [x] O estado de uma máquina não interfere no processamento de outra.
- [x] A transição de coleta considera conjuntamente prontidão e presença do objeto retido.
- [x] A aplicação dos patches é idempotente e registra falhas com contexto.
- [ ] Testes de integração no jogo verificam a compatibilidade com as versões suportadas de Harmony e SMAPI.
- [ ] A coleta de Casks e a interação com outras máquinas são validadas manualmente no jogo.

## Validação manual pendente

1. Iniciar o jogo com as versões suportadas de Stardew Valley e SMAPI e confirmar que o mod aplica seus patches sem erros.
2. Coletar um Cask pronto e confirmar que ele é reiniciado corretamente.
3. Intercalar interações com dois ou mais Casks em estados diferentes e confirmar que a coleta de um não altera o outro.
4. Interagir com um Cask que não esteja pronto e confirmar que ele não é reiniciado indevidamente.
5. Inserir itens em máquinas e Crystalariums e confirmar que o comportamento de configuração continua funcionando.
6. Repetir os cenários com outro mod que também aplique patches em `Object.checkForAction`, verificando que o comportamento não depende de uma ordem presumida.
7. Confirmar no log do SMAPI que não há aplicação duplicada nem exceções de Harmony.

A spec permanece em validação até a execução desses cenários. Não mover para `docs/specs/done/` antes da validação no jogo.
