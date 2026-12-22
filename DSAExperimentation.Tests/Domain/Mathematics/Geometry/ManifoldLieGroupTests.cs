using DSAExperimentation.Domain.Mathematics.Geometry;

namespace DSAExperimentation.Tests.Domain.Mathematics.Geometry;

// GL_2(R) is a four-dimensional Lie group with underlying manifold dimension 4; identity,
// associativity, left/right inverse and mutual inverses hold on sample invertible matrices.
public sealed class ManifoldLieGroupTests
{
    [Fact]
    public void Gl2RealLieGroup_SatisfiesGroupLawsOnSamples()
    {
        ILieGroup<Matrix2> group = new Gl2RealLieGroup();
        Matrix2[] samples =
        [
            new(1, 2, 0, 1),
            new(0, 1, 1, 0),
            new(2, 1, 1, 2),
        ];

        IManifold manifold = group.UnderlyingManifold;
        Assert.Equal(4, manifold.Dimension);

        foreach (var sample in samples)
        {
            Assert.Equal(sample, group.Multiply(group.Identity, sample));
            Assert.Equal(sample, group.Multiply(sample, group.Identity));
            Assert.Equal(group.Identity, group.Multiply(sample, group.Inverse(sample)));
            Assert.Equal(group.Identity, group.Multiply(group.Inverse(sample), sample));

            foreach (var other in samples)
            {
                foreach (var third in samples)
                {
                    Assert.Equal(
                        group.Multiply(group.Multiply(sample, other), third),
                        group.Multiply(sample, group.Multiply(other, third)));
                }
            }
        }
    }
}
