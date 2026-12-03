using StephHoel.ConfigureMachineSpeed;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class CaskAgingProgressionTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    [InlineData(4, true)]
    [InlineData(5, true)]
    public void HasReachedMaximumQuality_OnlyStopsAtIridiumQuality(int quality, bool expected)
    {
        Assert.Equal(expected, CaskAgingProgression.HasReachedMaximumQuality(quality));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(4, false)]
    [InlineData(5, false)]
    public void ShouldContinueAging_ContinuesUntilIridiumQuality(int quality, bool expected)
    {
        Assert.Equal(expected, CaskAgingProgression.ShouldContinueAging(quality));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    [InlineData(4, true)]
    [InlineData(5, true)]
    public void ShouldBeReadyForHarvest_OnlyWhenIridiumQualityIsReached(int quality, bool expected)
    {
        Assert.Equal(expected, CaskAgingProgression.ShouldBeReadyForHarvest(quality));
    }
}
