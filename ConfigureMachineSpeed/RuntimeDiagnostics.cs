using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using StardewModdingAPI;

namespace StephHoel.ConfigureMachineSpeed;

/// <summary>Verbose diagnostics for the active in-memory configuration lifecycle.</summary>
internal static class RuntimeDiagnostics
{
    private static readonly object Sync = new();
    private static object? previousReadConfig;
    private static string? previousReadFingerprint;
    private static long readSequence;
    private static long writeSequence;
    private static long mutationSequence;
    private static long accessSequence;
    private static long cacheEventSequence;

    internal static bool IsEnabled(IMonitor monitor) => monitor.IsVerbose;
    internal static long Start(bool enabled) => enabled ? Stopwatch.GetTimestamp() : 0L;
    internal static double ElapsedMilliseconds(long start, bool enabled)
        => enabled ? (Stopwatch.GetTimestamp() - start) * 1000d / Stopwatch.Frequency : 0d;

    internal static int GetInstanceId(object instance) => RuntimeHelpers.GetHashCode(instance);

    internal static T ReadConfig<T>(IModHelper helper, IMonitor monitor, string caller)
        where T : class, new()
    {
        if (!IsEnabled(monitor))
            return helper.ReadConfig<T>();

        long started = Stopwatch.GetTimestamp();
        T config = helper.ReadConfig<T>();
        double elapsed = ElapsedMilliseconds(started, true);
        string fingerprint = config is ModConfig modConfig ? GetConfigFingerprint(modConfig) : "not-available";
        long sequence;
        string sameInstance;
        string contentChanged;
        lock (Sync)
        {
            sequence = ++readSequence;
            sameInstance = previousReadConfig is null ? "unknown" :
                ReferenceEquals(previousReadConfig, config).ToString().ToLowerInvariant();
            contentChanged = previousReadFingerprint is null || fingerprint == "not-available" ? "unknown" :
                (!string.Equals(previousReadFingerprint, fingerprint, StringComparison.Ordinal)).ToString().ToLowerInvariant();
            previousReadConfig = config;
            previousReadFingerprint = fingerprint == "not-available" ? null : fingerprint;
        }

        monitor.Log(
            $"[ConfigCache] DiskRead<{typeof(T).Name}> caller={caller} readSequence={sequence} elapsedMs={elapsed:F3} " +
            $"instance={GetInstanceId(config):X8} sameInstanceAsPreviousRead={sameInstance} fingerprint={fingerprint} contentChanged={contentChanged}",
            LogLevel.Trace);
        return config;
    }

    internal static void LogConfigAccess(IMonitor monitor, ModConfig config, string caller)
    {
        if (!IsEnabled(monitor)) return;
        long sequence;
        lock (Sync) sequence = ++accessSequence;
        monitor.Log(
            $"[ConfigCache] ActiveConfigAccess accessSequence={sequence} caller={caller} " +
            $"instance={GetInstanceId(config):X8} fingerprint={GetConfigFingerprint(config)} entries={config.Machines?.Length ?? 0}",
            LogLevel.Trace);
    }

    internal static void LogConfigCacheEvent(IMonitor monitor, string eventName, ModConfig config, string details = "")
    {
        if (!IsEnabled(monitor)) return;
        long sequence;
        lock (Sync) sequence = ++cacheEventSequence;
        monitor.Log(
            $"[ConfigCache] CacheEvent event={eventName} eventSequence={sequence} instance={GetInstanceId(config):X8} " +
            $"fingerprint={GetConfigFingerprint(config)} entries={config.Machines?.Length ?? 0} {details}",
            LogLevel.Trace);
    }

    internal static void WriteConfig(IModHelper helper, IMonitor monitor, ModConfig config, string caller)
    {
        long started = Start(IsEnabled(monitor));
        helper.WriteConfig(config);
        if (!IsEnabled(monitor)) return;

        double elapsed = ElapsedMilliseconds(started, true);
        long sequence;
        lock (Sync) sequence = ++writeSequence;
        monitor.Log(
            $"[ConfigCache] DiskWrite caller={caller} writeSequence={sequence} elapsedMs={elapsed:F3} " +
            $"instance={GetInstanceId(config):X8} fingerprint={GetConfigFingerprint(config)}",
            LogLevel.Trace);
    }

    internal static void LogConfigState(ModConfig config, IMonitor monitor, string caller, string details = "")
    {
        if (!IsEnabled(monitor)) return;
        long sequence;
        lock (Sync) sequence = ++mutationSequence;
        monitor.Log(
            $"[ConfigCache] ConfigMutation caller={caller} mutationSequence={sequence} instance={GetInstanceId(config):X8} " +
            $"fingerprint={GetConfigFingerprint(config)} configuredEntries={config.Machines?.Length ?? 0} {details}",
            LogLevel.Trace);
    }

    private static string GetConfigFingerprint(ModConfig config)
    {
        var machines = config.Machines;
        if (machines is null) return "null";
        var builder = new StringBuilder();
        builder.Append(machines.Length).Append('|');
        foreach (var machine in machines)
        {
            if (machine is null) { builder.Append("null|"); continue; }
            AppendValue(builder, machine.Id);
            AppendValue(builder, machine.Name);
            builder.Append(machine.Time).Append('|');
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString())))[..12];
    }

    private static void AppendValue(StringBuilder builder, string? value)
    {
        if (value is null) { builder.Append("-1:"); return; }
        builder.Append(value.Length).Append(':').Append(value);
    }
}
