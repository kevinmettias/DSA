using DSAExperimentation.Domain.Science.Chemistry;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

public sealed class MathematicalChemistryTests
{
    [Fact]
    public void CrownLaws_CheckCrystallographicRestrictionAndDeficiencyZero()
    {
        Assert.Equal([1, 2, 3, 4, 6], CrystallographicRestriction.AllowedRotationOrders);
        Assert.True(CrystallographicRestriction.IsAllowed(6));
        Assert.False(CrystallographicRestriction.IsAllowed(5));
        Assert.Equal(0, CrystallographicRestriction.RotationTrace(4), 9);
        Assert.Equal(1, CrystallographicRestriction.RotationTrace(6), 9);

        Assert.Equal(0, ReactionNetworkCrownLaws.Deficiency(3, 1, 2));
        Assert.True(ReactionNetworkCrownLaws.HasUniqueStableEquilibrium(0, true));
        Assert.False(ReactionNetworkCrownLaws.HasUniqueStableEquilibrium(1, true));
        Assert.True(JahnTeller.PredictsDistortion(true, false));
        Assert.False(JahnTeller.PredictsDistortion(true, true));
        Assert.Equal(1, ThermodynamicCrownLaws.PhaseRuleDegreesOfFreedom(1, 2));
        Assert.Equal(0, ThermodynamicCrownLaws.PathEnthalpy([5.0, -3.0, -2.0]), 12);
    }
}
