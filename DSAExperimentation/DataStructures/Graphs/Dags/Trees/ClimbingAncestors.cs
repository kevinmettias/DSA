using DSAExperimentation.DataStructures.Capabilities.Ancestry;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// Lowest common ancestors by climbing (program S; the problem-minimal arm of ILowestCommonAncestors): each node's
// parent and depth, and a query that raises the deeper node to the other's depth and then raises both a level at a
// time until they meet - O(n) preparation and O(depth) a query, with no table and no range structure. It wins on a
// shallow tree, and a chain shows where it stops.
/// <summary>Lowest-common-ancestor queries by climbing parent links from both nodes until they meet.</summary>
public sealed class ClimbingAncestors : ILowestCommonAncestors
{
    private readonly int[] _parent;
    private readonly int[] _depth;

    /// <inheritdoc/>
    public int Count => _depth.Length;

    /// <summary>Records every node's parent and depth from a tour.</summary>
    /// <param name="tour">The tree's pre-order tour.</param>
    public ClimbingAncestors(PreOrderTour tour)
    {
        ArgumentNullException.ThrowIfNull(tour);
        _parent = [.. Enumerable.Range(0, tour.NodeCount).Select(tour.ParentOf)];
        _depth = TourDepths.Of(tour);
    }

    /// <inheritdoc/>
    public int Find(int first, int second)
    {
        while (_depth[first] > _depth[second])
        {
            first = _parent[first];
        }

        while (_depth[second] > _depth[first])
        {
            second = _parent[second];
        }

        while (first != second)
        {
            (first, second) = (_parent[first], _parent[second]);
        }

        return first;
    }
}
