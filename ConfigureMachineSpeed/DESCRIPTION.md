[size=4]Installation:[/size]
[list]
[*][url=https://www.nexusmods.com/stardewvalley/mods/2400]Install the latest version of SMAPI[/url]
[*]Extract "ConfigureMachineSpeed.zip" into the "../Stardew Valley/Mods" folder
[*]Run the game using SMAPI.
[/list]

[size=4]Compatibility:[/size]
[list]
[*]Works with Stardew Valley 1.6 on Linux/Mac/Windows.
[*]Compatible with SMAPI 4.x.
[*]This mod does [u][b]NOT[/b][/u] work for Farmhands in multiplayer (host only).
[*]Untested with custom machines.
[*]No known mod conflicts.
[/list]

[size=4]How To Use:[/size]
[list]
[*]Run the game using SMAPI at least once to generate the "config.json" file in "../Stardew Valley/Mods/ConfigureMachineSpeed"
[*]Edit "config.json" to set the desired processing times for each machine.
[*]You can also use the [url=https://www.nexusmods.com/stardewvalley/mods/5098]Generic Mod Config Menu[/url] to configure the mod.
[*]Changes are applied automatically during gameplay.
[*]Enjoy!
[/list]

[size=4]Config File:[/size]
[list]
[*]The "config.json" file contains only the list of machines and their processing times.
[*]Each machine has three main fields: Id, Name and Time.
[*]Id and Name are identifiers and should not be changed, as doing so may cause the mod to stop working correctly.
[*]Time defines the processing time in in-game minutes.
[*]The minimum time is 10 minutes (always rounded to the nearest multiple of 10).
[*]The maximum time is limited to the machine's original time.
[*]Duplicate machines are not allowed in the config.
[/list]

[size=4]Recent Updates:[/size]
[list]
[*]Fixed machine timer initialization for the Wood Chipper. Its configured processing time is now applied immediately after a successful item insertion, including cases where the game has not initialized the machine timer yet.
[*]Fixed processing-time updates for Worm Bins and Deluxe Worm Bins after collecting their output, so the next processing cycle uses the configured duration.
[*]Fixed Bait Maker and Bait Maker Deluxe cycle timing after output collection.
[*]Improved Cask collection handling by isolating each interaction's state, preventing interactions with different Casks from interfering with one another.
[*]Improved Harmony patch registration to prevent duplicate patching and provide safer recovery if patch application fails.
[*]Casks continue aging through Silver and Gold quality and stop aging only at Iridium quality.
[/list]

[size=4]Mod Behavior:[/size]
[list]
[*]Machine times are automatically updated whenever the in-game clock updates (every 10 minutes).
[*]Machines that restart their cycle upon item collection have their configured time applied immediately after collection.
[*]The Wood Chipper receives its configured processing time immediately after a successful item insertion.
[*]Cask collection state is tracked independently for each interaction, so collecting one Cask does not interfere with another.
[*]Casks continue aging through Silver and Gold quality and stop aging only at Iridium quality.
[*]Some machines depend on the start-of-day update to finish their processing cycle. See the list below.
[/list]

[size=4]Tested and Supported Machines:[/size]
[list]
[*]Bone Mill
[*]Cask
[*]Charcoal Kiln
[*]Cheese Press
[*]Crystalarium
[*]Deconstructor
[*]Dehydrator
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

[size=4]Day-Update Dependent Machines:[/size]
(these still require the start-of-day update to complete their process)
[list]
[*]Bee House
[*]Coffee Maker
[*]Crab Pot
[*]Incubator
[*]Mushroom Log
[*]Ostrich Incubator
[*]Slime Incubator
[/list]

[size=4]Original [url=https://www.nexusmods.com/stardewvalley/mods/3519]mod[/url] by [url=https://www.nexusmods.com/stardewvalley/users/65621396]BayesianBandit[/url][/size]

[size=4]Chinese translation by [url=https://www.nexusmods.com/stardewvalley/users/108837033]bancrogft[/url][/size]

[size=4][url=https://github.com/StephHoel/ModsStardewValley/tree/main/ConfigureMachineSpeed]Source Code[/url][/size]

[size=4]For new translations or improvements, open an issue or submit a pull request on GitHub.[/size]