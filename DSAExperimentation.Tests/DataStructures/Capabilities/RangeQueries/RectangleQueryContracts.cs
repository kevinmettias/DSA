using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The rectangle query's configurations (program S): the static ones run RectangleQueryContractTests - the matrix
// prefix sums, the row-composed prefix sums and the general rows over prefix sums - and the dynamic ones
// PointAddRectangleQueryContractTests, which includes it - the row-composed Fenwick trees, the general rows over
// either Fenwick tree, the two-dimensional Fenwick tree and the scan.
public static partial class RectangleQueryContracts
{
    /// <summary>The dedicated two-dimensional prefix sums.</summary>
    public sealed class MatrixPrefix : RectangleQueryContractTests<MatrixPrefixSums<int, Addition<int>>>
    {
        protected override MatrixPrefixSums<int, Addition<int>> Create(int[][] rows) => new(rows);
    }

    /// <summary>One prefix-sum array per row.</summary>
    public sealed class RowPrefix : RectangleQueryContractTests<RowPrefixSums<int, Addition<int>>>
    {
        protected override RowPrefixSums<int, Addition<int>> Create(int[][] rows) => new(rows);
    }

    /// <summary>The general rows, each a prefix-sum array.</summary>
    public sealed class RowsOfPrefixSums : RectangleQueryContractTests<RowRangeQueries<int, Addition<int>, PrefixSums<int, Addition<int>>>>
    {
        protected override RowRangeQueries<int, Addition<int>, PrefixSums<int, Addition<int>>> Create(int[][] rows) => new(rows, row => new(row));
    }

    /// <summary>One Fenwick tree per row.</summary>
    public sealed class RowFenwick : PointAddRectangleQueryContractTests<RowFenwickTrees<int, Addition<int>>>
    {
        protected override RowFenwickTrees<int, Addition<int>> Create(int[][] rows) => new(rows);
    }

    /// <summary>The general rows, each a Fenwick tree over the addition group.</summary>
    public sealed class RowsOfFenwickTrees : PointAddRectangleQueryContractTests<RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>>>
    {
        protected override RowPointAddRangeQueries<int, Addition<int>, FenwickTree<int, Addition<int>>> Create(int[][] rows) => new(rows, row => new(row));
    }

    /// <summary>The general rows, each the dedicated sum Fenwick tree.</summary>
    public sealed class RowsOfSumFenwickTrees : PointAddRectangleQueryContractTests<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>>
    {
        protected override RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>> Create(int[][] rows) => new(rows, row => new(row));
    }

    /// <summary>The two-dimensional Fenwick tree.</summary>
    public sealed class MatrixFenwick : PointAddRectangleQueryContractTests<MatrixFenwickTree<int, Addition<int>>>
    {
        protected override MatrixFenwickTree<int, Addition<int>> Create(int[][] rows) => new(rows);
    }

    /// <summary>The scan of the cells.</summary>
    public sealed class Scan : PointAddRectangleQueryContractTests<MatrixScan<int, Addition<int>>>
    {
        protected override MatrixScan<int, Addition<int>> Create(int[][] rows) => new(rows);
    }
}
