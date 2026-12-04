using StephHoel.AutoWater;
using Xunit;

namespace ModsStardewValley.Tests.AutoWater;

public class LocationSelectionTests
{
    [Fact]
    public void GetUniqueLocations_WhenSameInstanceAppearsMoreThanOnce_ReturnsItOnce()
    {
        var location = new TestLocation("Farm");
        var result = LocationSelection.GetUniqueLocations(new TestLocation?[] { location, location, location });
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
        var result = LocationSelection.GetUniqueLocations(new TestLocation?[] { null, location, null });
        Assert.Same(location, Assert.Single(result));
    }

    [Fact]
    public void GetUniqueLocations_WhenCollectionIsNull_ReturnsEmptySequence()
    {
        Assert.Empty(LocationSelection.GetUniqueLocations<TestLocation>(null));
    }

    [Fact]
    public void GetUniqueLocations_IsLazyAndEnumeratesSourceOnlyOncePerEnumeration()
    {
        var source = new CountingEnumerable<TestLocation?>(new TestLocation?[] { new("Farm"), null, new("Town") });
        var selected = LocationSelection.GetUniqueLocations(source);

        Assert.Equal(0, source.EnumerationCount);
        Assert.Equal(2, selected.Count());
        Assert.Equal(1, source.EnumerationCount);
    }

    [Fact]
    public void GetUniqueLocations_CanBeEnumeratedMoreThanOnce()
    {
        var selected = LocationSelection.GetUniqueLocations(new[] { new TestLocation("Farm"), new TestLocation("Town") });
        Assert.Equal(2, selected.Count());
        Assert.Equal(2, selected.Count());
    }

    private sealed class TestLocation
    {
        public TestLocation(string name) => Name = name;
        public string Name { get; }
        public override bool Equals(object? obj) => obj is TestLocation other && Name == other.Name;
        public override int GetHashCode() => Name.GetHashCode(StringComparison.Ordinal);
    }

    private sealed class CountingEnumerable<T> : IEnumerable<T>
    {
        private readonly IEnumerable<T> source;
        public CountingEnumerable(IEnumerable<T> source) => this.source = source;
        public int EnumerationCount { get; private set; }
        public IEnumerator<T> GetEnumerator()
        {
            EnumerationCount++;
            return source.GetEnumerator();
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
