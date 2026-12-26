using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Values.Numbers.Fractions;
using Ring = DSAExperimentation.Operations.Modules.Free.CommutativeMonoidAlgebra<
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
            Ring.Multiply(Ring.Combine(Square(X), Square(Y)), Ring.Combine(Square(u), Square(v))),
            Ring.Combine(
                Square(Minus(Ring.Multiply(X, u), Ring.Multiply(Y, v))),
                Square(Ring.Combine(Ring.Multiply(X, v), Ring.Multiply(Y, u)))));
    }

    [Fact]
    public void IsConstant_ADifferenceThatCancels_IsZero()
    {
        Assert.True(PolynomialValues<Rational, Rational>.IsConstant(Minus(Ring.Multiply(X, Y), Ring.Multiply(Y, X)), out var zero));
        Assert.Equal(0, zero);
        Assert.True(PolynomialValues<Rational, Rational>.IsConstant(PolynomialTerms.Sum((new Rational(2, 3), Monomial.Identity)), out var value));
        Assert.Equal(new Rational(2, 3), value);
        Assert.False(PolynomialValues<Rational, Rational>.IsConstant(X, out _));
        Assert.False(PolynomialValues<Rational, Rational>.IsConstant(Ring.Combine(X, Ring.One), out _));
    }

    [Fact]
    public void At_ACube_IsTheCubeOfTheValue()
    {
        var sum = Ring.Combine(X, Minus(Ring.One, Y));
        var cube = Ring.Multiply(sum, Square(sum));

        // (3/2 + 1 − 1/3)³ = (13/6)³
        Assert.Equal(new Rational(2197, 216), PolynomialValues<Rational, Rational>.At(cube, [new Rational(3, 2), new Rational(1, 3)]));
        Assert.Equal(0, PolynomialValues<Rational, Rational>.At(Ring.Identity, []));
    }

    private static FormalSum<Monomial, Rational> Minus(FormalSum<Monomial, Rational> left, FormalSum<Monomial, Rational> right) =>
        Ring.Combine(left, Ring.Invert(right));

    private static FormalSum<Monomial, Rational> Square(FormalSum<Monomial, Rational> value) => Ring.Multiply(value, value);
}
