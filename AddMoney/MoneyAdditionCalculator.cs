namespace StephHoel.AddMoney;

public enum MoneyAdditionStatus
{
    Added,
    InvalidAmount,
    PlayerUnavailable,
    BalanceLimitReached
}

public readonly record struct MoneyAdditionResult(MoneyAdditionStatus Status, int AmountAdded);

public static class MoneyAdditionCalculator
{
    public static MoneyAdditionResult Calculate(int requestedAmount, int? currentBalance)
    {
        if (currentBalance is null)
            return new(MoneyAdditionStatus.PlayerUnavailable, 0);

        if (requestedAmount <= 0)
            return new(MoneyAdditionStatus.InvalidAmount, 0);

        var remainingCapacity = Math.Max(0L, (long)int.MaxValue - currentBalance.Value);
        if (remainingCapacity == 0)
            return new(MoneyAdditionStatus.BalanceLimitReached, 0);

        var amountToAdd = (int)Math.Min(requestedAmount, remainingCapacity);
        return new(MoneyAdditionStatus.Added, amountToAdd);
    }
}
