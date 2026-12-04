# Changelog

Repository-wide quality automation and regression test improvements.

## Unreleased

### Added

- Added Python unit tests for translation-key validation, including valid translations, missing and extra keys, malformed JSON, duplicate keys, invalid JSON roots, missing default files, and unsupported mod arguments.
- Added a dedicated CI job for the translation validator unit tests.
- Expanded regression coverage across AddMoney, AutoWater, ConfigureMachineSpeed, Utils, TranslationSummary, and VersionUpdater.

### Changed

- Updated the Spec 014 documentation to distinguish automated coverage, manual in-game validation, and integration checks that require a Stardew Valley/SMAPI environment.
- Clarified that SMAPI/Harmony integration validation remains deferred until a suitable game-enabled build runner is available.
- Archived the redundant Spec 013 under cancelled specifications because translation-key validation is covered by Spec 014.
