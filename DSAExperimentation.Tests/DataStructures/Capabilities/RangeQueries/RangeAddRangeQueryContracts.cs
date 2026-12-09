using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The range-add range query's configurations, each running RangeAddRangeQueryContractTests (program S): the range
// Fenwick tree over the product group, the lazy segment tree, the difference trees over the general Fenwick tree and
// over the dedicated sum tree, the dedicated sum range tree, and the plain array.
public static partial class RangeAddRangeQueryContracts
{
    /// <summary>The Fenwick tree over the product group of differences and weighted differences.</summary>
    public sealed class RangeFenwick : RangeAddRangeQueryContractTests<RangeFenwickTree<long, Addition<long>>>
    {
        protected override RangeFenwickTree<long, Addition<long>> Create(int count) => new(count);
    }

    /// <summary>The lazy segment tree under range-add, range-sum.</summary>
    public sealed class LazySegment : RangeAddRangeQueryContractTests<LazySumSegmentTree<long>>
    {
        protected override LazySumSegmentTree<long> Create(int count) => new(count);
    }

    /// <summary>The difference sequences in two Fenwick trees under addition.</summary>
    public sealed class DifferencesInFenwickTrees : RangeAddRangeQueryContractTests<DifferenceTrees<long, FenwickTree<long, Addition<long>>>>
    {
        protected override DifferenceTrees<long, FenwickTree<long, Addition<long>>> Create(int count) => new(count, length => new(length));
    }

    /// <summary>The difference sequences in two dedicated sum Fenwick trees.</summary>
    public sealed class DifferencesInSumFenwickTrees : RangeAddRangeQueryContractTests<DifferenceTrees<long, SumFenwickTree<long>>>
    {
        protected override DifferenceTrees<long, SumFenwickTree<long>> Create(int count) => new(count, length => new(length));
    }

    /// <summary>The two difference arrays written by hand.</summary>
    public sealed class SumRangeFenwick : RangeAddRangeQueryContractTests<SumRangeFenwickTree<long>>
    {
        protected override SumRangeFenwickTree<long> Create(int count) => new(count);
    }

    /// <summary>The plain array.</summary>
    public sealed class PlainArray : RangeAddRangeQueryContractTests<RangeAddArray<long>>
    {
        protected override RangeAddArray<long> Create(int count) => new(count);
    }
}
