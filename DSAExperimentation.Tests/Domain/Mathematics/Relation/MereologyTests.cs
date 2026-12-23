using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class MereologyTests
{
    [Fact]
    public void Mereology_ChecksStrictPartOverlapAndAtoms()
    {
        // atom0 is a proper part of 1, and 1 is a proper part of 2; atom0 is also part of 2.
        bool[][] properPart =
        [
            [false, true, true],
            [false, false, true],
            [false, false, false],
        ];

        Assert.True(Mereology.IsStrictPartialOrder(properPart));
        Assert.True(Mereology.Overlaps(1, 2, properPart));
        Assert.True(Mereology.IsAtom(0, properPart));
        Assert.False(Mereology.IsAtom(1, properPart));

        bool[][] cyclic =
        [
            [true, false],
            [false, false],
        ];
        Assert.False(Mereology.IsStrictPartialOrder(cyclic));
    }
}
