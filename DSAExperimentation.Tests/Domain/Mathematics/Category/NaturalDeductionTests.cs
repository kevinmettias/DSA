using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Natural-deduction checking for the implicational fragment.
public sealed class NaturalDeductionTests
{
    [Fact]
    public void NaturalDeduction_AcceptsIdentityAndRejectsBadIntroduction()
    {
        var a = new PropositionalAtom("A");
        var b = new PropositionalAtom("B");

        NaturalDeductionLine[] identity =
        [
            new("assume", a, []),
            new("impIntro", new PropositionalImplies(a, a), [0], Discharged: 0),
        ];
        Assert.True(NaturalDeduction.Verify(identity));

        NaturalDeductionLine[] invalid =
        [
            new("assume", a, []),
            new("impIntro", new PropositionalImplies(b, a), [0], Discharged: 0),
        ];
        Assert.False(NaturalDeduction.Verify(invalid));
    }
}
