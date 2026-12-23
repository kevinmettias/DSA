using DSAExperimentation.Domain.Science.Ecology;

namespace DSAExperimentation.Tests.Domain.Science.Ecology;

public sealed class BiodiversityModelsTests
{
    [Fact]
    public void BiodiversityModels_ComputeDiversityIndicesAndSpeciesArea()
    {
        Assert.Equal(Math.Log(4), BiodiversityModels.Shannon([1, 1, 1, 1]), 12);
        Assert.Equal(0.75, BiodiversityModels.GiniSimpson([1, 1, 1, 1]), 12);
        Assert.Equal(10 * Math.Pow(100, 0.3), BiodiversityModels.SpeciesArea(10, 100, 0.3), 10);
        Assert.Throws<ArgumentException>(() => BiodiversityModels.Shannon([1, 0]));
    }
}
