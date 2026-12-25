using DSAExperimentation.DataStructures.Capabilities.Intervals;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The augmented search tree as an interval collection (program S; the tree arm of IIntervalOverlaps): the interval
// search tree, a treap whose subtrees each know their largest end, holding each added interval with its arrival
// number. The tree carries a value per interval, which the contract does not ask for, so this configuration states
// the contract and forwards, and the forwarding is part of the arm's measured cost.
/// <summary>Closed integer intervals in the interval search tree.</summary>
public sealed class IntervalSearchTreeOverlaps : IIntervalOverlaps<int>
{
    private readonly IntervalSearchTree<int> _tree;

    /// <summary>The number of intervals added.</summary>
    public int Count => _tree.Count;

    /// <summary>Builds an empty tree whose priorities come from a seeded source.</summary>
    /// <param name="random">The priority source.</param>
    public IntervalSearchTreeOverlaps(Random random) => _tree = new(random);

    /// <inheritdoc/>
    public void Add(int start, int end) => _tree.Insert(start, end, _tree.Count);

    /// <inheritdoc/>
    public bool HasOverlap(int start, int end) => _tree.TryFindOverlap(start, end, out _);
}
