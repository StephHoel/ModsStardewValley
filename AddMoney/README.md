# Add Money

Add Money lets you add gold to your Stardew Valley wallet by pressing a configurable key.

## Default behavior

- Activation key: `G`
- Amount per press: `100000` (100,000 whole gold)

## Configuration

You can edit `config.json` directly or use Generic Mod Config Menu (GMCM).

`GoldToAdd` is an integer setting. Decimal values in the JSON file are accepted for compatibility, but the fractional part is discarded toward zero, without rounding:

| Configured value | Loaded value |
| ---: | ---: |
| `123.99` | `123` |
| `123.50` | `123` |
| `-123.99` | `0` |
| `-0.99` | `0` |

Negative values in `config.json` are normalized to `0`, logged, and saved while other valid settings are preserved. Non-negative decimal values have their fractional part discarded toward zero. The GMCM field is restricted to `0` through `2147483647`. Values above `int.MaxValue` are clamped to `2147483647`; other valid settings, including the activation key, are preserved. Zero does not add gold.

The wallet balance is independently protected from exceeding `2147483647`. If the requested amount exceeds the remaining wallet capacity, the mod adds only the amount that fits and displays the actual amount added with a message explaining the wallet limit.

## Links

- [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/21016)
- [Source code](https://github.com/StephHoel/ModsStardewValley/tree/main/AddMoney)
