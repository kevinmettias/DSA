using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Experiments.Families.OrderedSets;

// The order-statistic sets (program S; phase 5, extending the declarations to the core DSA families): the size-augmented
// treap, the sorted array and the Fenwick counts over a bounded universe, each running OrderStatisticSetContractTests;
// and the composed order-statistic tree under the treap's balance over a runtime comparer and AVL's balance over the
// natural-order comparer, the two combinations the dedicated trees do not write.
/// <summary>The order-statistic set family's configurations.</summary>
[Family(typeof(IOrderStatisticSet<int>), LawSuite = "OrderStatisticSetContractTests", Benchmark = "OrderStatisticImplementationBenchmarks")]
[UnbuiltConfiguration(
    "ComposedSizeAndSum",
    Rung.Closed,
    ConfigurationRole.General,
    ConfigurationStatus.Possible,
    "A summary pairing the subtree size with a sum would count as `SubtreeSize` does, but no consumer asks for the sum.")]
public static class OrderStatisticSetConfigurations
{
    private const int Seed = 2026;

    /// <summary>The size-augmented treap.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("Treap", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static OrderStatisticTreap<int> Treap() => new(new Random(Seed));

    /// <summary>The sorted array.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("SortedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SortedArraySet<int> SortedArray() => new();

    /// <summary>The Fenwick counts over a bounded universe.</summary>
    /// <param name="universe">How many values the universe holds.</param>
    /// <returns>An empty set.</returns>
    [Configuration("FenwickCounts", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static FenwickOrderStatisticSet FenwickCounts(int universe) => new(universe);

    /// <summary>The composed tree under the treap's balance, counting by subtree sizes.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedTreap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ComposedOrderStatisticTree<int, RuntimeComparer<int>, PriorityBalance, SubtreeSize<int>, int> ComposedTreap() =>
        new(new(Comparer<int>.Default), new PriorityBalance(new Random(Seed)));

    /// <summary>The composed tree under AVL's balance, counting by subtree sizes.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedAvl", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int> ComposedAvl() =>
        new(default, default);

    /// <summary>The composed tree under no balance, counting by subtree sizes.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("ComposedUnbalanced", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, NoBalance, SubtreeSize<int>, int> ComposedUnbalanced() =>
        new(default, default);

    /// <summary>The left-leaning red-black tree augmented with subtree sizes.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("LeftLeaningRedBlack", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static OrderStatisticLeftLeaningRedBlackTree<int> LeftLeaningRedBlack() => new();
}
