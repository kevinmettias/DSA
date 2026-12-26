using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Values.Numbers.Fractions;
using Polynomials = DSAExperimentation.Operations.Modules.Free.CommutativeMonoidAlgebra<
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational>;
using PolynomialTerms = DSAExperimentation.Operations.Modules.Free.FreeModule<
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Values.Numbers.Fractions.Rational>;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings.Polynomials;

public sealed class PolynomialValuesTests
{
    private static readonly FormalSum<Monomial, Rational> X = PolynomialTerms.Of(Monomial.Variable(0));
    private static readonly FormalSum<Monomial, Rational> Y = PolynomialTerms.Of(Monomial.Variable(1));

    // (x² + y²)(u² + v²) = (xu − yv)² + (xv + yu)², known since Diophantus.
    [Fact]
    public void ProductsOfTwoSquares_AreSumsOfTwoSquares()
    {
        var (u, v) = (PolynomialTerms.Of(Monomial.Variable(2)), PolynomialTerms.Of(Monomial.Variable(3)));

        Assert.Equal(
            Polynomials.Multiply(Polynomials.Combine(Square(X), Square(Y)), Polynomials.Combine(Square(u), Square(v))),
            Polynomials.Combine(
                Square(Minus(Polynomials.Multiply(X, u), Polynomials.Multiply(Y, v))),
                Square(Polynomials.Combine(Polynomials.Multiply(X, v), Polynomials.Multiply(Y, u)))));
    }

    [Fact]
    public void IsConstant_ADifferenceThatCancels_IsZero()
    {
        Assert.True(PolynomialValues<Rational, Rational>.IsConstant(Minus(Polynomials.Multiply(X, Y), Polynomials.Multiply(Y, X)), out var zero));
        Assert.Equal(0, zero);
        Assert.True(PolynomialValues<Rational, Rational>.IsConstant(PolynomialTerms.Sum((new Rational(2, 3), Monomial.Identity)), out var value));
        Assert.Equal(new Rational(2, 3), value);
        Assert.False(PolynomialValues<Rational, Rational>.IsConstant(X, out _));
        Assert.False(PolynomialValues<Rational, Rational>.IsConstant(Polynomials.Combine(X, Polynomials.One), out _));
    }

    [Fact]
    public void At_ACube_IsTheCubeOfTheValue()
    {
        var sum = Polynomials.Combine(X, Minus(Polynomials.One, Y));
        var cube = Polynomials.Multiply(sum, Square(sum));

        // (3/2 + 1 − 1/3)³ = (13/6)³
        Assert.Equal(new Rational(2197, 216), PolynomialValues<Rational, Rational>.At(cube, [new Rational(3, 2), new Rational(1, 3)]));
        Assert.Equal(0, PolynomialValues<Rational, Rational>.At(Polynomials.Identity, []));
    }

    private static FormalSum<Monomial, Rational> Minus(FormalSum<Monomial, Rational> left, FormalSum<Monomial, Rational> right) =>
        Polynomials.Combine(left, Polynomials.Invert(right));

    private static FormalSum<Monomial, Rational> Square(FormalSum<Monomial, Rational> value) => Polynomials.Multiply(value, value);
}
