using StardewModdingAPI;
using StardewValley.Objects;
using StephHoel.ConfigureMachineSpeed.Config;
using Utils;
using Object = StardewValley.Object;

namespace StephHoel.ConfigureMachineSpeed;

public static class MachineConfigurator
{
    #region Public Methods
    public static void ConfigureAllMachines(this ModConfig config, IMonitor monitor)
    {
        if (!Context.IsMainPlayer) return;

        monitor.Log("[ConfigureAllMachines] Starting machine configuration.", LogLevel.Trace);

        var (cfgById, cfgByLegacyName) = BuildMachineConfigDictionaries(config);
        var locations = Locations.GetLocations().Distinct();

        foreach (var location in locations)
        {
            foreach (var obj in location.objects.Values)
            {
                if (obj is null || !TryGetConfig(cfgById, cfgByLegacyName, obj, out var machineConfig))
                    continue;

                obj.ConfigureMachine(machineConfig);
            }
        }
    }

    public static void ConfigureOneMachine(
        this Object obj,
        ModConfig config,
        IMonitor monitor,
        bool forceConfiguredTimeWhenTimerMissing = false)
    {
        if (!Context.IsMainPlayer) return;

        monitor.Log("[ConfigureOneMachine] Starting single-machine configuration.", LogLevel.Trace);

        var (cfgById, cfgByLegacyName) = BuildMachineConfigDictionaries(config);

        if (TryGetConfig(cfgById, cfgByLegacyName, obj, out var machineConfig))
            obj.ConfigureMachine(machineConfig, forceConfiguredTimeWhenTimerMissing);
    }
    #endregion Public Methods

    #region Private Methods
    private static (Dictionary<string, MachineConfig>, Dictionary<string, MachineConfig>) BuildMachineConfigDictionaries(ModConfig config)
    {
        var machines = config.Machines ?? [];
        var cfgById = machines.Where(m => !string.IsNullOrWhiteSpace(m.Id))
            .GroupBy(m => m.Id, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);

        var cfgByLegacyName = machines.Where(m => !string.IsNullOrWhiteSpace(m.Name))
            .GroupBy(m => m.Name!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        return (cfgById, cfgByLegacyName);
    }

    private static bool TryGetConfig(
        Dictionary<string, MachineConfig> cfgById,
        Dictionary<string, MachineConfig> cfgByLegacyName,
        Object obj,
        out MachineConfig cfg)
    {
        // Qualified IDs are authoritative. Legacy internal names are a fallback
        // only for old configuration entries which haven't been migrated yet.
        if (!string.IsNullOrWhiteSpace(obj.QualifiedItemId)
            && cfgById.TryGetValue(obj.QualifiedItemId, out cfg!))
            return true;

        if (cfgByLegacyName.TryGetValue(obj.name, out cfg!))
            return true;

        cfg = null!;
        return false;
    }

    private static void ConfigureMachine(
        this Object obj,
        MachineConfig cfg,
        bool forceConfiguredTimeWhenTimerMissing = false)
    {
        // Exclusions always take precedence, including when a new cycle has no timer yet.
        if (obj.QualifiedItemId.IsMachineExcluded() || obj.ItemId.IsMachineExcluded())
            return;

        if (obj.MinutesUntilReady <= 1)
        {
            obj.ResetMachine();

            if (!forceConfiguredTimeWhenTimerMissing || obj is Cask)
                return;

            // Some machines (notably the Wood Chipper) accept an item before vanilla
            // initializes MinutesUntilReady. The successful drop-in is the signal that
            // a new cycle has started, so use the configured duration instead of waiting
            // for the next TimeChanged event.
            int fallbackTarget = cfg.CalculateTarget(cfg.Time);
            obj.modData[Constants.AppliedKey] = fallbackTarget.ToString();
            obj.MinutesUntilReady = fallbackTarget;
            return;
        }

        var target = cfg.CalculateTarget(obj.MinutesUntilReady);
        if (!IsMachineReady(obj, target))
            return;

        obj.modData[Constants.AppliedKey] = target.ToString();

        if (obj.ProcessCask(target))
            return;

        obj.MinutesUntilReady = target;
    }

    private static bool IsMachineReady(Object obj, int target)
    {
        if (obj is Cask)
            return true;

        if (obj.modData.TryGetValue(Constants.AppliedKey, out var applied)
            && int.TryParse(applied, out var appliedValue)
            && appliedValue == target
            && obj.MinutesUntilReady <= target)
            return false;

        return true;
    }

    private static bool ProcessCask(this Object obj, int target)
    {
        if (obj is not Cask cask)
            return false;

        // Preserve vanilla's Cask timing window. Without this guard, every time-change
        // event can advance the aging cycle, regardless of the configured interval.
        if (cask.MinutesUntilReady > (999999 - target))
            return true;

        if (cask.heldObject.Value is not Object)
            return true;

        if (!cask.ShouldContinueAging())
            return true;

        cask.AdvanceQualityItem();
        return true;
    }

    private static bool ShouldContinueAging(this Cask cask)
    {
        if (cask.heldObject.Value is not Object heldItem)
            return false;

        if (CaskAgingProgression.ShouldBeReadyForHarvest(heldItem.Quality))
        {
            // A Cask already containing an Iridium-quality item must be collectible
            // even if its timer or ready flag was left stale by an older mod version.
            cask.modData[Constants.StopAgingKey] = "true";
            cask.MinutesUntilReady = 1;
            cask.readyForHarvest.Value = true;
            return false;
        }

        // Clear the legacy stop marker if it was written after an earlier quality
        // increase. Aging must continue through Silver and Gold until Iridium.
        cask.modData.Remove(Constants.StopAgingKey);
        return true;
    }

    private static void AdvanceQualityItem(this Cask cask)
    {
        const int hardCap = 100;
        var item = cask.heldObject.Value;
        if (item is null)
            return;

        int oldQuality = item.Quality;
        var maxIterations = Math.Clamp(cask.daysToMature.Value, 1, hardCap);
        var safety = 0;

        // Advance only until the next quality transition. The next transition must
        // wait for the Cask's configured timing window before another aging pass.
        while (ReferenceEquals(cask.heldObject.Value, item)
            && oldQuality == item.Quality
            && !CaskAgingProgression.HasReachedMaximumQuality(item.Quality)
            && safety < maxIterations)
        {
            cask.DayUpdate();
            safety++;
        }

        if (cask.heldObject.Value is Object currentItem
            && ReferenceEquals(currentItem, item)
            && CaskAgingProgression.HasReachedMaximumQuality(currentItem.Quality))
        {
            cask.modData[Constants.StopAgingKey] = "true";
            cask.MinutesUntilReady = 1;
            cask.readyForHarvest.Value = true;
        }
    }
    #endregion Private Methods
}
