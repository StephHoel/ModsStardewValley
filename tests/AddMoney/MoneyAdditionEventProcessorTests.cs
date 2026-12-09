using StephHoel.AddMoney;
using Xunit;

namespace ModsStardewValley.Tests.AddMoney;

public class MoneyAdditionEventProcessorTests
{
    [Theory]
    [InlineData(false, false, false, false, false)]
    [InlineData(false, false, false, true, false)]
    [InlineData(false, false, true, false, false)]
    [InlineData(false, false, true, true, false)]
    [InlineData(false, true, false, false, false)]
    [InlineData(false, true, false, true, false)]
    [InlineData(false, true, true, false, false)]
    [InlineData(false, true, true, true, false)]
    [InlineData(true, false, false, false, false)]
    [InlineData(true, false, false, true, false)]
    [InlineData(true, false, true, false, false)]
    [InlineData(true, false, true, true, false)]
    [InlineData(true, true, false, false, true)]
    [InlineData(true, true, false, true, false)]
    [InlineData(true, true, true, false, false)]
    [InlineData(true, true, true, true, false)]
    public void Process_HandlesEventOnlyWhenAllGuardsAllowIt(
        bool isWorldReady,
        bool isConfiguredButton,
        bool isTextInputActive,
        bool isMenuOpen,
        bool expectedToHandle
    )
    {
        var balanceReads = 0;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady,
            isConfiguredButton,
            isTextInputActive,
            isMenuOpen,
            requestedAmount: 100,
            getCurrentBalance: () =>
            {
                balanceReads++;
                return 500;
            }
        );

        Assert.Equal(expectedToHandle, result.ShouldHandle);
        Assert.Equal(expectedToHandle ? 1 : 0, balanceReads);
        Assert.Equal(expectedToHandle, result.Operation.HasValue);

        if (expectedToHandle)
        {
            Assert.Equal(MoneyAdditionStatus.Added, result.Operation!.Value.Status);
            Assert.Equal(600, result.Operation.Value.NewBalance);
            Assert.Equal(100, result.Operation.Value.AmountAdded);
        }
        else
        {
            Assert.Null(result.Operation);
        }
    }

    [Fact]
    public void Process_ReturnsBeforeValidatingBalanceCallback_WhenTextInputIsActive()
    {
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: true,
            isMenuOpen: false,
            requestedAmount: 100,
            getCurrentBalance: null!
        );

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
    }

    [Fact]
    public void Process_ReturnsBeforeValidatingBalanceCallback_WhenMenuIsOpenWithoutTextInput()
    {
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: true,
            requestedAmount: 100,
            getCurrentBalance: null!
        );

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
    }

    [Fact]
    public void Process_ThrowsWhenBalanceCallbackIsNullAndAllGuardsAllowProcessing()
    {
        Assert.Throws<ArgumentNullException>(() =>
            MoneyAdditionEventProcessor.Process(
                isWorldReady: true,
                isConfiguredButton: true,
                isTextInputActive: false,
                isMenuOpen: false,
                requestedAmount: 100,
                getCurrentBalance: null!
            )
        );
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
}
