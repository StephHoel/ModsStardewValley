# Changelog

All notable changes to Configure Machine Speed are documented in this file.

## [Unreleased]

### Changed
- Replaced the Cask collection patch's object-reference snapshot with an immutable, per-invocation state snapshot containing only the values required to detect a completed collection transition.
- Made Harmony patch registration thread-safe and idempotent.
- Added rollback of partially applied patches when Harmony registration fails, with mod-specific success and failure logs.

### Tests
- Added isolated unit tests for interleaved Cask calls, independent machine state, non-Cask calls, and collection transition preconditions.
- In-game integration checks are still required to verify Cask collection behavior and compatibility with other Harmony patches under the supported Stardew Valley and SMAPI versions.
