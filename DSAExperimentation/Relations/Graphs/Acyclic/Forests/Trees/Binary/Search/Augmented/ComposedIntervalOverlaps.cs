using DSAExperimentation.DataStructures.Capabilities.Intervals;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The interval tree from parts (Program Y, batch 4): the composed search tree ordered by start, with any balance and
// the largest end as its summary. Nothing of a tree is written here but the question, which reads the summaries.
// Under PriorityBalance it is IntervalSearchTree, node for node: that class writes the same order, the same
// priorities and the same summary by hand.
/// <summary>Closed integer intervals in the composed search tree, each subtree knowing its largest end.</summary>
/// <typeparam name="TBalance">The balance policy.</typeparam>
public sealed class ComposedIntervalOverlaps<TBalance> : IIntervalOverlaps<int>
    where TBalance : struct, ISearchTreeBalance
{
    private readonly ComposedSearchTree<KeptInterval, ByStart, TBalance, LargestEnd, int> _tree;

    /// <inheritdoc/>
    public int Count => _tree.Count;

    // The intervals in the tree's shape, for the test that compares it with the dedicated tree's.
    internal SearchTreeNode<KeptInterval, int>? Root => _tree.Root;

    /// <summary>Builds an empty collection over a balance policy.</summary>
    /// <param name="balance">The balance policy, such as a priority balance over its random stream.</param>
    public ComposedIntervalOverlaps(TBalance balance) => _tree = new(default, balance);

    /// <inheritdoc/>
    public void Add(int start, int end)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(end, start);
        _tree.Insert(new(start, end, _tree.Count));
    }

    // One descent. Where the left subtree's largest end reaches the question, that subtree settles it: either it holds
    // an overlap, or the interval with that end starts after the question ends, and so does everything to the right.
    /// <inheritdoc/>
    public bool HasOverlap(int start, int end)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(end, start);
        var node = _tree.Root;

        while (node is not null)
        {
            if (node.Value.Start <= end && start <= node.Value.End)
            {
                return true;
            }

            node = node.Left is { } left && left.Summary >= start ? left : node.Right;
        }

        return false;
    }
}
