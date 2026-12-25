using DSAExperimentation.Operations.Modules.LieAlgebras;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Spaces.Forms;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Transformations.LinearMaps.Groups;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Groups;

public sealed class MatrixLieGroupLawTests
{
    // The published Killing forms, as multiples of the trace of the product: 2n tr(XY) for traceless matrices, (n − 2) tr(XY)
    // for antisymmetric ones and (2n + 2) tr(XY) for symplectic ones of size 2n. All matrices together give 2n tr(XY) − 2 tr X·tr Y,
    // which is 0 for the identity. A complex trace is half that of the real blocks, so unitary ones have n times the latter.
    [Fact]
    public void KillingForms_AreThePublishedMultiplesOfTheTrace()
    {
        AssertKilling<SpecialLinearGroup<Rational, Rational, Two>>(3, (x, y) => 4 * TraceOfProduct(x, y, 2));
        AssertKilling<SpecialLinearGroup<Rational, Rational, Three>>(8, (x, y) => 6 * TraceOfProduct(x, y, 3));
        AssertKilling<SpecialOrthogonalGroup<Rational, Rational, Three>>(3, (x, y) => TraceOfProduct(x, y, 3));
        AssertKilling<SpecialOrthogonalGroup<Rational, Rational, Five>>(10, (x, y) => 3 * TraceOfProduct(x, y, 5));
        AssertKilling<SpecialUnitaryGroup<Rational, Rational, Two>>(3, (x, y) => 2 * TraceOfProduct(x, y, 4));
        AssertKilling<SpecialUnitaryGroup<Rational, Rational, Three>>(8, (x, y) => 3 * TraceOfProduct(x, y, 6));
        AssertKilling<SymplecticGroup<Rational, Rational, Two>>(10, (x, y) => 6 * TraceOfProduct(x, y, 4));
        AssertKilling<GeneralLinearGroup<Rational, Rational, Two>>(
            4, (x, y) => (4 * TraceOfProduct(x, y, 2)) - (2 * Trace(x, 2) * Trace(y, 2)));
    }

    // Cartan: semisimple exactly when the Killing form is not degenerate. All matrices have the multiples of the identity as
    // their center. A compact group has a negative definite form, which is how SU(2) differs from SL(2) over the reals.
    [Fact]
    public void KillingForm_TellsSemisimpleAndCompactAlgebras()
    {
        var linear = Algebra<GeneralLinearGroup<Rational, Rational, Three>>();
        var special = Algebra<SpecialLinearGroup<Rational, Rational, Two>>();
        var unitary = Algebra<SpecialUnitaryGroup<Rational, Rational, Two>>();

        Assert.Equal(8, FieldElimination<Rational, Rational>.Rank(linear.KillingForm()));
        Assert.Single(linear.Center());
        Assert.Equal(3, FieldElimination<Rational, Rational>.Rank(special.KillingForm()));
        Assert.False(DefiniteForm.IsPositiveDefinite(Negative(special.KillingForm())));
        Assert.True(DefiniteForm.IsPositiveDefinite(Negative(unitary.KillingForm())));
        Assert.True(DefiniteForm.IsPositiveDefinite(Negative(Algebra<SpecialOrthogonalGroup<Rational, Rational, Four>>().KillingForm())));
    }

    // The orders of the finite classical groups: (q² − 1)(q² − q) and q(q² − 1) for size 2, 168 for GL(3) over F_2, q(q² − 1) for
    // SO(3), q³ − q for SU(2) and q⁴(q² − 1)(q⁴ − 1) for Sp(4).
    [Fact]
    public void Membership_CountsTheFiniteClassicalGroups()
    {
        Assert.Equal(48, Count<ModuloThree, GeneralLinearGroup<long, PrimeField<ModuloThree>, Two>>());
        Assert.Equal(24, Count<ModuloThree, SpecialLinearGroup<long, PrimeField<ModuloThree>, Two>>());
        Assert.Equal(168, Count<ModuloTwo, GeneralLinearGroup<long, PrimeField<ModuloTwo>, Three>>());
        Assert.Equal(24, Count<ModuloThree, SpecialOrthogonalGroup<long, PrimeField<ModuloThree>, Three>>());
        Assert.Equal(720, Count<ModuloTwo, SymplecticGroup<long, PrimeField<ModuloTwo>, Two>>());
        Assert.Equal(24, Vectors(3, 8).Count(entries => SpecialUnitaryGroup<long, PrimeField<ModuloThree>, Two>.Contains(
            Realified([.. entries.Take(4)], [.. entries.Skip(4)]))));
        Assert.False(SpecialUnitaryGroup<long, PrimeField<ModuloThree>, Two>.Contains([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 2, 0]));
    }

    // The correspondence: the exponential of every nilpotent element of the algebra lies in the group.
    [Fact]
    public void Exponential_TakesTheAlgebraIntoTheGroup()
    {
        Assert.Equal(49, NilpotentsInto<ModuloSeven, SpecialLinearGroup<long, PrimeField<ModuloSeven>, Two>>());
        Assert.Equal(49, NilpotentsInto<ModuloSeven, SpecialOrthogonalGroup<long, PrimeField<ModuloSeven>, Three>>());
        Assert.Equal(49, NilpotentsInto<ModuloSeven, SpecialUnitaryGroup<long, PrimeField<ModuloSeven>, Two>>());
        Assert.True(NilpotentsInto<ModuloSeven, SymplecticGroup<long, PrimeField<ModuloSeven>, Two>>(20_000) > 5);
    }

    [Fact]
    public void NilpotentExponential_EqualsIdentityPlusMatrix()
    {
        Assert.Equal([1, 0, 0, 1], MatrixLieAlgebra<long, PrimeField<ModuloSeven>>.ExponentialOfNilpotent([0, 0, 0, 0], 2));
        Assert.Equal([1, 1, 0, 1], MatrixLieAlgebra<long, PrimeField<ModuloSeven>>.ExponentialOfNilpotent([0, 1, 0, 0], 2));
    }

    // The series divides by 2!, which has no inverse modulo 2; and a matrix with no zero power has no finite series.
    [Fact]
    public void NilpotentExponential_WhereTheSeriesHasNoValue_IsRefused()
    {
        long[] shift = [0, 1, 0, 0, 0, 1, 0, 0, 0];

        Assert.Throws<ArgumentException>(() => MatrixLieAlgebra<long, PrimeField<ModuloTwo>>.ExponentialOfNilpotent(shift, 3));
        Assert.Throws<ArgumentException>(() => MatrixLieAlgebra<long, PrimeField<ModuloSeven>>.ExponentialOfNilpotent([1, 0, 0, 1], 2));
        Assert.Equal([1, 1, 4, 0, 1, 1, 0, 0, 1], MatrixLieAlgebra<long, PrimeField<ModuloSeven>>.ExponentialOfNilpotent(shift, 3));
        Assert.Equal([1, 1, 0, 1], MatrixLieAlgebra<long, PrimeField<ModuloTwo>>.ExponentialOfNilpotent([0, 1, 0, 0], 2));
    }

    private static FiniteLieAlgebra<Rational, Rational> Algebra<TGroup>()
        where TGroup : struct, IMatrixLieGroup<Rational, Rational> =>
        FiniteLieAlgebra<Rational, Rational>.Spanned(TGroup.Basis, TGroup.MatrixSize);

    private static void AssertKilling<TGroup>(int dimension, Func<Rational[], Rational[], Rational> expected)
        where TGroup : struct, IMatrixLieGroup<Rational, Rational>
    {
        var algebra = Algebra<TGroup>();

        Assert.Equal(dimension, algebra.Dimension);
        Assert.True(algebra.SatisfiesLieLaws());
        Assert.Equal(TGroup.Basis.Select(x => TGroup.Basis.Select(y => expected(x, y)).ToArray()).ToArray(), algebra.KillingForm());
    }

    private static int Count<TModulus, TGroup>()
        where TModulus : struct, IPrimeModulus
        where TGroup : struct, IMatrixLieGroup<long, PrimeField<TModulus>> =>
        Vectors(TModulus.Value, TGroup.MatrixSize * TGroup.MatrixSize).Count(TGroup.Contains);

    // Checks every element of a small algebra, or as many random ones of a larger one, and counts the nilpotent ones.
    private static int NilpotentsInto<TModulus, TGroup>(int samples = 0)
        where TModulus : struct, IPrimeModulus
        where TGroup : struct, IMatrixLieGroup<long, PrimeField<TModulus>>
    {
        var random = new Random(19);
        var size = TGroup.MatrixSize;
        var elements = samples == 0
            ? Vectors(TModulus.Value, TGroup.Basis.Length)
            : Enumerable.Range(0, samples).Select(_ => TGroup.Basis.Select(_ => (long)random.Next((int)TModulus.Value)).ToArray());
        var count = 0;

        foreach (var coefficients in elements)
        {
            long[] matrix = [.. Enumerable.Range(0, size * size).Select(entry =>
                coefficients.Zip(TGroup.Basis, (coefficient, basis) => coefficient * basis[entry]).Sum() % TModulus.Value)];
            var power = matrix;

            for (var exponent = 1; exponent < size; exponent++)
            {
                power = MatrixLieAlgebra<long, PrimeField<TModulus>>.Multiply(power, matrix, size);
            }

            if (power.All(entry => entry == 0))
            {
                count++;
                Assert.True(TGroup.Contains(MatrixLieAlgebra<long, PrimeField<TModulus>>.ExponentialOfNilpotent(matrix, size)));
            }
        }

        return count;
    }

    private static IEnumerable<long[]> Vectors(long modulus, int length)
    {
        var vector = new long[length];

        while (true)
        {
            yield return [.. vector];
            var position = 0;

            while (position < length && vector[position] == modulus - 1)
            {
                vector[position++] = 0;
            }

            if (position == length)
            {
                yield break;
            }

            vector[position]++;
        }
    }

    private static long[] Realified(long[] real, long[] imaginary) =>
    [
        real[0], real[1], (3 - imaginary[0]) % 3, (3 - imaginary[1]) % 3, real[2], real[3], (3 - imaginary[2]) % 3, (3 - imaginary[3]) % 3,
        imaginary[0], imaginary[1], real[0], real[1], imaginary[2], imaginary[3], real[2], real[3],
    ];

    private static Rational[][] Negative(Rational[][] matrix) => [.. matrix.Select(row => row.Select(entry => -entry).ToArray())];

    private static Rational Trace(Rational[] matrix, int size) =>
        Enumerable.Range(0, size).Select(row => matrix[row * (size + 1)]).Aggregate((sum, entry) => sum + entry);

    private static Rational TraceOfProduct(Rational[] left, Rational[] right, int size) =>
        Trace(MatrixLieAlgebra<Rational, Rational>.Multiply(left, right, size), size);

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

    private readonly struct Five : IMatrixSize
    {
        public static int Size => 5;
    }
}
