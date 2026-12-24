using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class AdversaryMethodTests
{
    // Searching n bits takes about √n quantum queries.
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(10)]
    [InlineData(25)]
    public void Or_NeedsTheSquareRoot(int inputBits) =>
        Assert.Equal(Math.Sqrt(inputBits), AdversaryMethod.OrBound(inputBits), 9);

    // Parity: join the inputs that differ in one bit. The cube has norm n and each direction alone has norm 1.
    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void Parity_NeedsLinearlyManyQueries(int inputBits)
    {
        int[] inputs = [.. Enumerable.Range(0, 1 << inputBits)];
        double[][] cube =
        [
            .. inputs.Select(first => inputs.Select(second =>
                BitOperations.PopCount((uint)(first ^ second)) == 1 ? 1.0 : 0.0).ToArray()),
        ];

        Assert.Equal(
            inputBits, AdversaryMethod.QueryBound(input => BitOperations.PopCount((uint)input) % 2 == 1, inputs, cube), 9);
    }

    // Comparing 000 with all seven other inputs is a poor choice: norm √7, and each bit tells four pairs apart.
    [Fact]
    public void WeakAdversary_GivesAWeakBound()
    {
        int[] inputs = [.. Enumerable.Range(0, 8)];
        double[][] star = [.. inputs.Select(first => inputs.Select(second =>
            (first == 0) != (second == 0) ? 1.0 : 0.0).ToArray())];

        Assert.Equal(Math.Sqrt(7) / 2, AdversaryMethod.QueryBound(input => input != 0, inputs, star), 9);
        Assert.Throws<ArgumentException>(() => AdversaryMethod.QueryBound(_ => true, inputs, star));
    }

    [Fact]
    public void SpectralNorm_IsTheLargestAbsoluteEigenvalue()
    {
        Assert.Equal(1, AdversaryMethod.SpectralNorm([[0, 1], [1, 0]]), 9);
        Assert.Equal(2, AdversaryMethod.SpectralNorm([[0, 1, 1], [1, 0, 1], [1, 1, 0]]), 9);
        Assert.Equal(5, AdversaryMethod.SpectralNorm([[-5, 0], [0, 3]]), 9);
    }
}
