using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class ElasticBodiesTests
{
    [Fact]
    public void RodStiffness_OfALongerRod_IsLess() => Assert.Equal(
        50.0, ElasticBodies.RodStiffness(100.0 * Units.Pascal, Units.SquareMetre, 2.0 * Units.Metre) / (Units.Newton / Units.Metre), 12);

    [Fact]
    public void CantileverDeflection_OfALongerBeam_GrowsWithTheCube()
    {
        var section = Units.SquareMetre * Units.SquareMetre;
        var once = ElasticBodies.CantileverDeflection(Units.Newton, Units.Metre, 3.0 * Units.Pascal, section);

        Assert.Equal(1.0 / 9.0, once / Units.Metre, 12);
        Assert.Equal(8.0, ElasticBodies.CantileverDeflection(Units.Newton, 2.0 * Units.Metre, 3.0 * Units.Pascal, section) / once, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => ElasticBodies.CantileverDeflection(Units.Newton, default, Units.Pascal, section));
    }
}
