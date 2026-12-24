using DSAExperimentation.Algorithms.Matrices.Maps;

namespace DSAExperimentation.Tests.Algorithms.Matrices.Maps;

public sealed class DenseMapTests
{
    [Fact]
    public void Apply_MultipliesRowsByTheVector()
    {
        var map = new DenseMap(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
        var image = new double[2];
        map.Apply([1, 0, -1], image);

        Assert.Equal([-2.0, -2.0], image);
        Assert.Equal((2, 3), (map.Rows, map.Columns));
    }
}
