using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Qubit vectors satisfy the C² vector-space laws.
public sealed class QubitVectorSpaceTests
{
    [Fact]
    public void QubitVectorSpace_ScalesAndInverts()
    {
        ComplexVector vector = new(Complex.One, new Complex(0, 1));
        var scaled = QubitVectorSpace.Scale(vector, new Complex(2, 0));
        Assert.Equal(QubitVectorSpace.Combine(vector, vector), scaled);
        Assert.Equal(
            QubitVectorSpace.Identity,
            QubitVectorSpace.Combine(vector, QubitVectorSpace.Invert(vector)));
    }
}
