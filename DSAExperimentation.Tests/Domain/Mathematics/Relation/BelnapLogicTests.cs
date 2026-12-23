using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class BelnapLogicTests
{
    [Fact]
    public void BelnapLogic_HasNoExplosionFromAContradiction()
    {

        var contradiction = BelnapLogic.Conjunction(BelnapValue.Both, BelnapValue.Both);
        Assert.True(contradiction.IsDesignated);
        Assert.False(BelnapLogic.Entails(contradiction, BelnapValue.False));
        Assert.Equal(BelnapValue.False, BelnapValue.True.Negate());
        Assert.Equal(BelnapValue.Both, BelnapValue.Both.Negate());
    }
}
