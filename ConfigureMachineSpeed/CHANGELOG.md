# Changelog

All notable changes to Configure Machine Speed are documented in this file.

## 2.1.4

### Changed

- Replaced the Cask collection patch's shared static state with an immutable snapshot scoped to each Harmony invocation through `__state`.
- Preserved the original collection transition by checking both readiness and held-object presence before and after the action.
- Made Harmony patch registration synchronized and idempotent.
- Added rollback of partially applied patches when Harmony registration fails, with mod-specific success and failure logs.
- Enabled Bait Maker in machine-time configuration so its configured processing time is applied when items are inserted.
- Kept Casks aging through silver and gold quality, stopping only at iridium quality.
- Cleared the previous stop-aging flag on lower-quality Casks so existing saves can resume aging after upgrading.

### Tests

- Added isolated unit tests for interleaved Cask calls, independent machine state, and non-Cask calls.
- Covered all 16 combinations of the previous and current Cask readiness and held-object states.
- Added regression coverage confirming Bait Maker is configurable while existing special-machine exclusions remain excluded.
- In-game integration checks remain required to verify Cask collection behavior and compatibility with other Harmony patches under the supported Stardew Valley and SMAPI versions.
