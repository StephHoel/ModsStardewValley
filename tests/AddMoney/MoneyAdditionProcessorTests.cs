using StephHoel.AddMoney;
using Xunit;

namespace ModsStardewValley.Tests.AddMoney;

public class MoneyAdditionProcessorTests
{
    [Fact]
    public void Process_UpdatesBalanceAndReturnsActualAmount_WhenAdditionFits()
    {
        var result = MoneyAdditionProcessor.Process(250, 500);

        Assert.Equal(MoneyAdditionStatus.Added, result.Status);
        Assert.Equal(750, result.NewBalance);
        Assert.Equal(250, result.AmountAdded);
    }

    [Fact]
    public void Process_UpdatesOnlyRemainingCapacity_WhenAdditionExceedsLimit()
    {
        var result = MoneyAdditionProcessor.Process(500, int.MaxValue - 100);

        Assert.Equal(MoneyAdditionStatus.Added, result.Status);
        Assert.Equal(int.MaxValue, result.NewBalance);
        Assert.Equal(100, result.AmountAdded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Process_LeavesBalanceUnchanged_WhenAmountIsInvalid(int amount)
    {
        var result = MoneyAdditionProcessor.Process(amount, 500);

        Assert.Equal(MoneyAdditionStatus.InvalidAmount, result.Status);
        Assert.Equal(500, result.NewBalance);
        Assert.Equal(0, result.AmountAdded);
    }

    [Fact]
    public void Process_LeavesBalanceUnavailable_WhenPlayerBalanceIsMissing()
    {
        var result = MoneyAdditionProcessor.Process(100, null);

        Assert.Equal(MoneyAdditionStatus.PlayerUnavailable, result.Status);
        Assert.Null(result.NewBalance);
        Assert.Equal(0, result.AmountAdded);
    }

    [Fact]
    public void Process_LeavesBalanceUnchanged_WhenBalanceIsAlreadyAtMaximum()
    {
        var result = MoneyAdditionProcessor.Process(100, int.MaxValue);

        Assert.Equal(MoneyAdditionStatus.BalanceLimitReached, result.Status);
        Assert.Equal(int.MaxValue, result.NewBalance);
        Assert.Equal(0, result.AmountAdded);
    }
}
