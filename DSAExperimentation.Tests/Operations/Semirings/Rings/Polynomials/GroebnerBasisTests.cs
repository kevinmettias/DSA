using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings.Polynomials;

// Buchberger's algorithm over F_5: the Groebner basis reduces both generators and their products to
// zero while a non-member constant remains nonzero.
public sealed class GroebnerBasisTests
{
    [Fact]
    public void Buchberger_ReducesTheIdealGeneratorsToZero()
    {
        var x = MultivariatePolynomial<ModFive>.Variable(0, 2);
        var y = MultivariatePolynomial<ModFive>.Variable(1, 2);
        var first = MultivariatePolynomial<ModFive>.Subtract(
            MultivariatePolynomial<ModFive>.Multiply(x, x), y);
        var second = MultivariatePolynomial<ModFive>.Subtract(
            MultivariatePolynomial<ModFive>.Multiply(x, y), MultivariatePolynomial<ModFive>.Constant(1, 2));

        var basis = GroebnerBasis<ModFive>.Compute([first, second], 2);

        Assert.True(basis.Count >= 2);
        Assert.True(GroebnerBasis<ModFive>.Reduce(first, basis).IsZero);
        Assert.True(GroebnerBasis<ModFive>.Reduce(second, basis).IsZero);
        Assert.True(GroebnerBasis<ModFive>.Reduce(
            MultivariatePolynomial<ModFive>.Multiply(first, second), basis).IsZero);
        Assert.False(GroebnerBasis<ModFive>.Reduce(
            MultivariatePolynomial<ModFive>.Constant(1, 2), basis).IsZero);
    }

    private readonly struct ModFive : IPrimeModulus
    {
        public static long Value => 5;
    }

    // Modulo y^2 - 1 the normal form of x + y^2 is x + 1: x cannot be reduced, but y^2 below it can.
    [Fact]
    public void Reduce_ReducesTheTermsBelowAnIrreducibleLeadingTerm()
    {
        var x = MultivariatePolynomial<ModFive>.Variable(0, 2);
        var y = MultivariatePolynomial<ModFive>.Variable(1, 2);
        var one = MultivariatePolynomial<ModFive>.Constant(1, 2);
        var ySquared = MultivariatePolynomial<ModFive>.Multiply(y, y);
        var divisor = MultivariatePolynomial<ModFive>.Subtract(ySquared, one);

        var normalForm = GroebnerBasis<ModFive>.Reduce(MultivariatePolynomial<ModFive>.Add(x, ySquared), [divisor]);

        Assert.True(MultivariatePolynomial<ModFive>.Subtract(
            normalForm, MultivariatePolynomial<ModFive>.Add(x, one)).IsZero);
    }
}
