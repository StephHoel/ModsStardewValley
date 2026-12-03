# 018 - Configure Machine Speed: cobertura e ciclos especiais de máquinas

**Prioridade:** P1  
**Área:** Configure Machine Speed  
**Situação:** Planejada

## Contexto e evidências

Esta especificação consolida relatos publicados na página do [Configure Machine Speed SDV1.6 no Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/21005?tab=posts), incluindo comentários e a área de relatos de bugs.

- **Tappers (Seringueiras):** bug report aberto em 30/08/2026 na versão 2.1.3, com o título “Tappers seem to break with this mod”. É um problema atual e prioritário.
- **Seed Maker (Gerador de sementes):** comentário de 23/08/2026 relata que a configuração não altera o tempo observado, mesmo após testar valores diferentes, dormir até o dia seguinte e reiniciar o jogo.
- **Incubators (Chocadeiras):** comentário de 15/04/2026 aponta que Tappers e incubadoras deixaram de aparecer nas opções. A remoção foi intencional naquele momento para evitar oferecer configurações sem funcionamento confiável. O suporte deve ser reavaliado para Incubator, Ostrich Incubator e Slime Incubator, individualmente.
- **Cask (Barril de envelhecimento):** há relatos de que a configuração não reduz o envelhecimento ou não oferece granularidade suficiente para ajustar o tempo até Irídio. A versão 2.1.3 já recebeu correção de progressão por ciclo de tempo configurado; o trabalho deve verificar regressões e cenários ainda não cobertos, sem reimplementar cegamente a correção existente.
- **Máquinas com atualização diária:** comentários antigos relatam máquinas que só avançavam na mudança do dia, incluindo fundição de minérios. A documentação atual classifica Bee House, Coffee Maker, Crab Pot, Dehydrator, Deluxe Worm Bin, Incubator, Mushroom Log, Ostrich Incubator, Slime Incubator e Worm Bin como dependentes de atualização diária.
- **Desempenho geral:** há relato de lentidão/lag durante o uso do mod. A investigação deve verificar se a estratégia de atualização das máquinas provoca varreduras ou patches excessivos.

Relatos antigos de UpdateInterval sobrescrito, máquinas que não concluíam o ciclo e máquinas em interiores não encontradas pertencem a versões anteriores e foram tratados em atualizações posteriores. Devem ser usados como cenários de regressão, não como defeitos atuais presumidos. Reclamações sobre a remoção do modo percentual são tratadas separadamente pela Spec 016.

## Objetivos

- Corrigir ou delimitar com precisão o comportamento de Tappers.
- Restaurar suporte confiável ao Seed Maker.
- Reavaliar o suporte às três famílias de incubadoras sem comprometer a eclosão.
- Garantir que Casks respeitem o tempo configurado em todo o envelhecimento até Irídio.
- Classificar corretamente máquinas passivas e dependentes de atualização diária.
- Evitar regressões, duplicação de ciclos, perda de itens e custo desnecessário por atualização.
- Manter GMCM e documentação coerentes com o suporte efetivamente validado.

## Escopo de máquinas e investigação

| Máquina | Relato / risco | Investigação e resultado esperado |
| --- | --- | --- |
| Tapper | Bug aberto na versão 2.1.3; opção anteriormente ausente no GMCM | Inspecionar produção passiva, atualização diária, coleta e estado interno. Não assumir que alterar um temporizador resolve o ciclo. Definir se pode ser configurada com segurança. |
| Seed Maker | Configuração aparentemente ignorada; permanece no tempo vanilla | Reproduzir com diferentes tempos e entradas. Verificar quando o jogo inicializa/atualiza o temporizador e se usa fluxo diferente do padrão. |
| Incubator | Opção removida temporariamente; eclosão dependente de atualização diária | Verificar temporizador, progresso diário, conclusão e nascimento. Não duplicar nem antecipar incorretamente a eclosão. |
| Ostrich Incubator | Implementação potencialmente distinta | Validar separadamente o progresso do ovo, conclusão e nascimento. |
| Slime Incubator | Opção removida temporariamente; eclosão dependente de atualização diária | Validar progresso e criação do Slime, inclusive limites de ocupação e coleta. |
| Cask | Relatos de tempo não reduzido e granularidade insuficiente; correção parcial entregue em 2.1.3 | Verificar transições de qualidade, tempo restante, coleta, reinserção e Automate. Preservar progressão por ciclo e limite de Irídio. |
| Bee House | Produção passiva / atualização diária | Verificar produção e coleta; determinar se existe estado de tempo ajustável. |
| Coffee Maker | Produção vinculada à atualização diária | Verificar se é possível antecipar a produção sem duplicar o item diário. |
| Crab Pot | Produção passiva diária | Verificar isca, captura, coleta e reinício. Não alterar se não houver temporizador seguro. |
| Dehydrator | Ciclo com particularidades de atualização diária | Verificar inserção, processamento, coleta e múltiplos itens, se aplicável. |
| Deluxe Worm Bin / Worm Bin | Ciclo reiniciado após coleta e atualização diária | Confirmar aplicação no momento correto e ausência de ciclo duplicado. |
| Mushroom Log | Produção vinculada à atualização diária | Verificar progresso, quantidade/qualidade e coleta; não presumir temporizador padrão. |
| Furnace / máquinas de fundição | Relatos antigos de conclusão apenas na mudança do dia | Usar como regressão: a configuração deve ser aplicada durante o dia e não depender de dormir. |

A tabela é uma matriz de investigação, não uma declaração de que todas as máquinas apresentam defeito na versão atual. A implementação deve registrar quais foram reproduzidas, quais já funcionam e quais não podem ser suportadas sem alterar regras fundamentais do jogo.

## Requisitos funcionais

1. **Tapper**
   - Reproduzir o bug reportado na versão atual antes de alterar o comportamento.
   - Verificar a aplicação da configuração na produção, atualização diária e após a coleta.
   - Garantir que a árvore não produza itens em duplicidade, que o estado de produção não seja perdido e que a coleta continue funcional.
   - Se o ciclo não possuir temporizador compatível com o modelo atual, manter a máquina fora das opções configuráveis e documentar a limitação até existir implementação segura.

2. **Seed Maker**
   - Aplicar o tempo configurado no evento correto, inclusive quando o temporizador vanilla ainda não tiver sido inicializado.
   - Validar diferentes entradas e saídas, incluindo resultados aleatórios e múltiplas sementes quando aplicável.
   - Não alterar probabilidade, quantidade ou identidade dos resultados.

3. **Incubadoras**
   - Investigar cada tipo separadamente.
   - Não confundir o término do temporizador com a execução da eclosão, que pode depender de DayUpdate.
   - Não permitir eclosão duplicada, perda de ovo, criação incorreta ou conclusão antes das regras do jogo permitirem.
   - Só expor a configuração no GMCM quando o comportamento estiver implementado e validado.

4. **Casks**
   - Preservar a correção da versão 2.1.3 que avança uma etapa de qualidade por ciclo de tempo configurado.
   - Confirmar que cada ciclo utiliza o valor configurado e que o envelhecimento continua até Irídio.
   - Garantir que coleta, reinserção, troca do item armazenado e automação não prendam o Cask, reiniciem a contagem indevidamente ou executem DayUpdate em duplicidade.
   - Documentar limitações inerentes ao ciclo diário do jogo.

5. **Máquinas passivas e diárias**
   - Classificar cada máquina pelo mecanismo real: temporizador, DayUpdate, produção passiva, evento de coleta ou combinação.
   - Não simular temporizador onde o jogo não possui estado equivalente.
   - Quando não houver suporte seguro, manter a máquina fora da lista configurável e explicar a razão.

6. **Desempenho e compatibilidade**
   - Evitar varreduras completas de localidades/máquinas em cada atualização do relógio quando desnecessárias.
   - Reutilizar indexação e isolamento de patches existentes.
   - Evitar loops de atualização, processamento duplicado ou custo crescente sem necessidade.
   - Testar coexistência com Automate e outros mods que interagem com inserção/coleta, registrando limitações reproduzíveis.

7. **GMCM e configuração**
   - Exibir somente máquinas cujo comportamento esteja implementado e validado.
   - Manter IDs qualificados estáveis e não depender de nomes localizados.
   - Não alterar silenciosamente valores existentes.
   - Quando uma máquina não puder ser suportada, explicar a limitação em vez de oferecer opção inoperante.

## Requisitos técnicos

- Inspecionar MachineList, MachineConfigurator, MachineTimeRules, MachineCollectPatch, ObjectDropInPatch e patches específicos de Cask antes de introduzir novos patches.
- Reutilizar classificação e aplicação estabelecidas pelas Specs 009 e 010.
- Isolar lógica de cálculo/classificação em funções testáveis sem dependência das APIs do jogo sempre que possível.
- Manter .NET 6 e a estrutura centralizada em tests/ModsStardewValley.Tests.csproj.
- Evitar exceções como fluxo normal de controle.
- Adicionar logs úteis sem spam a cada tick.
- Não adicionar suporte a máquinas de mods externos por inferência de nome; IDs e parâmetros devem ser verificados.

## Testes automatizados

- [ ] Tapper: classificação, elegibilidade e aplicação no ponto correto do ciclo.
- [ ] Seed Maker: configuração aplicada antes/depois da inicialização do temporizador, conforme o ciclo real.
- [ ] Incubator, Ostrich Incubator e Slime Incubator: regras específicas sem eclosão duplicada.
- [ ] Cask: transições de qualidade, tempo por ciclo, interrupção segura e independência entre unidades.
- [ ] Máquinas diárias: não executar processamento duas vezes no mesmo dia.
- [ ] Máquinas passivas sem temporizador: não receber alteração artificial de tempo.
- [ ] Regressão de máquinas comuns: configuração aplicada sem depender da mudança do dia.
- [ ] Coleta e reinício do ciclo sem duplicação de saída.
- [ ] Automate: inserção/coleta sem perda, duplicação ou bloqueio.
- [ ] Ausência de varreduras/execuções redundantes nos caminhos que não precisam de atualização.
- [ ] Suíte consolidada e validações de CI.

## Validação manual no jogo

- [ ] Tapper em árvore, com tempo padrão e alterado; aguardar produção, coletar e aguardar novo ciclo.
- [ ] Seed Maker com diferentes entradas e configurações; comparar tempo real e resultado.
- [ ] Incubator com ovo comum, incluindo conclusão e eclosão.
- [ ] Ostrich Incubator com ovo de avestruz, incluindo conclusão e eclosão.
- [ ] Slime Incubator com ovo de Slime, incluindo conclusão e criação.
- [ ] Cask com produto de qualidade inicial, acompanhar estágios até Irídio e coletar/reinserir.
- [ ] Cask com Automate, confirmando que o fluxo não prende nem reinicia o envelhecimento.
- [ ] Bee House, Coffee Maker, Crab Pot, Dehydrator, Worm Bins e Mushroom Log, conforme classificação definida.
- [ ] Furnace e outras máquinas comuns durante o mesmo dia, sem depender de dormir.
- [ ] Conferir que as opções GMCM correspondem às máquinas efetivamente suportadas.
- [ ] Observar logs e desempenho com várias máquinas na fazenda, galpão, celeiro e adega.

## Critérios de aceitação

- [ ] Cada relato atual tem reprodução documentada ou conclusão técnica fundamentada de que não é causado pelo mod.
- [ ] Tapper e Seed Maker têm comportamento corrigido ou limitação explícita e coerente na interface/documentação.
- [ ] Cada incubadora é validada individualmente; nenhuma opção é exposta sem suporte funcional.
- [ ] Casks continuam envelhecendo corretamente até Irídio, inclusive com coleta/reinserção e Automate.
- [ ] Máquinas diárias/passivas são tratadas conforme seu mecanismo real, sem duplicação ou perda.
- [ ] Máquinas comuns mantêm processamento configurado sem depender da virada do dia.
- [ ] Não há regressão de desempenho perceptível nem execução redundante introduzida.
- [ ] Testes automatizados, build e validação manual no jogo foram concluídos.
- [ ] A descrição e a lista de máquinas suportadas no Nexus Mods refletem o resultado final.
