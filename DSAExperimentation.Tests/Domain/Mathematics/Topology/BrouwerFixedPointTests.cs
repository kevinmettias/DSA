using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class BrouwerFixedPointTests
{
    // One step of a random walk is such a map, and its fixed point is the stationary law: here 25, 13 and 7 parts of 45.
    [Theory]
    [InlineData(10)]
    [InlineData(200)]
    [InlineData(3000)]
    public void Near_ForOneStepOfARandomWalk_ComesToTheStationaryLaw(int grid)
    {
        double[][] steps = [[0.5, 0.3, 0.2], [0.8, 0.1, 0.1], [0.3, 0.6, 0.1]];
        double[] fixedPoint = [25.0 / 45, 13.0 / 45, 7.0 / 45];

        var near = BrouwerFixedPoint.Near(
            law => [.. Enumerable.Range(0, 3).Select(to => law.Select((chance, from) => chance * steps[from][to]).Sum())], 3, grid);

        Assert.All(near.Zip(fixedPoint), pair => Assert.Equal(pair.Second, pair.First, 3.0 / grid));
    }

    // A turn of the coordinates never settles when it is repeated. Only the middle stays where it is.
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(6)]
    public void Near_ForATurn_FindsTheMiddle(int size)
    {
        const int Grid = 60;

        var near = BrouwerFixedPoint.Near(point => [.. point.Skip(1), point[0]], size, Grid);

        Assert.All(near, coordinate => Assert.Equal(1.0 / size, coordinate, size / (double)Grid));
    }

    // Maps with several fixed points or none that attracts: the point found is hardly moved, and less with a finer grid.
    [Fact]
    public void Near_ForAnyMap_IsHardlyMoved()
    {
        Func<IReadOnlyList<double>, double[]>[] maps =
        [
            point => Scaled([.. point.Select(coordinate => coordinate * coordinate)]),
            point => Scaled([.. point.Select((coordinate, place) => 1 + Math.Sin((7 * coordinate) + (3 * point[(place + 1) % point.Count])))]),
            point => Scaled([.. point.Select(coordinate => Math.Exp(-9 * coordinate))]),
        ];

        foreach (var map in maps)
        {
            foreach (var grid in (int[])[100, 2000])
            {
                var near = BrouwerFixedPoint.Near(map, 4, grid);

                Assert.Equal(1, near.Sum(), 1e-12);
                Assert.All(map(near).Zip(near), pair => Assert.Equal(pair.Second, pair.First, 60.0 / grid));
            }
        }

        static double[] Scaled(double[] sizes) => [.. sizes.Select(size => size / sizes.Sum())];
    }
}
