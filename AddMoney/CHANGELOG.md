# Changelog

## 1.3.4
- Clarified that the default amount is 100,000 whole gold.
- Decimal values in `config.json` now have their fractional part discarded without rounding.
- Values above the supported 32-bit integer range are clamped to `int.MaxValue`, preserving other valid settings.
- Negative values in `config.json` are normalized to zero, logged, and saved.
- The GMCM amount field now accepts values from zero through `int.MaxValue`.
- Partial additions now report the actual amount added and explain when the wallet limit prevents adding the full requested amount.
