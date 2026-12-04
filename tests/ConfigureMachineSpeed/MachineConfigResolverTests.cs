using StephHoel.ConfigureMachineSpeed;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public sealed class MachineConfigResolverTests
{
    [Fact]
    public void TryResolve_PrefersQualifiedIdWhenBothKeysExist()
    {
        var qualified = new MachineConfig("(BC)10") { Time = 20 };
        var legacy = new MachineConfig("") { Name = "Keg", Time = 60 };
        var byId = new Dictionary<string, MachineConfig>(StringComparer.Ordinal)
        {
            ["(BC)10"] = qualified
        };
        var byName = new Dictionary<string, MachineConfig>(StringComparer.OrdinalIgnoreCase)
        {
            ["Keg"] = legacy
        };

        var found = MachineConfigResolver.TryResolve(byId, byName, "(BC)10", "Keg", out var result);

        Assert.True(found);
        Assert.Same(qualified, result);
    }

    [Fact]
    public void TryResolve_FallsBackToLegacyNameWhenQualifiedIdIsMissing()
    {
        var legacy = new MachineConfig("") { Name = "Keg", Time = 60 };
        var byId = new Dictionary<string, MachineConfig>(StringComparer.Ordinal);
        var byName = new Dictionary<string, MachineConfig>(StringComparer.OrdinalIgnoreCase)
        {
            ["Keg"] = legacy
        };

        var found = MachineConfigResolver.TryResolve(byId, byName, "(BC)999", "Keg", out var result);

        Assert.True(found);
        Assert.Same(legacy, result);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", " ")]
    [InlineData("  ", null)]
    public void TryResolve_ReturnsFalseWhenNoUsableKeyIsProvided(string? qualifiedId, string? legacyName)
    {
        var found = MachineConfigResolver.TryResolve(
            new Dictionary<string, MachineConfig>(),
            new Dictionary<string, MachineConfig>(),
            qualifiedId,
            legacyName,
            out var result);

        Assert.False(found);
        Assert.Null(result);
    }
}
