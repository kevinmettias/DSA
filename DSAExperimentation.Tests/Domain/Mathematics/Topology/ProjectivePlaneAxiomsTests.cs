using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// The Fano plane satisfies the finite projective-plane incidence axioms.
public sealed class ProjectivePlaneAxiomsTests
{
    [Fact]
    public void FanoPlane_SatisfiesProjectivePlaneAxioms()
    {
        Assert.True(ProjectivePlaneAxioms.IsProjectivePlane(new FanoProjectivePlane()));
    }

    [Fact]
    public void BrokenPlane_FailsIncidenceAxioms()
    {
        Assert.False(ProjectivePlaneAxioms.IsProjectivePlane(new BrokenPlane()));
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
