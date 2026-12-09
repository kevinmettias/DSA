using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The point-update rectangle laws (IPointAddRectangleQuery; program S), held by the row-composed Fenwick trees, the
// two-dimensional Fenwick tree and the scan: after seeded deltas, every rectangle's total is the direct sum of the
// updated matrix; a cell outside the matrix is refused.
public abstract class PointAddRectangleQueryContractTests<TQuery> : RectangleQueryContractTests<TQuery>
    where TQuery : IPointAddRectangleQuery<int>
{
    private const int Seed = 314;
    private const int Matrices = 10;
    private const int Deltas = 15;

    [Fact]
    public void Add_ThenQuery_IsTheUpdatedMatrixsSum()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Matrices; trial++)
        {
            var rows = RandomMatrix(random);
            var totals = Create([.. rows.Select(row => (int[])[.. row])]);

            for (var delta = 0; delta < Deltas; delta++)
            {
                var (row, column, amount) = (random.Next(rows.Length), random.Next(rows[0].Length), random.Next(-5, 6));
                totals.Add(row, column, amount);
                rows[row][column] += amount;
            }

            Assert.All(Rectangles(rows.Length, rows[0].Length), rectangle =>
                Assert.Equal(DirectSum(rows, rectangle), totals.Query(rectangle.Top, rectangle.Left, rectangle.Bottom, rectangle.Right)));
        }
    }

    // Below the last row and past the last column: each bound is checked, not only the one a row's own structure
    // would refuse anyway.
    [Fact]
    public void Add_ACellOutsideTheMatrix_IsRefused()
    {
        var totals = Create([[1, 2], [3, 4]]);

        Assert.Throws<ArgumentOutOfRangeException>(() => totals.Add(2, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => totals.Add(0, 2, 1));
    }
}
