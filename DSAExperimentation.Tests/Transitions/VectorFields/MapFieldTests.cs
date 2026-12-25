using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Transitions.VectorFields;

public sealed class MapFieldTests
{
    [Fact]
    public void Velocity_IsAMultipleOfTheImage()
    {
        // x' = 2(-y), y' = 2x turns twice as fast as the angle: at time π/4 a quarter turn is done.
        var turning = new MapField<DenseMap>(new(new double[,] { { 0, -1 }, { 1, 0 } }), 2);
        var end = AdaptiveSteps.Integrate<DormandPrinceTableau, MapField<DenseMap>>(turning, 0, [1, 0], Math.PI / 4).End;

        Assert.Equal(2, turning.Dimension);
        Assert.Equal(0, end[0], 7);
        Assert.Equal(1, end[1], 7);
    }
}
