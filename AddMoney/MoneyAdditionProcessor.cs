namespace StephHoel.AddMoney;

/// <summary>
/// Applies the calculator result to a balance without depending on game APIs.
/// </summary>
public static class MoneyAdditionProcessor
{
    public static MoneyAdditionOperation Process(int requestedAmount, int? currentBalance)
    {
        var calculation = MoneyAdditionCalculator.Calculate(requestedAmount, currentBalance);

        if (calculation.Status != MoneyAdditionStatus.Added)
        {
            return new MoneyAdditionOperation(
                calculation.Status,
                currentBalance,
                0
            );
        }

        return new MoneyAdditionOperation(
            calculation.Status,
            currentBalance!.Value + calculation.AmountAdded,
            calculation.AmountAdded
        );
    }
}

public readonly record struct MoneyAdditionOperation(
    MoneyAdditionStatus Status,
    int? NewBalance,
    int AmountAdded
);
