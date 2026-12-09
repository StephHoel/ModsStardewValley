namespace StephHoel.AddMoney;

/// <summary>
/// Coordinates the guards and balance calculation for the button event without game API dependencies.
/// </summary>
public static class MoneyAdditionEventProcessor
{
    public static MoneyAdditionEventResult Process(
        bool isWorldReady,
        bool isConfiguredButton,
        bool isTextInputActive,
        bool isMenuOpen,
        int requestedAmount,
        Func<int?> getCurrentBalance
    )
    {
        if (!isWorldReady || !isConfiguredButton || isTextInputActive || isMenuOpen)
            return new MoneyAdditionEventResult(false, null);

        ArgumentNullException.ThrowIfNull(getCurrentBalance);

        var operation = MoneyAdditionProcessor.Process(requestedAmount, getCurrentBalance());
        return new MoneyAdditionEventResult(true, operation);
    }
}

public readonly record struct MoneyAdditionEventResult(
    bool ShouldHandle,
    MoneyAdditionOperation? Operation
);
