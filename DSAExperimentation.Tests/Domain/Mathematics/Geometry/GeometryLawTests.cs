using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Geometry;

namespace DSAExperimentation.Tests.Domain.Mathematics.Geometry;

// Affine F2 satisfies the translation action laws; the canonical basis is a Darboux basis of R^2
// with Ω(e,f)=1; and the Fano plane satisfies the finite projective-plane incidence axioms.
public sealed class GeometryLawTests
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

    [Fact]
    public void SymplecticPlane_CanonicalBasisIsDarboux()
    {
        ISymplecticVectorSpace<(double X, double Y)> space = new SymplecticPlane();
        (double X, double Y)[] basis = [(1, 0), (0, 1)];

        Assert.True(GeometryVerification.IsDarbouxBasis(space, basis));
        Assert.False(GeometryVerification.IsDarbouxBasis(space, [(1, 0), (1, 0)]));
    }

    [Fact]
    public void FanoPlane_SatisfiesProjectivePlaneAxioms()
    {
        Assert.True(GeometryVerification.IsProjectivePlane(new FanoProjectivePlane()));
    }

    [Fact]
    public void BrokenPlane_FailsIncidenceAxioms()
    {
        Assert.False(GeometryVerification.IsProjectivePlane(new BrokenPlane()));
    }

    private sealed class BrokenPlane : IIncidenceStructure<int, int>
    {
        private readonly FanoProjectivePlane _inner = new();

        public IReadOnlyList<int> Points => _inner.Points;

        public IReadOnlyList<int> Lines => _inner.Lines;

        public bool IsIncident(int point, int line) =>
            line == 0 && point == 0 ? false : _inner.IsIncident(point, line);
    }
}
