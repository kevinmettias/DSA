using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding;

// The DAG tier's policy remembers each closed node's result and checks nothing else.
public sealed partial class MemoizedFoldTests
{
    private const string Result = "folded";

    private static readonly TestNode Node = new("A");

    [Fact]
    public void Aborted_IsAlwaysFalse() => Assert.False(new MemoizedFold<TestNode, string, HashVertexMap<TestNode, string>>(new()).Aborted);

    [Fact]
    public void TryRecall_BeforeClose_Misses() => Assert.False(new MemoizedFold<TestNode, string, HashVertexMap<TestNode, string>>(new()).TryRecall(Node, out _));

    [Fact]
    public void Close_ThenTryRecall_ReturnsTheClosedResult()
    {
        var memo = new MemoizedFold<TestNode, string, HashVertexMap<TestNode, string>>(new());

        memo.Close(Node, Result);

        Assert.True(memo.TryRecall(Node, out var recalled));
        Assert.Equal(Result, recalled);
    }

    // IDagTopology rules cycles out, so opening a node already open is not checked.
    [Fact]
    public void TryOpen_SameNodeTwice_OpensBothTimes()
    {
        var memo = new MemoizedFold<TestNode, string, HashVertexMap<TestNode, string>>(new());

        Assert.True(memo.TryOpen(Node));
        Assert.True(memo.TryOpen(Node));
    }

    // FoldRecursion threads the policy by value, so every copy must read and write one memo.
    [Fact]
    public void Close_OnACopy_IsRecalledThroughTheOriginal()
    {
        var memo = new MemoizedFold<TestNode, string, HashVertexMap<TestNode, string>>(new());
        var copy = memo;

        copy.Close(Node, Result);

        Assert.True(memo.TryRecall(Node, out _));
    }
}
