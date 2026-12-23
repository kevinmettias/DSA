using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class AdversaryMethodTests
{
    [Fact]
    public void OrAdversaryMatrix_HasSpectralNormSqrtNMinusOne()
    {
        Assert.Equal(Math.Sqrt(7), AdversaryMethod.OrSpectralBound(3), 9);
        Assert.Equal(Math.Sqrt(15), AdversaryMethod.OrSpectralBound(4), 9);
        Assert.Equal(1, AdversaryMethod.SpectralNorm([[0, 1], [1, 0]]), 9);
        Assert.Equal(2, AdversaryMethod.SpectralNorm([[0, 1, 1], [1, 0, 1], [1, 1, 0]]), 9);
    }
}
