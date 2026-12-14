# 019 - AutoWater: seleção dos alvos de irrigação automática

**Prioridade:** P2  
**Área:** AutoWater

## Contexto

Atualmente, quando o AutoWater está ativo, o evento `DayStarted` executa todas as rotinas de irrigação implementadas pelo mod: altera o estado do solo arado (`HoeDirt`), rega vasos internos (`IndoorPot`) e enche a tigela do animal de estimação (Pet Bowl), quando disponível.

O usuário não consegue escolher quais desses alvos devem ser processados. Esta especificação adiciona uma opção independente para cada alvo, permitindo personalizar a irrigação automática sem desativar o mod por completo.

## Objetivo

Adicionar três opções booleanas independentes à configuração do AutoWater, expostas no Generic Mod Config Menu (GMCM):

- Irrigar solo arado (`HoeDirt`);
- Irrigar vasos internos (`IndoorPot`);
- Encher a tigela do animal (Pet Bowl).

Cada opção controla exclusivamente sua rotina correspondente durante o evento `DayStarted`.

## Escopo

- Adicionar propriedades booleanas à configuração do AutoWater, uma para cada alvo.
- Definir as três opções como habilitadas por padrão, preservando o comportamento atual para instalações existentes e novas.
- Expor as três opções como checkboxes independentes no GMCM.
- Fazer com que o processamento em `DayStarted` respeite cada opção individualmente.
- Garantir que a configuração seja persistida e restaurada corretamente.
- Adicionar ou atualizar testes automatizados para cobrir os padrões e a seleção independente dos alvos.
- Atualizar a documentação pública e o changelog do AutoWater para explicar as opções.

## Requisitos funcionais

### 1. Configuração

A configuração deve conter três propriedades booleanas distintas. Os nomes finais podem seguir a convenção existente no código, mas devem deixar inequívoco qual alvo cada propriedade controla.

| Opção | Comportamento quando habilitada |
| --- | --- |
| Solo arado | Define como regado o estado dos objetos `HoeDirt` processados pelo AutoWater. |
| Vasos internos | Chama a rotina de irrigação dos objetos `IndoorPot` encontrados nas localidades processadas pelo mod. |
| Tigela do animal | Enche a Pet Bowl da fazenda quando ela existe. |

As três propriedades devem ter valor padrão `true`. Essa escolha é obrigatória para que configurações antigas, que não contenham as novas propriedades, mantenham o comportamento anterior após a atualização.

Desabilitar uma opção não deve modificar nem impedir o processamento dos outros alvos.

### 2. Generic Mod Config Menu

- Registrar três checkboxes separados, um para cada alvo.
- Cada checkbox deve ler e atualizar somente sua propriedade correspondente.
- Alterar uma opção não pode sobrescrever o valor das outras opções nem substituir configurações não relacionadas.
- O botão de redefinição do GMCM deve restaurar as três opções para seus padrões habilitados, além dos padrões já existentes.
- O salvamento do GMCM deve persistir as três opções em `config.json`.
- As alterações feitas no GMCM devem atualizar a configuração ativa usada pelo mod, seguindo o comportamento atual das opções existentes.

### 3. Evento DayStarted

- A rotina de solo arado só deve executar quando a opção correspondente estiver habilitada.
- A rotina de vasos internos só deve executar quando a opção correspondente estiver habilitada.
- A rotina da Pet Bowl só deve executar quando a opção correspondente estiver habilitada.
- O processamento continua condicionado ao mod estar globalmente ativo e ao jogador ser o anfitrião/jogador principal, como no comportamento atual.
- Uma opção desabilitada deve impedir somente sua rotina. Não deve impedir as demais.
- Se todas as três opções estiverem desabilitadas, o evento não deve executar nenhuma rotina de irrigação.
- A ausência de Pet Bowl continua sendo uma condição válida e não deve causar falha.
- Manter as proteções existentes para localidades duplicadas, referências nulas e falhas isoladas durante o processamento de localidades.

### 4. Compatibilidade e persistência

- Configurações existentes sem as três novas propriedades devem carregá-las como `true`, sem exigir migração manual ou exclusão do `config.json`.
- Valores explicitamente salvos como `false` devem continuar desabilitados após reiniciar o jogo.
- Valores alterados pelo GMCM devem permanecer consistentes entre a interface, a configuração em memória e o arquivo salvo.
- O atalho global atual continua habilitando ou desabilitando o AutoWater inteiro. Ele não deve alterar as três opções individuais.
- A configuração manual do arquivo deve seguir o mecanismo atual de leitura na inicialização do mod.

## Fora de escopo

- Alterar o momento da execução: a irrigação continua vinculada ao evento `DayStarted`.
- Alterar quais objetos ou localidades são considerados por cada rotina.
- Alterar a regra de execução exclusiva do anfitrião/jogador principal.
- Alterar a tecla de alternância global ou seu comportamento.
- Adicionar opções para outros tipos de plantas, máquinas ou objetos.
- Modificar requisitos mínimos de Stardew Valley ou SMAPI.
- Reestruturar o sistema de configuração além do necessário para suportar as três opções.
- Alterar outros mods.

## Testes e validação

### Testes automatizados

- Confirmar que as três propriedades têm padrão `true`.
- Confirmar que uma configuração antiga, sem as novas propriedades, mantém as três rotinas habilitadas.
- Confirmar que cada opção pode ser desabilitada independentemente das outras.
- Confirmar que desabilitar solo arado não impede vasos internos nem Pet Bowl.
- Confirmar que desabilitar vasos internos não impede solo arado nem Pet Bowl.
- Confirmar que desabilitar Pet Bowl não impede solo arado nem vasos internos.
- Confirmar que as três opções desabilitadas não executam nenhuma rotina.
- Confirmar que a alternância global do mod continua independente das opções individuais.
- Cobrir o salvamento e a restauração dos valores, conforme a infraestrutura de testes disponível.

### Validação manual

- Abrir o GMCM e verificar a presença das três checkboxes, com rótulos claros.
- Desmarcar cada opção individualmente e confirmar que somente o alvo correspondente deixa de ser processado no próximo `DayStarted`.
- Confirmar que os outros dois alvos continuam funcionando em cada cenário.
- Desmarcar as três opções e confirmar que nenhum alvo é processado.
- Salvar, fechar e reabrir o GMCM para confirmar a persistência.
- Reiniciar o jogo e confirmar que os valores continuam salvos.
- Testar uma configuração anterior sem as novas propriedades e confirmar que os três alvos continuam habilitados.
- Confirmar que redefinir as opções no GMCM restaura os três checkboxes para habilitado.
- Confirmar que o atalho global continua ativando e desativando o mod sem alterar as seleções individuais.

## Critérios de aceitação

- [ ] Existem três opções independentes, uma para cada alvo de irrigação.
- [ ] As três opções são exibidas como checkboxes no GMCM.
- [ ] Todas as opções são habilitadas por padrão, inclusive ao carregar configurações antigas.
- [ ] Cada checkbox controla somente sua rotina durante `DayStarted`.
- [ ] O estado global do AutoWater e a regra de anfitrião continuam funcionando como antes.
- [ ] Os valores são salvos e restaurados corretamente.
- [ ] Os testes automatizados relevantes passam.
- [ ] A validação manual confirma os cenários individuais, combinados e de compatibilidade.
- [ ] A descrição e o changelog do AutoWater documentam as novas opções.
