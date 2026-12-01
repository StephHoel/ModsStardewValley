using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StephHoel.AutoWater.Config;
using Utils;

namespace StephHoel.AutoWater;

public class ModEntry : Mod
{
    private ModConfig Config = new();

    public override void Entry(IModHelper helper)
    {
        I18n.Init(helper.Translation);
        FileUtils.RemoveObsoleteFiles(helper, Monitor);
        Config = helper.ReadConfig<ModConfig>();

        helper.Events.GameLoop.GameLaunched += (_, _) =>
        {
            GMCM.Register(helper, ModManifest, () => Config, config => Config = config);
        };

        helper.Events.Input.ButtonPressed += OnButtonPressed;

        helper.Events.GameLoop.DayStarted += (_, _) =>
        {
            if (!Context.IsMainPlayer || !Config.IsActive) return;

            WaterAllLocations();
            WaterPetBowl();
        };
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!ToggleInput.TryToggle(
            isConfiguredButton: e.Button == Config.Toggle,
            isWorldReady: Context.IsWorldReady,
            isMainPlayer: Context.IsMainPlayer,
            isEventActive: Game1.eventUp,
            hasActiveMenu: Game1.activeClickableMenu is not null,
            isChatActive: Game1.chatBox?.isActive() == true,
            hasTextInput: Game1.keyboardDispatcher.Subscriber is not null,
            currentState: Config.IsActive,
            newState: out var newState))
        {
            return;
        }

        Config.IsActive = newState;
        Helper.WriteConfig(Config);

        var message = Config.IsActive ? I18n.Enabled() : I18n.Disabled();
        Game1.addHUDMessage(new HUDMessage(message, 2));
        Monitor.Log($"AutoWater {(Config.IsActive ? "enabled" : "disabled")} using {e.Button}.", LogLevel.Debug);
    }

    private void WaterAllLocations()
    {
        // Include building interiors exposed by the shared helper and process
        // each location instance only once, even if it appears in both collections.
        foreach (var location in LocationSelection.GetUniqueLocations(Locations.GetLocations()))
        {
            try
            {
                WaterGardenPots(location);
            }
            catch (Exception ex)
            {
                Monitor.Log($"Skipped garden pots in location '{location.NameOrUniqueName}': {ex}", LogLevel.Warn);
            }

            try
            {
                WaterHoeDirts(location);
            }
            catch (Exception ex)
            {
                Monitor.Log($"Skipped hoed dirt in location '{location.NameOrUniqueName}': {ex}", LogLevel.Warn);
            }
        }
    }

    private static void WaterGardenPots(GameLocation location)
    {
        foreach (var pot in location.objects.Values.OfType<IndoorPot>())
            pot.Water();
    }

    private static void WaterHoeDirts(GameLocation location)
    {
        foreach (var terrain in location.terrainFeatures.Values.OfType<HoeDirt>())
            terrain.state.Value = 1;
    }

    private void WaterPetBowl()
    {
        // Pet bowl can be missing (e.g., no pet yet, custom farms, etc.).
        try
        {
            var farm = Game1.getFarm();
            var bowl = farm?.getBuildingByType("Pet Bowl");

            if (bowl is PetBowl pet)
                pet.watered.Value = true;
            else
                Monitor.Log("Pet bowl not found.", LogLevel.Trace);
        }
        catch (Exception ex)
        {
            Monitor.Log($"Failed to water pet bowl: {ex}", LogLevel.Trace);
        }
    }
}
