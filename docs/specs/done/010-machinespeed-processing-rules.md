# 010 - Configure Machine Speed: regras de processamento

**Prioridade:** P1  
**Área:** Configure Machine Speed  
**Situação:** Concluída e validada manualmente no jogo

## Contexto

O comportamento de processamento envolve `MachineConfigurator`, `MachineList`, exclusões, tratamentos especiais, máquinas que iniciam um novo ciclo ao coletar a saída e máquinas que só inicializam o temporizador depois da ação de inserção. Esses fluxos precisavam de regras explícitas e verificação durante a execução do jogo.

## Requisitos e implementação

- [x] Documentar a fonte de verdade da velocidade das máquinas e a precedência das regras de configuração.
- [x] Definir exclusões e tratamentos especiais para chocadeiras, Cristalários, Casks e máquinas com atualização diária.
- [x] Aplicar a configuração no evento correto: inserção de item ou coleta de saída, conforme o ciclo da máquina.
- [x] Tratar máquinas cujo temporizador vanilla ainda não foi inicializado no postfix da inserção, sem aguardar o próximo evento `TimeChanged`.
- [x] Limitar loops e garantir sua terminação sem interromper progressões válidas.
- [x] Utilizar IDs qualificados e estáveis para os itens, mantendo migração/fallback seguro para nomes legados ou localizados.
- [x] Garantir que o processamento diário não seja executado duas vezes nem viole as regras de progressão do jogo.

## Alterações entregues

- IDs qualificados passaram a ser a fonte de verdade da configuração. O campo legado `Name` é utilizado apenas para migrar configurações antigas; nomes não resolvidos são ignorados com registro no log.
- Entradas duplicadas são normalizadas, e exclusões explícitas são aplicadas antes de qualquer configuração de tempo.
- A identificação do Cristalário usa o ID qualificado `(BC)21`, sem depender de `BaseName` ou do idioma do jogo.
- Worm Bin `(BC)154` e Deluxe Worm Bin `(BC)DeluxeWormBin` são configurados após a coleta, quando começa o próximo ciclo, e não são indevidamente excluídos por sua classificação de atualização diária.
- Bait Maker e Bait Maker Deluxe também recebem o tempo configurado após a coleta da saída, pois não iniciam o ciclo por inserção de itens.
- Wood Chipper `(BC)211` recebe o tempo configurado imediatamente após uma inserção bem-sucedida, inclusive quando o jogo ainda não inicializou o temporizador vanilla. A inicialização forçada respeita as exclusões.
- O envelhecimento dos Casks continua através das qualidades Prata e Ouro e só é interrompido em Irídio. O processamento é limitado a 100 chamadas de `DayUpdate` por execução e interrompe se o item armazenado mudar.
- Marcadores legados de interrupção são removidos de itens abaixo de Irídio para permitir que saves existentes continuem envelhecendo. Casks que já contêm um item Irídio são marcados como prontos para coleta mesmo quando o estado anterior estava desatualizado.
- O estado de cada interação com Cask é isolado, evitando interferência entre barris diferentes.
- O registro de patches Harmony é idempotente e possui recuperação segura em caso de falha parcial.
- A normalização dos tempos foi extraída para lógica testável sem dependências do jogo, com proteção contra overflow, arredondamento em múltiplos de 10 e respeito aos limites configurados.

## Testes automatizados

- [x] Classificação de Worm Bin, Deluxe Worm Bin, Bait Maker, Bait Maker Deluxe e Wood Chipper.
- [x] Verificação de que Worm Bins e Bait Makers permanecem elegíveis à configuração e de que exclusões especiais continuam prevalecendo.
- [x] Identificação de máquinas por IDs qualificados, sem dependência de nomes localizados.
- [x] Progressão de envelhecimento dos Casks, prontidão em Irídio e independência de estado entre interações.
- [x] Normalização, arredondamento, limites mínimo/máximo e proteção contra overflow.
- [x] Execução da suíte automatizada do repositório e validações de CI.

> A suíte automatizada cobre as regras puras e os estados extraídos para teste. Ela não compila o assembly do mod, que depende das referências do jogo/SMAPI; a compilação e os cenários de execução foram validados separadamente no ambiente Stardew Valley.

## Validação manual no jogo

- [x] Worm Bin: atualização imediata do tempo após coletar a saída.
- [x] Deluxe Worm Bin: atualização imediata do tempo após coletar a saída.
- [x] Bait Maker e Bait Maker Deluxe: atualização imediata após a coleta.
- [x] Wood Chipper: temporizador inicia com o tempo configurado após inserir madeira de lei, sem exibir o tempo vanilla de 3 horas nem adicionar um ciclo extra.
- [x] Casks: progressão correta entre Prata, Ouro e Irídio, respeitando o tempo configurado.
- [x] Cask que já contém item Irídio: fica pronto para coleta.
- [x] Casks diferentes mantêm estados independentes.
- [x] Automate: inserção e coleta automáticas não duplicam nem interrompem o processamento.
- [x] Configuração: tempo mínimo de 10 minutos, arredondamento em múltiplos de 10, limite superior, ID qualificado, migração de nomes legados, tratamento de nomes inválidos e precedência de exclusões.
- [x] SMAPI: sem erros de carregamento, exceções durante processamento, erros Harmony ou erros inesperados do Automate.

A especificação está concluída. Melhorias independentes de configuração de tempo permanecem documentadas em suas próprias specs.
