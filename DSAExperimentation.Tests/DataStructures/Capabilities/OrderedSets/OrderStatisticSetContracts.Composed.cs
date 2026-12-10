using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.OrderedSets;

// The composed order-statistic tree's configurations (program S, R6): the treap's balance with sizes, the
// OrderStatisticTreap's configuration of the general engine, and AVL's balance with sizes, the combination no
// dedicated tree has.
public static partial class OrderStatisticSetContracts
{
    /// <summary>The composed tree under the treap's balance, counting by subtree sizes.</summary>
    public sealed class ComposedTreap
        : OrderStatisticSetContractTests<ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, PriorityBalance, SubtreeSize<int>, int>>
    {
        protected override ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, PriorityBalance, SubtreeSize<int>, int> Create() =>
            new(default, new PriorityBalance(new Random(Seed)));
    }

    /// <summary>The composed tree under AVL's balance, counting by subtree sizes.</summary>
    public sealed class ComposedAvl
        : OrderStatisticSetContractTests<ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int>>
    {
        protected override ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int> Create() =>
            new(default, default);
    }
}
