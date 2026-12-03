# 010 - Configure Machine Speed: regras de processamento

**Prioridade:** P1  
**Área:** Configure Machine Speed

## Contexto

O comportamento de processamento envolve `MachineConfigurator`, `MachineList`, exclusões, tratamentos especiais, máquinas que iniciam um novo ciclo ao coletar a saída e máquinas que só inicializam o temporizador depois da ação de inserção. Esses fluxos precisam de regras explícitas e verificação durante a execução do jogo.

## Requisitos

- Documentar a fonte de verdade da velocidade das máquinas e a precedência das regras de configuração.
- Definir exclusões e tratamentos especiais para chocadeiras, Cristalários, barris de envelhecimento e máquinas com atualização diária.
- Aplicar a configuração no evento correto: inserção de item ou coleta de saída, conforme o ciclo da máquina.
- Tratar máquinas cujo temporizador vanilla ainda não foi inicializado no postfix da inserção, sem aguardar o próximo evento `TimeChanged`.
- Limitar loops e garantir sua terminação sem interromper progressões válidas.
- Utilizar IDs qualificados e estáveis para os itens; oferecer migração ou fallback seguro para nomes legados ou localizados.
- Garantir que o processamento diário não seja executado duas vezes nem viole as regras de progressão do jogo.

## Correções aplicadas na PR 28

- Bait Maker, Bait Maker Deluxe e Deluxe Bait Maker são reconfigurados após a coleta da saída, pois iniciam o próximo ciclo pelo gatilho de coleta, não por inserção de itens.
- Worm Bin `(BC)154` e Deluxe Worm Bin `(BC)DeluxeWormBin` também são tratados no evento de coleta. Embora façam parte do grupo de máquinas com atualização diária, deixam de ser excluídos da configuração de tempo.
- O Wood Chipper `(BC)211` recebe o tempo configurado imediatamente após a inserção bem-sucedida, inclusive quando o temporizador vanilla ainda está zerado. Nesse caso, o CMS inicializa o timer com o valor configurado em vez de esperar o próximo `TimeChanged`.
- Os Casks foram validados manualmente pelo usuário e estão respeitando o tempo estipulado. Nenhuma alteração adicional na lógica de Casks foi feita nesta rodada.

## Testes automatizados

- Cobertura dos IDs de Worm Bin, Deluxe Worm Bin, Bait Maker e suas variantes no classificador de máquinas que reiniciam o ciclo após coleta.
- Confirmação de que os dois Worm Bins e os Bait Makers não são excluídos da configuração.
- Confirmação de que o Wood Chipper não é classificado como máquina excluída.

## Validação manual

- [ ] Worm Bin: confirmar atualização imediata do tempo após coletar a saída.
- [ ] Deluxe Worm Bin: confirmar atualização imediata do tempo após coletar a saída.
- [ ] Bait Maker e Bait Maker Deluxe: confirmar atualização imediata após cada coleta.
- [ ] Wood Chipper: inserir madeira de lei com configuração de 10 minutos e confirmar que o timer já começa em 10 minutos, sem exibir 3 horas nem somar um ciclo adicional.
- [x] Casks: usuário confirmou que o envelhecimento respeita o tempo estipulado.
- [ ] Repetir os cenários com Automate instalado e confirmar que coleta automática e inserção automática não duplicam nem interrompem o processamento.
