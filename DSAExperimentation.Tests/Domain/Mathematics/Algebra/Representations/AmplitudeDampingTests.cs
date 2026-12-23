using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class AmplitudeDampingTests
{
    private static readonly Complex[][] PureOne =
    [
        [Complex.Zero, Complex.Zero],
        [Complex.Zero, Complex.One],
    ];

    [Fact]
    public void AmplitudeDamping_DecaysExcitationAndPreservesTrace()
    {
        var damped = AmplitudeDamping.Apply(PureOne, 0.25);

        Assert.Equal(0.25, damped[0][0].Real, 12);
        Assert.Equal(0.75, damped[1][1].Real, 12);
        Assert.Equal(1, damped[0][0].Real + damped[1][1].Real, 12);
        Assert.Equal(0.625, DensityMatrix.Purity(damped), 12);
    }
}
