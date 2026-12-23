using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class OverlappingGenerationsTests
{
    [Fact]
    public void OverlappingGenerations_SavesTheClosedFormShare()
    {
        Assert.Equal(0.5, OverlappingGenerations.SavingRate(1.0), 12);
        Assert.Equal(50.0, OverlappingGenerations.Saving(100.0, 1.0), 12);
    }
}
