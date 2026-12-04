using Utils;
using Xunit;

namespace StardewValley
{
    // Minimal test doubles keep the shared enumeration logic testable without
    // requiring a locally installed Stardew Valley game assembly in CI.
    public class GameLocation
    {
        private readonly IEnumerable<GameLocation> interiors;

        public GameLocation(params GameLocation[] interiors)
        {
            this.interiors = interiors;
        }

        public string? EqualityKey { get; set; }

        public int InteriorEnumerationCount { get; private set; }

        public virtual IEnumerable<GameLocation> GetInstancedBuildingInteriors()
        {
            InteriorEnumerationCount++;
            return interiors;
        }

        public override bool Equals(object? obj)
            => obj is GameLocation other
                && EqualityKey is not null
                && EqualityKey == other.EqualityKey;

        public override int GetHashCode()
            => EqualityKey?.GetHashCode() ?? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);
    }

    public static class Game1
    {
        public static IList<GameLocation> locations { get; set; } = new List<GameLocation>();
    }
}

namespace ModsStardewValley.Tests.Utils
{
    public class LocationsTests
    {
        [Fact]
        public void GetLocations_IncludesTopLevelLocationsAndInstancedInteriors()
        {
            var farmhouse = new StardewValley.GameLocation();
            var shedInterior = new StardewValley.GameLocation();
            var farm = new StardewValley.GameLocation(shedInterior);
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                farm,
                farmhouse
            };

            var result = Locations.GetLocations().ToList();

            Assert.Equal(new[] { farm, shedInterior, farmhouse }, result);
        }

        [Fact]
        public void GetLocations_ReturnsEachInstanceOnlyOnce()
        {
            var sharedInterior = new StardewValley.GameLocation();
            var first = new StardewValley.GameLocation(sharedInterior, sharedInterior);
            var second = new StardewValley.GameLocation(sharedInterior);
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                first,
                first,
                second,
                sharedInterior
            };

            var result = Locations.GetLocations().ToList();

            Assert.Equal(new[] { first, sharedInterior, second }, result);
            Assert.Equal(result.Count, result.Distinct(ReferenceEqualityComparer.Instance).Count());
        }

        [Fact]
        public void GetLocations_IncludesVanillaAndCustomBuildingInteriors()
        {
            var vanillaShedInterior = new StardewValley.GameLocation();
            var customBuildingInterior = new StardewValley.GameLocation();
            var farm = new StardewValley.GameLocation(vanillaShedInterior);
            var customFarm = new StardewValley.GameLocation(customBuildingInterior);
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                farm,
                customFarm
            };

            var result = Locations.GetLocations().ToList();

            Assert.Equal(
                new[] { farm, vanillaShedInterior, customFarm, customBuildingInterior },
                result);
        }

        [Fact]
        public void GetLocations_PreservesDifferentInstancesThatCompareEqual()
        {
            var first = new StardewValley.GameLocation { EqualityKey = "same-location" };
            var second = new StardewValley.GameLocation { EqualityKey = "same-location" };
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                first,
                second
            };

            var result = Locations.GetLocations().ToList();

            Assert.Equal(first, second);
            Assert.NotSame(first, second);
            Assert.Equal(2, result.Count);
            Assert.Same(first, result[0]);
            Assert.Same(second, result[1]);
        }

        [Fact]
        public void GetLocations_IncludesCustomLoadedLocations()
        {
            var customLocation = new StardewValley.GameLocation();
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                customLocation
            };

            Assert.Same(customLocation, Assert.Single(Locations.GetLocations()));
        }

        [Fact]
        public void GetLocations_DoesNotInventUnloadedLocations()
        {
            var loaded = new StardewValley.GameLocation();
            _ = new StardewValley.GameLocation();
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                loaded
            };

            Assert.Same(loaded, Assert.Single(Locations.GetLocations()));
        }

        [Fact]
        public void GetLocations_DoesNotEnumerateTheSameParentInteriorsMoreThanOnce()
        {
            var interior = new StardewValley.GameLocation();
            var farm = new StardewValley.GameLocation(interior);
            StardewValley.Game1.locations = new List<StardewValley.GameLocation>
            {
                farm,
                farm
            };

            var result = Locations.GetLocations().ToList();

            Assert.Equal(new[] { farm, interior }, result);
            Assert.Equal(1, farm.InteriorEnumerationCount);
        }

        [Fact]
        public void GetLocations_DoesNotEnumerateInteriorsUntilEnumerationStarts()
        {
            var farm = new StardewValley.GameLocation(new StardewValley.GameLocation());
            StardewValley.Game1.locations = new List<StardewValley.GameLocation> { farm };

            var locations = Locations.GetLocations();

            Assert.Equal(0, farm.InteriorEnumerationCount);

            using var enumerator = locations.GetEnumerator();
            Assert.True(enumerator.MoveNext());
            Assert.Same(farm, enumerator.Current);
            Assert.Equal(0, farm.InteriorEnumerationCount);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(1, farm.InteriorEnumerationCount);
        }
    }
}
