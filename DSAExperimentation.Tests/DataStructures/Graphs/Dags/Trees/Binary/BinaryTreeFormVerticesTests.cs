using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The form's dense universe, held to the bijection, and walked through P2.3's dense-guard overload
// over a test-only successor that reads the form's slots: every node is visited once with an array
// visited set, and a value-vertex probe sees no boxed equality call.
public sealed partial class BinaryTreeFormVerticesTests
{
    [Fact]
    public void Count_IsTheFormsNodeCount() =>
        Assert.Equal(TestBinaryTreeForms.SampleCount, new BinaryTreeFormVertices<int>(TestBinaryTreeForms.Sample()).Count);

    [Fact]
    public void VertexAtAndIndexOf_AreTheNodeIndexItself()
    {
        var vertices = new BinaryTreeFormVertices<int>(TestBinaryTreeForms.Sample());

        Assert.All(Enumerable.Range(0, vertices.Count), index =>
        {
            Assert.Equal(index, vertices.VertexAt(index));
            Assert.Equal(index, vertices.IndexOf(index));
        });
    }

    [Fact]
    public void VertexAt_PastTheLastNode_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BinaryTreeFormVertices<int>(TestBinaryTreeForms.Sample()).VertexAt(TestBinaryTreeForms.SampleCount));

    [Fact]
    public void ReduceGraph_DenseGuardOverTheForm_VisitsEveryNodeOnce()
    {
        var form = TestBinaryTreeForms.Sample();

        var count = Reduce.Graph<
            FormSlotSuccessors, BinaryTreeFormVertices<int>, int, FormSlotChildren,
            DepthFirstReduceOrder<int>, CountReduce, int>(
            new FormSlotSuccessors(form), new BinaryTreeFormVertices<int>(form), form.Root);

        Assert.Equal(TestBinaryTreeForms.SampleCount, count);
    }

    [Fact]
    public void ReduceGraph_ValueVertexProbeOverTheForm_NeverBoxesAnEqualityCall()
    {
        var form = TestBinaryTreeForms.Sample();
        var watch = new EqualsWatch();

        var count = Reduce.Graph<
            ProbeSuccessors, ProbeVertices, ProbeVertex, ProbeChildren,
            DepthFirstReduceOrder<ProbeVertex>, CountProbeReduce, int>(
            new ProbeSuccessors(form, watch), new ProbeVertices(form, watch), new ProbeVertex(form.Root, watch));

        Assert.Equal(TestBinaryTreeForms.SampleCount, count);
        Assert.Equal(0, watch.BoxedCalls);
    }

    // The test-only successor the item names: a form's slots with Absent skipped, left before right.
    private readonly struct FormSlotSuccessors(BinaryTreeForm<int> form) : ISuccessors<int, FormSlotChildren>
    {
        public FormSlotChildren Successors(int vertex) => new(form.LeftSlotOf(vertex), form.RightSlotOf(vertex));
    }

    private readonly struct FormSlotChildren(int left, int right) : IChildren<int>
    {
        public int Count => (left == BinaryTreeForm<int>.Absent ? 0 : 1) + (right == BinaryTreeForm<int>.Absent ? 0 : 1);

        public int Get(int index) => index == 0 && left != BinaryTreeForm<int>.Absent ? left : right;
    }

    private readonly struct CountReduce : IReduceAlgebra<int, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, int node, int depth) => state + 1;
    }

    private sealed class EqualsWatch
    {
        public int BoxedCalls { get; private set; }

        public void Boxed() => BoxedCalls++;
    }

    private readonly struct ProbeVertex(int index, EqualsWatch watch) : IEquatable<ProbeVertex>
    {
        public int Index => index;

        public bool Equals(ProbeVertex other) => index == other.Index;

        public override bool Equals(object? obj)
        {
            watch.Boxed();
            return obj is ProbeVertex other && Equals(other);
        }

        public override int GetHashCode() => index;
    }

    private readonly struct ProbeVertices(BinaryTreeForm<int> form, EqualsWatch watch) : IDenseVertices<ProbeVertex>
    {
        public int Count => form.Count;

        public ProbeVertex VertexAt(int index) => new(index, watch);

        public int IndexOf(ProbeVertex vertex) => vertex.Index;
    }

    private readonly struct ProbeSuccessors(BinaryTreeForm<int> form, EqualsWatch watch) : ISuccessors<ProbeVertex, ProbeChildren>
    {
        public ProbeChildren Successors(ProbeVertex vertex) =>
            new(new FormSlotChildren(form.LeftSlotOf(vertex.Index), form.RightSlotOf(vertex.Index)), watch);
    }

    private readonly struct ProbeChildren(FormSlotChildren slots, EqualsWatch watch) : IChildren<ProbeVertex>
    {
        public int Count => slots.Count;

        public ProbeVertex Get(int index) => new(slots.Get(index), watch);
    }

    private readonly struct CountProbeReduce : IReduceAlgebra<ProbeVertex, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, ProbeVertex node, int depth) => state + 1;
    }
}
