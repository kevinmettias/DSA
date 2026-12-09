using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Algorithms.Sequences;

// LC 1314's block sums over 1..9 at radius 1, the same over every rectangle query: each cell's 3 by 3 block,
// clipped at the edges.
public sealed partial class RectangleReadingsTests
{
    private static readonly int[][] Matrix = [[1, 2, 3], [4, 5, 6], [7, 8, 9]];
    private static readonly int[][] Blocks = [[12, 21, 16], [27, 45, 33], [24, 39, 28]];

    [Fact]
    public void BlockTotals_EveryQuery_ReadsTheClippedBlocks() =>
        Assert.All(
            [
                RectangleReadings.BlockTotals<MatrixPrefixSums<int, Addition<int>>, int>(new(Matrix), 1),
                RectangleReadings.BlockTotals<RowPrefixSums<int, Addition<int>>, int>(new(Matrix), 1),
                RectangleReadings.BlockTotals<MatrixFenwickTree<int, Addition<int>>, int>(new(Matrix), 1),
                RectangleReadings.BlockTotals<MatrixScan<int, Addition<int>>, int>(new(Matrix), 1),
            ],
            blocks => Assert.Equal(Blocks, blocks));

    [Fact]
    public void BlockTotals_ANegativeRadius_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RectangleReadings.BlockTotals<MatrixScan<int, Addition<int>>, int>(new(Matrix), -1));
}
