using System.Collections;
using System.Reflection;
using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData.Machines;

namespace StephHoel.ConfigureMachineSpeed;

public static class Machines
{
    private static Dictionary<string, string>? CachedLegacyNameToId;
    private static List<MachineConfig>? CachedMachines;


    /// <summary>
    /// Logs the complete machine data and a summary of declared processing durations.
    /// This is intentionally verbose diagnostic output; details are written at Trace level.
    /// </summary>
    public static void LogMachineBaseTimes(IMonitor monitor)
    {
        var machineData = Game1.content.Load<Dictionary<string, MachineData>>("Data/Machines");
        var machineCount = 0;
        var ruleCount = 0;
        var minuteRules = 0;
        var dayRules = 0;
        var customOutputMethods = 0;
        var rulesWithoutExplicitTime = 0;
        var missingOutputRules = 0;
        var nullOutputRules = 0;
        var emptyOutputRules = 0;

        foreach (var (machineId, data) in machineData)
        {
            machineCount++;

            LogSerializedMachineData(monitor, machineId, data);

            if (!TryGetMemberValue(data, "OutputRules", out var rawOutputRules, out var memberError))
            {
                if (memberError is null)
                {
                    missingOutputRules++;
                    monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}' OutputRules member is missing.", LogLevel.Trace);
                }
                else
                {
                    monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}' OutputRules member could not be read: {memberError}", LogLevel.Warn);
                }
                continue;
            }

            if (rawOutputRules is null)
            {
                nullOutputRules++;
                monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}' OutputRules is null.", LogLevel.Trace);
                continue;
            }

            if (rawOutputRules is not IEnumerable outputRules)
            {
                monitor.Log(
                    $"[BaseTimeDiagnostics] Machine='{machineId}' OutputRules has unsupported type '{rawOutputRules.GetType().FullName}'.",
                    LogLevel.Trace);
                continue;
            }

            var ruleIndex = 0;
            foreach (var rule in outputRules)
            {
                if (rule is null)
                {
                    monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}' contains a null output rule at index {ruleIndex}.", LogLevel.Trace);
                    ruleIndex++;
                    continue;
                }

                ruleCount++;
                var minutes = GetMemberValue(rule, "MinutesUntilReady");
                var days = GetMemberValue(rule, "DaysUntilReady");
                var hasMinutes = IsExplicitDuration(minutes);
                var hasDays = IsExplicitDuration(days);
                if (hasMinutes) minuteRules++;
                if (hasDays) dayRules++;
                if (!hasMinutes && !hasDays) rulesWithoutExplicitTime++;

                var ruleId = GetMemberValue(rule, "Id")?.ToString() ?? ruleIndex.ToString();
                var outputItemCount = 0;
                var ruleOutputMethods = 0;

                if (TryGetMemberValue(rule, "OutputItem", out var outputItemValue, out _))
                    InspectOutputItems(monitor, machineId, ruleId, outputItemValue, ref outputItemCount, ref ruleOutputMethods);
                else if (TryGetMemberValue(rule, "OutputItems", out var outputItemsValue, out _))
                    InspectOutputItems(monitor, machineId, ruleId, outputItemsValue, ref outputItemCount, ref ruleOutputMethods);
                else
                    monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}': no OutputItem/OutputItems member found.", LogLevel.Trace);

                customOutputMethods += ruleOutputMethods;

                monitor.Log(
                    $"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}', " +
                    $"MinutesUntilReady='{FormatDiagnosticValue(minutes)}' (explicit={hasMinutes}), " +
                    $"DaysUntilReady='{FormatDiagnosticValue(days)}' (explicit={hasDays}), " +
                    $"OutputItems={outputItemCount}, OutputMethods={ruleOutputMethods}.",
                    LogLevel.Trace);

                ruleIndex++;
            }

            if (ruleIndex == 0)
            {
                emptyOutputRules++;
                monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}' has an empty OutputRules collection.", LogLevel.Trace);
            }
        }

        monitor.Log(
            $"[BaseTimeDiagnostics] Inspected {machineCount} machines and {ruleCount} non-null output rules. " +
            $"Rules with explicit minute values: {minuteRules}; explicit day values: {dayRules}; " +
            $"nested custom OutputMethods: {customOutputMethods}; without explicit minute/day values: {rulesWithoutExplicitTime}. " +
            $"Machines with missing OutputRules: {missingOutputRules}; null OutputRules: {nullOutputRules}; empty OutputRules: {emptyOutputRules}. " +
            "A value of -1 is treated as not declared; zero is an explicit duration. Full machine data and detailed entries are available at Trace level.",
            LogLevel.Info);
    }

    private static void LogSerializedMachineData(IMonitor monitor, string machineId, MachineData data)
    {
        try
        {
            var options = new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true,
                MaxDepth = 64,
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
            };

            var json = System.Text.Json.JsonSerializer.Serialize(data, data.GetType(), options);
            monitor.Log($"[BaseTimeDiagnostics] Full Data/Machines entry for '{machineId}':{Environment.NewLine}{json}", LogLevel.Trace);
        }
        catch (Exception ex)
        {
            monitor.Log(
                $"[BaseTimeDiagnostics] Failed to serialize machine '{machineId}' ({data.GetType().FullName}): {ex.GetType().Name}: {ex.Message}",
                LogLevel.Warn);
        }
    }

    private static void InspectOutputItems(
        IMonitor monitor,
        string machineId,
        string ruleId,
        object? rawItems,
        ref int itemCount,
        ref int outputMethodCount)
    {
        if (rawItems is null)
        {
            monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}': output item collection is null.", LogLevel.Trace);
            return;
        }

        if (rawItems is not IEnumerable items || rawItems is string)
        {
            itemCount++;
            var method = GetMemberValue(rawItems, "OutputMethod");
            if (IsDeclaredOutputMethod(method))
                outputMethodCount++;
            monitor.Log(
                $"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}', OutputItem[0], " +
                $"Type='{rawItems.GetType().FullName}', OutputMethod='{FormatDiagnosticValue(method)}'.",
                LogLevel.Trace);
            return;
        }

        var index = 0;
        foreach (var item in items)
        {
            if (item is null)
            {
                monitor.Log($"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}', OutputItem[{index}] is null.", LogLevel.Trace);
                index++;
                continue;
            }

            itemCount++;
            var method = GetMemberValue(item, "OutputMethod");
            if (IsDeclaredOutputMethod(method))
                outputMethodCount++;

            monitor.Log(
                $"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}', OutputItem[{index}], " +
                $"Type='{item.GetType().FullName}', OutputMethod='{FormatDiagnosticValue(method)}'.",
                LogLevel.Trace);
            index++;
        }
    }

    private static bool IsExplicitDuration(object? value)
    {
        if (value is null)
            return false;

        try
        {
            return Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture) != -1;
        }
        catch
        {
            // Preserve unfamiliar non-null values as declared so the log exposes them.
            return true;
        }
    }

    private static bool IsDeclaredOutputMethod(object? value)
        => value is not null && !string.IsNullOrWhiteSpace(value.ToString());

    private static bool TryGetMemberValue(object instance, string memberName, out object? value, out string? error)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = instance.GetType();

        try
        {
            var property = type.GetProperty(memberName, flags);
            if (property is not null)
            {
                value = property.GetValue(instance);
                error = null;
                return true;
            }

            var field = type.GetField(memberName, flags);
            if (field is not null)
            {
                value = field.GetValue(instance);
                error = null;
                return true;
            }
        }
        catch (Exception ex)
        {
            value = null;
            error = $"{ex.GetType().Name}: {ex.Message}";
            return false;
        }

        value = null;
        error = null;
        return false;
    }

    private static object? GetMemberValue(object instance, string memberName)
        => TryGetMemberValue(instance, memberName, out var value, out _) ? value : null;

    private static string FormatDiagnosticValue(object? value)
        => value is null ? "<not declared>" : value.ToString() ?? "<null>";

    public static string GetTranslation(string machineId, IMonitor? monitor = null)
    {
        if (!Context.IsGameLaunched)
            return machineId;

        var itemData = ItemRegistry.GetData(machineId);

        if (!string.IsNullOrWhiteSpace(itemData?.DisplayName))
            return itemData.DisplayName;

        if (!string.IsNullOrWhiteSpace(itemData?.InternalName))
            return itemData.InternalName;

        return machineId;
    }

    public static MachineConfig[] OrderByMachineName(this MachineConfig[] machines, IMonitor monitor)
    {
        foreach (var machine in machines)
            machine.Name = GetTranslation(machine.Id, monitor);

        return machines
            .OrderBy(m => GetTranslation(m.Id, monitor), StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    public static List<MachineConfig> MachinesList => GetMachines();

    public static MachineConfig[] GetMachines(IEnumerable<MachineConfig>? machineIds = null)
    {
        machineIds ??= [];
        var source = machineIds.ToList();
        source.AddRange(MachinesList);

        // Keep unresolved legacy entries separate until NormalizeMachineConfig
        // has a chance to migrate each one by its saved name.
        var identified = source.Where(m => !string.IsNullOrWhiteSpace(m.Id))
            .GroupBy(m => m.Id, StringComparer.Ordinal)
            .Select(g => g.First());
        var legacy = source.Where(m => string.IsNullOrWhiteSpace(m.Id));

        return [.. identified.Concat(legacy)];
    }

    public static bool TryResolveMachineId(string? qualifiedItemId, string? legacyName, out string? machineId)
    {
        if (!string.IsNullOrWhiteSpace(qualifiedItemId))
            return MachineConfigResolver.TryResolve(qualifiedItemId, null, EmptyLegacyNameMap, out machineId);

        if (string.IsNullOrWhiteSpace(legacyName) || !Context.IsGameLaunched)
        {
            machineId = null;
            return false;
        }

        CachedLegacyNameToId ??= BuildLegacyNameToIdMap();
        return MachineConfigResolver.TryResolve(null, legacyName, CachedLegacyNameToId, out machineId);
    }

    public static bool TryResolveLegacyNameToId(string legacyName, out string? machineId)
        => TryResolveMachineId(null, legacyName, out machineId);

    private static readonly IReadOnlyDictionary<string, string> EmptyLegacyNameMap =
        new Dictionary<string, string>();

    private static List<MachineConfig> GetMachines()
    {
        if (CachedMachines is not null)
            return CachedMachines;

        var machines = new HashSet<MachineConfig>();
        var machineData = Game1.content.Load<Dictionary<string, MachineData>>("Data/Machines");
        foreach (var machineId in machineData.Keys)
            machines.Add(new MachineConfig(machineId));

        CachedMachines = machines.GroupBy(m => m.Id)
            .Select(g => g.First())
            .OrderBy(m => m.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return CachedMachines;
    }

    private static Dictionary<string, string> BuildLegacyNameToIdMap()
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var machineData = Game1.content.Load<Dictionary<string, MachineData>>("Data/Machines");

        foreach (var machineId in machineData.Keys)
        {
            var itemData = ItemRegistry.GetData(machineId);
            if (!string.IsNullOrWhiteSpace(itemData?.InternalName))
                map.TryAdd(itemData.InternalName, machineId);

            if (!string.IsNullOrWhiteSpace(itemData?.DisplayName))
                map.TryAdd(itemData.DisplayName, machineId);
        }

        return map;
    }

    public static string? GetIdByMachineName(string machineName)
    {
        var map = BuildLegacyNameToIdMap();
        return map.TryGetValue(machineName, out var id) ? id : null;
    }
}
