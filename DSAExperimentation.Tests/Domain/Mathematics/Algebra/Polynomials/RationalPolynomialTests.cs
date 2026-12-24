using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Polynomials;

public sealed class RationalPolynomialTests
{
    private static readonly RationalPolynomial X = RationalPolynomial.Variable(0);
    private static readonly RationalPolynomial Y = RationalPolynomial.Variable(1);

    // (x² + y²)(u² + v²) = (xu − yv)² + (xv + yu)², known since Diophantus.
    [Fact]
    public void ProductsOfTwoSquares_AreSumsOfTwoSquares()
    {
        var (u, v) = (RationalPolynomial.Variable(2), RationalPolynomial.Variable(3));

        Assert.Equal(
            Times(Plus(Square(X), Square(Y)), Plus(Square(u), Square(v))),
            Plus(Square(Minus(Times(X, u), Times(Y, v))), Square(Plus(Times(X, v), Times(Y, u)))));
    }

    [Fact]
    public void ADifferenceThatCancels_IsTheConstantZero()
    {
        var difference = Minus(Times(X, Y), Times(Y, X));

        Assert.Equal(RationalPolynomial.Identity, difference);
        Assert.Equal(0, difference.ConstantValue);
        Assert.Null(X.ConstantValue);
        Assert.Equal(new Rational(2, 3), RationalPolynomial.Constant(new Rational(2, 3)).ConstantValue);
    }

    [Fact]
    public void ACube_HasTheValueOfTheCube()
    {
        var sum = Plus(X, Minus(RationalPolynomial.One, Y));
        var cube = Times(sum, Square(sum));

        // (3/2 + 1 − 1/3)³ = (13/6)³
        Assert.Equal(new Rational(2197, 216), cube.Evaluate([new Rational(3, 2), new Rational(1, 3)]));
    }

    private static RationalPolynomial Plus(RationalPolynomial left, RationalPolynomial right) => RationalPolynomial.Combine(left, right);

    private static RationalPolynomial Minus(RationalPolynomial left, RationalPolynomial right) => Plus(left, RationalPolynomial.Invert(right));

    private static RationalPolynomial Times(RationalPolynomial left, RationalPolynomial right) => RationalPolynomial.Multiply(left, right);

    private static RationalPolynomial Square(RationalPolynomial value) => Times(value, value);
}
