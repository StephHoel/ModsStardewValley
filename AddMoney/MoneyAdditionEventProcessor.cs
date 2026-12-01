namespace StephHoel.AddMoney;

/// <summary>
/// Coordinates the guards and balance calculation for the button event without game API dependencies.
/// </summary>
public static class MoneyAdditionEventProcessor
{
    public static MoneyAdditionEventResult Process(
        bool isWorldReady,
        bool isConfiguredButton,
        int requestedAmount,
        Func<int?> getCurrentBalance
    )
    {
        if (!isWorldReady || !isConfiguredButton)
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
