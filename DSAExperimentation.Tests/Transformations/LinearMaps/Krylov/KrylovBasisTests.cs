using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Krylov;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Krylov;

public sealed class KrylovBasisTests
{
    // Hilbert's matrix sends almost everything the same way, so its powers lose their directions at once; the basis
    // stays orthonormal all the same.
    [Fact]
    public void TryGrow_KeepsTheBasisOrthonormal()
    {
        foreach (var matrix in new[] { Random(20, 20, 6), Hilbert(20) })
        {
            var basis = new KrylovBasis<DenseMap>(new(matrix), Enumerable.Repeat(1.0, 20).ToArray());

            while (basis.Dimension < 10 && basis.TryGrow())
            {
            }

            var vectors = Enumerable.Range(0, basis.Dimension).Select(index => basis.Combine(Axis(basis.Dimension, index))).ToArray();
            var columns = Tabulate(20, vectors.Length, (row, column) => vectors[column][row]);

            AssertOrthonormalColumns(columns);
            Assert.True(Distance(basis.Projection(), Product(Transposed(columns), Product(matrix, columns))) <= 20 * Roundoff);
        }
    }

    [Fact]
    public void TryGrow_StopsWhenTheMapStaysInTheSpace()
    {
        // The vector lies in the first two axes, which the map only mixes with one another.
        var basis = new KrylovBasis<DenseMap>(new(new double[,] { { 0, 1, 0 }, { 2, 0, 0 }, { 0, 0, 5 } }), [1.0, 0, 0]);

        Assert.True(basis.TryGrow());
        Assert.Equal(2, basis.Remainder, 12);
        Assert.True(basis.TryGrow());
        Assert.True(basis.IsInvariant);
        Assert.False(basis.TryGrow());
        Assert.Equal(2, basis.Dimension);
        Assert.Equal(0, basis.Remainder);
    }

    [Fact]
    public void Constructor_RefusesAVectorItCannotStartFrom()
    {
        Assert.Throws<ArgumentException>(() => new KrylovBasis<DenseMap>(new(Hilbert(3)), new double[3]));
        Assert.Throws<ArgumentException>(() => new KrylovBasis<DenseMap>(new(Hilbert(3)), [1.0]));
        Assert.Throws<ArgumentException>(() => new KrylovBasis<DenseMap>(new(new double[3, 2]), [1.0, 1, 1]));
    }

    private static double[] Axis(int size, int index) => [.. Enumerable.Range(0, size).Select(entry => entry == index ? 1.0 : 0.0)];
}
