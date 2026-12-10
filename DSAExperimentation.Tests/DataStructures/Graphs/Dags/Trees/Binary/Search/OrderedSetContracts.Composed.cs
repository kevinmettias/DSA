using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The composed search tree's configurations under the removable contract (program S, R6): each of the three balance
// policies with each of the two augmentations, the order a struct comparer. The unsized three are the dedicated
// unbalanced tree, AVL tree and treap as configurations of one engine; the sized three carry the summary the
// order-statistic tree descends by, held here to the plain ordered-set laws as well.
public static partial class OrderedSetContracts
{
    /// <summary>The composed tree, unbalanced, without augmentation.</summary>
    public sealed class ComposedUnbalancedOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() =>
            new ComposedSearchTree<int, NaturalOrderComparer<int>, NoBalance, NoAugmentation<int>, EmptySummary>(default, default);
    }

    /// <summary>The composed tree, unbalanced, keeping subtree sizes.</summary>
    public sealed class ComposedUnbalancedSizedOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() =>
            new ComposedSearchTree<int, NaturalOrderComparer<int>, NoBalance, SubtreeSize<int>, int>(default, default);
    }

    /// <summary>The composed tree under AVL's balance, without augmentation.</summary>
    public sealed class ComposedAvlOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() =>
            new ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, NoAugmentation<int>, EmptySummary>(default, default);
    }

    /// <summary>The composed tree under AVL's balance, keeping subtree sizes.</summary>
    public sealed class ComposedAvlSizedOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() =>
            new ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int>(default, default);
    }

    /// <summary>The composed tree under the treap's balance, without augmentation.</summary>
    public sealed class ComposedTreapOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() =>
            new ComposedSearchTree<int, NaturalOrderComparer<int>, PriorityBalance, NoAugmentation<int>, EmptySummary>(
                default, new PriorityBalance(new Random(Seed)));
    }

    /// <summary>The composed tree under the treap's balance, keeping subtree sizes.</summary>
    public sealed class ComposedTreapSizedOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() =>
            new ComposedSearchTree<int, NaturalOrderComparer<int>, PriorityBalance, SubtreeSize<int>, int>(
                default, new PriorityBalance(new Random(Seed)));
    }
}
