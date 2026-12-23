using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class BelnapValueTests
{
    [Fact]
    public void ParaconsistentLogic_HasNoExplosionFromAContradiction()
    {

        var contradiction = ParaconsistentLogic.Conjunction(BelnapValue.Both, BelnapValue.Both);
        Assert.True(contradiction.IsDesignated);
        Assert.False(ParaconsistentLogic.Entails(contradiction, BelnapValue.False));
        Assert.Equal(BelnapValue.False, BelnapValue.True.Negate());
        Assert.Equal(BelnapValue.Both, BelnapValue.Both.Negate());
    }
}
