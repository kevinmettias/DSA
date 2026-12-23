using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DutchBookTests
{
    [Fact]
    public void DutchBook_DetectsIncoherentComplementPricesAndAcceptsCoherent()
    {
        bool[][] events =
        [
            [true, false],
            [false, true],
        ];

        Assert.True(DutchBook.HasSureLoss(events, [0.6, 0.6]));
        Assert.False(DutchBook.HasSureLoss(events, [0.3, 0.7]));
    }
}
