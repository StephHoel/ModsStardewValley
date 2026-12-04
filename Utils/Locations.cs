using StardewValley;

namespace Utils;

/// <summary>
/// Enumerates the currently loaded world locations and loaded interiors of
/// instantiated buildings through the public Stardew Valley 1.6 API.
/// </summary>
public static class Locations
{
    /// <summary>
    /// Gets each loaded location instance once.
    /// </summary>
    /// <remarks>
    /// Locations outside <see cref="Game1.locations"/> and interiors not exposed
    /// by <see cref="GameLocation.GetInstancedBuildingInteriors"/> are not loaded
    /// by this method. Non-instanced interiors already present in
    /// <see cref="Game1.locations"/> are included as ordinary locations.
    /// </remarks>
    public static IEnumerable<GameLocation> GetLocations()
    {
        // Location identity is instance-based. Do not rely on a GameLocation
        // implementation overriding Equals/GetHashCode consistently.
        var visited = new HashSet<GameLocation>(ReferenceEqualityComparer.Instance);

        foreach (var location in Game1.locations)
        {
            if (location is null || !visited.Add(location))
                continue;

            yield return location;

            // This public API exposes instantiated building interiors which
            // aren't necessarily listed as top-level entries in Game1.locations.
            foreach (var interior in location.GetInstancedBuildingInteriors())
            {
                if (interior is null || !visited.Add(interior))
                    continue;

                yield return interior;
            }
        }
    }
}
