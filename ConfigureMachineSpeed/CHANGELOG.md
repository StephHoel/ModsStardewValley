# Changelog

All notable changes to Configure Machine Speed are documented in this file.

## 2.1.5

### Fixed

- Reconfigure Worm Bin and Deluxe Worm Bin immediately after output collection, including their next processing cycle.
- Keep Worm Bins eligible for configured timing despite their special day-update classification.
- Initialize the Wood Chipper timer with the configured duration immediately after a successful drop-in when vanilla has not initialized its timer yet.

### Tests

- Added regression coverage for Worm Bin, Deluxe Worm Bin, Bait Maker, Bait Maker Deluxe, and Wood Chipper machine classification.
- Corrected the stale test expectation that incorrectly classified the Wood Chipper as excluded.

## 2.1.4

### Changed

- Replaced the Cask collection patch's shared static state with an immutable snapshot scoped to each Harmony invocation through `__state`.
- Preserved the original collection transition by checking both readiness and held-object presence before and after the action.
- Made Harmony patch registration synchronized and idempotent.
- Added rollback of partially applied patches when Harmony registration fails, with mod-specific success and failure logs.
- Reconfigured Bait Maker and Bait Maker Deluxe immediately after output collection, when their next cycle starts.
- Applied machine timing immediately after successful item drop-in even when the machine has not populated `heldObject` yet, fixing the Wood Chipper's delayed adjustment.
- Kept Casks aging through silver and gold quality, stopping only at iridium quality.
- Cleared the previous stop-aging flag on lower-quality Casks so existing saves can resume aging after upgrading.

### Tests

- Added isolated unit tests for interleaved Cask calls, independent machine state, and non-Cask calls.
- Covered all 16 combinations of the previous and current Cask readiness and held-object states.
- Added regression coverage confirming Bait Maker is configurable while existing special-machine exclusions remain excluded.
- In-game integration checks remain required to verify Cask collection behavior and compatibility with other Harmony patches under the supported Stardew Valley and SMAPI versions.
