using DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.RelationAlgebra;

// On the three-element carrier the relation algebra satisfies identity, associativity of
// composition and converse involution.
public sealed class RelationAlgebraLawTests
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
}
