# Changelog

Repository-level engineering and quality improvements.

## Unreleased

### Added

- Consolidated automated regression tests for AddMoney, AutoWater, ConfigureMachineSpeed, Utils, TranslationSummary, and VersionUpdater.
- Added automated coverage for translation status classification, warning collection, and deterministic report generation.
- Added regression coverage for qualified machine ID precedence and legacy-name fallback.
- Added location-enumeration regression coverage for duplicate parent references and repeated interior enumeration.
- Added a reusable translation-key validation script with independent CI jobs for each mod.

### Changed

- Streamlined the automated test workflow and included TranslationSummary source changes in its test triggers.
- Removed the obsolete duplicate test workflow from the repository root.
- Removed outdated test instructions and test cases that referenced a non-existent test project.
