using Xunit;
using StephHoel.AddMoney;

namespace ModsStardewValley.Tests.AddMoney;

public class MoneyAdditionCalculatorTests
{
    [Fact]
    public void Calculate_ReturnsPlayerUnavailable_WhenBalanceIsMissing()
    {
        var result = MoneyAdditionCalculator.Calculate(100, null);

        Assert.Equal(MoneyAdditionStatus.PlayerUnavailable, result.Status);
        Assert.Equal(0, result.AmountAdded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Calculate_RejectsNonPositiveAmounts(int requestedAmount)
    {
        var result = MoneyAdditionCalculator.Calculate(requestedAmount, 500);

        Assert.Equal(MoneyAdditionStatus.InvalidAmount, result.Status);
        Assert.Equal(0, result.AmountAdded);
    }

    [Fact]
    public void Calculate_AddsRequestedAmount_WhenItFits()
    {
        var result = MoneyAdditionCalculator.Calculate(250, 500);

        Assert.Equal(MoneyAdditionStatus.Added, result.Status);
        Assert.Equal(250, result.AmountAdded);
    }

    [Fact]
    public void Calculate_RejectsAddition_WhenBalanceIsAtMaximum()
    {
        var result = MoneyAdditionCalculator.Calculate(1, int.MaxValue);

        Assert.Equal(MoneyAdditionStatus.BalanceLimitReached, result.Status);
        Assert.Equal(0, result.AmountAdded);
    }

    [Theory]
    [InlineData(100, int.MaxValue - 1, 1)]
    [InlineData(int.MaxValue, int.MaxValue - 100, 100)]
    [InlineData(int.MaxValue, 0, int.MaxValue)]
    public void Calculate_ClampsAddition_ToRemainingCapacity(
        int requestedAmount,
        int currentBalance,
        int expectedAmount)
    {
        var result = MoneyAdditionCalculator.Calculate(requestedAmount, currentBalance);

        Assert.Equal(MoneyAdditionStatus.Added, result.Status);
        Assert.Equal(expectedAmount, result.AmountAdded);
    }

    [Fact]
    public void Calculate_DoesNotOverflow_WhenRequestedAmountExceedsRemainingCapacity()
    {
        var result = MoneyAdditionCalculator.Calculate(int.MaxValue, int.MaxValue - 1);

        Assert.Equal(MoneyAdditionStatus.Added, result.Status);
        Assert.Equal(1, result.AmountAdded);
    }
}
