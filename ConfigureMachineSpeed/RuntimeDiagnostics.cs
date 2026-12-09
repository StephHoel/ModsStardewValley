using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using StardewModdingAPI;

namespace StephHoel.ConfigureMachineSpeed;

/// <summary>
/// Low-overhead Trace diagnostics used to measure runtime configuration paths.
/// Timers and configuration fingerprints are only calculated when Trace is enabled.
/// </summary>
internal static class RuntimeDiagnostics
{
    private static readonly object ConfigDiagnosticsSync = new();
    private static object? previousReadConfig;
    private static string? previousReadFingerprint;
    private static long readSequence;
    private static long writeSequence;
    private static long mutationSequence;

    internal static bool IsEnabled(IMonitor monitor)
        => monitor.IsVerbose;

    internal static long Start(bool enabled)
        => enabled ? Stopwatch.GetTimestamp() : 0L;

    internal static double ElapsedMilliseconds(long start, bool enabled)
        => enabled
            ? (Stopwatch.GetTimestamp() - start) * 1000d / Stopwatch.Frequency
            : 0d;

    internal static T ReadConfig<T>(IModHelper helper, IMonitor monitor, string caller)
        where T : class, new()
    {
        if (!IsEnabled(monitor))
            return helper.ReadConfig<T>();

        long started = Stopwatch.GetTimestamp();
        T config = helper.ReadConfig<T>();
        double elapsed = ElapsedMilliseconds(started, true);

        string fingerprint = config is ModConfig modConfig
            ? GetConfigFingerprint(modConfig)
            : "not-available";
        string sameInstanceText;
        string contentChangedText;
        long sequence;

        lock (ConfigDiagnosticsSync)
        {
            sequence = ++readSequence;
            sameInstanceText = previousReadConfig is null
                ? "unknown"
                : ReferenceEquals(previousReadConfig, config).ToString().ToLowerInvariant();
            contentChangedText = previousReadFingerprint is null || fingerprint == "not-available"
                ? "unknown"
                : (!string.Equals(previousReadFingerprint, fingerprint, StringComparison.Ordinal))
                    .ToString()
                    .ToLowerInvariant();

            previousReadConfig = config;
            previousReadFingerprint = fingerprint == "not-available" ? null : fingerprint;
        }

        int instanceHash = RuntimeHelpers.GetHashCode(config);
        monitor.Log(
            $"[ConfigDiagnostics] ConfigReload<{typeof(T).Name}> caller={caller} elapsedMs={elapsed:F3} " +
            $"readSequence={sequence} instanceHash={instanceHash:X8} sameInstanceAsPreviousRead={sameInstanceText} " +
            $"contentFingerprint={fingerprint} contentChangedSincePreviousRead={contentChangedText}",
            LogLevel.Trace);

        return config;
    }

    internal static void WriteConfig(
        IModHelper helper,
        IMonitor monitor,
        ModConfig config,
        string caller)
    {
        if (!IsEnabled(monitor))
        {
            helper.WriteConfig(config);
            return;
        }

        long started = Stopwatch.GetTimestamp();
        helper.WriteConfig(config);
        double elapsed = ElapsedMilliseconds(started, true);
        long sequence;

        lock (ConfigDiagnosticsSync)
            sequence = ++writeSequence;

        monitor.Log(
            $"[ConfigDiagnostics] ConfigSave<ModConfig> caller={caller} elapsedMs={elapsed:F3} " +
            $"writeSequence={sequence} contentFingerprint={GetConfigFingerprint(config)}",
            LogLevel.Trace);
    }

    internal static void LogConfigState(ModConfig config, IMonitor monitor, string caller, string details = "")
    {
        if (!IsEnabled(monitor))
            return;

        long sequence;
        lock (ConfigDiagnosticsSync)
            sequence = ++mutationSequence;

        monitor.Log(
            $"[ConfigDiagnostics] ConfigMutation caller={caller} mutationSequence={sequence} " +
            $"contentFingerprint={GetConfigFingerprint(config)} configuredEntries={config.Machines?.Length ?? 0} {details}",
            LogLevel.Trace);
    }

    private static string GetConfigFingerprint(ModConfig config)
    {
        var machines = config.Machines;
        if (machines is null)
            return "null";

        var builder = new StringBuilder();
        builder.Append(machines.Length).Append('|');

        foreach (var machine in machines)
        {
            if (machine is null)
            {
                builder.Append("null|");
                continue;
            }

            AppendValue(builder, machine.Id);
            AppendValue(builder, machine.Name);
            builder.Append(machine.Time).Append('|');
        }

        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString()));
        return Convert.ToHexString(hash)[..12];
    }

    private static void AppendValue(StringBuilder builder, string? value)
    {
        if (value is null)
        {
            builder.Append("-1:");
            return;
        }

        builder.Append(value.Length).Append(':').Append(value);
    }
}
