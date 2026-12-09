using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The ordered sets' configurations, each running its contract's suite: the five search trees, the AVL tree
// under both its run-time and its static order (S12), and the skip list, a realization that is not a tree
// (R5).
public static partial class OrderedSetContracts
{
    /// <summary>The unbalanced search tree.</summary>
    public sealed class BinarySearchTreeOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new BinarySearchTree<int>();
    }

    /// <summary>The AVL tree over its runtime comparer.</summary>
    public sealed class AvlTreeOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new AvlTree<int>();
    }

    // The order bound statically (S12): the same AVL engine over a struct comparer, the comparison inlined.
    /// <summary>The AVL tree with its order a struct comparer.</summary>
    public sealed class AvlTreeNaturalOrderOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new AvlTree<int, NaturalOrderComparer<int>>(default);
    }

    /// <summary>The treap.</summary>
    public sealed class TreapOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new Treap<int>(new Random(Seed));
    }

    // Not a tree (R5): a sorted linked list with random express lanes, under the same removable contract.
    /// <summary>The skip list under the removable ordered-set contract.</summary>
    /// <summary>The skip list.</summary>
    public sealed class SkipListOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new SkipList<int>(new Random(Seed));
    }

    /// <summary>The sorted array, the problem-minimal arm.</summary>
    public sealed class SortedArrayOrderedSetContract : RemovableOrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new SortedArraySet<int>();
    }

    /// <summary>The left-leaning red-black tree, insertions only.</summary>
    public sealed class LeftLeaningRedBlackTreeOrderedSetContract : OrderedSetContractTests
    {
        protected override IOrderedSet<int> Create() => new LeftLeaningRedBlackTree<int>();
    }

    /// <summary>The order-statistic treap.</summary>
    public sealed class OrderStatisticTreapOrderedSetContract : RemovableOrderedSetContractTests
    {
        [Fact]
        public void SelectAndRankOf_FollowTheModelsOrder()
        {
            IOrderStatisticSet<int> set = new OrderStatisticTreap<int>(new Random(Seed));
            var model = new SortedSet<int>();
            var random = new Random(Seed + 2);

            for (var operation = 0; operation < Operations; operation++)
            {
                var value = random.Next(Values);

                if (random.Next(3) == 0)
                {
                    Assert.Equal(model.Remove(value), set.TryDelete(value));
                }
                else
                {
                    set.Insert(value);
                    model.Add(value);
                }
            }

            var ordered = model.ToArray();
            Assert.Equal(ordered, Enumerable.Range(0, set.Count).Select(set.Select));
            Assert.All(Enumerable.Range(0, Values), value => Assert.Equal(ordered.Count(held => held < value), set.RankOf(value)));
        }

        protected override IOrderedSet<int> Create() => new OrderStatisticTreap<int>(new Random(Seed));
    }
}
