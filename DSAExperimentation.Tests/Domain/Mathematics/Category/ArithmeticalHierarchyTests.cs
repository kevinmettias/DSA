using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class ArithmeticalHierarchyTests
{
    [Fact]
    public void Classify_CountsAlternationBlocksByLeadingQuantifier()
    {
        var sigmaOne = ArithmeticalHierarchy.Classify([true]);
        var piTwo = ArithmeticalHierarchy.Classify([false, false, true]);

        Assert.Equal(ArithmeticalKind.Sigma, sigmaOne.Kind);
        Assert.Equal(1, sigmaOne.Level);
        Assert.Equal(ArithmeticalKind.Pi, piTwo.Kind);
        Assert.Equal(2, piTwo.Level);
        Assert.Equal(ArithmeticalClass.Decidable, ArithmeticalHierarchy.Classify([]));
    }

    [Fact]
    public void Satisfies_EvaluatesAlternatingFiniteQuantifiers()
    {
        Assert.True(ArithmeticalHierarchy.Satisfies([true], values => values[0] == 2, 3));
        Assert.False(ArithmeticalHierarchy.Satisfies([false], values => values[0] < 2, 3));
        Assert.True(ArithmeticalHierarchy.Satisfies(
            [true, false],
            values => values[0] <= values[1],
            3));
        Assert.False(ArithmeticalHierarchy.Satisfies(
            [true, false],
            values => values[0] < values[1],
            3));
    }

    [Fact]
    public void RiceReduction_MapsHaltingBitToNontrivialProperty()
    {
        var reduction = new RiceReduction(propertyOnHalting: true, propertyOnDiverging: false);

        Assert.True(reduction.IsNontrivial);
        Assert.True(reduction.DecidesProperty(halts: true));
        Assert.False(reduction.DecidesProperty(halts: false));
    }
}
