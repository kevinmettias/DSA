using DSAExperimentation.DataStructures.Associative.Intervals;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Intervals;

// The interval collections' configurations, each running IntervalOverlapsContractTests (program S): the merged
// sorted array, the interval search tree, coverage counts in the range Fenwick tree, the lazy segment tree and the
// plain array, and the scanned list.
public static partial class IntervalOverlapsContracts
{
    private const int TreeSeed = 12;

    /// <summary>The merged, sorted interval set.</summary>
    public sealed class Merged : IntervalOverlapsContractTests<IntervalSet<int>>
    {
        protected override IntervalSet<int> Create(int universe) => new();
    }

    /// <summary>The interval search tree.</summary>
    public sealed class Tree : IntervalOverlapsContractTests<IntervalSearchTreeOverlaps>
    {
        protected override IntervalSearchTreeOverlaps Create(int universe) => new(new Random(TreeSeed));
    }

    /// <summary>Coverage counts in the range Fenwick tree.</summary>
    public sealed class CoverageInRangeFenwick : IntervalOverlapsContractTests<CoverageOverlaps<RangeFenwickTree<long, Addition<long>>>>
    {
        protected override CoverageOverlaps<RangeFenwickTree<long, Addition<long>>> Create(int universe) => new(universe, length => new(length));
    }

    /// <summary>Coverage counts in the lazy segment tree.</summary>
    public sealed class CoverageInLazySegment : IntervalOverlapsContractTests<CoverageOverlaps<LazySumSegmentTree<long>>>
    {
        protected override CoverageOverlaps<LazySumSegmentTree<long>> Create(int universe) => new(universe, length => new(length));
    }

    /// <summary>Coverage counts in the plain array.</summary>
    public sealed class CoverageInArray : IntervalOverlapsContractTests<CoverageOverlaps<RangeAddArray<long>>>
    {
        protected override CoverageOverlaps<RangeAddArray<long>> Create(int universe) => new(universe, length => new(length));
    }

    /// <summary>The scanned list.</summary>
    public sealed class Listed : IntervalOverlapsContractTests<IntervalList<int>>
    {
        protected override IntervalList<int> Create(int universe) => new();
    }
}
