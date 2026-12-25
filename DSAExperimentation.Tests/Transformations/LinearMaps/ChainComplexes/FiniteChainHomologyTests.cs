using System.Numerics;

using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes;

// The homology engine over a finite complex over F_2: the filled triangle has H_0 = F_2 and no
// higher homology, while the bare cycle has H_0 = F_2 and H_1 = F_2. The orders and Betti numbers
// come from ResidueRingLinearSystem's solution counts, not from a second elimination.
public sealed class FiniteChainHomologyTests
{
    [Fact]
    public void FilledTriangle_HasH0DimensionOneAndNoHigherHomology()
    {
        var complex = new FilledTriangle();

        Assert.Equal([new BigInteger(2), BigInteger.One, BigInteger.One], FiniteChainHomology.Orders<ModuloTwo>(complex));
        Assert.Equal([1, 0, 0], FiniteChainHomology.BettiNumbers<ModuloTwo>(complex));
    }

    [Fact]
    public void Cycle_HasH0AndH1DimensionOne()
    {
        var complex = new Cycle();

        Assert.Equal([new BigInteger(2), new BigInteger(2)], FiniteChainHomology.Orders<ModuloTwo>(complex));
        Assert.Equal([1, 1], FiniteChainHomology.BettiNumbers<ModuloTwo>(complex));
    }

    // Vertices 0, 1, 2; edges 0 -> 1, 1 -> 2, 2 -> 0; one face filling the triangle.
    private readonly struct FilledTriangle : IChainComplex<ModuloTwo>
    {
        private static readonly long[][] EdgeToVertex =
        [
            [1, 0, 1],
            [1, 1, 0],
            [0, 1, 1],
        ];

        private static readonly long[][] FaceToEdge =
        [
            [1],
            [1],
            [1],
        ];

        public int DegreeCount => 3;

        public int RankAt(int degree) => degree == 2 ? 1 : 3;

        public long[][] BoundaryAt(int degree) => degree switch
        {
            0 => [],
            1 => EdgeToVertex,
            2 => FaceToEdge,
            _ => throw new ArgumentOutOfRangeException(nameof(degree)),
        };
    }

    private readonly struct Cycle : IChainComplex<ModuloTwo>
    {
        private static readonly long[][] EdgeToVertex =
        [
            [1, 0, 1],
            [1, 1, 0],
            [0, 1, 1],
        ];

        public int DegreeCount => 2;

        public int RankAt(int degree) => 3;

        public long[][] BoundaryAt(int degree) => degree switch
        {
            0 => [],
            1 => EdgeToVertex,
            _ => throw new ArgumentOutOfRangeException(nameof(degree)),
        };
    }

    // d1 d2 = 1, so this is no complex, though the image of d2 has two elements, as many as the kernel of d1.
    [Fact]
    public void Orders_BoundariesThatDoNotComposeToZero_AreRefused()
        => Assert.Throws<InvalidOperationException>(() => FiniteChainHomology.Orders<ModuloTwo>(new NotAComplex()));

    private readonly struct NotAComplex : IChainComplex<ModuloTwo>
    {
        public int DegreeCount => 3;

        public int RankAt(int degree) => degree == 1 ? 2 : 1;

        public long[][] BoundaryAt(int degree) => degree switch
        {
            0 => [],
            1 => [[1, 0]],
            _ => [[1], [0]],
        };
    }
}
