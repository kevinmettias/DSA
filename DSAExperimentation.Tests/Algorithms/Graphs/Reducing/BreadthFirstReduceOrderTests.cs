using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing;

// Evaluate is called directly here, with the guard handed in, rather than through
// Reduce.Tree/Graph: which guard to build is Reduce's decision, while starting the walk
// from the algebra's Seed at depth zero and honouring whatever guard it is given is the
// strategy's.
public sealed partial class BreadthFirstReduceOrderTests
{
    // A -> [B, C, D], B -> [E, F], D -> [G] (TestTrees.NArySample)
    [Fact]
    public void Evaluate_StartsFromSeedAtDepthZeroAndEntersLevelByLevel()
    {
        var root = TestTrees.NArySample();

        var walk = Evaluate(root, default(UnguardedVisit<TestNode>));

        Assert.Equal("*(A0(B1(C1(D1(E2(F2(G2", walk);
    }

    [Fact]
    public void Evaluate_NeverCallsExit()
    {
        // A breadth-first walk has no moment at which a subtree is finished, so the
        // algebra's Exit - which would close a bracket - is never reached.
        var root = TestTrees.NArySample();

        var walk = Evaluate(root, default(UnguardedVisit<TestNode>));

        Assert.DoesNotContain(")", walk);
    }

    [Fact]
    public void Evaluate_DoesNotExpandAChildTheGuardRejects()
    {
        // B is already in the set, so B is never entered and its children E and F never
        // join the next level.
        var root = TestTrees.NArySample();
        var b = root.Children[0];

        var walk = Evaluate(root, new SetVisitGuard<TestNode, HashVertexSet<TestNode>>(new HashVertexSet<TestNode>([root, b])));

        Assert.Equal("*(A0(C1(D1(G2", walk);
    }

    private static string Evaluate<TGuard>(TestNode root, TGuard guard)
        where TGuard : struct, IVisitGuard<TestNode>
        => EvaluateThroughContract<BreadthFirstReduceOrder<TestNode>, TGuard>(root, guard);

    // Evaluate implements an internal member of IReduceOrderStrategy explicitly, so it is
    // reachable only through that contract - the way Reduce itself calls it.
    private static string EvaluateThroughContract<TOrderStrategy, TGuard>(TestNode root, TGuard guard)
        where TOrderStrategy : IReduceOrderStrategy<TestNode>
        where TGuard : struct, IVisitGuard<TestNode>
        => TOrderStrategy.Evaluate<
            StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            TGuard, NestingReduceAlgebra, string>(root, NestingReduceAlgebra.Seed, default, guard);
}
