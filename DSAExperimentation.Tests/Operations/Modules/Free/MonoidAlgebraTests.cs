using System.Numerics;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Operations.Semirings.Rings;
using DSAExperimentation.Transformations.LinearMaps.Fourier;
using Laurent = DSAExperimentation.Operations.Modules.Free.CommutativeMonoidAlgebra<int, System.Numerics.BigInteger,
    DSAExperimentation.Operations.Monoids.Groups.Addition<int>,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<System.Numerics.BigInteger>>;
using LaurentTerms = DSAExperimentation.Operations.Modules.Free.FreeModule<int, System.Numerics.BigInteger,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<System.Numerics.BigInteger>>;

namespace DSAExperimentation.Tests.Operations.Modules.Free;

// The same few lines over different monoids, each compared with what is known about the ring that it gives.
public sealed class MonoidAlgebraTests
{
    [Fact]
    public void OverWholeNumbersUnderAddition_IsACommutativeRing() =>
        RingLaws.HoldAndCommute<FormalSum<int, BigInteger>, Laurent>(
            [Laurent.Identity, Laurent.One, LaurentTerms.Sum((1, 1), (1, -1)), LaurentTerms.Sum((-2, 3), (5, 0)), LaurentTerms.Of(-4)]);

    // Words are multiplied by joining them, so the variables of these polynomials do not commute.
    [Fact]
    public void OverWords_IsARingThatDoesNotCommute()
    {
        RingLaws.Hold<FormalSum<string, long>, MonoidAlgebra<string, long, Concatenation, PrimeField<ModulusSeven>>>(
        [
            Words(), Words((1, "")), Words((1, "x"), (2, "y")), Words((3, "xy"), (-1, "yx")), Words((6, "x"), (5, "")),
        ]);

        // (x + y)(x − y) = x² − xy + yx − y², where the two in the middle do not cancel.
        Assert.Equal(
            Words((1, "xx"), (-1, "xy"), (1, "yx"), (-1, "yy")),
            MonoidAlgebra<string, long, Concatenation, PrimeField<ModulusSeven>>.Multiply(
                Words((1, "x"), (1, "y")), Words((1, "x"), (-1, "y"))));
    }

    // (x + 1/x)⁴ = x⁴ + 4x² + 6 + 4x⁻² + x⁻⁴ by the binomial theorem.
    [Fact]
    public void APower_HasTheBinomialCoefficients()
    {
        var sum = LaurentTerms.Sum((1, 1), (1, -1));
        var square = Laurent.Multiply(sum, sum);

        Assert.Equal(LaurentTerms.Sum((1, -4), (4, -2), (6, 0), (4, 2), (1, 4)), Laurent.Multiply(square, square));
    }

    // (1 − x)(1 + x + x² + x³) = 1 − x⁴: three of the terms cancel.
    [Fact]
    public void TermsThatCancel_AreGone()
    {
        var product = Laurent.Multiply(LaurentTerms.Sum((1, 0), (-1, 1)), LaurentTerms.Sum((1, 0), (1, 1), (1, 2), (1, 3)));

        Assert.Equal(2, product.Terms.Count);
        Assert.Equal(LaurentTerms.Sum((1, 0), (-1, 4)), product);
    }

    // Exponents from 0 on are the polynomials in one variable, which have a type of their own that keeps the coefficients in
    // an array.
    [Fact]
    public void OverNaturalNumbers_AgreesWithPolynomials()
    {
        var random = new Random(3);

        for (var round = 0; round < 200; round++)
        {
            var (left, right) = (Coefficients(), Coefficients());
            var dense = Polynomial<PrimeField<ModulusSeven>>.Multiply(
                Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(left), Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(right));
            var sparse = CommutativeMonoidAlgebra<int, long, Addition<int>, PrimeField<ModulusSeven>>.Multiply(Sparse(left), Sparse(right));

            Assert.Equal(sparse, Sparse([.. Enumerable.Range(0, dense.Degree + 1).Select(dense.CoefficientAt)]));
        }

        long[] Coefficients() => [.. Enumerable.Range(0, random.Next(0, 6)).Select(_ => random.NextInt64(0, 7))];

        static FormalSum<int, long> Sparse(long[] coefficients) =>
            FreeModule<int, long, PrimeField<ModulusSeven>>.Sum(coefficients.Select((coefficient, exponent) => (coefficient, exponent)));
    }

    // The Walsh-Hadamard transform is the change of basis in which the product over bit sets is taken entry by entry.
    [Fact]
    public void OverBitSetsUnderExclusiveOr_IsWhatTheWalshHadamardTransformMultiplies()
    {
        var random = new Random(5);
        int[][] values = [.. Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 16).Select(_ => random.Next(-9, 10)).ToArray())];
        var product = CommutativeMonoidAlgebra<int, int, BitwiseXor<int>, CheckedInteger<int>>.Multiply(Sum(values[0]), Sum(values[1]));

        var (left, right) = (WalshHadamardTransform.Forward(Real(values[0])), WalshHadamardTransform.Forward(Real(values[1])));
        var transformed = WalshHadamardTransform.Inverse([.. left.Zip(right, (first, second) => first * second)]);

        Assert.Equal(product, Sum([.. transformed.Select(value => (int)Math.Round(value))]));

        static double[] Real(int[] values) => [.. values.Select(value => (double)value)];

        static FormalSum<int, int> Sum(int[] values) =>
            FreeModule<int, int, CheckedInteger<int>>.Sum(values.Select((value, set) => (value, set)));
    }

    // The coefficients may themselves be sums: polynomials in y whose coefficients are polynomials in x are polynomials in both.
    [Fact]
    public void OverItself_IsTheAlgebraOfThePairs()
    {
        RingLaws.HoldAndCommute<FormalSum<int, FormalSum<int, BigInteger>>, CommutativeMonoidAlgebra<int, FormalSum<int, BigInteger>, Addition<int>, Laurent>>(
        [
            FreeModule<int, FormalSum<int, BigInteger>, Laurent>.Identity,
            FreeModule<int, FormalSum<int, BigInteger>, Laurent>.Sum((LaurentTerms.Of(1), 0), (LaurentTerms.Of(0), 1)),
            FreeModule<int, FormalSum<int, BigInteger>, Laurent>.Sum((LaurentTerms.Sum((2, 0), (-1, 1)), 2)),
        ]);
    }

    private static FormalSum<string, long> Words(params (long Coefficient, string Word)[] terms) =>
        FreeModule<string, long, PrimeField<ModulusSeven>>.Sum(terms);

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
