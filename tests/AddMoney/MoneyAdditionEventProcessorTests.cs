using StephHoel.AddMoney;
using Xunit;

namespace ModsStardewValley.Tests.AddMoney;

public class MoneyAdditionEventProcessorTests
{
    [Fact]
    public void Process_DoesNotHandleEvent_WhenWorldIsNotReady()
    {
        var balanceRead = false;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: false,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 100,
            getCurrentBalance: () =>
            {
                balanceRead = true;
                return 500;
            }
        );

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
        Assert.False(balanceRead);
    }

    [Fact]
    public void Process_DoesNotHandleEvent_WhenButtonDoesNotMatch()
    {
        var balanceRead = false;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: false,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 100,
            getCurrentBalance: () =>
            {
                balanceRead = true;
                return 500;
            }
        );

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
        Assert.False(balanceRead);
    }

    [Fact]
    public void Process_ReturnsBalanceOperation_WhenWorldAndButtonAreValid()
    {
        var balanceReads = 0;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 250,
            getCurrentBalance: () =>
            {
                balanceReads++;
                return 500;
            }
        );

        Assert.True(result.ShouldHandle);
        Assert.NotNull(result.Operation);
        Assert.Equal(MoneyAdditionStatus.Added, result.Operation.Value.Status);
        Assert.Equal(750, result.Operation.Value.NewBalance);
        Assert.Equal(250, result.Operation.Value.AmountAdded);
        Assert.Equal(1, balanceReads);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Process_ReportsInvalidAmount_WithoutChangingBalance(int requestedAmount)
    {
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: requestedAmount,
            getCurrentBalance: () => 500
        );

        Assert.True(result.ShouldHandle);
        Assert.Equal(MoneyAdditionStatus.InvalidAmount, result.Operation!.Value.Status);
        Assert.Equal(500, result.Operation.Value.NewBalance);
        Assert.Equal(0, result.Operation.Value.AmountAdded);
    }

    [Fact]
    public void Process_ReportsActualPartialAmount_WhenRequestedAmountExceedsWalletCapacity()
    {
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 500,
            getCurrentBalance: () => int.MaxValue - 100
        );

        Assert.True(result.ShouldHandle);
        Assert.Equal(MoneyAdditionStatus.Added, result.Operation!.Value.Status);
        Assert.Equal(int.MaxValue, result.Operation.Value.NewBalance);
        Assert.Equal(100, result.Operation.Value.AmountAdded);
    }

    [Fact]
    public void Process_ReportsPlayerUnavailable_WhenBalanceCannotBeRead()
    {
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 100,
            getCurrentBalance: () => null
        );

        Assert.True(result.ShouldHandle);
        Assert.Equal(MoneyAdditionStatus.PlayerUnavailable, result.Operation!.Value.Status);
        Assert.Null(result.Operation.Value.NewBalance);
        Assert.Equal(0, result.Operation.Value.AmountAdded);
    }
    [Fact]
    public void Process_DoesNotHandleEvent_WhenTextInputIsActive()
    {
        var balanceRead = false;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: true,
            isMenuOpen: false,
            requestedAmount: 100,
            getCurrentBalance: () =>
            {
                balanceRead = true;
                return 500;
            }
        );

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
        Assert.False(balanceRead);
    }

    [Fact]
    public void Process_DoesNotHandleEvent_WhenMenuIsOpenWithoutTextInput()
    {
        var balanceRead = false;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: true,
            requestedAmount: 100,
            getCurrentBalance: () =>
            {
                balanceRead = true;
                return 500;
            }
        );

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
        Assert.False(balanceRead);
    }

}
