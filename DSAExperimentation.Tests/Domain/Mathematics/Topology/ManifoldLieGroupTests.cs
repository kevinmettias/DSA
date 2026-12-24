using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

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

    // A small matrix is as invertible as a large one: only the size of the determinant against its terms says otherwise.
    [Fact]
    public void Gl2RealLieGroup_InvertsSmallMatricesAndRefusesSingularOnes()
    {
        var group = new Gl2RealLieGroup();
        var inverse = group.Inverse(new Matrix2(1e-7, 0.0, 0.0, 1e-7));

        Assert.Equal(1e7, inverse.A, 1e-6);
        Assert.Equal(1e7, inverse.D, 1e-6);
        Assert.Throws<InvalidOperationException>(() => group.Inverse(new Matrix2(1.0, 2.0, 2.0, 4.0)));
        Assert.Throws<InvalidOperationException>(() => group.Inverse(new Matrix2(0.1e9, 0.3e9, 0.3e9, 0.9e9)));
        Assert.Throws<InvalidOperationException>(() => group.Inverse(new Matrix2(0.0, 0.0, 0.0, 0.0)));
    }
}
