<!-- markdownlint-disable-file MD024 -->
# Changelog

> **Historical note:** The repository history available for this review documents detailed changes through version 1.4.5. It contains a 1.4.7 release archive, but no verifiable release notes for versions 1.4.6–1.4.8. Those entries are intentionally omitted rather than reconstructed.

## Version 1.4.5

- Extended automatic watering to building interiors returned by the shared location helper.
- Prevented the same location instance from being processed more than once.
- Skipped null location references and isolated garden pot and hoed dirt watering failures so remaining locations can still be processed.

## Version 1.4.4

- Fixed GMCM reset and save callbacks to always use the current configuration instance.
- Persisted reset defaults immediately and kept runtime behavior synchronized with GMCM.
- Fixed the toggle key handler to change the active state only once per key press.

## Version 1.4.3

- Fixed the configured toggle key so it correctly enables and disables AutoWater.
- Kept the toggle state synchronized with GMCM and saved configuration.
- Prevented accidental toggles while using menus, chat, text fields, events, or playing as a multiplayer farmhand.
- Added localized feedback when AutoWater is enabled or disabled.

## Version 1.4.2

- Added a toggle key to enable or disable the mod at any time.
- Added full configuration support via GMCM (Generic Mod Config Menu).
- Quickly turn auto watering on or off without restarting the game.
