using StephHoel.AutoWater;
using Xunit;

namespace ModsStardewValley.Tests.AutoWater;

public class LocationSelectionTests
{
    [Fact]
    public void GetUniqueLocations_WhenSameInstanceAppearsMoreThanOnce_ReturnsItOnce()
    {
        var location = new TestLocation("Farm");

        var result = LocationSelection.GetUniqueLocations(new TestLocation?[]
        {
            location,
            location,
            location
        });

        Assert.Single(result);
        Assert.Same(location, Assert.Single(result));
    }

    [Fact]
    public void GetUniqueLocations_WhenDifferentInstancesHaveSameName_KeepsBoth()
    {
        var first = new TestLocation("CustomInterior");
        var second = new TestLocation("CustomInterior");

        var result = LocationSelection.GetUniqueLocations(new[] { first, second });

        Assert.Equal(2, result.Count());
        Assert.Same(first, result.First());
        Assert.Same(second, result.Last());
    }

    [Fact]
    public void GetUniqueLocations_WhenCollectionContainsNull_SkipsNullEntries()
    {
        var location = new TestLocation("Farm");

        var result = LocationSelection.GetUniqueLocations(new TestLocation?[]
        {
            null,
            location,
            null
        });

        Assert.Same(location, Assert.Single(result));
    }

    [Fact]
    public void GetUniqueLocations_WhenCollectionIsNull_ReturnsEmptySequence()
    {
        var result = LocationSelection.GetUniqueLocations<TestLocation>(null);

        Assert.Empty(result);
    }

    private sealed class TestLocation
    {
        public TestLocation(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public override bool Equals(object? obj) =>
            obj is TestLocation other && Name == other.Name;

        public override int GetHashCode() => Name.GetHashCode(StringComparison.Ordinal);
    }
}
