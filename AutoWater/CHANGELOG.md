<!-- markdownlint-disable-file MD024 -->
# Changelog

> **Nota histórica:** O histórico disponível no repositório documenta alterações detalhadas até a versão 1.4.5. Existe um arquivo de release 1.4.7, mas não há notas de versão verificáveis para 1.4.6–1.4.8. Essas entradas foram omitidas em vez de reconstruídas.

## Versão 1.4.5

- A irrigação automática passou a incluir interiores de construções retornados pelo helper compartilhado de localidades.
- A mesma instância de localidade deixou de ser processada mais de uma vez.
- Referências nulas de localidades passaram a ser ignoradas, e falhas ao irrigar vasos ou solo arado passaram a ser isoladas para permitir o processamento das demais localidades.

### NexusMods

- Extended automatic watering to building interiors returned by the shared location helper.
- Prevented the same location instance from being processed more than once.
- Skipped null location references and isolated garden pot and hoed dirt watering failures so remaining locations can still be processed.

## Versão 1.4.4

- Corrigidos os callbacks de redefinição e salvamento do GMCM para sempre utilizar a instância atual da configuração.
- Os valores padrão passaram a ser persistidos imediatamente após a redefinição, mantendo o comportamento em execução sincronizado com o GMCM.
- Corrigido o tratamento da tecla de alternância para alterar o estado ativo apenas uma vez por pressionamento.

### NexusMods

- Fixed GMCM reset and save callbacks to always use the current configuration instance.
- Persisted reset defaults immediately and kept runtime behavior synchronized with GMCM.
- Fixed the toggle key handler to change the active state only once per key press.

## Versão 1.4.3

- Corrigida a tecla configurada para habilitar e desabilitar corretamente o AutoWater.
- O estado da tecla de alternância passou a permanecer sincronizado com o GMCM e com a configuração salva.
- A alternância acidental passou a ser bloqueada durante eventos, menus, chat, campos de texto e ao jogar como participante que não é o anfitrião.
- Adicionado feedback localizado ao habilitar ou desabilitar o AutoWater.

### NexusMods

- Fixed the configured toggle key so it correctly enables and disables AutoWater.
- Kept the toggle state synchronized with GMCM and saved configuration.
- Prevented accidental toggles while using menus, chat, text fields, events, or playing as a multiplayer farmhand.
- Added localized feedback when AutoWater is enabled or disabled.

## Versão 1.4.2

- Adicionada uma tecla configurável para alternar o AutoWater entre ativo e inativo durante o jogo.
- Adicionado suporte de configuração pelo Generic Mod Config Menu (GMCM).
- A alternância permite ativar ou desativar a irrigação automática sem reiniciar o jogo.

### NexusMods

- Added a configurable hotkey to enable or disable AutoWater during gameplay.
- Added configuration support via GMCM (Generic Mod Config Menu).
- Allows auto watering to be enabled or disabled without restarting the game.
