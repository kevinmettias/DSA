using DSAExperimentation.DataStructures.Capabilities.Ancestry;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// Lowest common ancestors through any range minimum (program S; the general arm of ILowestCommonAncestors): the
// technique PreOrderLowestCommonAncestor hard-wires to its segment tree - the smallest parent position over a stretch
// of the pre-order tour is the ancestor's - with the structure answering that minimum injected. A sparse table answers
// it in O(1) after O(n log n) preparation, a segment tree in O(log n) after O(n), so the range-query family's arms
// become this family's configurations.
/// <summary>Lowest-common-ancestor queries as range minima of parent positions over a pre-order tour.</summary>
/// <typeparam name="TRangeMinimum">The range-minimum structure over the tour's parent positions.</typeparam>
public sealed class TourAncestors<TRangeMinimum> : ILowestCommonAncestors
    where TRangeMinimum : IRangeQuery<int>
{
    private readonly PreOrderTour _tour;
    private readonly TRangeMinimum _parentPositions;

    /// <inheritdoc/>
    public int Count => _tour.NodeCount;

    /// <summary>Prepares the queries over a tour, building the range minimum over its parent positions.</summary>
    /// <param name="tour">The tree's pre-order tour.</param>
    /// <param name="build">Builds the range-minimum structure over the parent position at each tour position.</param>
    public TourAncestors(PreOrderTour tour, Func<IReadOnlyList<int>, TRangeMinimum> build)
    {
        ArgumentNullException.ThrowIfNull(tour);
        ArgumentNullException.ThrowIfNull(build);
        _tour = tour;
        _parentPositions = build(PreOrderLowestCommonAncestor.ParentPositions(tour));
    }

    /// <inheritdoc/>
    public int Find(int first, int second)
    {
        if (first == second)
        {
            return first;
        }

        return AncestorOfDistinct(first, second);
    }

    // Two distinct nodes' ancestor: the node at the least parent position strictly after the earlier and up to the later.
    private int AncestorOfDistinct(int first, int second)
    {
        var (firstPosition, secondPosition) = (_tour.PositionOf(first), _tour.PositionOf(second));
        var (earlier, later) = (Math.Min(firstPosition, secondPosition), Math.Max(firstPosition, secondPosition));
        var ancestorPosition = _parentPositions.Query(earlier + 1, later);

        return _tour.NodeAt(ancestorPosition);
    }
}
