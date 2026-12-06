using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Traversal.BreadthFirst;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Traversal.BreadthFirst.Fixtures;

// Counts by value - see CountingVisitHooks: the count is visible only in the hook value the
// walk hands back.
internal struct CountingLevelHooks : ILevelGroupedHooks<TestNode>
{
    public int Levels { get; private set; }

    public void OnLevel(IReadOnlyList<TestNode> level, int depth) => Levels++;
}
