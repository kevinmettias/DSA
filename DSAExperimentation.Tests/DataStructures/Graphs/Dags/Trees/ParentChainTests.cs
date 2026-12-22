using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees;

// The walk held to its one rule over a successor relation written out by hand, so no structure's
// arithmetic stands between the test and the walk: the starting vertex first, then each successor in
// turn until the relation ends. The witness states only ITrySuccessor, acyclic here by construction,
// so the walk is held to the weaker contract rather than the tree-tier refinement.
public sealed class ParentChainTests
{
    // Two trees: 0 <- 1 <- 3 <- 4 and 0 <- 2, and 5 alone.
    private static readonly int[] Parents = [-1, 0, 0, 1, 3, -1];

    [Fact]
    public void Reduce_FromALeaf_VisitsTheLeafThenEachAncestorUpToTheRoot()
        => Assert.Equal([4, 3, 1, 0], Chain(4));

    [Fact]
    public void Reduce_FromARoot_VisitsTheRootAlone()
        => Assert.Equal([0], Chain(0));

    [Fact]
    public void Reduce_FromAnIsolatedVertex_VisitsItAlone()
        => Assert.Equal([5], Chain(5));

    [Fact]
    public void Reduce_ThreadsTheSeedThroughEveryVisit()
        => Assert.Equal(100 + 2 + 0, ParentChain.Reduce(2, new ArrayParentStep(Parents), default(SumAlgebra), 100));

    private static List<int> Chain(int start)
        => ParentChain.Reduce(start, new ArrayParentStep(Parents), default(RecordAlgebra), new List<int>());

    private readonly struct ArrayParentStep(int[] parents) : ITrySuccessor<int>
    {
        public bool TryNext(int vertex, out int next)
        {
            next = parents[vertex];

            return next >= 0;
        }
    }

    private readonly struct RecordAlgebra : IChainAlgebra<int, List<int>>
    {
        public List<int> Visit(List<int> state, int vertex)
        {
            state.Add(vertex);

            return state;
        }
    }

    private readonly struct SumAlgebra : IChainAlgebra<int, int>
    {
        public int Visit(int state, int vertex) => state + vertex;
    }
}
