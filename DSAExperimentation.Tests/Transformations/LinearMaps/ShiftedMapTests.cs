using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Tests.Transformations.LinearMaps;

public sealed class ShiftedMapTests
{
    [Fact]
    public void Apply_AddsAMultipleOfTheVectorToAMultipleOfTheImage()
    {
        var map = new ShiftedMap<DenseMap>(new(new double[,] { { 0, 1 }, { 1, 0 } }), scale: 2, shift: 10);
        var image = new double[2];
        map.Apply([1, 3], image);

        Assert.Equal([16.0, 32.0], image);
    }
}
