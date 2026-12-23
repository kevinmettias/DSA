using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// Affine F2 satisfies the translation action laws.
public sealed class AffinePlaneF2Tests
{
    [Fact]
    public void AffinePlaneF2_TranslationActionLawsHold()
    {
        IAffineSpace<(int X, int Y), (int X, int Y)> space = new AffinePlaneF2();
        (int X, int Y) origin = (0, 0);
        (int X, int Y) point = (1, 1);
        (int X, int Y) first = (1, 0);
        (int X, int Y) second = (0, 1);

        Assert.Equal(point, space.Translate(origin, space.Difference(point, origin)));
        Assert.Equal(origin, space.Difference(point, point));
        Assert.Equal(
            space.Translate(point, space.Add(first, second)),
            space.Translate(space.Translate(point, first), second));
    }
}
