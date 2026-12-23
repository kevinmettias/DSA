using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class EllsbergParadoxTests
{
    [Fact]
    public void EllsbergParadox_NeedsAmbiguityAversion()
    {
        Assert.True(EllsbergParadox.KnownUrnPreferredForBothColours(0.5));
        Assert.False(EllsbergParadox.KnownUrnPreferredForBothColours(0.3));
        Assert.False(EllsbergParadox.KnownUrnPreferredForBothColours(0.7));
    }
}
