using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class VcDimensionTests
{
    [Fact]
    public void VcDimension_ShattersTwoOfThreePoints() =>
        Assert.Equal(2, VcDimension.Of([0b000UL, 0b100UL, 0b010UL, 0b001UL, 0b111UL], 3));
}
