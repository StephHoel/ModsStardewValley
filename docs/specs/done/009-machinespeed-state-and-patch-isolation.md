# 009 - Configure Machine Speed: isolamento de estado dos patches

**Prioridade:** P1  
**Área:** Configure Machine Speed  
**Situação:** Concluída e validada manualmente no jogo

## Contexto

O patch `MachineCollectPatch` utilizava campos estáticos (`wasReady` e `previousHeld`) para comparar o estado de um Cask antes e depois de `Object.checkForAction`. Como esses valores eram compartilhados, chamadas intercaladas em máquinas diferentes podiam sobrescrever o snapshot umas das outras.

Neste contexto, `previousHeld` representa o objeto armazenado em `Cask.heldObject`, não o estado de uma tecla ou botão de entrada.

## Requisitos

- Identificar o ciclo de vida do patch Harmony e o escopo adequado para o estado.
- Substituir o estado mutável compartilhado por estado associado à chamada Harmony.
- Garantir que a lógica não dependa da ordem de execução de outros patches.
- Manter a aplicação dos patches idempotente e informar claramente falhas de aplicação.
- Cobrir por testes as transições relevantes de prontidão e presença do objeto retido.

## Implementação

- Criada a estrutura imutável `CaskActionState`, capturada no `Prefix` e recebida no `Postfix` via Harmony `__state`.
- O snapshot registra se a instância é um Cask, se estava pronto para coleta e se possuía um objeto retido antes da ação.
- O reset ocorre somente quando a chamada transforma um Cask pronto e com objeto retido em um Cask não pronto e sem objeto retido, preservando a condição da implementação original.
- Removidos os campos estáticos compartilhados do patch.
- A aplicação dos patches em `ModEntry` é protegida por sincronização, evita uma segunda aplicação e tenta reverter patches parcialmente aplicados quando ocorre uma falha.
- Os testes cobrem snapshots intercalados, independência entre máquinas, instâncias que não são Casks e a matriz completa das 16 combinações de estado anterior/posterior de prontidão e objeto retido.
- O tratamento de máquinas foi complementado para reconfigurar Bait Maker, Bait Maker Deluxe, Worm Bin, Deluxe Worm Bin e Wood Chipper nos momentos adequados do ciclo de processamento.

## Critérios de aceitação

- [x] Testes cobrem operações intercaladas em várias máquinas.
- [x] O estado de uma máquina não interfere no processamento de outra.
- [x] A transição de coleta considera conjuntamente prontidão e presença do objeto retido.
- [x] A aplicação dos patches é idempotente e registra falhas com contexto.
- [x] O comportamento foi validado manualmente no jogo após a implementação.
- [x] Casks respeitam o tempo de processamento configurado.
- [x] Worm Bins e Bait Makers atualizam o ciclo após a coleta.
- [x] Wood Chipper inicia com o tempo configurado após a inserção, inclusive no cenário de madeira de lei.

## Validação

A validação manual no jogo foi concluída. Os cenários de processamento e coleta foram verificados, incluindo Casks, Worm Bins, Bait Makers e Wood Chipper. Os Casks mantiveram o comportamento esperado e respeitaram o tempo configurado; os ajustes específicos das demais máquinas também foram verificados.

A spec está concluída. Melhorias futuras independentes, como a seleção entre tempo absoluto e percentual, permanecem documentadas em suas próprias especificações.
