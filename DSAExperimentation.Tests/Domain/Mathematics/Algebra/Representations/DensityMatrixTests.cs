using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class DensityMatrixTests
{
    private static readonly Complex[][] ProjectZero =
    [
        [Complex.One, Complex.Zero],
        [Complex.Zero, Complex.Zero],
    ];

    private static readonly Complex[][] PureOne =
    [
        [Complex.Zero, Complex.Zero],
        [Complex.Zero, Complex.One],
    ];

    [Fact]
    public void PartialTraceOfBellState_IsMaximallyMixedAndPureEntropyIsOne()
    {
        var root = 1.0 / Math.Sqrt(2);
        Complex[] bell = [new(root, 0), Complex.Zero, Complex.Zero, new(root, 0)];
        var density = DensityMatrix.FromPure(bell);
        var reduced = DensityMatrix.PartialTrace(density, [2, 2], [0]);

        Assert.Equal(0.5, reduced[0][0].Real, 12);
        Assert.Equal(0.5, reduced[1][1].Real, 12);
        Assert.Equal(0, reduced[0][1].Magnitude, 12);
        Assert.Equal(1, DensityMatrixOperations.VonNeumannEntropy(reduced), 12);
        Assert.Equal(1, DensityMatrix.Purity(density), 12);
    }

    [Fact]
    public void Distinguishability_FidelityAndTraceDistanceRecallOrthogonality()
    {
        Complex[] zero = [Complex.One, Complex.Zero];
        Complex[] one = [Complex.Zero, Complex.One];

        Assert.Equal(1, DensityMatrix.PureFidelity(zero, zero), 12);
        Assert.Equal(0, DensityMatrix.PureFidelity(zero, one), 12);
        Assert.Equal(1, DensityMatrix.TraceDistance(ProjectZero, PureOne), 12);
        Assert.Equal(0, DensityMatrix.TraceDistance(ProjectZero, ProjectZero), 12);
        Assert.Equal(0.5, DensityMatrix.Purity(DensityMatrixOperations.MaximallyMixed), 12);
    }

    // Parts of 2, 3 and 2 levels that have nothing to do with one another: forgetting some of them leaves the product of the others.
    [Fact]
    public void PartialTrace_OfAProduct_IsTheProductOfWhatIsKept()
    {
        var random = new Random(20261224);
        Complex[][][] parts = [RandomState(random, 2), RandomState(random, 3), RandomState(random, 2)];
        var whole = Product(Product(parts[0], parts[1]), parts[2]);
        int[] sizes = [2, 3, 2];

        for (var kept = 0; kept < 8; kept++)
        {
            int[] chosen = [.. Enumerable.Range(0, 3).Where(part => (kept >> part & 1) == 1)];
            var expected = chosen.Aggregate((Complex[][])[[Complex.One]], (product, part) => Product(product, parts[part]));

            Assert.Equal(0, DensityMatrix.TraceDistance(expected, DensityMatrix.PartialTrace(whole, sizes, chosen)), 12);
        }

        Assert.Throws<ArgumentException>(() => DensityMatrix.PartialTrace(whole, [2, 2, 2], [0]));
        Assert.Throws<ArgumentException>(() => DensityMatrix.PartialTrace(whole, sizes, [1, 0]));
        Assert.Throws<ArgumentException>(() => DensityMatrix.PartialTrace(whole, sizes, [3]));
    }

    // Between pure states the distance is the sine of the angle, and between two mixtures of the same levels it is half of what the
    // probabilities differ by. No channel makes two states easier to tell apart.
    [Fact]
    public void TraceDistance_HasItsKnownValuesAndNeverGrowsUnderAChannel()
    {
        var random = new Random(7);

        for (var trial = 0; trial < 50; trial++)
        {
            var (first, second) = (RandomVector(random, 5), RandomVector(random, 5));
            var distance = DensityMatrix.TraceDistance(DensityMatrix.FromPure(first), DensityMatrix.FromPure(second));
            Assert.Equal(Math.Sqrt(1 - DensityMatrix.PureFidelity(first, second)), distance, 10);

            var (one, other) = (RandomState(random, 6), RandomState(random, 6));
            var before = DensityMatrix.TraceDistance(one, other);
            Assert.InRange(DensityMatrix.TraceDistance(DensityMatrix.PartialTrace(one, [2, 3], [1]), DensityMatrix.PartialTrace(other, [2, 3], [1])), 0, before + 1e-12);
            Assert.Equal(0.7 * before, DensityMatrix.TraceDistance(
                DensityMatrixOperations.Depolarizing(one, 0.3), DensityMatrixOperations.Depolarizing(other, 0.3)), 12);
        }

        Assert.Equal(0.3, DensityMatrix.TraceDistance(Levels(0.5, 0.3, 0.2), Levels(0.2, 0.4, 0.4)), 12);
    }

    private static Complex[][] Levels(params double[] shares) =>
        [.. shares.Select((share, row) => shares.Select((_, column) => row == column ? new Complex(share, 0) : Complex.Zero).ToArray())];

    internal static Complex[] RandomVector(Random random, int size)
    {
        Complex[] entries = [.. Enumerable.Range(0, size).Select(_ => new Complex(random.NextDouble() - 0.5, random.NextDouble() - 0.5))];
        var length = Math.Sqrt(entries.Sum(entry => entry.SquaredMagnitude));

        return [.. entries.Select(entry => entry / length)];
    }

    // A mixture of as many random pure states as there are levels.
    internal static Complex[][] RandomState(Random random, int size) =>
        DensityMatrix.PartialTrace(DensityMatrix.FromPure(RandomVector(random, size * size)), [size, size], [0]);

    internal static Complex[][] Product(Complex[][] left, Complex[][] right) =>
        [.. left.SelectMany(first => right.Select(second => first.SelectMany(entry => second.Select(other => entry * other)).ToArray()))];
}
