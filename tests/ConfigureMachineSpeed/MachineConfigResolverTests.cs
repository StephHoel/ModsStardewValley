using StephHoel.ConfigureMachineSpeed;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public sealed class MachineConfigResolverTests
{
    private static readonly IReadOnlyDictionary<string, string> LegacyNames =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Keg"] = "(BC)12",
            ["Preserves Jar"] = "(BC)15"
        };

    [Fact]
    public void TryResolve_PreservesQualifiedIdWhenBothIdAndLegacyNameExist()
    {
        var found = MachineConfigResolver.TryResolve("(BC)10", "Keg", LegacyNames, out var result);

        Assert.True(found);
        Assert.Equal("(BC)10", result);
    }

    [Fact]
    public void TryResolve_MapsLegacyNameToQualifiedId()
    {
        var found = MachineConfigResolver.TryResolve(null, "kEg", LegacyNames, out var result);

        Assert.True(found);
        Assert.Equal("(BC)12", result);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", " ")]
    [InlineData("  ", null)]
    [InlineData(null, "Unknown machine")]
    public void TryResolve_ReturnsFalseWhenNoMappingCanBeResolved(string? qualifiedId, string? legacyName)
    {
        var found = MachineConfigResolver.TryResolve(qualifiedId, legacyName, LegacyNames, out var result);

        Assert.False(found);
        Assert.Null(result);
    }
}
