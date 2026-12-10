using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Sorted;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The order-statistic experiment (program S; ARCHITECTURE 21.10): seeded values from 0 to Count - 1 inserted into
// every implementation of IOrderStatisticSet through one generic loop with periodic Select and RankOf - the treap,
// a balanced tree augmented with sizes (the baseline); the sorted array, whose insert shifts later members; and
// the Fenwick counts, specialized to the values' universe. Each arm builds its set from empty. The composed
// order-statistic tree (R6) runs twice: under the treap's balance, over the treap's comparer object and seed, so it
// differs from the baseline only in the composition; and under AVL's, the combination no dedicated tree has.
public class OrderStatisticImplementationBenchmarks
{
    private const int Seed = 315;

    private int[] _values = null!;

    [Params(1_000, 20_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Count).Select(_ => random.Next(Count))];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] Treap() => OrderStatisticRun.Of(new OrderStatisticTreap<int>(new Random(Seed)), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SortedArray() => OrderStatisticRun.Of(new SortedArraySet<int>(), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] FenwickCounts() => OrderStatisticRun.Of(new FenwickOrderStatisticSet(Count), _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] ComposedTreap() =>
        OrderStatisticRun.Of(
            new ComposedOrderStatisticTree<int, RuntimeComparer<int>, PriorityBalance, SubtreeSize<int>, int>(
                new(Comparer<int>.Default), new PriorityBalance(new Random(Seed))),
            _values);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] ComposedAvl() =>
        OrderStatisticRun.Of(
            new ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int>(default, default),
            _values);
}
