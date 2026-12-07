# 007 - Configure Machine Speed: ciclo de vida do GMCM

**Prioridade:** P2  
**Área:** Configure Machine Speed  
**Status:** Implementada; validação manual pendente

## Contexto atual

O `ModEntry.Entry` registrava callbacks de integração com o Generic Mod Config Menu (GMCM) em dois eventos:

- `RenderedActiveMenu` chamava `GenericModConfigMenu.Register` a cada renderização de um menu ativo.
- `LocaleChanged` chamava o mesmo método novamente quando o idioma mudava.

Esse registro repetido era desnecessário e podia ocorrer diversas vezes durante uma sessão. O evento `GameLaunched` já era utilizado para carregar, normalizar e persistir `ModConfig`, sendo o ponto de inicialização apropriado para registrar a integração uma única vez.

A implementação de `Config/GenericModConfigMenu.cs` consulta a API opcional por `GetApi`, retorna sem erro quando o GMCM não está instalado e chama `Unregister` antes de registrar novamente as opções. Os callbacks existentes carregam a configuração, permitem redefini-la e persistem as alterações por `WriteConfig`.

## Objetivo

Registrar as opções do Configure Machine Speed no GMCM uma única vez durante a inicialização do jogo, sem depender da abertura de menus ou de alterações de idioma.

## Requisitos funcionais

1. Executar o registro do GMCM no evento `GameLaunched`.
2. No fluxo desse evento, carregar a configuração, executar `NormalizeMachineConfig` e persistir a configuração normalizada antes de disponibilizar as opções do GMCM.
3. Chamar `GenericModConfigMenu.Register` uma única vez por inicialização da instância do mod.
4. Remover as inscrições de registro do GMCM em `RenderedActiveMenu` e `LocaleChanged`.
5. Manter o comportamento opcional da dependência: se `spacechase0.GenericModConfigMenu` não estiver instalado ou sua API não estiver disponível, o mod deverá continuar carregando normalmente, sem exceções causadas pela integração.
6. Preservar os callbacks atuais de leitura, redefinição e gravação da configuração. As alterações feitas nas opções devem continuar sendo normalizadas e persistidas em `config.json` pelo fluxo já existente.
7. Não adicionar inscrições duplicadas em eventos nem introduzir estado global adicional para controlar o registro, se o próprio ciclo de vida de `GameLaunched` já garantir uma única execução por instância.

## Escopo e restrições

- Alterar somente o fluxo de inicialização/registro da integração com o GMCM.
- Não alterar o formato de `ModConfig`, as regras de normalização, os valores das opções, as traduções ou o comportamento de processamento das máquinas.
- Não substituir nem reimplementar a interface local `IGenericModConfigMenuApi`.
- Manter a chamada a `Unregister` dentro do método de registro, como proteção contra registros anteriores, sem utilizá-la como justificativa para registrar repetidamente em eventos de interface.
- Não tornar o GMCM uma dependência obrigatória.

## Critérios de aceitação

- [x] `GenericModConfigMenu.Register` é chamado somente no fluxo de `GameLaunched`, depois da normalização e persistência inicial da configuração.
- [x] Não existem mais inscrições de registro do GMCM em `RenderedActiveMenu` ou `LocaleChanged`.
- [ ] Abrir, fechar e reabrir menus não provoca novas chamadas de registro.
- [ ] Alterar o idioma durante a sessão não provoca novo registro e não impede o uso das opções já registradas.
- [ ] Com o GMCM instalado, as opções continuam disponíveis, permitindo redefinir e salvar a configuração.
- [ ] Sem o GMCM instalado, o mod inicia e mantém suas funcionalidades normalmente.
- [ ] A configuração normalizada e as alterações salvas pelo GMCM permanecem após reiniciar o jogo.

## Validação

### Automatizada

- [x] Inspecionar o fluxo de inicialização para confirmar que o registro está associado somente a `GameLaunched`, depois da normalização e persistência, e que `RenderedActiveMenu` e `LocaleChanged` não registram novamente o GMCM.
- [ ] Executar a suíte de testes existente do repositório.

### Manual no jogo

- [ ] Iniciar o jogo com o GMCM instalado e confirmar que as opções do Configure Machine Speed aparecem.
- [ ] Abrir e fechar diferentes menus repetidamente e confirmar que o registro não é repetido.
- [ ] Alterar o idioma e confirmar que as opções continuam funcionando sem novo registro.
- [ ] Alterar uma configuração, salvar, reiniciar o jogo e confirmar a persistência.
- [ ] Repetir a inicialização sem o GMCM instalado e confirmar que o mod funciona sem erros da integração.
