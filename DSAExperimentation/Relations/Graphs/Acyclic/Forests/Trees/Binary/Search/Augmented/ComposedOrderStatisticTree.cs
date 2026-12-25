using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The composed search tree answering by rank (program S, R6): the same engine, over an augmentation whose summary
// counts, with Select and RankOf as descents that read the left subtree's count at each node. It holds a
// ComposedSearchTree rather than re-implementing it - one engine, two entry points - because C# cannot make the
// general tree state IOrderStatisticSet only when its augmentation counts. Over PriorityBalance and SubtreeSize it
// is OrderStatisticTreap's configuration; over HeightBalance it is the combination no dedicated tree has, rank and
// selection in a guaranteed O(log n) rather than an expected one.
//
// Select trusts the counts to describe the tree; an augmentation whose CountOf breaks that law can send the descent
// past a leaf, which is refused rather than read as a missing node.
/// <summary>A composed search tree whose augmentation counts, answering rank and selection queries.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TComparer">The order, a struct comparer.</typeparam>
/// <typeparam name="TBalance">The balance policy.</typeparam>
/// <typeparam name="TAugment">The augmentation, whose summary tells a subtree's size.</typeparam>
/// <typeparam name="TSummary">The summary each node keeps of its subtree.</typeparam>
public sealed class ComposedOrderStatisticTree<TValue, TComparer, TBalance, TAugment, TSummary> : IOrderStatisticSet<TValue>
    where TComparer : struct, IComparer<TValue>
    where TBalance : struct, ISearchTreeBalance
    where TAugment : struct, ICountingAugmentation<TValue, TSummary>
{
    private const string CountsDisagreeMessage = "The augmentation's counts disagree with the tree's shape.";

    private readonly TComparer _comparer;

    /// <inheritdoc/>
    public int Count => Tree.Count;

    // The engine this tree reads, for the tests' invariant walk.
    internal ComposedSearchTree<TValue, TComparer, TBalance, TAugment, TSummary> Tree { get; }

    /// <summary>Creates an empty tree over an order and a balance policy.</summary>
    /// <param name="comparer">The order the tree keeps.</param>
    /// <param name="balance">The balance policy, such as a priority balance over its random stream.</param>
    public ComposedOrderStatisticTree(TComparer comparer, TBalance balance)
    {
        _comparer = comparer;
        Tree = new(comparer, balance);
    }

    /// <inheritdoc/>
    public void Insert(TValue value) => Tree.Insert(value);

    /// <inheritdoc/>
    public bool Has(TValue value) => Tree.Has(value);

    /// <inheritdoc/>
    public bool TryDelete(TValue value) => Tree.TryDelete(value);

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => Tree.TryGetMinimum(out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => Tree.TryGetMaximum(out value);

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The augmentation's counts do not describe the tree.</exception>
    public TValue Select(int rank)
    {
        RequireMemberRank(rank);
        var node = Tree.Root;

        while (node is not null)
        {
            var below = CountOf(node.Left);

            if (rank == below)
            {
                return node.Value;
            }

            if (rank < below)
            {
                node = node.Left;
            }
            else
            {
                rank -= below + 1;
                node = node.Right;
            }
        }

        throw new InvalidOperationException(CountsDisagreeMessage);
    }

    private void RequireMemberRank(int rank)
    {
        if ((uint)rank >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rank), rank, OrderStatisticConstants.RankMessage);
        }
    }

    /// <inheritdoc/>
    public int RankOf(TValue value)
    {
        var rank = 0;
        var node = Tree.Root;

        while (node is not null)
        {
            if (_comparer.Compare(value, node.Value) <= 0)
            {
                node = node.Left;
                continue;
            }

            rank += CountOf(node.Left) + 1;
            node = node.Right;
        }

        return rank;
    }

    private static int CountOf(SearchTreeNode<TValue, TSummary>? node) =>
        TAugment.CountOf(SearchTreeRotator<TValue, TSummary, TBalance, TAugment>.SummaryOf(node));
}
