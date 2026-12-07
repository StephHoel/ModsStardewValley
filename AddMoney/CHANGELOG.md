# Changelog

## 1.3.4

- Clarified that the default amount is 100,000 whole Gold.
- Decimal values in `config.json` have their fractional part discarded without rounding.
- Negative values in `config.json` are normalized to zero, logged, and saved.
- Values above the supported 32-bit integer range are clamped to 2,147,483,647, while preserving other valid settings.
- The Generic Mod Config Menu (GMCM) amount field accepts whole-number values from 0 to 2,147,483,647. Invalid input is converted to zero.
- When the wallet cannot hold the full requested amount, the mod adds the amount that fits and displays the actual amount added with an explanation of the wallet limit.

### Nexus Mods copy

```text
- Clarified that the default amount is 100,000 whole Gold.
- Decimal values in config.json have their fractional part discarded without rounding.
- Negative values in config.json are normalized to zero, logged, and saved.
- Values above the supported 32-bit integer range are clamped to 2,147,483,647, while preserving other valid settings.
- The GMCM amount field accepts whole-number values from 0 to 2,147,483,647. Invalid input is converted to zero.
- When the wallet cannot hold the full requested amount, the mod adds the amount that fits and displays the actual amount added with an explanation of the wallet limit.
```
