# Changelog

All notable changes to Configure Machine Speed are documented in this file.

## 2.1.16

### Performance

- Keep one active configuration instance in memory and reuse it in machine events and Harmony patches instead of rereading the JSON file for each operation.
- Synchronize GMCM edits, reset, normalization, and save with the active in-memory configuration.
- Add verbose diagnostics for active-config access, instance identity, fingerprints, cache replacement, disk reads/writes, GMCM lifecycle, and normalization.

### Compatibility

- External edits to the configuration file are loaded on the next game launch; live external-file watching is not introduced.


All notable changes to Configure Machine Speed are documented in this file.

## 2.1.15

### Fixed

- Register Generic Mod Config Menu options on the update tick after the game finishes changing language, so machine names and ordering use the new locale.

## 2.1.14

### Diagnostics

- Keep configuration reload, mutation, reset, normalization, and save diagnostics with elapsed times and content fingerprints.
- Remove machine traversal, lookup, dictionary-build, and per-machine configuration performance logs.

## 2.1.13

### Fixed

- Register Generic Mod Config Menu options after game launch instead of on every active-menu render.
- Re-register the options when the game language changes.

## 2.1.12

### Diagnostics

- Record configuration read identity and a content fingerprint to distinguish new instances from actual configuration changes.
- Trace GMCM edits and configuration writes without changing the existing read or write frequency.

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

- Fixed Cask aging progression through Silver and Gold, stopping only at Iridium.
- Fixed Casks containing an Iridium-quality item that were not marked ready for harvest.
- Fixed independent Cask state so collecting one Cask no longer affects another.
- Fixed Worm Bin and Deluxe Worm Bin timers to apply configured processing times immediately after collecting output.
- Fixed Bait Maker and Bait Maker Deluxe timers to apply configured processing times when a new cycle starts after collection.
- Fixed Wood Chipper timer initialization after inserting an item, including Hardwood, so the configured duration is applied immediately instead of retaining the vanilla timer.
- Improved machine configuration reliability by using qualified machine IDs and safely migrating legacy name-based settings.
- Improved exclusion handling so excluded machines cannot be affected by forced timer initialization.
- Improved processing-time normalization with a 10-minute minimum, 10-minute increments, configured upper bounds, and overflow protection.
- Improved Harmony patch registration to avoid duplicate patches and handle partial patch failures safely.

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
