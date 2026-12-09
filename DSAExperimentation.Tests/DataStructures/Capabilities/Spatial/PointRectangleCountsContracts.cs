using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Spatial;

// The range counters' configurations, each running PointRectangleCountsContractTests (program S): the k-d tree, the
// grid buckets, counts in the two-dimensional Fenwick tree, in the general rows over sum Fenwick trees and in the
// scan, and the list.
public static partial class PointRectangleCountsContracts
{
    private const int CellSide = 3;

    /// <summary>The k-d tree.</summary>
    public sealed class KdTree : PointRectangleCountsContractTests<PointKdTree>
    {
        protected override PointKdTree Create(int side) => new();
    }

    /// <summary>The grid buckets, in cells of a side that does not divide the grid's.</summary>
    public sealed class Buckets : PointRectangleCountsContractTests<GridBuckets>
    {
        protected override GridBuckets Create(int side) => new(CellSide);
    }

    /// <summary>Counts in the two-dimensional Fenwick tree.</summary>
    public sealed class CountsInMatrixFenwick : PointRectangleCountsContractTests<GridCounts<MatrixFenwickTree<int, Addition<int>>>>
    {
        protected override GridCounts<MatrixFenwickTree<int, Addition<int>>> Create(int side) => new(side, side, rows => new(rows));
    }

    /// <summary>Counts in the general rows over dedicated sum Fenwick trees.</summary>
    public sealed class CountsInSumFenwickRows : PointRectangleCountsContractTests<GridCounts<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>>>
    {
        protected override GridCounts<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>> Create(int side) =>
            new(side, side, rows => new(rows, row => new(row)));
    }

    /// <summary>Counts in the scan of cells.</summary>
    public sealed class CountsInScan : PointRectangleCountsContractTests<GridCounts<MatrixScan<int, Addition<int>>>>
    {
        protected override GridCounts<MatrixScan<int, Addition<int>>> Create(int side) => new(side, side, rows => new(rows));
    }

    /// <summary>The list of points.</summary>
    public sealed class Listed : PointRectangleCountsContractTests<PointList>
    {
        protected override PointList Create(int side) => new();
    }
}
