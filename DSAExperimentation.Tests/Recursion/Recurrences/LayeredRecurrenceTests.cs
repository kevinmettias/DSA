using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

using Children = ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>;
using Successors = SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>;

// One fold, and every way the library has of working it out: over any graph, over one without cycles, over a tree, and as a
// recurrence, the general one and the one written out for two places. The recurrences are also mixed, with one for the top
// vertex, another for its children and a third for all that is below. The algebra writes the whole tree down in order, so
// that a child left out, taken twice or in the wrong place shows.
public sealed class LayeredRecurrenceTests
{
    private const int Vertices = 5;

    [Fact]
    public void AFold_WorkedOutInAnyWay_GivesTheSame()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var expected = TreeFold.Fold<Successors, BinaryTreeNode<int>, Children, Written, string>(default, root, default);

            Assert.Equal(expected, DagFold.Fold<Successors, BinaryTreeNode<int>, Children, Written, string>(default, root, default));
            Assert.True(CheckedFold.TryFold<Successors, BinaryTreeNode<int>, Children, Written, string>(default, root, default, out var overAGraph));
            Assert.Equal(expected, overAGraph);

            foreach (var (top, middle, below) in from top in Recursions() from middle in Recursions() from below in Recursions() select (top, middle, below))
            {
                var mixed = new LayeredRecurrence<BinaryTreeNode<int>, string>(top, new LayeredRecurrence<BinaryTreeNode<int>, string>(middle, below));

                Assert.Equal(expected, mixed.Replay(root, mixed));
            }
        }
    }

    // The layer hands its own second recursion down, whatever it is given itself.
    [Fact]
    public void Replay_AsksTheTopOnce_AndTheSecondForTheRest()
    {
        var root = new BinaryTreeNode<int>(1) { Left = new BinaryTreeNode<int>(2) { Right = new BinaryTreeNode<int>(3) }, Right = new BinaryTreeNode<int>(4) };
        var (top, below) = (new Counted(General()), new Counted(TwoSlots()));
        var layered = new LayeredRecurrence<BinaryTreeNode<int>, string>(top, below);

        layered.Replay(root, top);

        Assert.Equal((1, 3), (top.Asked, below.Asked));
    }

    private static IRecurrence<BinaryTreeNode<int>, string>[] Recursions() => [General(), TwoSlots(), Remembering(General()), Remembering(TwoSlots())];

    private static FoldRecurrence<Successors, BinaryTreeNode<int>, Children, Written, string> General() => new(default, default);

    private static TwoSlotFoldRecurrence<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, Written, string> TwoSlots() => new(default, default);

    private static MemoizedRecurrence<BinaryTreeNode<int>, string, HashVertexMap<BinaryTreeNode<int>, string>> Remembering(IRecurrence<BinaryTreeNode<int>, string> recurrence) =>
        new(new(), recurrence);

    private readonly struct Written : IFoldAlgebra<BinaryTreeNode<int>, string>
    {
        public string Empty => ".";

        public string Combine(BinaryTreeNode<int> node, ReadOnlySpan<string> children) => $"({node.Value}{string.Concat(children.ToArray())})";
    }

    private sealed class Counted(IRecurrence<BinaryTreeNode<int>, string> recurrence) : IRecurrence<BinaryTreeNode<int>, string>
    {
        public int Asked { get; private set; }

        public string Replay(BinaryTreeNode<int> state, IRecurrence<BinaryTreeNode<int>, string> rest)
        {
            Asked++;
            return recurrence.Replay(state, rest);
        }
    }
}
