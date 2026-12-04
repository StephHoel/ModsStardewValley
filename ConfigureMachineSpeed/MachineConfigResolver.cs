namespace StephHoel.ConfigureMachineSpeed;

/// <summary>Resolves stable qualified machine IDs before legacy name mappings.</summary>
public static class MachineConfigResolver
{
    public static bool TryResolve(
        string? qualifiedItemId,
        string? legacyName,
        IReadOnlyDictionary<string, string> legacyNameToId,
        out string? resolvedItemId)
    {
        if (!string.IsNullOrWhiteSpace(qualifiedItemId))
        {
            resolvedItemId = qualifiedItemId;
            return true;
        }

        if (!string.IsNullOrWhiteSpace(legacyName)
            && legacyNameToId.TryGetValue(legacyName, out var mappedId)
            && !string.IsNullOrWhiteSpace(mappedId))
        {
            resolvedItemId = mappedId;
            return true;
        }

        resolvedItemId = null;
        return false;
    }
}
