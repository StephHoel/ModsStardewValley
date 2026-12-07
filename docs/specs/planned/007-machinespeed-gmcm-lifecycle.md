# 007 - Configure Machine Speed: ciclo de vida do GMCM

**Prioridade:** P2  
**Área:** Configure Machine Speed  
**Status:** Revisada; implementação pendente de adequação e validação manual

## Contexto

A integração com o Generic Mod Config Menu (GMCM) era registrada em três momentos:

- GameLaunched: inicialização do mod e normalização da configuração.
- LocaleChanged: atualização das opções quando o idioma do jogo mudava.
- RenderedActiveMenu: tentativa de garantir que a integração fosse registrada quando a interface estivesse sendo exibida.

O registro incondicional em RenderedActiveMenu é inadequado porque o evento ocorre repetidamente. Cada chamada a GenericModConfigMenu.Register executa Unregister e reconstrói as opções, gerando trabalho redundante e podendo interferir na interface.

Por outro lado, remover completamente LocaleChanged também é incorreto: as opções do mod incluem nomes de máquinas obtidos dos dados localizados do jogo e são ordenadas alfabeticamente por esses nomes. Ao trocar o idioma, os rótulos e a ordem precisam ser reconstruídos para refletir a localização atual.

O teste manual também identificou que os nomes das máquinas permanecem em inglês independentemente do idioma selecionado. Esse comportamento deve ser corrigido como parte desta spec. O nome salvo em MachineConfig.Name não pode prevalecer sobre o nome localizado obtido pelo ID da máquina.

## Objetivo

Manter a integração com o GMCM disponível durante toda a sessão, evitando registros redundantes e preservando a atualização dos nomes e da ordem alfabética das máquinas quando o idioma do jogo mudar.

## Requisitos funcionais

1. No evento GameLaunched, carregar a configuração, executar NormalizeMachineConfig, persistir a configuração normalizada e tentar registrar a integração com o GMCM.
2. O GMCM deve continuar sendo opcional. Se sua API não estiver disponível durante a tentativa inicial, o mod deve continuar funcionando normalmente.
3. RenderedActiveMenu pode ser mantido exclusivamente como mecanismo de recuperação da tentativa inicial: tentar registrar somente enquanto o registro ainda não tiver sido concluído. Depois de um registro bem-sucedido, renderizações subsequentes não podem chamar novamente GenericModConfigMenu.Register.
4. O método de registro deve informar se conseguiu obter a API e concluir o registro, para que o estado de registro reflita um sucesso real. A ausência da API não deve marcar o registro como concluído.
5. Em LocaleChanged, se o GMCM já estiver registrado, reconstruir suas opções uma única vez para atualizar os nomes localizados e a ordenação alfabética no idioma atual. A atualização deve usar Unregister antes de registrar novamente, evitando definições duplicadas.
6. Se o GMCM ainda não tiver sido registrado, LocaleChanged não deve marcar o registro como concluído nem impedir a tentativa de recuperação por RenderedActiveMenu.
7. Os nomes apresentados para as máquinas devem ser obtidos a partir do ID da máquina e dos dados localizados do jogo, usando Machines.GetTranslation(machine.Id). Um valor antigo ou persistido em MachineConfig.Name não pode substituir o nome localizado na interface do GMCM.
8. A lista de máquinas deve ser ordenada alfabeticamente pelo nome localizado no idioma atual sempre que as opções forem registradas ou reconstruídas após uma troca de idioma.
9. Preservar os callbacks de leitura, redefinição e gravação da configuração. As alterações feitas no GMCM devem continuar sendo normalizadas e persistidas em config.json.
10. O estado que controla se o GMCM foi registrado deve ser limitado à instância do mod. Não adicionar inscrições duplicadas nos eventos.
11. Preservar o comportamento de DayStarted e TimeChanged, sem alterar o processamento das máquinas.

## Regras para os eventos

| Evento | Comportamento esperado |
|---|---|
| GameLaunched | Normalizar e persistir a configuração; tentar registrar o GMCM. |
| RenderedActiveMenu | Servir apenas como fallback enquanto o registro não tiver sido concluído; nunca reconstruir opções a cada renderização após sucesso. |
| LocaleChanged | Reconstruir as opções se o GMCM já estiver registrado, atualizando rótulos e ordem no idioma atual. |
| DayStarted | Manter o comportamento atual de configuração das máquinas. |
| TimeChanged | Manter o comportamento atual de configuração das máquinas. |

## Escopo e restrições

- Ajustar o ciclo de vida do registro e a atualização da lista de máquinas exibida no GMCM.
- Corrigir a origem dos nomes apresentados no GMCM para que sejam sempre localizados pelo jogo.
- Não alterar o formato de ModConfig, as regras de normalização, os valores das opções ou o comportamento de processamento das máquinas.
- Não alterar a lógica de migração de configurações antigas baseada em nomes; MachineConfig.Name ainda pode ser necessário para compatibilidade e migração, mas não deve ser a fonte do rótulo exibido no GMCM.
- Não substituir nem reimplementar a interface local IGenericModConfigMenuApi.
- Não tornar o GMCM uma dependência obrigatória.
- Não registrar novamente a integração em cada renderização de menu.
- Não remover LocaleChanged enquanto a reconstrução das opções for necessária para atualizar localização e ordenação.

## Critérios de aceitação

- [ ] A configuração é carregada, normalizada e persistida antes do registro inicial do GMCM.
- [ ] O registro inicial é tentado em GameLaunched.
- [ ] Se a API não estiver disponível na tentativa inicial, o mod continua funcionando e pode tentar novamente pelo fallback de RenderedActiveMenu.
- [ ] Após o primeiro registro bem-sucedido, abrir, fechar ou renderizar menus não provoca novos registros.
- [ ] Alterar o idioma provoca uma única reconstrução das opções do GMCM, sem duplicar definições.
- [ ] Os nomes de todas as máquinas exibidas no GMCM correspondem ao idioma atual do jogo, e não a nomes antigos armazenados na configuração.
- [ ] A ordem alfabética das máquinas corresponde aos nomes localizados no idioma atual, inclusive após trocar o idioma durante a sessão.
- [ ] Redefinir, alterar e salvar opções continua funcionando e persiste os valores em config.json.
- [ ] Sem o GMCM instalado, o mod inicia e mantém suas funcionalidades normalmente.
- [ ] Os eventos DayStarted e TimeChanged mantêm o comportamento atual.

## Validação

### Automatizada

- [ ] Verificar que o registro inicial ocorre após normalização e persistência da configuração.
- [ ] Verificar que o fallback de RenderedActiveMenu só tenta registrar enquanto não houver registro bem-sucedido.
- [ ] Verificar que LocaleChanged reconstrói as opções somente quando o GMCM já estiver registrado.
- [ ] Verificar que os rótulos usam Machines.GetTranslation(machine.Id), sem fallback prioritário para MachineConfig.Name.
- [ ] Verificar que a ordenação utiliza os nomes localizados.
- [ ] Executar a suíte de testes existente do repositório.

### Manual no jogo

- [ ] Iniciar com o GMCM instalado e confirmar que as opções aparecem.
- [ ] Abrir e fechar menus repetidamente e confirmar que não há registros repetidos após o primeiro sucesso.
- [ ] Testar a recuperação quando a API não estiver disponível na tentativa inicial, confirmando que o primeiro menu renderizado permite concluir o registro.
- [ ] Conferir os nomes das máquinas em pelo menos dois idiomas suportados pelo jogo.
- [ ] Conferir a ordem alfabética em cada idioma.
- [ ] Trocar o idioma durante a sessão e confirmar que nomes e ordem são atualizados sem duplicação ou perda das configurações.
- [ ] Alterar uma configuração, salvar, reiniciar o jogo e confirmar a persistência.
- [ ] Repetir a inicialização sem o GMCM instalado e confirmar que o mod funciona sem erros da integração.
