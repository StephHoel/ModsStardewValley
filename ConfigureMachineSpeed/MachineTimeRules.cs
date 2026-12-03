namespace StephHoel.ConfigureMachineSpeed;

public static class MachineTimeRules
{
    public static int RoundToNearestTen(int value)
    {
        // Use Int64 to safely handle int.MinValue and rounding near int.MaxValue.
        var longValue = (long)value;
        var remainder = (int)(Math.Abs(longValue) % 10);
        var rounded = longValue - (longValue >= 0 ? remainder : -remainder);

        if (remainder >= 5)
            rounded += longValue >= 0 ? 10 : -10;

        // Keep the result within Int32 and on a multiple of ten.
        const long maximumRoundedValue = int.MaxValue - (int.MaxValue % 10);
        return (int)Math.Clamp(rounded, 10L, maximumRoundedValue);
    }

    public static int CalculateTarget(int configuredTime, int originalTime)
        => Math.Min(originalTime, RoundToNearestTen(configuredTime));
}
