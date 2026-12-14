<!-- markdownlint-disable-file MD024 -->
# Changelog

## 1.3.5

- O atalho do AddMoney não é mais acionado enquanto houver um campo de entrada de texto ativo.
- O atalho também não é acionado enquanto qualquer menu estiver aberto, incluindo menus adicionados por outros mods.
- A tecla pressionada continua sendo recebida normalmente pelo campo de texto ou menu ativo.
- O atalho continua funcionando normalmente durante o jogo, quando não há menus abertos nem entrada de texto ativa.

### NexusMods

- The AddMoney hotkey is no longer triggered while a text input field is active.
- The hotkey is also disabled while any menu is open, including menus added by other mods.
- The pressed key is still passed through normally to the active text input or menu.
- The hotkey continues to work as expected during gameplay when no menu or text input is active.

## 1.3.4

### NexusMods

- Clarified that the default amount is 100,000 whole Gold.
- Decimal values in config.json have their fractional part discarded without rounding.
- Negative values in config.json are normalized to zero, logged, and saved.
- Values above the supported 32-bit integer range are clamped to 2,147,483,647, while preserving other valid settings.
- The Generic Mod Config Menu (GMCM) amount field accepts whole-number values from 0 to 2,147,483,647. Invalid input is converted to zero.
- When the wallet cannot hold the full requested amount, the mod adds the amount that fits and displays the actual amount added with an explanation of the wallet limit.
