using StephHoel.ConfigureMachineSpeed;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class MachineTimeRulesTests
{
    [Theory]
    [InlineData(10, 10)]
    [InlineData(14, 10)]
    [InlineData(15, 20)]
    [InlineData(16, 20)]
    [InlineData(24, 20)]
    [InlineData(25, 30)]
    [InlineData(0, 10)]
    [InlineData(-10, 10)]
    [InlineData(int.MinValue, 10)]
    [InlineData(int.MaxValue, 2147483640)]
    public void RoundToNearestTen_ClampsAndRoundsSafely(int value, int expected)
    {
        Assert.Equal(expected, MachineTimeRules.RoundToNearestTen(value));
    }

    [Theory]
    [InlineData(100, 300, 100)]
    [InlineData(500, 300, 300)]
    [InlineData(15, 300, 20)]
    [InlineData(15, 18, 18)]
    public void CalculateTarget_NeverExceedsOriginalProcessingTime(
        int configuredTime,
        int originalTime,
        int expected)
    {
        Assert.Equal(expected, MachineTimeRules.CalculateTarget(configuredTime, originalTime));
    }
}
