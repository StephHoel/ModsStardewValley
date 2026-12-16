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
    /// Logs the processing durations declared by the game's machine data.
    /// Reflection is intentional: it keeps this diagnostic tolerant of game-data
    /// members changing between supported Stardew Valley versions.
    /// </summary>
    public static void LogMachineBaseTimes(IMonitor monitor)
    {
        var machineData = Game1.content.Load<Dictionary<string, MachineData>>("Data/Machines");
        var machineCount = 0;
        var ruleCount = 0;
        var minuteRules = 0;
        var dayRules = 0;
        var customRules = 0;
        var rulesWithoutExplicitTime = 0;

        foreach (var (machineId, data) in machineData)
        {
            machineCount++;
            var outputRules = GetMemberValue(data, "OutputRules") as IEnumerable;
            if (outputRules is null)
            {
                monitor.Log($"[BaseTimeDiagnostics] Machine '{machineId}' has no readable OutputRules collection.", LogLevel.Trace);
                continue;
            }

            var ruleIndex = 0;
            foreach (var rule in outputRules)
            {
                if (rule is null)
                    continue;

                ruleCount++;
                var minutes = GetMemberValue(rule, "MinutesUntilReady");
                var days = GetMemberValue(rule, "DaysUntilReady");
                var outputMethod = GetMemberValue(rule, "OutputMethod");
                var hasMinutes = minutes is not null;
                var hasDays = days is not null;
                var hasOutputMethod = outputMethod is not null
                    && !string.IsNullOrWhiteSpace(outputMethod.ToString());

                if (hasMinutes) minuteRules++;
                if (hasDays) dayRules++;
                if (hasOutputMethod) customRules++;
                if (!hasMinutes && !hasDays) rulesWithoutExplicitTime++;

                var ruleId = GetMemberValue(rule, "Id")?.ToString() ?? ruleIndex.ToString();
                monitor.Log(
                    $"[BaseTimeDiagnostics] Machine='{machineId}', Rule='{ruleId}', " +
                    $"MinutesUntilReady='{FormatDiagnosticValue(minutes)}', " +
                    $"DaysUntilReady='{FormatDiagnosticValue(days)}', " +
                    $"OutputMethod='{FormatDiagnosticValue(outputMethod)}'.",
                    LogLevel.Trace);

                ruleIndex++;
            }

            if (ruleIndex == 0)
                monitor.Log($"[BaseTimeDiagnostics] Machine '{machineId}' has an empty OutputRules collection.", LogLevel.Trace);
        }

        monitor.Log(
            $"[BaseTimeDiagnostics] Inspected {machineCount} machines and {ruleCount} output rules. " +
            $"Rules with minute values: {minuteRules}; day values: {dayRules}; " +
            $"custom OutputMethod: {customRules}; without explicit minute/day values: {rulesWithoutExplicitTime}. " +
            "Detailed entries are available at Trace level.",
            LogLevel.Info);
    }

    private static object? GetMemberValue(object instance, string memberName)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = instance.GetType();

        return type.GetProperty(memberName, flags)?.GetValue(instance)
            ?? type.GetField(memberName, flags)?.GetValue(instance);
    }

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
