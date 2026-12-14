[b]Add Money[/b]

Press the configured key to add [b]100,000 whole gold[/b] to your wallet by default. The default activation key is [b]G[/b].

Change the amount and activation key in `config.json`, or use Generic Mod Config Menu (GMCM).

The hotkey does not trigger while a menu or text input field is active. The pressed key is still received normally by the active menu or text field.

[b]Amount rules[/b]
[list]
[*]Only whole-number gold amounts are supported. Decimal values are never rounded.
[*]If `GoldToAdd` is decimal in `config.json`, its fractional part is discarded. For example, `123.99` is loaded as `123`.
[*]Negative values in `config.json` are normalized to `0`, logged, and saved.
[*]The GMCM amount field accepts whole numbers from `0` to `2,147,483,647`. Invalid text, decimal values, negative values, and numbers outside this range are converted to `0`.
[*]If the configured number is greater than `2,147,483,647` in `config.json`, it is clamped to `2,147,483,647`, preserving other valid settings.
[*]The wallet balance never exceeds the game's supported integer limit of `2,147,483,647`. If the requested amount exceeds the remaining capacity, only the amount that fits is added, and an in-game message reports the actual amount added and explains the wallet limitation.
[/list]

[size=4][url=https://github.com/StephHoel/ModsStardewValley/tree/main/AddMoney]Source Code[/url]

For new translations, open an issue or submit a pull request on GitHub. Thanks![/size]
