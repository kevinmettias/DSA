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
}
