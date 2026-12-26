using DSAExperimentation.Transformations.RealFunctions;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Values.Numbers.DualNumbers;

using First = DualNumber<RealNumber>;
using Second = DualNumber<DualNumber<RealNumber>>;

// ISmoothNumber promises that a function written over it carries its derivatives. Here each elementary function is held to
// the derivatives known for it, to the first and to the second order.
public sealed class SmoothNumberTests
{
    public static TheoryData<string, double> Places()
    {
        var places = new TheoryData<string, double>();

        foreach (var (function, at) in from function in Known.Keys from at in (double[])[0.3, 1.0, 2.7] select (function, at))
        {
            places.Add(function, at);
        }

        return places;
    }

    [Theory]
    [MemberData(nameof(Places))]
    public void ElementaryFunction_OverDualNumbers_HasItsKnownDerivatives(string name, double at)
    {
        var (function, expected) = Known[name];
        var (value, slope, bend) = expected(at);
        var second = function.At<Second>([new(new(at, 1), new(1, 0))]);

        Assert.Equal(value, function.ValueAt(at), 14);
        Assert.Equal(slope, function.At<First>([new(at, 1)]).Infinitesimal.Value, 13);
        Assert.Equal(value, second.Value, 14);
        Assert.Equal(slope, second.Real.Infinitesimal.Value, 13);
        Assert.Equal(slope, second.Infinitesimal.Real.Value, 13);
        Assert.Equal(bend, second.Infinitesimal.Infinitesimal.Value, 12);
    }

    // The direction of a point, on every side of the origin and not only where it is atan(y/x).
    [Theory]
    [InlineData(1, 2)]
    [InlineData(1, -2)]
    [InlineData(-1, -2)]
    [InlineData(-1, 2)]
    [InlineData(1, 0)]
    public void Atan2_ChangesByTheCrossProductOverTheSquaredDistance(double y, double x)
    {
        var alongY = First.Atan2(new(y, 1), new(x, 0));
        var alongX = First.Atan2(new(y, 0), new(x, 1));

        Assert.Equal(Math.Atan2(y, x), alongY.Value);
        Assert.Equal(x / ((x * x) + (y * y)), alongY.Infinitesimal.Value, 15);
        Assert.Equal(-y / ((x * x) + (y * y)), alongX.Infinitesimal.Value, 15);
    }

    // Two infinitesimals, each of square 0, whose product is not 0: it is where the second derivative stands.
    [Fact]
    public void Infinitesimals_OfTwoDepths_AreNilpotentAndIndependent()
    {
        Second outer = Second.Epsilon;
        Second inner = new(First.Epsilon, First.Zero);

        Assert.Equal((0, 1, 2), (RealNumber.Depth, First.Depth, Second.Depth));
        Assert.Equal(Second.Zero, outer * outer);
        Assert.Equal(Second.Zero, inner * inner);
        Assert.Equal(new Second(First.Zero, First.Epsilon), outer * inner);
    }

    [Fact]
    public void AConstant_HasNoDerivative()
    {
        Second constant = 2.5;

        Assert.Equal(new Second(new First(2.5, 0), First.Zero), constant);
        Assert.Equal(-constant, Second.Zero - constant);
        Assert.Equal(2.5, constant.Value);
    }

    // The derivative is not a limit, so it stays exact where a difference of two values loses half of the digits.
    [Fact]
    public void Derivative_HasMoreDigitsThanADifferenceOfTwoValues()
    {
        var expected = Math.Exp(1.0) * (Math.Sin(1.0) + Math.Cos(1.0));
        var exact = default(Wave).DerivativeIn(0).ValueAt(1.0);
        var difference = FiniteDifferences.Slope(at => default(Wave).ValueAt(at), 1.0);

        Assert.InRange(Math.Abs(exact - expected), 0, 1e-15);
        Assert.InRange(Math.Abs(difference - expected), 1e-13, 1e-8);
    }

    private static Dictionary<string, (ISmoothFunction Function, Func<double, (double, double, double)> Expected)> Known { get; } = new()
    {
        ["sin"] = (default(Sine), at => (Math.Sin(at), Math.Cos(at), -Math.Sin(at))),
        ["cos"] = (default(Cosine), at => (Math.Cos(at), -Math.Sin(at), -Math.Cos(at))),
        ["exp"] = (default(Exponential), at => (Math.Exp(at), Math.Exp(at), Math.Exp(at))),
        ["log"] = (default(Logarithm), at => (Math.Log(at), 1 / at, -1 / (at * at))),
        ["sqrt"] = (default(Root), at => (Math.Sqrt(at), 0.5 / Math.Sqrt(at), -0.25 / (at * Math.Sqrt(at)))),
        ["reciprocal"] = (default(Reciprocal), at => (1 / at, -1 / (at * at), 2 / (at * at * at))),
        ["arctangent"] = (default(Arctangent), at => (Math.Atan(at), 1 / (1 + (at * at)), -2 * at / Math.Pow(1 + (at * at), 2))),
    };

    private readonly struct Sine : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Sin(point[0]);
    }

    private readonly struct Cosine : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Cos(point[0]);
    }

    private readonly struct Exponential : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Exp(point[0]);
    }

    private readonly struct Logarithm : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Log(point[0]);
    }

    private readonly struct Root : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Sqrt(point[0]);
    }

    private readonly struct Reciprocal : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => 1.0 / point[0];
    }

    private readonly struct Arctangent : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Atan2(point[0], 1.0);
    }

    // e^x·sin x.
    private readonly struct Wave : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Exp(point[0]) * TNumber.Sin(point[0]);
    }
}
