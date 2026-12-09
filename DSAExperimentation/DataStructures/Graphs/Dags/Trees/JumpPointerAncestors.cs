using DSAExperimentation.DataStructures.Capabilities.Ancestry;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// Lowest common ancestors by jump pointers (program S; the dedicated arm of ILowestCommonAncestors; binary lifting):
// each node keeps its ancestor 2^k levels up for every k, so the deeper of two nodes rises to the other's depth in one
// jump per bit of the difference, and then both rise together by every jump that leaves them apart, ending one below
// the ancestor. O(n log n) preparation and O(log n) a query, with no tour position and no range structure - the tree's
// own parent relation, tabled.
/// <summary>Lowest-common-ancestor queries by tables of each node's ancestors at every power-of-two distance.</summary>
public sealed class JumpPointerAncestors : ILowestCommonAncestors
{
    private readonly int[] _depth;

    // _jumps[k][node] is node's ancestor 2^k levels up, or the root when the tree is not that deep.
    private readonly int[][] _jumps;

    /// <inheritdoc/>
    public int Count => _depth.Length;

    /// <summary>Tables every node's power-of-two ancestors from a tour.</summary>
    /// <param name="tour">The tree's pre-order tour.</param>
    public JumpPointerAncestors(PreOrderTour tour)
    {
        ArgumentNullException.ThrowIfNull(tour);
        _depth = TourDepths.Of(tour);
        _jumps = JumpsOf(tour);
    }

    /// <inheritdoc/>
    public int Find(int first, int second)
    {
        var (deeper, shallower) = DeeperFirst(first, second);
        var level = Lift(deeper, _depth[deeper] - _depth[shallower]);

        if (level == shallower)
        {
            return level;
        }

        return MeetingAbove(level, shallower);
    }

    // The two nodes, the deeper first.
    private (int Deeper, int Shallower) DeeperFirst(int first, int second)
    {
        if (_depth[first] < _depth[second])
        {
            return (second, first);
        }

        return (first, second);
    }

    // The node a given number of levels above another, one jump per set bit of the distance.
    private int Lift(int node, int distance)
    {
        for (var level = 0; distance > 0; level++, distance >>= 1)
        {
            if ((distance & 1) == 1)
            {
                node = _jumps[level][node];
            }
        }

        return node;
    }

    // Two distinct nodes at one depth rise together by every jump that leaves them apart, ending one below where they
    // meet.
    private int MeetingAbove(int deeper, int shallower)
    {
        for (var level = _jumps.Length - 1; level >= 0; level--)
        {
            if (_jumps[level][deeper] != _jumps[level][shallower])
            {
                (deeper, shallower) = (_jumps[level][deeper], _jumps[level][shallower]);
            }
        }

        return _jumps[0][deeper];
    }

    private static int[][] JumpsOf(PreOrderTour tour)
    {
        var count = tour.NodeCount;
        var deepestPossible = Math.Max(1, count - 1);
        var levels = int.Log2(deepestPossible) + 1;
        var jumps = new int[levels][];
        jumps[0] = new int[count];
        var root = tour.NodeAt(0);
        jumps[0][root] = root;

        for (var position = 1; position < count; position++)
        {
            var node = tour.NodeAt(position);
            jumps[0][node] = tour.ParentOf(node);
        }

        for (var level = 1; level < levels; level++)
        {
            var below = jumps[level - 1];
            jumps[level] = [.. below.Select(halfway => below[halfway])];
        }

        return jumps;
    }
}
