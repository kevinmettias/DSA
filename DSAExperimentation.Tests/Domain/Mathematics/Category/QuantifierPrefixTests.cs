using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class QuantifierPrefixTests
{
    [Fact]
    public void Classify_CountsAlternationBlocksByLeadingQuantifier()
    {
        var sigmaOne = QuantifierPrefix.Classify([true]);
        var piTwo = QuantifierPrefix.Classify([false, false, true]);

        Assert.Equal(ArithmeticalKind.Sigma, sigmaOne.Kind);
        Assert.Equal(1, sigmaOne.Level);
        Assert.Equal(ArithmeticalKind.Pi, piTwo.Kind);
        Assert.Equal(2, piTwo.Level);
        Assert.Equal(ArithmeticalClass.Decidable, QuantifierPrefix.Classify([]));
    }

    [Fact]
    public void Satisfies_EvaluatesAlternatingFiniteQuantifiers()
    {
        Assert.True(QuantifierPrefix.Satisfies([true], values => values[0] == 2, 3));
        Assert.False(QuantifierPrefix.Satisfies([false], values => values[0] < 2, 3));
        Assert.True(QuantifierPrefix.Satisfies(
            [true, false],
            values => values[0] <= values[1],
            3));
        Assert.False(QuantifierPrefix.Satisfies(
            [true, false],
            values => values[0] < values[1],
            3));
    }
}
