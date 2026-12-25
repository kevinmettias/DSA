using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Connectivity;

namespace DSAExperimentation.Tests.Relations.Graphs.Connectivity;

// The least-id reduce starts above every id and keeps the lesser of what it holds and what it enters.
public sealed partial class LeastIdReduceAlgebraTests
{
    private const int Held = 5;

    private const int Entered = 3;

    [Fact]
    public void Seed_IsAboveEveryId() => Assert.Equal(int.MaxValue, LeastIdReduceAlgebra.Seed);

    [Fact]
    public void Enter_KeepsTheLesserId() => Assert.Equal(Entered, LeastIdReduceAlgebra.Enter(Held, new AdjacencyNode(Entered), 0));
}
