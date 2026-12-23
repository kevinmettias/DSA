using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// The canonical basis is a Darboux basis of R^2 with Ω(e,f)=1.
public sealed class DarbouxBasisTests
{
    [Fact]
    public void SymplecticPlane_CanonicalBasisIsDarboux()
    {
        ISymplecticVectorSpace<(double X, double Y)> space = new SymplecticPlane();
        (double X, double Y)[] basis = [(1, 0), (0, 1)];

        Assert.True(DarbouxBasis.IsDarbouxBasis(space, basis));
        Assert.False(DarbouxBasis.IsDarbouxBasis(space, [(1, 0), (1, 0)]));
    }
}
