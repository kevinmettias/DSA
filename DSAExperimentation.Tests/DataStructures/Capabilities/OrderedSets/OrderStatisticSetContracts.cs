using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Sorted;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.OrderedSets;

// The order-statistic set's configurations, each running OrderStatisticSetContractTests (program S): the treap,
// a balanced tree augmented with sizes; the sorted array, no tree; and the Fenwick counts, specialized to the
// universe's integers.
public static partial class OrderStatisticSetContracts
{
    private const int Seed = 2026;

    /// <summary>The size-augmented treap.</summary>
    public sealed class Treap : OrderStatisticSetContractTests<OrderStatisticTreap<int>>
    {
        protected override OrderStatisticTreap<int> Create() => new(new Random(Seed));
    }

    /// <summary>The sorted array.</summary>
    public sealed class SortedArray : OrderStatisticSetContractTests<SortedArraySet<int>>
    {
        protected override SortedArraySet<int> Create() => new();
    }

    /// <summary>The Fenwick counts over the universe.</summary>
    public sealed class FenwickCounts : OrderStatisticSetContractTests<FenwickOrderStatisticSet>
    {
        protected override FenwickOrderStatisticSet Create() => new(Universe);
    }
}
