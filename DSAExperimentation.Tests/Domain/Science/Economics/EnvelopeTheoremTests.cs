using DSAExperimentation.Domain.Science.Economics;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Domain.Science.Economics;

public sealed class EnvelopeTheoremTests
{
    private static readonly ArithmeticExpression X = new ArithmeticExpression.Variable(0);
    private static readonly ArithmeticExpression P = new ArithmeticExpression.Variable(1);

    // −x² + px is greatest at p/2, so the value p²/4 has the derivative p/2.
    [Theory]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void Quadratic_HasDerivativeHalfTheParameter(double parameter) =>
        AssertEnvelope(new SmoothFormula((P * X) - (X * X)), parameter, (0, 10), parameter / 2, parameter / 2);

    // px − x³/3 is greatest at √p, so the value (2/3)p^(3/2) has the derivative √p.
    [Theory]
    [InlineData(4.0, 2.0)]
    [InlineData(2.25, 1.5)]
    public void Cubic_HasDerivativeTheSquareRoot(double parameter, double root) =>
        AssertEnvelope(
            new SmoothFormula((P * X) - (X * X * X / new ArithmeticExpression.Constant(3))), parameter, (0, 10), root, root);

    // ln x − x/p³ is greatest at p³, where the value 3 ln p − 1 has the derivative 3/p. The choice itself moves
    // fast here, with derivative 3p², and still does not enter.
    [Fact]
    public void Logarithm_IgnoresHowFastTheChoiceMoves() =>
        AssertEnvelope(default(LogarithmLessACube), 2.0, (0.1, 100), 8.0, 1.5);

    private readonly struct LogarithmLessACube : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> =>
            TNumber.Log(point[0]) - (point[0] / (point[1] * point[1] * point[1]));
    }

    private static void AssertEnvelope(
        ISmoothFunction objective,
        double parameter,
        (double Lower, double Upper) choices,
        double choice,
        double derivative)
    {
        Assert.Equal(choice, EnvelopeTheorem.Optimizer(objective, parameter, choices), 5);
        Assert.Equal(objective.ValueAt(choice, parameter), EnvelopeTheorem.Value(objective, parameter, choices), 9);
        Assert.Equal(derivative, EnvelopeTheorem.ValueDerivative(objective, parameter, choices), 5);
        Assert.Equal(derivative, EnvelopeTheorem.PartialDerivativeAtOptimizer(objective, parameter, choices), 5);
    }
}
