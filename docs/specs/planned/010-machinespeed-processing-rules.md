# 010 - Configure Machine Speed: regras de processamento

**Prioridade:** P1  
**Área:** Configure Machine Speed

## Contexto

O comportamento de processamento envolve `MachineConfigurator`, `MachineList`, exclusões, `DayUpdate`, chocadeiras, Cristalários e barris de envelhecimento (Casks). `ProcessCask` pode chamar `DayUpdate` repetidamente até que a qualidade mude, com um limite relatado de 100 iterações. Esses fluxos precisam de regras explícitas e verificação durante a execução do jogo.

## Requisitos

- Documentar a fonte de verdade da velocidade das máquinas e a precedência das regras de configuração.
- Definir exclusões e tratamentos especiais para chocadeiras, Cristalários e barris de envelhecimento.
- Limitar os loops e garantir sua terminação sem interromper progressões válidas.
- Utilizar IDs qualificados e estáveis para os itens; oferecer migração ou fallback seguro para nomes legados ou localizados.
- Garantir que o processamento diário não seja executado duas vezes nem viole as regras de progressão do jogo.

## Critérios de aceitação

- Cada categoria de máquina especial possui comportamento esperado documentado e testado.
- Casos extremos e término dos loops são cobertos por testes.
- Testes durante a execução confirmam que não há produtos duplicados, etapas ignoradas ou corrupção dos arquivos de salvamento.

## Correções aplicadas na PR 28

- O Bait Maker (`(BC)BaitMaker`) deixou de fazer parte das exclusões. A configuração de tempo agora é aplicada no fluxo de inserção de itens, inclusive quando um novo ciclo começa após a coleta.
- A progressão dos Casks não deve mais ser interrompida na primeira mudança de qualidade. A lógica continua avançando pelas etapas prata e ouro e só marca o barril como pronto ao atingir irídio.
- A flag de interrupção gravada por versões anteriores é removida quando o item ainda não atingiu irídio, permitindo que barris existentes retomem o envelhecimento após a atualização.
- Foram adicionados testes unitários para a exclusão do Bait Maker e para a condição de qualidade máxima do Cask.

### Validação manual pendente

- [ ] Confirmar no jogo que Bait Maker aplica o tempo configurado a iscas comuns e Iscas de Luxo, inclusive após coletar e inserir novos itens.
- [ ] Confirmar que Casks continuam de prata para ouro e de ouro para irídio no intervalo configurado.
- [ ] Repetir os cenários com Automate instalado e confirmar que coleta automática e inserção automática não interrompem nem duplicam o processamento.
- [ ] Confirmar que Casks já existentes, que tenham recebido a flag antiga de interrupção, retomam o envelhecimento.
- [ ] Investigar o relato de perda de item ao tentar retirá-lo antes do fim do processamento. O cenário ainda precisa identificar a máquina, o item inserido e a interação exata.
