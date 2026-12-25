using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Transitions.VectorFields;

namespace DSAExperimentation.Tests.Relations.Graphs.Laplacian;

// The operator against its tridiagonal matrix, and on its eigenvectors: the sine waves that vanish at both walls.
public sealed partial class PathLaplacianTests
{
    private const double Weight = 1.5;
    private const int Points = 7;
    private const int Digits = 12;

    public static TheoryData<int> PathLengths { get; } = [1, 2, Points];

    [Theory]
    [MemberData(nameof(PathLengths))]
    public void Apply_IsTheTridiagonalMatrixsProduct(int points)
    {
        double[] field = [.. Enumerable.Range(0, points).Select(index => (index * index) - (3.0 * index) + 1)];
        double[][] matrix =
            [.. Enumerable.Range(0, points).Select(row => Enumerable.Range(0, points).Select(column => Math.Abs(row - column) switch
            {
                0 => 2 * Weight,
                1 => -Weight,
                _ => 0.0,
            }).ToArray())];

        Assert.Equal(new MatrixDifferentialOperator(matrix).Apply(field), new PathLaplacian(Weight).Apply(field));
    }

    [Fact]
    public void Apply_AWaveThatVanishesAtBothWalls_ScalesIt()
    {
        for (var mode = 1; mode <= Points; mode++)
        {
            var angle = mode * Math.PI / (Points + 1);
            double[] wave = [.. Enumerable.Range(1, Points).Select(point => Math.Sin(point * angle))];
            var eigenvalue = Weight * (2 - (2 * Math.Cos(angle)));

            Assert.All(new PathLaplacian(Weight).Apply(wave).Zip(wave), pair => Assert.Equal(eigenvalue * pair.Second, pair.First, Digits));
        }
    }

    [Fact]
    public void Apply_AnEmptyField_IsEmpty() => Assert.Empty(new PathLaplacian(Weight).Apply([]));
}
