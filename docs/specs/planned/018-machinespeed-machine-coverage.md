# 018 - Configure Machine Speed: cobertura, cálculo de tempo e ciclos especiais

**Prioridade:** P1  
**Área:** Configure Machine Speed  
**Situação:** Planejada  
**Referências relacionadas:** Spec 016 (modos de configuração de tempo), Specs 009 e 010 (estado dos patches e regras de processamento), Specs 007 e 008 (GMCM e indexação/runtime)

## Contexto e evidências

Esta especificação consolida os relatos publicados na página do [Configure Machine Speed SDV1.6 no Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/21005?tab=posts), incluindo comentários e relatos de bugs. Ela reúne a investigação de cobertura de máquinas e os problemas de cálculo, persistência, ciclos diários e desempenho em um único plano de implementação.

Os relatos mais relevantes incluem:

- **Tapper:** bug report na versão 2.1.3; produção acelerada após recarregar a localidade; divergência entre GMCM exibindo 100 e arquivo contendo 30; produção horária ou múltipla no mesmo dia.
- **Seed Maker:** valores personalizados aparentemente ignorados; processamento continua em aproximadamente 20–30 minutos mesmo após dormir ou reiniciar.
- **Cask:** relato de vinho levando 56 dias mesmo com valor 100, com pedido de reduzir para aproximadamente 28 dias e afetar somente Casks. A versão 2.1.3 já recebeu uma correção de progressão por ciclo configurado; a implementação deve reproduzir o cenário na versão atual e preservar o que já funciona.
- **Bee House / Apiary:** produção excessiva, com relato de aproximadamente 250 méis por dia; comportamento descontínuo entre valores 200 e 190; valor 0 atingindo um mínimo observado de 10 minutos.
- **Wooden Bucket:** relato de duração de 56 dias enquanto outras máquinas respeitam a configuração. A origem e o ID ainda precisam ser identificados.
- **Incubators:** relatos anteriores de remoção das opções. O suporte deve ser reavaliado individualmente para Incubator, Ostrich Incubator e Slime Incubator.
- **Outras máquinas com atualização diária ou produção passiva:** Coffee Maker, Crab Pot, Dehydrator, Deluxe Worm Bin, Mushroom Log e Worm Bin, além de máquinas de fundição.
- **Configuração geral:** remoção do modo percentual, defaults excessivamente rápidos de 100 game ticks (1h40 no jogo), limite de 200 ticks no GMCM e dificuldade de configurar cada máquina individualmente.
- **Desempenho:** relato de lag significativo durante o uso do mod.

Os relatos são evidências para investigação, não confirmação automática de defeitos na versão atual. Problemas antigos de UpdateInterval sobrescrito, máquinas que não concluíam ciclos e máquinas em interiores não encontradas devem ser tratados como cenários de regressão quando aplicável. A implementação deve verificar o estado atual do código antes de alterar comportamentos já corrigidos.

## Objetivos

- Consolidar o comportamento dos modos absoluto e percentual, em alinhamento com a Spec 016.
- Preservar o tempo vanilla por padrão e permitir configuração individual por máquina.
- Garantir sincronização entre GMCM, configuração em memória, arquivo e runtime.
- Corrigir ou delimitar o suporte a Tappers, Seed Makers, Casks, Bee Houses e demais máquinas com ciclos especiais.
- Reavaliar incubadoras e máquinas passivas/diárias individualmente.
- Identificar corretamente máquinas externas, como o Wooden Bucket, antes de oferecer suporte.
- Impedir produção duplicada, ciclos acelerados indevidamente, perda de itens e regressões.
- Investigar e reduzir custo de execução e lag.
- Manter documentação e lista de máquinas suportadas coerentes com o comportamento validado.

## Matriz de máquinas e áreas de investigação

| Máquina / área | Relato ou risco | Investigação e resultado esperado |
| --- | --- | --- |
| Tapper | Produção acelerada/horária; GMCM 100 vs. arquivo 30; reload da localidade altera a cadência | Rastrear configuração, inicialização, produção, DayUpdate, coleta e reload. Impedir duplicação e manter estado/cadência estáveis. |
| Seed Maker | Tempo customizado aparentemente ignorado | Identificar o evento real de início e atualização do ciclo; aplicar configuração sem depender de dormir ou reiniciar. |
| Cask | 56 dias mesmo com valor 100; pedido de metade do tempo apenas para Casks | Validar tempo total até Irídio, modo percentual e modo absoluto; preservar progressão por estágio, coleta/reinserção e Automate. |
| Bee House / Apiary | Produção excessiva e saltos entre 200, 190 e 0 | Classificar mecanismo diário/passivo; respeitar cadência do jogo e garantir cálculo contínuo, sem executar DayUpdate repetidamente. |
| Wooden Bucket | Continua levando 56 dias | Identificar ID qualificado, mod de origem e mecanismo. Não inferir suporte pelo nome. |
| Incubator | Eclosão dependente de atualização diária; opção anteriormente removida | Validar temporizador, progresso diário, conclusão e nascimento, sem antecipar ou duplicar eclosão. |
| Ostrich Incubator | Implementação potencialmente distinta | Validar progresso do ovo, conclusão e nascimento separadamente. |
| Slime Incubator | Eclosão e criação de Slime dependentes de regras próprias | Validar progresso, ocupação, conclusão e criação sem duplicação. |
| Coffee Maker | Produção vinculada à atualização diária | Verificar se há estado de tempo configurável e se antecipar a produção é seguro. |
| Crab Pot | Produção passiva diária | Verificar isca, captura, coleta e reinício. Não simular temporizador inexistente. |
| Dehydrator | Ciclo com particularidades de atualização diária | Verificar inserção, processamento, coleta e processamento de múltiplos itens. |
| Deluxe Worm Bin / Worm Bin | Ciclo reiniciado após coleta e atualização diária | Confirmar aplicação no ponto correto e ausência de ciclo duplicado. |
| Mushroom Log | Produção vinculada à atualização diária | Verificar progresso, quantidade/qualidade e coleta; não presumir temporizador padrão. |
| Furnace / máquinas comuns | Relatos antigos de conclusão somente na virada do dia | Usar como regressão: máquinas com temporizador devem respeitar o tempo configurado durante o dia. |
| Todas as máquinas | Default de 100 ticks, limite GMCM 200 e necessidade de configurar máquina por máquina | Defaults devem preservar vanilla; limites e modos devem ser coerentes e documentados. |
| GMCM / configuração | Valor exibido diferente do arquivo/runtime | Manter valor, semântica e persistência sincronizados em todos os ciclos de vida. |
| Runtime | Relato de lag | Medir e reduzir varreduras, atualizações e operações redundantes. |

A matriz é um roteiro de investigação. A implementação deve registrar quais problemas foram reproduzidos, quais máquinas já funcionam e quais não podem ser suportadas com segurança. Não se deve expor no GMCM uma opção que aparenta funcionar, mas é ignorada pelo mecanismo real da máquina.

## Requisitos funcionais

### 1. Modos de tempo, cálculo e defaults

- Reutilizar os modos absoluto e percentual definidos na Spec 016. Não criar uma representação concorrente.
- No modo percentual, 100% mantém o tempo vanilla, 50% utiliza metade do tempo vanilla e 200% utiliza o dobro.
- O cálculo deve ser contínuo e monotônico. Pequenas alterações percentuais não podem causar saltos desproporcionais, como o relato de 200 para 190 no Apiary.
- O default deve preservar o tempo vanilla, sem impor 100 game ticks globalmente.
- O usuário deve poder alterar somente uma máquina, por exemplo Casks, sem modificar as demais.
- A conversão para unidades internas deve ocorrer de forma consistente, com arredondamento, precisão e limites documentados.
- Revisar o teto de 200 ticks do GMCM. Os limites devem comportar durações válidas e não truncar silenciosamente valores.
- Definir explicitamente o comportamento de zero e dos valores mínimos. Investigar o mínimo de 10 minutos relatado no Apiary; a interface deve informar qualquer normalização aplicada. Nunca permitir duração inválida ou divisão por zero.
- Preservar a semântica de configurações existentes. Não reinterpretar silenciosamente valores absolutos como percentuais durante migrações.

### 2. Persistência e sincronização GMCM

- O valor exibido no GMCM deve corresponder ao valor efetivo carregado pelo runtime.
- Alterações no GMCM devem atualizar memória e arquivo de configuração de forma consistente.
- Valores editados no arquivo devem ser carregados sem serem sobrescritos por defaults ou estado antigo em memória.
- Abrir, alterar, fechar e reabrir o GMCM não pode apresentar valores divergentes.
- Recarregar mapa/localidade, trocar de tela, dormir, salvar/carregar ou reiniciar o jogo não pode restaurar valores antigos nem alterar a cadência.
- Aplicar fallback determinístico para configurações ausentes/inválidas e registrar diagnóstico útil.
- Usar IDs qualificados como fonte de verdade, nunca nomes localizados.

### 3. Tapper

- Reproduzir os relatos na versão atual antes de alterar o comportamento.
- Investigar a divergência GMCM 100 vs. arquivo 30 e confirmar qual valor o runtime realmente utiliza.
- Verificar início do ciclo, atualização diária, produção, coleta e reinício após coleta.
- Recarregar mapa/localidade, sair e entrar na área, salvar/carregar ou dormir não pode acelerar o ciclo nem multiplicar a produção.
- Impedir que atualizações por tick/hora simulem vários dias de produção.
- Validar diferentes tipos de árvore e garantir ausência de duplicação ou perda de itens.
- Se o mecanismo não puder ser ajustado com segurança, manter a máquina fora das opções configuráveis e documentar a limitação.

### 4. Seed Maker

- Identificar o caminho real de inicialização e atualização do processamento.
- Aplicar o tempo configurado após inserção bem-sucedida, inclusive quando o temporizador vanilla ainda não tiver sido inicializado.
- Verificar se rotinas posteriores do jogo sobrescrevem o tempo aplicado.
- Validar diferentes entradas, resultados aleatórios e múltiplas sementes quando aplicável.
- Não alterar probabilidades, quantidade, identidade ou regras de geração.
- O tempo observado deve corresponder à configuração sem exigir dormir ou reiniciar.

### 5. Cask

- Reproduzir o relato na versão atual antes de concluir que a correção existente falhou.
- Garantir que a configuração afete o tempo total de envelhecimento até Irídio, não apenas um temporizador visual ou uma etapa isolada.
- No modo percentual, 50% deve resultar em aproximadamente metade do tempo vanilla total. O cenário de referência é vinho passando de 56 para aproximadamente 28 dias.
- No modo absoluto, respeitar a semântica definida na Spec 016 e documentar como o valor se aplica a cada estágio.
- A configuração deve ser independente das demais máquinas.
- Preservar a progressão de qualidade e impedir saltos, regressões ou envelhecimento duplicado.
- Coleta, reinserção, troca do item, save/load e Automate não podem reiniciar ou duplicar indevidamente o progresso.
- Confirmar o limite final em Irídio e impedir processamento adicional após o estado pronto para coleta.

### 6. Bee House / Apiary

- Confirmar tecnicamente o mecanismo real da máquina e classificá-la como diária/passiva quando aplicável.
- Não permitir múltiplas saídas durante o mesmo dia apenas porque o relógio avançou ou o patch foi executado várias vezes.
- Não chamar DayUpdate repetidamente para simular tempo menor.
- Respeitar os limites e a cadência definidos pelo jogo.
- Investigar separadamente os valores 200, 190 e 0, incluindo o mínimo observado de 10 minutos.
- Garantir que reload de mapa/localidade não reinicie o ciclo nem multiplique produção.
- Se não existir temporizador compatível com o modelo de configuração, documentar a limitação em vez de simular um ciclo artificial.

### 7. Wooden Bucket

- Identificar o objeto pelo ID qualificado e determinar se é vanilla, conteúdo de mod externo ou objeto com comportamento especial.
- Rastrear o ponto em que o tempo é iniciado e atualizado.
- Verificar se 56 dias é tempo vanilla legítimo, configuração ignorada ou ciclo baseado em DayUpdate.
- Não adicionar suporte a conteúdo externo com base apenas no nome. Confirmar ID, dependência e mecanismo.
- Se não houver suporte seguro, não exibir opção inoperante e documentar a limitação.

### 8. Incubadoras

- Investigar Incubator, Ostrich Incubator e Slime Incubator separadamente.
- Não confundir término de temporizador com execução da eclosão, que pode depender de DayUpdate.
- Não permitir eclosão duplicada, perda de ovo, criação incorreta ou conclusão antecipada.
- Só expor a configuração no GMCM quando o comportamento estiver implementado e validado.

### 9. Máquinas passivas e dependentes de atualização diária

- Classificar cada máquina pelo mecanismo real: temporizador, DayUpdate, produção passiva, evento de coleta ou combinação.
- Avaliar individualmente Bee House, Coffee Maker, Crab Pot, Dehydrator, Deluxe Worm Bin, Incubators, Mushroom Log e Worm Bin.
- Não simular temporizador onde o jogo não possui estado equivalente.
- Não executar processamento diário múltiplas vezes para acelerar máquinas.
- Quando não houver suporte seguro, manter a máquina fora da lista configurável e explicar a razão.
- Preservar as regras vanilla de entrada, saída, qualidade, quantidade, ocupação e coleta.

### 10. Desempenho e compatibilidade

- Medir o custo dos patches com muitas máquinas distribuídas em fazenda, galpão, celeiro e adega.
- Evitar varrer todas as máquinas a cada tick quando a configuração não exige atualização.
- Reutilizar indexação/cache existentes e invalidá-los somente em eventos relevantes.
- Evitar DayUpdate artificial, loops de atualização, processamento duplicado, serialização repetitiva e logs por tick.
- Registrar comparação reproduzível de desempenho antes/depois.
- Testar coexistência com Automate e outros mods que interagem com inserção/coleta, registrando limitações reproduzíveis.

## Requisitos técnicos

- Inspecionar MachineList, MachineConfigurator, MachineTimeRules, ModConfig, ConfigUtils, MachineCollectPatch, ObjectDropInPatch e patches específicos de Cask.
- Revisar o ciclo de vida do GMCM, persistência por máquina e indexação/runtime.
- Reutilizar os modos da Spec 016 e o isolamento/regras das Specs 009 e 010.
- Reutilizar ou coordenar com as Specs 007 e 008, evitando implementar novamente lifecycle de GMCM ou indexação já cobertos por elas.
- Centralizar cálculo absoluto/percentual e classificação em lógica pura testável sempre que possível.
- Usar IDs qualificados como fonte de verdade.
- Manter compatibilidade com .NET 6 e com tests/ModsStardewValley.Tests.csproj.
- Evitar exceções como fluxo normal de controle.
- Adicionar logs úteis sem spam.
- Não adicionar suporte a máquinas de mods externos por inferência de nome.

## Testes automatizados

- [ ] Percentual 0, mínimo, 50, 100, 190, 200 e máximo permitido.
- [ ] Monotonicidade: aumentar percentual nunca reduz o tempo resultante.
- [ ] Conversão percentual para máquinas com tempos vanilla muito diferentes.
- [ ] Modo absoluto preserva a semântica da Spec 016.
- [ ] Default preserva tempo vanilla e não impõe 100 ticks globalmente.
- [ ] Limites do GMCM não truncam ou reinterpretam valores válidos.
- [ ] GMCM, memória e valor serializado permanecem sincronizados.
- [ ] Configuração legada é migrada sem alteração semântica.
- [ ] Reload de localidade não altera configuração ou cadência.
- [ ] Tapper: classificação, aplicação no ciclo correto, coleta e ausência de produção duplicada.
- [ ] Seed Maker: configuração aplicada no ciclo correto e não sobrescrita pelo jogo.
- [ ] Cask: 50% reduz aproximadamente pela metade o prazo até Irídio; progressão, coleta, reinserção, save/load e Automate.
- [ ] Bee House: não ultrapassa a produção permitida pelo ciclo diário.
- [ ] Incubator, Ostrich Incubator e Slime Incubator: regras específicas sem eclosão/criação duplicada.
- [ ] Máquinas diárias: não executam processamento duas vezes no mesmo dia.
- [ ] Máquinas passivas sem temporizador não recebem alteração artificial de tempo.
- [ ] Wooden Bucket: classificação por ID e comportamento documentado.
- [ ] Regressão de máquinas comuns durante o dia, sem depender da virada do dia.
- [ ] Coleta e reinício do ciclo sem duplicação de saída.
- [ ] Automate: inserção/coleta sem perda, duplicação ou bloqueio.
- [ ] Ausência de varreduras e atualizações redundantes.
- [ ] Suíte consolidada, build e validações de CI.

## Validação manual no jogo

- [ ] Configurar somente Cask em 50%, acompanhar vinho do início até Irídio e comparar com a duração vanilla.
- [ ] Testar Cask em modo absoluto e percentual, incluindo coleta, reinserção, save/load e Automate.
- [ ] Configurar Seed Maker com diferentes valores e entradas; medir o tempo sem dormir entre testes.
- [ ] Configurar Bee House em 100, 200, 190 e 0; confirmar ausência de produção múltipla no mesmo dia.
- [ ] Configurar Tapper em diferentes valores; comparar GMCM, arquivo e comportamento real.
- [ ] Recarregar mapa/localidade com Tappers instalados e observar estabilidade da produção.
- [ ] Testar Incubator com ovo comum, Ostrich Incubator com ovo de avestruz e Slime Incubator com ovo de Slime.
- [ ] Validar Coffee Maker, Crab Pot, Dehydrator, Worm Bins e Mushroom Log conforme a classificação definida.
- [ ] Validar Wooden Bucket com o mod que o fornece, se aplicável.
- [ ] Testar Furnace e máquinas comuns durante o mesmo dia, sem depender de dormir.
- [ ] Salvar, fechar e reabrir o jogo; confirmar sincronização de GMCM, arquivo e runtime.
- [ ] Observar logs e desempenho com várias máquinas em diferentes localidades.
- [ ] Testar Automate nos fluxos suportados e verificar que nenhuma máquina produz em duplicidade.

## Critérios de aceitação

- [ ] Cada relato atual tem reprodução documentada ou conclusão técnica fundamentada.
- [ ] Modos absoluto e percentual seguem a Spec 016, com cálculo previsível e defaults vanilla.
- [ ] GMCM, configuração persistida e runtime nunca divergem silenciosamente.
- [ ] Tapper e Seed Maker têm comportamento corrigido ou limitação explícita e coerente.
- [ ] Casks respeitam a configuração até Irídio, inclusive com coleta/reinserção e Automate.
- [ ] Bee Houses e Tappers não produzem várias vezes por dia devido a atualizações artificiais.
- [ ] Cada incubadora é validada individualmente; nenhuma opção é exposta sem suporte funcional.
- [ ] Máquinas diárias/passivas são tratadas conforme o mecanismo real, sem duplicação ou perda.
- [ ] Wooden Bucket tem suporte comprovado ou limitação documentada.
- [ ] Máquinas comuns mantêm processamento configurado sem depender da virada do dia.
- [ ] Não há regressão de desempenho perceptível nem execução redundante introduzida.
- [ ] Testes automatizados, build e validação manual no jogo foram concluídos.
- [ ] A documentação e a descrição do Nexus Mods refletem os modos, defaults, máquinas suportadas e limitações finais.
