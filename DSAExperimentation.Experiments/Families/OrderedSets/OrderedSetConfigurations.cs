using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Experiments.Families.OrderedSets;

// The ordered sets (program S; phase 5): the AVL tree under its runtime and struct comparers, the unbalanced search
// tree, the treap, the skip list and the sorted array, and the composed search tree under three balance policies
// with and without subtree sizes, each running OrderedSetContractTests or its removable refinement.
/// <summary>The ordered set family's configurations.</summary>
[Family(typeof(IOrderedSet<int>), LawSuite = "RemovableOrderedSetContractTests", Benchmark = "OrderedSetImplementationBenchmarks")]
[UnbuiltConfiguration(
    "ComposedRedBlackTree",
    Rung.Closed,
    ConfigurationRole.General,
    ConfigurationStatus.Excluded,
    "The left-leaning tree deletes top-down, but the composed tree repairs only on the way up, so a red-black policy could insert and not delete.")]
[UnbuiltConfiguration(
    "ComposedWeightBalancedTree",
    Rung.Closed,
    ConfigurationRole.General,
    ConfigurationStatus.Excluded,
    "Its balance reads the size summary, which couples the balance and augmentation dimensions, and nothing asks for it.")]
[UnbuiltConfiguration(
    "ComposedIntervalTree",
    Rung.Closed,
    ConfigurationRole.General,
    ConfigurationStatus.Excluded,
    "Duplicate starts and a payload per interval make it no ordered set, and `IIntervalOverlaps` already holds it.")]
public static class OrderedSetConfigurations
{
    /// <summary>The AVL tree over its runtime comparer.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("AvlTree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static AvlTree<int> AvlTree() => new();

    /// <summary>The AVL tree over a struct comparer.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("AvlTreeStructComparer", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static AvlTree<int, NaturalOrderComparer<int>> AvlTreeStructComparer() => new(default);

    /// <summary>The unbalanced search tree.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("UnbalancedTree", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static BinarySearchTree<int> UnbalancedTree() => new();

    /// <summary>The treap.</summary>
    /// <param name="treeSeed">The seed the priorities are drawn from.</param>
    /// <returns>An empty set.</returns>
    [Configuration("Treap", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static Treap<int> Treap(int treeSeed) => new(new Random(treeSeed));

    /// <summary>The skip list.</summary>
    /// <param name="treeSeed">The seed the tower heights are drawn from.</param>
    /// <returns>An empty set.</returns>
    [Configuration("SkipList", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SkipList<int> SkipList(int treeSeed) => new(new Random(treeSeed));

    /// <summary>The sorted array.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("SortedArray", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SortedArraySet<int> SortedArray() => new();

    /// <summary>The left-leaning red-black tree, insertions only.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("LeftLeaningRedBlackTree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuite = "OrderedSetContractTests")]
    public static LeftLeaningRedBlackTree<int> LeftLeaningRedBlackTree() => new();

    /// <summary>The order-statistic treap.</summary>
    /// <param name="treeSeed">The seed the priorities are drawn from.</param>
    /// <returns>An empty set.</returns>
    [Configuration("OrderStatisticTreap", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static OrderStatisticTreap<int> OrderStatisticTreap(int treeSeed) => new(new Random(treeSeed));

    /// <summary>The composed tree, unbalanced, without augmentation.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedUnbalancedTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ComposedSearchTree<int, RuntimeComparer<int>, NoBalance, NoAugmentation<int>, EmptySummary> ComposedUnbalancedTree() =>
        new(new RuntimeComparer<int>(Comparer<int>.Default), default);

    /// <summary>The composed tree, unbalanced, keeping subtree sizes.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedUnbalancedSized", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static ComposedSearchTree<int, NaturalOrderComparer<int>, NoBalance, SubtreeSize<int>, int> ComposedUnbalancedSized() =>
        new(default, default);

    /// <summary>The composed tree under AVL's balance, without augmentation.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedAvlTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, NoAugmentation<int>, EmptySummary> ComposedAvlTree() =>
        new(default, default);

    /// <summary>The composed tree under AVL's balance, keeping subtree sizes.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedAvlSized", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int> ComposedAvlSized() =>
        new(default, default);

    /// <summary>The composed tree under the treap's balance, without augmentation.</summary>
    /// <param name="treeSeed">The seed the priorities are drawn from.</param>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedTreap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ComposedSearchTree<int, RuntimeComparer<int>, PriorityBalance, NoAugmentation<int>, EmptySummary> ComposedTreap(int treeSeed) =>
        new(new RuntimeComparer<int>(Comparer<int>.Default), new PriorityBalance(new Random(treeSeed)));

    /// <summary>The composed tree under the treap's balance, keeping subtree sizes.</summary>
    /// <param name="treeSeed">The seed the priorities are drawn from.</param>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedTreapSized", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static ComposedSearchTree<int, NaturalOrderComparer<int>, PriorityBalance, SubtreeSize<int>, int> ComposedTreapSized(int treeSeed) =>
        new(default, new PriorityBalance(new Random(treeSeed)));
}
