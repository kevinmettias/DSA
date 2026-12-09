namespace DSAExperimentation.DataStructures.Capabilities.Spatial;

// The orthogonal range-counting question (program S): a growing multiset of integer points in the plane, asked how
// many lie inside an inclusive axis-aligned rectangle - a map's points in view, people in a placement (LC 3025),
// events in a time-and-value window. Its implementations run from a k-d tree and grid buckets to counts kept in any
// two-dimensional point-add structure over a bounded grid and a scanned list, and differ only in cost.
//
// Laws: after Add(x, y) for each point of a multiset, CountIn(minX, minY, maxX, maxY) is the number of those points,
// counted with multiplicity, with minX <= x <= maxX and minY <= y <= maxY; a rectangle with a minimum above its
// maximum holds nothing. An implementation over a bounded grid may refuse a point outside it.
/// <summary>A growing multiset of integer points, asked how many lie in an axis-aligned rectangle.</summary>
public interface IPointRectangleCounts
{
    /// <summary>The number of points added, with multiplicity.</summary>
    int Count { get; }

    /// <summary>Adds a point.</summary>
    /// <param name="x">Its x-coordinate.</param>
    /// <param name="y">Its y-coordinate.</param>
    void Add(int x, int y);

    /// <summary>How many points lie in an inclusive rectangle.</summary>
    /// <param name="minX">The least x.</param>
    /// <param name="minY">The least y.</param>
    /// <param name="maxX">The greatest x.</param>
    /// <param name="maxY">The greatest y.</param>
    /// <returns>The count, with multiplicity.</returns>
    int CountIn(int minX, int minY, int maxX, int maxY);
}
