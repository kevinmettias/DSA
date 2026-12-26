using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings.Polynomials;

// The polynomial ring laws over F_7 and the degree laws: addition and multiplication are
// associative, distributive and commutative, identities hold, zero is the additive identity, and
// degrees add under nonzero multiplication while addition cannot exceed the maximum degree.
public sealed class PolynomialLawTests
{
    private static readonly Polynomial<PrimeField<ModulusSeven>>[] Sample =
    [
        Polynomial<PrimeField<ModulusSeven>>.Zero,
        Polynomial<PrimeField<ModulusSeven>>.One,
        Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(1, 2),
        Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(0, 1, 3),
        Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(4, 0, 0, 2),
    ];

    [Fact]
    public void PolynomialRing_HoldsTheCommutativeRingLaws()
    {
        foreach (var left in Sample)
        {
            Assert.Equal(left, PolynomialRing<PrimeField<ModulusSeven>>.Combine(left, PolynomialRing<PrimeField<ModulusSeven>>.Identity));
            Assert.Equal(left, PolynomialRing<PrimeField<ModulusSeven>>.Multiply(left, PolynomialRing<PrimeField<ModulusSeven>>.One));
            Assert.Equal(PolynomialRing<PrimeField<ModulusSeven>>.Identity, PolynomialRing<PrimeField<ModulusSeven>>.Combine(left, PolynomialRing<PrimeField<ModulusSeven>>.Invert(left)));

            foreach (var right in Sample)
            {
                Assert.Equal(
                    PolynomialRing<PrimeField<ModulusSeven>>.Combine(left, right),
                    PolynomialRing<PrimeField<ModulusSeven>>.Combine(right, left));

                foreach (var third in Sample)
                {
                    Assert.Equal(
                        PolynomialRing<PrimeField<ModulusSeven>>.Combine(
                            PolynomialRing<PrimeField<ModulusSeven>>.Combine(left, right), third),
                        PolynomialRing<PrimeField<ModulusSeven>>.Combine(
                            left, PolynomialRing<PrimeField<ModulusSeven>>.Combine(right, third)));
                    Assert.Equal(
                        PolynomialRing<PrimeField<ModulusSeven>>.Multiply(
                            PolynomialRing<PrimeField<ModulusSeven>>.Multiply(left, right), third),
                        PolynomialRing<PrimeField<ModulusSeven>>.Multiply(
                            left, PolynomialRing<PrimeField<ModulusSeven>>.Multiply(right, third)));
                    Assert.Equal(
                        PolynomialRing<PrimeField<ModulusSeven>>.Multiply(
                            left, PolynomialRing<PrimeField<ModulusSeven>>.Combine(right, third)),
                        PolynomialRing<PrimeField<ModulusSeven>>.Combine(
                            PolynomialRing<PrimeField<ModulusSeven>>.Multiply(left, right),
                            PolynomialRing<PrimeField<ModulusSeven>>.Multiply(left, third)));
                }
            }
        }
    }

    [Fact]
    public void Degree_AddsUnderMultiplicationAndIsBoundedByAddition()
    {
        foreach (var left in Sample)
        {
            foreach (var right in Sample)
            {
                var sum = left.Add(right);
                var product = left.Multiply(right);

                Assert.True(sum.Degree <= Math.Max(left.Degree, right.Degree));

                if (left.Degree >= 0 && right.Degree >= 0)
                {
                    Assert.Equal(left.Degree + right.Degree, product.Degree);
                }
                else
                {
                    Assert.Equal(-1, product.Degree);
                }
            }
        }
    }

    [Fact]
    public void Evaluate_IsARingHomomorphism()
    {
        var left = Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(1, 2, 3);
        var right = Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(2, 4);
        var point = 5L;

        Assert.Equal(
            PrimeField<ModulusSeven>.Combine(left.Evaluate(point), right.Evaluate(point)),
            left.Add(right).Evaluate(point));
        Assert.Equal(
            PrimeField<ModulusSeven>.Multiply(left.Evaluate(point), right.Evaluate(point)),
            left.Multiply(right).Evaluate(point));
    }

    // Whoever has another way to keep a polynomial can add it to this one and multiply by it.
    [Fact]
    public void AddAndMultiply_TakeAPolynomialThatTheLibraryDoesNotKnow()
    {
        var polynomial = Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(1, 2);
        var term = new SingleTerm(3, 4);

        Assert.Equal(Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(1, 2, 0, 0, 3), polynomial.Add(term));
        Assert.Equal(Polynomial<PrimeField<ModulusSeven>>.FromCoefficients(0, 0, 0, 0, 3, 6), polynomial.Multiply(term));
    }

    // A coefficient and a power of x, and none of the zeros below it.
    private sealed record SingleTerm(long Coefficient, int Degree) : IUnivariatePolynomial<PrimeField<ModulusSeven>>
    {
        public long CoefficientAt(int degree) => degree == Degree ? Coefficient : 0;

        public long Evaluate(long value) => Dense().Evaluate(value);

        public IUnivariatePolynomial<PrimeField<ModulusSeven>> Add(IUnivariatePolynomial<PrimeField<ModulusSeven>> other) =>
            Dense().Add(other);

        public IUnivariatePolynomial<PrimeField<ModulusSeven>> Multiply(IUnivariatePolynomial<PrimeField<ModulusSeven>> other) =>
            Dense().Multiply(other);

        private IUnivariatePolynomial<PrimeField<ModulusSeven>> Dense() => Polynomial<PrimeField<ModulusSeven>>.Zero.Add(this);
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
