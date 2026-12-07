namespace StephHoel.ConfigureMachineSpeed;

public static class LocalizedMachineSorter
{
    public static IEnumerable<T> OrderByLocalizedName<T>(
        IEnumerable<T> machines,
        Func<T, string> getLocalizedName
    )
        => machines.OrderBy(getLocalizedName, StringComparer.CurrentCultureIgnoreCase);
}
