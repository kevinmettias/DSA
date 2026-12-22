using DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.RelationAlgebra;

// On the three-element carrier the relation algebra satisfies identity, associativity of
// composition and converse involution; the two-variable cylindric algebra satisfies the quantifier
// axioms for every pair of masks; and the two-valuation Lindenbaum quotient has four classes.
public sealed class AlgebraicLogicLawTests
{
    private const uint RelationR = (1u << 1) | (1u << 5); // (0,1) and (1,2)
    private const uint RelationS = (1u << 0) | (1u << 4) | (1u << 2);

    [Fact]
    public void RelationAlgebra_LawsHoldOnSmallRelation()
    {
        Assert.Equal(RelationR, FiniteRelationAlgebra3.Compose(FiniteRelationAlgebra3.Identity, RelationR));
        Assert.Equal(RelationR, FiniteRelationAlgebra3.Compose(RelationR, FiniteRelationAlgebra3.Identity));
        Assert.Equal(RelationR, FiniteRelationAlgebra3.Converse(FiniteRelationAlgebra3.Converse(RelationR)));
        Assert.Equal(
            FiniteRelationAlgebra3.Compose(FiniteRelationAlgebra3.Compose(RelationR, RelationS), RelationR),
            FiniteRelationAlgebra3.Compose(RelationR, FiniteRelationAlgebra3.Compose(RelationS, RelationR)));
        Assert.Equal(1u << 2, FiniteRelationAlgebra3.Compose(RelationR, RelationR));
    }

    [Fact]
    public void CylindricAlgebra_QuantifierAxiomsHold()
    {
        for (var variable = 0; variable < 2; variable++)
        {
            for (var element = 0; element < 16; element++)
            {
                var quantified = CylindricAlgebra2.Exists(variable, element);
                Assert.Equal(quantified, CylindricAlgebra2.Exists(variable, quantified));
                Assert.Equal(element, CylindricAlgebra2.Meet(element, quantified));
            }

            for (var first = 0; first < 16; first++)
            {
                for (var second = 0; second < 16; second++)
                {
                    var left = CylindricAlgebra2.Exists(
                        variable,
                        CylindricAlgebra2.Meet(first, CylindricAlgebra2.Exists(variable, second)));
                    var right = CylindricAlgebra2.Meet(
                        CylindricAlgebra2.Exists(variable, first),
                        CylindricAlgebra2.Exists(variable, second));
                    Assert.Equal(left, right);
                }
            }
        }

        Assert.Equal(
            CylindricAlgebra2.Exists(0, CylindricAlgebra2.Exists(1, 0b0001)),
            CylindricAlgebra2.Exists(1, CylindricAlgebra2.Exists(0, 0b0001)));
    }

    [Fact]
    public void LindenbaumQuotient_HasFourClassesForTwoValuations()
    {
        Assert.Equal(4, LindenbaumTarski.QuotientSize(2));
        Assert.Equal(2, LindenbaumTarski.TruthTableMask([false, true]));
        Assert.True(LindenbaumTarski.Equivalent(2, 2));
        Assert.False(LindenbaumTarski.Equivalent(2, 1));
    }
}
