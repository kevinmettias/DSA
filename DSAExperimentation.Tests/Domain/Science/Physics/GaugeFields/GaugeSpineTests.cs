using DSAExperimentation.Domain.Science.Physics.GaugeFields;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Tests.Domain.Science.Physics.GaugeFields;

public sealed class GaugeSpineTests
{
    private static readonly ArithmeticExpression X = new ArithmeticExpression.Variable(0);
    private static readonly ArithmeticExpression Y = new ArithmeticExpression.Variable(1);

    [Fact]
    public void GaugeSpine_CurvatureIsGaugeInvariant()
    {
        var connection = U1FieldStrength.UniformMagnetic(2.0);

        Assert.Equal(2.0, GaugeSpine.Curvature(connection, 0.2, 0.3));
        Assert.True(GaugeSpine.GaugeShiftPreservesCurvature(connection, U1Connection.Gradient(new SmoothFormula(X * Y)), 0.2, 0.3));
    }

    // The shift is the gradient of (xy)², whose components are thousands of times the field; the others are no gradients.
    [Theory]
    [InlineData(1000)]
    [InlineData(1001)]
    [InlineData(999)]
    public void ALargeGaugeShift_PreservesCurvatureOnlyWhenItIsAGradient(long thousandths)
    {
        var connection = U1FieldStrength.UniformMagnetic(1.0);
        var share = new ArithmeticExpression.Constant(thousandths) / new ArithmeticExpression.Constant(500);
        var shift = new U1Connection(
            new SmoothFormula(new ArithmeticExpression.Constant(2) * X * Y * Y), new SmoothFormula(share * X * X * Y));

        Assert.Equal(thousandths == 1000, GaugeSpine.GaugeShiftPreservesCurvature(connection, shift, 10, 10));
        Assert.True(GaugeSpine.GaugeShiftPreservesCurvature(
            connection, U1Connection.Gradient(new SmoothFormula(X * X * Y * Y)), 10, 10));
    }
}
