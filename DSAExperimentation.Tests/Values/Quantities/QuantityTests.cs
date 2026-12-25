using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Numbers.Fractions;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Values.Quantities;

public sealed class QuantityTests
{
    private static readonly Quantity<Length, double> Metre = Units.Metre;

    [Fact]
    public void Arithmetic_OfOneKind_IsThatOfItsNumbers()
    {
        Assert.Equal(new(5.0), (2.0 * Metre) + (Metre * 3.0));
        Assert.Equal(new(-1.0), (2.0 * Metre) - (3.0 * Metre));
        Assert.Equal(new(-2.0), -(2.0 * Metre));
        Assert.Equal(new(1.5), 3.0 * Metre / 2.0);
        Assert.Equal(1.5, 3.0 * Metre / (2.0 * Metre));
    }

    [Fact]
    public void Comparison_OfOneKind_IsThatOfItsNumbers()
    {
        var (less, more) = (Metre, 2.0 * Metre);

        Assert.True(less < more && less <= more && more > less && more >= less);
        Assert.False(more < less || more <= less || less > more || less >= more);
        Assert.True(more <= 2.0 * Metre && more >= 2.0 * Metre);
    }

    // Exact numbers stay exact, and nothing about a kind asks for floating point.
    [Fact]
    public void Arithmetic_OverFractions_IsExact()
    {
        var third = new Quantity<Length, Rational>(new Rational(1, 3));

        Quantity<Area, Rational> square = third * third;

        Assert.Equal(new Rational(1, 9), square.Value);
        Assert.Equal(third, square / third);
        Assert.Equal(new Rational(1, 1), (third + third + third).Value);
    }

    [Fact]
    public void Multiply_WithKindsAsParameters_IsTheOperator()
    {
        static Quantity<TProduct, double> Times<TLeft, TRight, TProduct>(Quantity<TLeft, double> left, Quantity<TRight, double> right)
            where TLeft : IQuantityKind
            where TRight : IQuantityKind
            where TProduct : IProduct<TLeft, TRight> => QuantityArithmetic.Multiply<TLeft, TRight, TProduct, double>(left, right);

        Assert.Equal(6.0 * Units.Joule, Times<Force, Length, Energy>(2.0 * Units.Newton, 3.0 * Metre));
        Assert.Equal(6.0 * Units.Joule, Times<Length, Force, Energy>(3.0 * Metre, 2.0 * Units.Newton));
        Assert.Equal(6.0, QuantityArithmetic.Cancel(2.0 * Units.Hertz, 3.0 * Units.Second));
        Assert.Equal(6.0, QuantityArithmetic.Cancel(3.0 * Units.Second, 2.0 * Units.Hertz));
    }

    [Fact]
    public void SquareRoot_OfAProductOfOneKindWithItself_IsThatKind()
    {
        Assert.Equal(3.0 * Metre, (9.0 * Units.SquareMetre).SquareRoot());
        Assert.Equal(4.0 * Units.Hertz, (16.0 * (Units.Hertz * Units.Hertz)).SquareRoot());
    }

    [Fact]
    public void ToString_NamesTheUnit() => Assert.Equal("2 kg·m·s⁻²", (2.0 * Units.Newton).ToString());

    [Fact]
    public void UnitScale_ThatDoesNotStartAtZero_ReadsBackWhatItWasGiven()
    {
        Assert.Equal(293.15, Units.Celsius.At(20.0) / Units.Kelvin, 12);
        Assert.Equal(68.0, Units.Fahrenheit.Read(Units.Celsius.At(20.0)), 9);
        Assert.Equal(-40.0, Units.Fahrenheit.Read(Units.Celsius.At(-40.0)), 9);
    }

    [Fact]
    public void Allows_AValueWithinTheUncertainty_AndNoOther()
    {
        var measured = new Measured<Length>(100.0 * Metre, 0.01);

        Assert.True(measured.Allows(101.9 * Metre));
        Assert.False(measured.Allows(102.1 * Metre));
        Assert.False(measured.Allows(97.9 * Metre));
        Assert.True(measured.Allows(97.9 * Metre, 3.0));
    }
}
