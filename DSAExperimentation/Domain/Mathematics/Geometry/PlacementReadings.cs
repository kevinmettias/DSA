using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.Domain.Mathematics.Geometry;

// The consumer the range-counting contract is written for (program S): the placements of two people (LC 3025, find
// the number of ways to place people I) where one stands at or left of and at or above the other and the rectangle
// they span holds no one else - one rectangle count per ordered pair, written once against IPointRectangleCounts
// and run unchanged over the k-d tree, the grid buckets, counts in any point-add rectangle query and the list.
/// <summary>Readings of a set of points that rely on the range-counting contract alone.</summary>
public static class PlacementReadings
{
    /// <summary>How many ordered pairs of distinct people span a rectangle holding no one else.</summary>
    /// <typeparam name="TPoints">The range counter, empty, which every person joins.</typeparam>
    /// <param name="counts">The range counter.</param>
    /// <param name="people">The people's distinct positions.</param>
    /// <returns>The number of such placements.</returns>
    public static int EmptyPlacementsOf<TPoints>(TPoints counts, IReadOnlyList<(int X, int Y)> people)
        where TPoints : IPointRectangleCounts
    {
        ArgumentNullException.ThrowIfNull(people);

        foreach (var (x, y) in people)
        {
            counts.Add(x, y);
        }

        var placements = 0;

        for (var first = 0; first < people.Count; first++)
        {
            for (var second = 0; second < people.Count; second++)
            {
                if (first != second && IsEmptyPlacement(counts, people[first], people[second]))
                {
                    placements++;
                }
            }
        }

        return placements;
    }

    // The upper-left person at or left of and at or above the lower-right one, and the two alone in their rectangle.
    private static bool IsEmptyPlacement<TPoints>(TPoints counts, (int X, int Y) upperLeft, (int X, int Y) lowerRight)
        where TPoints : IPointRectangleCounts =>
        upperLeft.X <= lowerRight.X && upperLeft.Y >= lowerRight.Y && counts.CountIn(upperLeft.X, lowerRight.Y, lowerRight.X, upperLeft.Y) == 2;
}
