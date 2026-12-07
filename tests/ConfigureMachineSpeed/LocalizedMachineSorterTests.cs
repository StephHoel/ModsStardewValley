using System.Globalization;
using StephHoel.ConfigureMachineSpeed;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class LocalizedMachineSorterTests
{
    [Fact]
    public void OrderByLocalizedName_UsesCurrentLocalizedNamesWithoutMutatingLegacyNames()
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var machines = new[]
            {
                new Machine("Legacy Z", "Zucchini"),
                new Machine("Legacy A", "Apple"),
                new Machine("Legacy B", "Banana")
            };

            var result = LocalizedMachineSorter
                .OrderByLocalizedName(machines, machine => machine.LocalizedName)
                .ToArray();

            Assert.Equal(new[] { "Apple", "Banana", "Zucchini" }, result.Select(machine => machine.LocalizedName));
            Assert.Equal(new[] { "Legacy Z", "Legacy A", "Legacy B" }, machines.Select(machine => machine.Name));
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    private sealed record Machine(string Name, string LocalizedName);
}
