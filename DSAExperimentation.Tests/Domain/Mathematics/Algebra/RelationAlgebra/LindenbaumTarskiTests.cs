using DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.RelationAlgebra;

// The two-valuation Lindenbaum quotient has four classes.
public sealed class LindenbaumTarskiTests
{
    [Fact]
    public void LindenbaumQuotient_HasFourClassesForTwoValuations()
    {
        Assert.Equal(4, LindenbaumTarski.QuotientSize(2));
        Assert.Equal(2, LindenbaumTarski.TruthTableMask([false, true]));
        Assert.True(LindenbaumTarski.Equivalent(2, 2));
        Assert.False(LindenbaumTarski.Equivalent(2, 1));
    }

    // Five variables have 32 valuations: two to the 32 classes, and the last valuation has its own bit.
    [Fact]
    public void LindenbaumQuotient_PastAnIntsBits_KeepsItsClassesApart()
    {
        var onlyTheLast = new bool[33];
        onlyTheLast[32] = true;

        Assert.Equal(4_294_967_296, LindenbaumTarski.QuotientSize(32));
        Assert.Equal(4_294_967_296, LindenbaumTarski.TruthTableMask(onlyTheLast));
        Assert.False(LindenbaumTarski.Equivalent(LindenbaumTarski.TruthTableMask(onlyTheLast), LindenbaumTarski.TruthTableMask([true])));
    }
}
