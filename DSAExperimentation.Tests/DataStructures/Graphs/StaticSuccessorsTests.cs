using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The three adapters carry a static topology witness onto the instance successor path
// unchanged: each names exactly the children the witness names, in its order, and the
// three successor tiers still nest, so a tree witness is usable wherever a DAG or bare
// graph successor value is expected - the property that keeps the compile-time tier gate
// meaningful once the engines take the contract as a value.
public sealed partial class StaticSuccessorsTests
{
    [Fact]
    public void StaticGraphSuccessors_NamesTheWitnessChildrenInItsOrder()
    {
        var root = TestTrees.NArySample();

        var children = GraphTierInstance().Successors(root);

        Assert.Equal(["B", "C", "D"], Names(children));
    }

    [Fact]
    public void StaticDagSuccessors_NamesTheWitnessChildrenInItsOrder()
    {
        var root = TestTrees.NArySample();

        var children = DagTierInstance().Successors(root);

        Assert.Equal(["B", "C", "D"], Names(children));
    }

    [Fact]
    public void StaticTreeSuccessors_NamesTheWitnessChildrenInItsOrder()
    {
        var root = TestTrees.NArySample();

        var children = TreeTierInstance().Successors(root);

        Assert.Equal(["B", "C", "D"], Names(children));
    }

    [Fact]
    public void TreeAdapter_IsUsableAtTheDagTier()
    {
        var root = TestTrees.NArySample();

        Assert.Equal(
            ["B", "C", "D"],
            Names(ThroughDagTier<TestNode, ListChildren<TestNode>, StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>>(
                TreeTierInstance(), root)));
    }

    [Fact]
    public void TreeAdapter_IsUsableAtTheBareGraphTier()
    {
        var root = TestTrees.NArySample();

        Assert.Equal(
            ["B", "C", "D"],
            Names(ThroughGraphTier<TestNode, ListChildren<TestNode>, StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>>(
                TreeTierInstance(), root)));
    }

    [Fact]
    public void DagAdapter_IsUsableAtTheBareGraphTier()
    {
        var root = TestTrees.NArySample();

        Assert.Equal(
            ["B", "C", "D"],
            Names(ThroughGraphTier<TestNode, ListChildren<TestNode>, StaticDagSuccessors<TestTopology, TestNode, ListChildren<TestNode>>>(
                DagTierInstance(), root)));
    }

    private static StaticGraphSuccessors<TestTopology, TestNode, ListChildren<TestNode>> GraphTierInstance() => default;

    private static StaticDagSuccessors<TestTopology, TestNode, ListChildren<TestNode>> DagTierInstance() => default;

    private static StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>> TreeTierInstance() => default;

    // The value is taken through a weaker tier's contract, proving the refinement chain is a
    // subtype relation a caller can rely on: any successor value an engine constrained on
    // IDagSuccessors or ISuccessors accepts.
    private static TChildren ThroughDagTier<TVertex, TChildren, TSuccessors>(TSuccessors successors, TVertex vertex)
        where TVertex : class
        where TChildren : struct, IChildren<TVertex>
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        => successors.Successors(vertex);

    private static TChildren ThroughGraphTier<TVertex, TChildren, TSuccessors>(TSuccessors successors, TVertex vertex)
        where TVertex : class
        where TChildren : struct, IChildren<TVertex>
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        => successors.Successors(vertex);

    private static string[] Names(ListChildren<TestNode> children) =>
        Enumerable.Range(0, children.Count).Select(i => children.Get(i).Name).ToArray();
}
