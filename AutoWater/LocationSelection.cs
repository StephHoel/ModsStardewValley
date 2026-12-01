namespace StephHoel.AutoWater;

internal static class LocationSelection
{
    public static IEnumerable<T> GetUniqueLocations<T>(IEnumerable<T?>? locations)
        where T : class
    {
        if (locations is null)
            yield break;

        var visited = new HashSet<T>(ReferenceEqualityComparer.Instance);

        foreach (var location in locations)
        {
            if (location is not null && visited.Add(location))
                yield return location;
        }
    }
}
