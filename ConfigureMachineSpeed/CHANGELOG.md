# Changelog

All notable changes to Configure Machine Speed are documented in this file.

## 2.1.9

### Fixed

- Register Generic Mod Config Menu options after the machine configuration has been normalized and persisted.
- Retry the optional GMCM registration through `RenderedActiveMenu` only until the API registration succeeds.
- Rebuild GMCM options after locale changes so machine labels and alphabetical ordering use the current game language.
- Resolve machine section labels directly from localized item data by machine ID instead of using the legacy name stored in the configuration.

### Changed

- Sort GMCM machine options by their current localized names without overwriting legacy machine names in the configuration.

### Tests

- Add regression tests for GMCM registration retries, locale refresh state, and localized machine ordering.

## 2.1.6

### Fixed

- Mark Casks already holding an iridium-quality item as ready for harvest, even when their previous aging state is stale.
- Ensure Cask aging progresses through silver and gold quality and stops only at iridium quality.
- Preserve independent Cask interaction state so collecting one Cask cannot interfere with another.
- Apply configured processing times immediately after output collection for Worm Bins, Deluxe Worm Bins, Bait Makers, and Bait Maker Deluxe.
- Initialize the Wood Chipper timer with its configured duration immediately after a successful item insertion, including when vanilla has not initialized the timer.
- Prevent integer overflow while normalizing extreme configured processing-time values.

### Changed

- Use qualified machine IDs as the source of truth for configuration, retaining legacy Name matching only for migration.
- Normalize duplicate machine entries and apply explicit machine exclusions before configured timing.
- Safely skip and report unresolved legacy machine names instead of applying ambiguous matches.
- Keep Cask aging separate from the regular machine-timer configuration path.
- Initialize processing timers at the correct lifecycle event: item insertion or output collection, depending on the machine.
- Keep special day-update-dependent machines excluded while allowing Worm Bins and Bait Makers to use their configured processing times.
- Make Harmony patch registration idempotent and improve recovery from partial patch failures.

### Tests

- Add regression coverage for Cask aging progression, harvest readiness, and independent interaction state.
- Cover machine classification, configured-time initialization, exclusion precedence, qualified IDs, legacy-name migration, and processing-time normalization.
- Validate minimum and maximum processing times, rounding to 10-minute increments, and extreme integer values.

### Nexus Mods release notes

- Fixed Cask aging progression through Silver and Gold quality, stopping only at Iridium.
- Fixed Casks containing an Iridium-quality item that were not marked ready for harvest.
- Fixed independent Cask state so collecting one Cask no longer affects another.
- Fixed Worm Bin and Deluxe Worm Bin timers to apply configured processing times immediately after collecting output.
- Fixed Bait Maker and Bait Maker Deluxe timers to apply configured processing times when a new cycle starts after collection.
- Fixed Wood Chipper timer initialization after inserting an item, including Hardwood, so the configured duration is applied immediately instead of retaining the vanilla timer.
- Improved machine configuration reliability by using qualified machine IDs and safely migrating legacy name-based settings.
- Improved exclusion handling so excluded machines cannot be affected by forced timer initialization.
- Improved processing-time normalization with a 10-minute minimum, 10-minute increments, configured upper bounds, and overflow protection.
- Improved Harmony patch registration to avoid duplicate patches and handle partial failures safely.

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
- Completed manual in-game validation of the Cask collection behavior and the affected machine-processing scenarios.
