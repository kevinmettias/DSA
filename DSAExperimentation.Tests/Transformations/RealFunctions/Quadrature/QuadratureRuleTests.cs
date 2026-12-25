using DSAExperimentation.Transformations.RealFunctions.Quadrature;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Quadrature;

// What a rule is: right for every power up to its degree, and wrong for the next even one.
public sealed class QuadratureRuleTests
{
    [Fact]
    public void Weights_AreRightUpToTheDegreeAndNoFarther()
    {
        AssertDegree(default(TrapezoidRule), default(TrapezoidRule).Weights, 1);
        AssertDegree(default(SimpsonRule), default(SimpsonRule).Weights, 3);
        AssertDegree(default(SimpsonRule), default(SimpsonRule).CoarseWeights, 1);
        AssertDegree(default(GaussKronrodRule), default(GaussKronrodRule).CoarseWeights, 13);

        foreach (var count in new[] { 1, 2, 3, 4, 7, 12 })
        {
            var rule = new GaussLegendreRule(count);
            AssertDegree(rule, rule.Weights, (2 * count) - 1);
        }
    }

    // The next even power, 24, is off by less than a double can show beside the others.
    [Fact]
    public void Weights_OfGaussKronrodAreRightUpToDegree22()
    {
        for (var power = 0; power <= 22; power++)
        {
            Assert.Equal(IntegralOf(power), SumOf(default(GaussKronrodRule), default(GaussKronrodRule).Weights, power), 14);
        }
    }

    [Fact]
    public void Nodes_OfGaussLegendreAreTheTabulatedOnes()
    {
        double[] nodes = [-0.906179845938664, -0.5384693101056831, 0, 0.5384693101056831, 0.906179845938664];
        double[] weights = [0.23692688505618908, 0.47862867049936647, 128.0 / 225, 0.47862867049936647, 0.23692688505618908];
        var rule = new GaussLegendreRule(5);

        for (var index = 0; index < nodes.Length; index++)
        {
            Assert.Equal(nodes[index], rule.Nodes[index], 14);
            Assert.Equal(weights[index], rule.Weights[index], 14);
        }
    }

    // Every second of the fifteen places is one of Gauss's seven.
    [Fact]
    public void Nodes_OfGaussKronrodHoldGausss()
    {
        var seven = new GaussLegendreRule(7);
        var fifteen = default(GaussKronrodRule);

        for (var index = 0; index < 7; index++)
        {
            Assert.Equal(seven.Nodes[index], fifteen.Nodes[(2 * index) + 1], 14);
            Assert.Equal(seven.Weights[index], fifteen.CoarseWeights[(2 * index) + 1], 14);
        }
    }

    [Fact]
    public void Constructor_WorksOutALargeRule()
    {
        var rule = new GaussLegendreRule(200);

        Assert.Equal(2, rule.Weights.ToArray().Sum(), 12);
        Assert.Equal(rule.Nodes.ToArray().Order(), rule.Nodes.ToArray());
        Assert.Equal(Math.PI, PanelQuadrature.Integrate(at => 4 / (1 + (at * at)), 0, 1, rule), 13);
        Assert.Throws<ArgumentOutOfRangeException>(() => new GaussLegendreRule(0));
    }

    private static void AssertDegree<TRule>(TRule rule, ReadOnlySpan<double> weights, int degree)
        where TRule : struct, IQuadratureRule
    {
        for (var power = 0; power <= degree; power++)
        {
            Assert.Equal(IntegralOf(power), SumOf(rule, weights, power), 13);
        }

        Assert.True(Math.Abs(IntegralOf(degree + 1) - SumOf(rule, weights, degree + 1)) > 1e-10, $"{typeof(TRule).Name} is right for {degree + 1} too");
    }

    private static double IntegralOf(int power) => power % 2 == 0 ? 2.0 / (power + 1) : 0;

    private static double SumOf<TRule>(TRule rule, ReadOnlySpan<double> weights, int power)
        where TRule : struct, IQuadratureRule
    {
        var sum = 0.0;

        for (var index = 0; index < weights.Length; index++)
        {
            sum += weights[index] * Math.Pow(rule.Nodes[index], power);
        }

        return sum;
    }

    // The default value of the type is the rule of one place, not an empty rule whose every integral is 0.
    [Fact]
    public void GaussLegendreRule_ByDefault_IsTheRuleOfOnePlace()
    {
        var rule = default(GaussLegendreRule);

        Assert.Equal(new GaussLegendreRule(1).Nodes.ToArray(), rule.Nodes.ToArray());
        Assert.Equal(new GaussLegendreRule(1).Weights.ToArray(), rule.Weights.ToArray());
        Assert.Equal(1, PanelQuadrature.Integrate(_ => 1, 0, 1, rule), 1e-15);
        Assert.Equal(0.5, PanelQuadrature.Integrate(at => at, 0, 1, rule), 1e-15);
    }
}
