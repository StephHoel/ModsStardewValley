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
        => Assert.Equal(expected, MachineTimeRules.RoundToNearestTen(value));

    [Theory]
    [InlineData(100, 300, 100)]
    [InlineData(500, 300, 300)]
    [InlineData(15, 300, 20)]
    [InlineData(15, 18, 18)]
    [InlineData(0, 5, 5)]
    [InlineData(-10, 5, 5)]
    public void CalculateTarget_NeverExceedsOriginalProcessingTime(int configuredTime, int originalTime, int expected)
        => Assert.Equal(expected, MachineTimeRules.CalculateTarget(configuredTime, originalTime));

    [Fact]
    public void RoundToNearestTen_AlwaysReturnsPositiveMultipleOfTenWithinIntRange()
    {
        for (var value = -100_000; value <= 100_000; value++)
        {
            var result = MachineTimeRules.RoundToNearestTen(value);
            Assert.InRange(result, 10, int.MaxValue - int.MaxValue % 10);
            Assert.Equal(0, result % 10);
        }
    }

    [Fact]
    public void RoundToNearestTen_IsMonotonicForIncreasingInputs()
    {
        var previous = MachineTimeRules.RoundToNearestTen(-100_000);
        for (var value = -99_999; value <= 100_000; value++)
        {
            var current = MachineTimeRules.RoundToNearestTen(value);
            Assert.True(current >= previous);
            previous = current;
        }
    }
}
