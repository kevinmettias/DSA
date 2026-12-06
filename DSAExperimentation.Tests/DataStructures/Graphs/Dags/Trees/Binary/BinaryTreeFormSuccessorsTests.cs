using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The four derivations of one form answer the same tree (§21.6 phase 3): the graph, DAG and tree
// witnesses over the form's slots, and the dedicated tree the form builds, read through its
// BinaryTreeSlots and SlotTreeSuccessors. Walked in lockstep from the roots, each node pair holds the
// same value and the same slots, and every witness returns the same children in the same order.
// The DAG and tree witnesses join P2.5's suites in their own test classes, at the tier each declares.
public sealed partial class BinaryTreeFormSuccessorsTests
{
    [Fact]
    public void Successors_FourDerivations_AnswerTheSameTree()
    {
        var form = TestBinaryTreeForms.Sample();
        var dedicated = new SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>(default);
        var pending = new Queue<(int FormNode, BinaryTreeNode<int> Node)>();
        pending.Enqueue((form.Root, form.ToBinaryTreeNode()));
        var values = new List<int>();

        while (pending.Count > 0)
        {
            var (formNode, node) = pending.Dequeue();
            values.Add(node.Value);
            Assert.Equal(form.ValueAt(formNode), node.Value);
            AssertSameSlots(form, formNode, node);

            var graph = ChildrenOf(new BinaryTreeFormSuccessors<int>(form), formNode);
            var expected = dedicated.Successors(node);

            Assert.Equal(graph, ChildrenOf(new BinaryTreeFormDagSuccessors<int>(form), formNode));
            Assert.Equal(graph, ChildrenOf(new BinaryTreeFormTreeSuccessors<int>(form), formNode));
            Assert.Equal(expected.Count, graph.Length);

            for (var position = 0; position < graph.Length; position++)
            {
                Assert.Equal(form.ValueAt(graph[position]), expected.Get(position).Value);
                pending.Enqueue((graph[position], expected.Get(position)));
            }
        }

        Assert.Equal(form.Count, values.Count);
        Assert.Equal(Enumerable.Range(0, form.Count).Select(form.ValueAt).Order(), values.Order());
    }

    // Presence at each slot, and the child a present slot holds - the dedicated node's value against
    // the value at the form's index - so a right-only child must be the right child in both.
    private static void AssertSameSlots(BinaryTreeForm<int> form, int formNode, BinaryTreeNode<int> node)
    {
        var formSlots = new BinaryTreeFormSlots<int>(form, formNode);
        var nodeSlots = new BinaryTreeSlots<int>(node);

        for (var slot = 0; slot < 2; slot++)
        {
            Assert.Equal(nodeSlots.HasChildIn(slot), formSlots.HasChildIn(slot));

            if (formSlots.HasChildIn(slot))
            {
                Assert.Equal(form.ValueAt(formSlots.ChildIn(slot)), nodeSlots.ChildIn(slot)?.Value);
            }
        }
    }

    private static int[] ChildrenOf<TSuccessors>(TSuccessors successors, int vertex)
        where TSuccessors : struct, ISuccessors<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>
    {
        var children = successors.Successors(vertex);
        var result = new int[children.Count];

        for (var position = 0; position < result.Length; position++)
        {
            result[position] = children.Get(position);
        }

        return result;
    }
}
