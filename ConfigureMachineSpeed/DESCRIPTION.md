[size=4]Installation:[/size]
[list]
[*][url=https://www.nexusmods.com/stardewvalley/mods/2400]Install the latest version of SMAPI[/url]
[*]Extract "ConfigureMachineSpeed.zip" into the "../Stardew Valley/Mods" folder.
[*]Run the game using SMAPI.
[/list]

[size=4]Compatibility:[/size]
[list]
[*]Works with Stardew Valley 1.6 on Linux, macOS, and Windows.
[*]Requires SMAPI 4.2.0 or later.
[*]This mod does [u][b]NOT[/b][/u] work for farmhands in multiplayer (host only).
[*]Custom machines may be discovered from the game's machine data, but have not been tested.
[*]No known mod conflicts.
[/list]

[size=4]How To Use:[/size]
[list]
[*]Run the game using SMAPI at least once to generate "config.json" in "../Stardew Valley/Mods/ConfigureMachineSpeed".
[*]Edit "config.json" to set the desired processing times for each machine.
[*]You can also configure the mod through [url=https://www.nexusmods.com/stardewvalley/mods/5098]Generic Mod Config Menu[/url] (GMCM).
[*]Changes made through GMCM are applied to the active configuration and saved when you use the menu's save action.
[*]The GMCM options are registered after the game has launched. If you change the game's language, the options are registered again using the current language.
[*]Changes made directly to config.json while the game is running are loaded the next time the game starts. The file is not monitored for live external changes.
[/list]

[size=4]Configuration and Processing Rules:[/size]
[list]
[*]The "config.json" file contains machine IDs and their configured processing times.
[*]Qualified machine IDs are the source of truth. The legacy Name field is read to migrate older configurations to IDs; unresolved legacy names are skipped safely and reported in the SMAPI log.
[*]The active configuration is kept in memory and reused by gameplay events and Harmony patches. The JSON file is not repeatedly read for each machine operation.
[*]GMCM changes, reset, normalization, and saving are synchronized with the active in-memory configuration.
[*]Time defines the configured processing time in in-game minutes. Each machine defaults to 100 minutes. Values are normalized to a minimum of 10 minutes and rounded to the nearest multiple of 10. GMCM limits its input to 10–200 minutes; values loaded from config.json are not capped at 200 minutes.
[*]The configured time is an upper bound: a machine is never made slower than its original processing time.
[*]Qualified IDs take precedence over legacy internal-name matching. Explicit exclusions take precedence over all configured values.
[*]Duplicate machine IDs are collapsed during normalization.
[*]Casks use a dedicated aging path. Aging advances through Silver and Gold quality and stops only at Iridium. Processing is bounded to at most 100 DayUpdate calls per execution and stops if the held item changes. A Cask already holding an Iridium-quality item is marked ready for harvest, even if its previous state was stale.
[*]Machines that rely on the game's DayUpdate processing instead of the regular timer path are excluded from acceleration: Bee Houses, Coffee Makers, Crab Pots, Dehydrators, and Mushroom Logs. Incubators (standard, Ostrich, and Slime) are also excluded.
[*]Tapper, Heavy Tapper, Lightning Rod, Solar Panel, and Anvil are also excluded.
[*]Worm Bins, Deluxe Worm Bins, Bait Makers, and Deluxe Bait Makers are configured immediately after output collection, because collecting the output starts their next processing cycle. Regular and Deluxe Worm Bins are a special case: although they use DayUpdate processing, they remain configurable through this collection hook.
[*]The Wood Chipper is configured immediately after a successful item insertion, even if the game has not initialized its vanilla timer yet.
[/list]

[size=4]Recent Updates:[/size]
[list]
[*]Reduced repeated configuration file reads by keeping one active configuration instance in memory and reusing it during gameplay.
[*]Synchronized GMCM edits, reset, normalization, and saves with the active in-memory configuration.
[*]Fixed GMCM registration so it no longer runs on every active-menu render.
[*]Fixed GMCM machine names and sorting to refresh using the current game language after a language change.
[*]Fixed Cask aging progression through Silver and Gold quality, stopping only at Iridium.
[*]Fixed Casks containing an Iridium-quality item that were not marked ready for harvest.
[*]Fixed independent Cask state so collecting one Cask no longer affects another.
[*]Fixed Worm Bin and Deluxe Worm Bin timers to apply configured processing times immediately after collecting output.
[*]Fixed Bait Maker and Deluxe Bait Maker timers to apply configured processing times when a new cycle starts after collection.
[*]Fixed Wood Chipper timer initialization after inserting an item, including Hardwood, so the configured duration is applied immediately instead of retaining the vanilla timer.
[*]Improved machine configuration reliability by using qualified machine IDs and safely migrating legacy name-based settings.
[*]Improved exclusion handling so excluded machines cannot be affected by forced timer initialization.
[*]Improved processing-time normalization with a 10-minute minimum, 10-minute increments, configured upper bounds, and overflow protection.
[*]Improved Harmony patch registration to avoid duplicate patches and handle partial failures safely.
[/list]

[size=4]Mod Behavior:[/size]
[list]
[*]Machine times are automatically updated whenever the in-game clock updates (every 10 minutes).
[*]Gameplay events and machine patches use the active in-memory configuration instead of repeatedly loading config.json.
[*]Machines that restart their cycle upon item collection have their configured time applied immediately after collection.
[*]The Wood Chipper receives its configured processing time immediately after a successful item insertion.
[*]Cask collection state is tracked independently for each interaction, so collecting one Cask does not interfere with another.
[*]Casks continue aging through Silver and Gold quality and stop aging only at Iridium quality. Casks already holding Iridium quality are made ready for harvest.
[*]Changes made directly to config.json during a game session take effect after restarting the game.
[*]Some machines depend on the start-of-day update to complete their processing cycle. See the list below.
[/list]

[size=4]Known Machines with Configurable Processing Times:[/size]
[list]
[*]Bait Maker
[*]Bone Mill
[*]Cask
[*]Charcoal Kiln
[*]Cheese Press
[*]Crystalarium
[*]Deconstructor
[*]Deluxe Bait Maker
[*]Deluxe Worm Bin
[*]Fish Smoker
[*]Furnace
[*]Geode Crusher
[*]Heavy Furnace
[*]Keg
[*]Loom
[*]Mayonnaise Machine
[*]Oil Maker
[*]Preserves Jar
[*]Recycling Machine
[*]Seed Maker
[*]Slime Egg-Press
[*]Wood Chipper
[*]Worm Bin
[/list]

[size=4]Day-Update and Incubator Machines:[/size]
(these rely on special daily processing and are excluded from regular timer acceleration; Worm Bins are handled separately after collection)
[list]
[*]Bee House
[*]Coffee Maker
[*]Crab Pot
[*]Dehydrator
[*]Incubator
[*]Mushroom Log
[*]Ostrich Incubator
[*]Slime Incubator
[/list]

[size=4]Original [url=https://www.nexusmods.com/stardewvalley/mods/3519]mod[/url] by [url=https://www.nexusmods.com/stardewvalley/users/65621396]BayesianBandit[/url][/size]

[size=4]Chinese translation by [url=https://www.nexusmods.com/stardewvalley/users/108837033]bancrogft[/url][/size]

[size=4][url=https://github.com/StephHoel/ModsStardewValley/tree/main/ConfigureMachineSpeed]Source Code[/url][/size]

[size=4]For new translations or improvements, open an issue or submit a pull request on GitHub.[/size]
