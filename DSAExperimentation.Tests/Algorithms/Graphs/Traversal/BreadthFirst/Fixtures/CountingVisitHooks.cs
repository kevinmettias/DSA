using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Traversal.BreadthFirst;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Traversal.BreadthFirst.Fixtures;

// Counts by value - see CountingEnterExitHooks: the count is visible only in the hook value
// a walk hands back.
internal struct CountingVisitHooks : IBreadthFirstHooks<TestNode>
{
    public int Visited { get; private set; }

    public void Visit(TestNode node, int depth) => Visited++;
}
