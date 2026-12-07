using StardewModdingAPI;
using StephHoel.ConfigureMachineSpeed;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public sealed class ConfigUtilsTests
{
    [Fact]
    public void NormalizeMachineConfig_RoundsQualifiedMachineTime()
    {
        var machine = new MachineConfig("(BC)10") { Time = 25 };
        var config = new ModConfig { Machines = new[] { machine } };

        var result = config.NormalizeMachineConfig();

        Assert.Same(config, result);
        Assert.Equal(30, Assert.Single(result.Machines).Time);
        Assert.Equal("(BC)10", machine.Id);
    }

    [Fact]
    public void NormalizeMachineConfig_MigratesLegacyNameAndClearsName()
    {
        var machine = new MachineConfig("") { Name = "Bee House", Time = 16 };
        var config = new ModConfig { Machines = new[] { machine } };
        var monitor = new TestMonitor();

        config.NormalizeMachineConfig(monitor);

        Assert.Equal("(BC)10", machine.Id);
        Assert.Null(machine.Name);
        Assert.Equal(20, machine.Time);
        Assert.Contains(monitor.Messages, entry => entry.Level == LogLevel.Trace && entry.Message.Contains("Migrated"));
    }

    [Fact]
    public void NormalizeMachineConfig_PreservesUnresolvedQualifiedLegacyId()
    {
        var machine = new MachineConfig("") { Name = "(BC)CustomMachine", Time = 10 };
        var config = new ModConfig { Machines = new[] { machine } };
        var monitor = new TestMonitor();

        config.NormalizeMachineConfig(monitor);

        Assert.Equal("(BC)CustomMachine", machine.Id);
        Assert.Null(machine.Name);
        Assert.Contains(monitor.Messages, entry => entry.Level == LogLevel.Trace && entry.Message.Contains("Kept qualified legacy machine ID"));
    }

    [Fact]
    public void NormalizeMachineConfig_SkipsUnknownLegacyNamesAndDeduplicatesQualifiedIds()
    {
        var first = new MachineConfig("(BC)10") { Time = 20 };
        var duplicate = new MachineConfig("(BC)10") { Time = 30 };
        var unresolved = new MachineConfig("") { Name = "Unknown Machine", Time = 40 };
        var config = new ModConfig { Machines = new[] { first, duplicate, unresolved } };
        var monitor = new TestMonitor();

        config.NormalizeMachineConfig(monitor);

        var normalized = Assert.Single(config.Machines);
        Assert.Same(first, normalized);
        Assert.Equal(20, normalized.Time);
        Assert.Contains(monitor.Messages, entry => entry.Level == LogLevel.Warn && entry.Message.Contains("Unknown Machine"));
    }

    [Fact]
    public void NormalizeMachineConfig_InitializesNullMachineCollection()
    {
        var config = new ModConfig { Machines = null! };

        config.NormalizeMachineConfig();

        Assert.Empty(config.Machines);
    }

    [Fact]
    public void CalculateTarget_ReturnsOriginalForNullConfigAndCapsConfiguredTime()
    {
        MachineConfig? missing = null;
        var longer = new MachineConfig("(BC)10") { Time = 100 };
        var shorter = new MachineConfig("(BC)10") { Time = 30 };

        Assert.Equal(45, ConfigUtils.CalculateTarget(missing!, 45));
        Assert.Equal(45, longer.CalculateTarget(45));
        Assert.Equal(30, shorter.CalculateTarget(100));
    }

    [Fact]
    public void ResetMachine_RemovesOnlyInternalModDataKeys()
    {
        var machine = new StardewValley.Object();
        machine.modData[Constants.StopAgingKey] = "true";
        machine.modData[Constants.AppliedKey] = "true";
        machine.modData["OtherMod/Key"] = "keep";

        machine.ResetMachine();

        Assert.False(machine.modData.ContainsKey(Constants.StopAgingKey));
        Assert.False(machine.modData.ContainsKey(Constants.AppliedKey));
        Assert.Equal("keep", machine.modData["OtherMod/Key"]);
    }

    [Theory]
    [InlineData(14, 10)]
    [InlineData(15, 20)]
    [InlineData(-15, 10)]
    public void RoundedTime_UsesSharedRoundingRules(int input, int expected)
    {
        Assert.Equal(expected, ConfigUtils.RoundedTime(input));
    }

    private sealed class TestMonitor : IMonitor
    {
        public List<(string Message, LogLevel Level)> Messages { get; } = new();

        public void Log(string message, LogLevel level)
            => Messages.Add((message, level));
    }
}
