using DSAExperimentation.Relations.Graphs.Traversal.BreadthFirst;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Traversal.BreadthFirst.Fixtures;

// Counts by value - see CountingVisitHooks: the count is visible only in the hook value the
// walk hands back.
internal struct CountingLevelHooks : ILevelGroupedHooks<TestNode>
{
    public int Levels { get; private set; }

    public void OnLevel(IReadOnlyList<TestNode> level, int depth) => Levels++;
}
