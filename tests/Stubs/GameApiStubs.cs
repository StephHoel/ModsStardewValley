namespace StardewValley
{
    public class Object
    {
        public Dictionary<string, string> modData { get; } = new();
    }
}

namespace StardewValley.Extensions
{
    public static class StringExtensions
    {
        public static bool StartsWithIgnoreCase(this string value, string prefix)
            => value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
    }
}

namespace StephHoel.ConfigureMachineSpeed
{
    public static class Machines
    {
        private static readonly IReadOnlyDictionary<string, string> LegacyNameToId =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Bee House"] = "(BC)10"
            };

        public static MachineConfig[] GetMachines(IEnumerable<MachineConfig>? configured = null)
            => configured?.ToArray() ?? Array.Empty<MachineConfig>();

        public static bool TryResolveMachineId(string? qualifiedItemId, string? legacyName, out string? machineId)
            => MachineConfigResolver.TryResolve(qualifiedItemId, legacyName, LegacyNameToId, out machineId);
    }
}
