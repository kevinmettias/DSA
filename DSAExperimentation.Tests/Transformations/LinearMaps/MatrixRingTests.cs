using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Groups;

namespace DSAExperimentation.Tests.Transformations.LinearMaps;

// What follows for matrices because they are a ring: powers by doubling, matrices of matrices, and the commutator. That
// they hold the ring laws is checked in RingLawTests with the other rings.
public sealed class MatrixRingTests
{
    // The number of walks of n steps, once by a power and once by walking.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    [InlineData(10)]
    public void APower_CountsTheWalksOfThatLength(int steps)
    {
        long[] edges = [1, 1, 0, 0, 0, 1, 1, 1, 0];
        var power = RepeatedCombination.Of<MultiplicativeMonoid<MatrixRing<long, CheckedInteger<long>, Three>, long[]>, long[]>(edges, steps);

        Assert.Equal(
            from source in Enumerable.Range(0, 3) from target in Enumerable.Range(0, 3) select Walks(edges, source, target, steps),
            power);
    }

    // Ninety steps are found by doubling: the entry is the 90th Fibonacci number.
    [Fact]
    public void APower_OfTheFibonacciStep_IsTheFibonacciNumbers() =>
        Assert.Equal(
            2880067194370816120,
            RepeatedCombination.Of<MultiplicativeMonoid<MatrixRing<long, CheckedInteger<long>, Two>, long[]>, long[]>([1, 1, 1, 0], 90)[1]);

    // Two by two blocks of two by two are the four by four matrices, cut into blocks.
    [Fact]
    public void MatricesOfMatrices_AreTheMatricesCutIntoBlocks()
    {
        var random = new Random(3);
        long[] left = [.. Enumerable.Range(0, 16).Select(_ => (long)random.Next(-5, 6))];
        long[] right = [.. Enumerable.Range(0, 16).Select(_ => (long)random.Next(-5, 6))];

        Assert.Equal(
            Blocks(MatrixRing<long, CheckedInteger<long>, Four>.Multiply(left, right)),
            MatrixRing<long[], MatrixRing<long, CheckedInteger<long>, Two>, Two>.Multiply(Blocks(left), Blocks(right)));
    }

    [Fact]
    public void AMatrixOfAnotherSize_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => MatrixRing<long, CheckedInteger<long>, Two>.Multiply([1, 2, 3], [1, 2, 3, 4]));
        Assert.Throws<ArgumentException>(() => MatrixRing<long, CheckedInteger<long>, Two>.Combine([1, 2, 3, 4], [1]));
        Assert.Throws<ArgumentException>(() => MatrixRing<long, CheckedInteger<long>, Two>.Invert([1]));
    }

    // Writing into the 0 or the 1 that the ring gave out must not change the ring.
    [Fact]
    public void TheConstants_AreNewEachTime()
    {
        MatrixRing<long, CheckedInteger<long>, Two>.One[1] = 5;
        MatrixRing<long, CheckedInteger<long>, Two>.Identity[0] = 5;

        Assert.Equal([1L, 0L, 0L, 1L], MatrixRing<long, CheckedInteger<long>, Two>.One);
        Assert.Equal([0L, 0L, 0L, 0L], MatrixRing<long, CheckedInteger<long>, Two>.Identity);
    }

    // The size as a type and the size as a number are the same bracket.
    [Fact]
    public void TheCommutator_IsTheBracketOfTheMatrixLieAlgebra()
    {
        long[] left = [1, 2, 3, 4, 5, 6, 0, 1, 3];
        long[] right = [0, 1, 0, 2, 0, 5, 6, 1, 1];

        Assert.Equal(
            MatrixLieAlgebra<long, PrimeField<ModuloSeven>>.Bracket(left, right, 3),
            CommutatorAlgebra<long, PrimeField<ModuloSeven>, long[], MatrixRing<long, PrimeField<ModuloSeven>, Three>>.Bracket(left, right));
    }

    private static long Walks(long[] edges, int source, int target, int steps) =>
        steps == 0
            ? source == target ? 1 : 0
            : Enumerable.Range(0, 3).Sum(middle => edges[(source * 3) + middle] * Walks(edges, middle, target, steps - 1));

    private static long[][] Blocks(long[] matrix) =>
        [.. from row in new[] { 0, 2 } from column in new[] { 0, 2 }
            select new[] { matrix[(row * 4) + column], matrix[(row * 4) + column + 1], matrix[(row * 4) + column + 4], matrix[(row * 4) + column + 5] }];

    private readonly struct Two : IMatrixSize
    {
        public static int Size => 2;
    }

    private readonly struct Three : IMatrixSize
    {
        public static int Size => 3;
    }

    private readonly struct Four : IMatrixSize
    {
        public static int Size => 4;
    }
}
