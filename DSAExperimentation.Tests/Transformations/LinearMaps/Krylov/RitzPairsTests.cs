using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Krylov;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Krylov;

public sealed class RitzPairsTests
{
    // One eigenvalue apart from the rest is seen long before the space is as large as the map's.
    [Fact]
    public void Of_SeesTheOuterEigenvalueFirst()
    {
        const int Size = 300;
        var map = SparseMatrix.Of(Size, Size, Enumerable.Range(0, Size).Select(index => (index, index, index == Size - 1 ? 2.0 : index / (double)Size)));
        var first = RitzPairs.Of(map, Enumerable.Repeat(1.0, Size).ToArray(), steps: 25)[0];

        Assert.Equal(2, first.Value.Real, 12);
        Assert.Equal(1, first.Vector[^1].Magnitude, 9);
        Assert.True(first.Residual < 1e-9);
    }

    // For a symmetric map a true eigenvalue lies within the residual, for good pairs and bad ones.
    [Fact]
    public void Residual_BoundsTheDistanceToATrueEigenvalue()
    {
        const int Size = 40;
        var eigenvalues = Enumerable.Range(1, Size).Select(index => 2 - (2 * Math.Cos(index * Math.PI / (Size + 1)))).ToArray();
        var random = new Random(8);
        var pairs = RitzPairs.Of(new DenseMap(SecondDifference(Size)), [.. Enumerable.Range(0, Size).Select(_ => random.NextDouble())], steps: 12);

        Assert.Equal(12, pairs.Length);
        Assert.All(pairs, pair => Assert.True(eigenvalues.Min(value => (value - pair.Value).Magnitude) <= pair.Residual + 1e-12));
        Assert.Contains(pairs, pair => pair.Residual > 1e-3);
    }

    [Fact]
    public void Of_MeasuresTheResidualItReports()
    {
        const int Size = 25;
        var matrix = Random(Size, Size, 14);
        var pairs = RitzPairs.Of(new DenseMap(matrix), Enumerable.Repeat(1.0, Size).ToArray(), steps: 8);

        Assert.All(pairs, pair =>
        {
            var left = Enumerable.Range(0, Size).Select(row =>
                pair.Vector.Select((entry, column) => matrix[row, column] * entry).Aggregate(Complex.Add) - (pair.Value * pair.Vector[row]));

            Assert.Equal(Math.Sqrt(left.Sum(entry => entry.Magnitude * entry.Magnitude)), pair.Residual, 11);
        });
    }

    [Fact]
    public void Of_GivesFewerWhenTheSpaceCannotGrow() =>
        Assert.Equal(3, RitzPairs.Of(new DenseMap(Random(3, 3, 5)), [1.0, 2, 3], steps: 10).Length);
}
