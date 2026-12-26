using System.Numerics;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transformations.LinearMaps.Fourier;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Fourier;

// One suite for every way to work the transform out. Over a field of residues each has to agree with the definition
// digit for digit, so a wrong root or a wrong place cannot hide behind a tolerance. 65 537 is prime and one more than a
// power of two, so it has a root of every order that is one; 421 has roots of the orders 12, 15 and 20 besides.
public sealed class FourierTransformContractTests
{
    private static readonly int[] PowersOfTwo = [1, 2, 4, 8, 16, 32, 64, 256];

    [Fact]
    public void EachWay_OverResidues_AgreesWithTheDefinition()
    {
        foreach (var length in PowersOfTwo)
        {
            AgreesWithTheDefinition<Fermat, HalvingInPlace<Residues<Fermat>, long>>(length, 3);
            AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, TwoPointTransform<Residues<Fermat>, long>, FourierByDefinition<Residues<Fermat>, long>>>(length, 3);
        }
    }

    // The parts of the split are free of each other: a split may stand inside a split, and what is not a power of two is
    // left to whatever is inside.
    [Fact]
    public void ASplitOfASplit_AgreesWithTheDefinition()
    {
        foreach (var length in PowersOfTwo.Where(length => length > 1))
        {
            AgreesWithTheDefinition<
                Fermat,
                SplitTransform<
                    Residues<Fermat>, long, TwoPointTransform<Residues<Fermat>, long>,
                    SplitTransform<Residues<Fermat>, long, TwoPointTransform<Residues<Fermat>, long>, TwoPointTransform<Residues<Fermat>, long>>>>(length, 3);
        }

        foreach (var length in new[] { 3, 5, 12, 15, 20, 28, 60, 84 })
        {
            AgreesWithTheDefinition<
                FourHundredTwentyOne,
                SplitTransform<
                    Residues<FourHundredTwentyOne>, long, TwoPointTransform<Residues<FourHundredTwentyOne>, long>,
                    FourierByDefinition<Residues<FourHundredTwentyOne>, long>>>(length, 2);
        }
    }

    // The transforms that are written out, alone and as the parts of a longer one: 8 · 8, 16 · 16, 8 · 16, and 8 with halves.
    [Fact]
    public void AWrittenOutTransform_AgreesWithTheDefinition()
    {
        AgreesWithTheDefinition<Fermat, EightPointTransform<Residues<Fermat>, long>>(8, 3);
        AgreesWithTheDefinition<Fermat, SixteenPointTransform<Residues<Fermat>, long>>(16, 3);
        AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, EightPointTransform<Residues<Fermat>, long>, EightPointTransform<Residues<Fermat>, long>>>(64, 3);
        AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, SixteenPointTransform<Residues<Fermat>, long>, SixteenPointTransform<Residues<Fermat>, long>>>(256, 3);
        AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, EightPointTransform<Residues<Fermat>, long>, SixteenPointTransform<Residues<Fermat>, long>>>(128, 3);
        AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, TwoPointTransform<Residues<Fermat>, long>, EightPointTransform<Residues<Fermat>, long>>>(256, 3);
    }

    // A transform of one value is a fixed transform like any other, and splitting by it would leave the line as long as it was.
    [Fact]
    public void AnOuterTransformOfOneValue_SplitsNothing()
    {
        AgreesWithTheDefinition<Fermat, OnePointTransform>(1, 3);
        AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, OnePointTransform, FourierByDefinition<Residues<Fermat>, long>>>(8, 3);
        AgreesWithTheDefinition<Fermat, SplitTransform<Residues<Fermat>, long, TwoPointTransform<Residues<Fermat>, long>, OnePointTransform>>(8, 3);
        Assert.True(SplitTransform<Residues<Fermat>, long, OnePointTransform, OnePointTransform>.Takes(1));
        Assert.False(SplitTransform<Residues<Fermat>, long, OnePointTransform, OnePointTransform>.Takes(2));
    }

    [Fact]
    public void ALengthThatNoPartTakes_IsRefused()
    {
        Assert.False(SplitTransform<Residues<Fermat>, long, TwoPointTransform<Residues<Fermat>, long>, TwoPointTransform<Residues<Fermat>, long>>.Takes(12));
        Assert.False(HalvingInPlace<Residues<Fermat>, long>.Takes(12));
        Assert.Throws<ArgumentException>(() => new FourierPair<Residues<FourHundredTwentyOne>, long, HalvingInPlace<Residues<FourHundredTwentyOne>, long>>(new long[12]));
    }

    // Exactly, and for two lines whose convolution is written out here by its own definition.
    [Fact]
    public void Convolve_OverResidues_AddsTheProductsWhosePlacesAddUp()
    {
        const int Length = 16;
        var random = new Random(5);
        var (left, right) = (Line(Length, random), Line(Length, random));
        var expected = new long[Length];

        for (var first = 0; first < Length; first++)
        {
            for (var second = 0; second < Length; second++)
            {
                expected[(first + second) % Length] += left[first] * right[second];
            }
        }

        Assert.Equal(
            expected.Select(value => value % Fermat.Value),
            new FourierPair<Residues<Fermat>, long, HalvingInPlace<Residues<Fermat>, long>>(RootsOf<Fermat>(Length, 3)).Convolve(left, right));
    }

    [Fact]
    public void EachWay_OverComplexNumbers_AgreesWithTheDefinitionUpToRounding()
    {
        const int Length = 64;
        var random = new Random(9);
        Complex[] line = [.. Enumerable.Range(0, Length).Select(_ => new Complex(random.NextDouble(), random.NextDouble()))];
        Complex[] roots = [.. Enumerable.Range(0, Length).Select(power => Complex.FromPolarCoordinates(1, -2 * Math.PI * power / Length))];

        var expected = new FourierPair<OperatorArithmetic<Complex>, Complex, FourierByDefinition<OperatorArithmetic<Complex>, Complex>>(roots).Forward(line);
        var halved = new FourierPair<OperatorArithmetic<Complex>, Complex, HalvingInPlace<OperatorArithmetic<Complex>, Complex>>(roots);

        Assert.All(expected.Zip(halved.Forward(line)), pair => Assert.True((pair.First - pair.Second).Magnitude < 1e-12));
        Assert.All(line.Zip(halved.Inverse(halved.Forward(line))), pair => Assert.True((pair.First - pair.Second).Magnitude < 1e-14));
    }

    private static void AgreesWithTheDefinition<TModulus, TTransform>(int length, long generator)
        where TModulus : struct, IPrimeModulus
        where TTransform : struct, IFourierTransform<long>
    {
        var roots = RootsOf<TModulus>(length, generator);
        var line = Line(length, new Random(length));
        var pair = new FourierPair<Residues<TModulus>, long, TTransform>(roots);
        var coefficients = pair.Forward(line);

        Assert.Equal(new FourierPair<Residues<TModulus>, long, FourierByDefinition<Residues<TModulus>, long>>(roots).Forward(line), coefficients);
        Assert.Equal(line.Select(value => value % TModulus.Value), pair.Inverse(coefficients));
    }

    // The powers of a root of this order: the generator of the whole group, raised to as many steps as leave that order.
    private static long[] RootsOf<TModulus>(int order, long generator)
        where TModulus : struct, IPrimeModulus
    {
        var root = RepeatedCombination.Of<MultiplicativeMonoid<PrimeField<TModulus>, long>, long>(generator, (int)((TModulus.Value - 1) / order));
        var powers = new long[order];
        powers[0] = 1;

        for (var power = 1; power < order; power++)
        {
            powers[power] = powers[power - 1] * root % TModulus.Value;
        }

        return powers;
    }

    private static long[] Line(int length, Random random) => [.. Enumerable.Range(0, length).Select(_ => (long)random.Next(400))];

    private readonly struct Residues<TModulus> : IArithmetic<long>
        where TModulus : struct, IPrimeModulus
    {
        public static long Zero => FieldArithmetic<PrimeField<TModulus>, long>.Zero;

        public static long One => FieldArithmetic<PrimeField<TModulus>, long>.One;

        public static long FromInteger(long value) => FieldArithmetic<PrimeField<TModulus>, long>.FromInteger(value);

        public static long Add(long left, long right) => FieldArithmetic<PrimeField<TModulus>, long>.Add(left, right);

        public static long Subtract(long left, long right) => FieldArithmetic<PrimeField<TModulus>, long>.Subtract(left, right);

        public static long Multiply(long left, long right) => FieldArithmetic<PrimeField<TModulus>, long>.Multiply(left, right);

        public static long Divide(long dividend, long divisor) => FieldArithmetic<PrimeField<TModulus>, long>.Divide(dividend, divisor);
    }

    private readonly struct OnePointTransform : IFixedFourierTransform<long>
    {
        public static int Length => 1;

        public static bool Takes(int length) => length == Length;

        public static void Transform(ReadOnlySpan<long> input, int inputStep, ReadOnlySpan<long> roots, int rootStep, Span<long> output) =>
            output[0] = input[0];
    }

    private readonly struct Fermat : IPrimeModulus
    {
        public static long Value => 65_537;
    }

    private readonly struct FourHundredTwentyOne : IPrimeModulus
    {
        public static long Value => 421;
    }
}
