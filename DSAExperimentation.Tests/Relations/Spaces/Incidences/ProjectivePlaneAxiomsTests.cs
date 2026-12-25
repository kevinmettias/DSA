using DSAExperimentation.Relations.Spaces.Incidences;

namespace DSAExperimentation.Tests.Relations.Spaces.Incidences;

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

    // Two points always share a line and two lines a point in these, but none has four points with no three on a line.
    [Fact]
    public void DegeneratePlanes_AreRefused()
    {
        Assert.False(ProjectivePlaneAxioms.IsProjectivePlane(new Incidences(0)));
        Assert.False(ProjectivePlaneAxioms.IsProjectivePlane(new Incidences(3, [0, 1, 2])));
        Assert.False(ProjectivePlaneAxioms.IsProjectivePlane(new Incidences(3, [0, 1], [1, 2], [0, 2])));
        Assert.False(ProjectivePlaneAxioms.IsProjectivePlane(new Incidences(5, [0, 1, 2, 3], [0, 4], [1, 4], [2, 4], [3, 4])));
    }

    private sealed class Incidences(int points, params int[][] lines) : IIncidenceStructure<int, int>
    {
        public IReadOnlyList<int> Points { get; } = [.. Enumerable.Range(0, points)];

        public IReadOnlyList<int> Lines { get; } = [.. Enumerable.Range(0, lines.Length)];

        public bool IsIncident(int point, int line) => lines[line].Contains(point);
    }
}
