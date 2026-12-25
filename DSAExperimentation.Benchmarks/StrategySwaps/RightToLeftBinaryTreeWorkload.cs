using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One binary tree in the input form each right-to-left binary tree arm is built from (program S): left and right
// child arrays for the dedicated tree, two positions per vertex for the bounded tree, and position-labelled edges
// for the positional graph and DAG, the arena form itself for the slot-tree arms, and each vertex's label as its
// value. Every form is read from BinaryTreeRepresentationForms' tree of the same shape and size, so the arms hold
// one tree, and every form is made while the workload is built, outside any timed call.
internal sealed class RightToLeftBinaryTreeWorkload
{
    public int[] Left { get; }

    public int[] Right { get; }

    public int Root { get; }

    // The arena form the arrays are read from: the slot-tree arms' representation.
    public BinaryTreeForm<int> Form { get; }

    // Each vertex's label, its value in the form and in linked nodes.
    public int[] Values { get; }

    public int VertexCount => Left.Length;

    // Each vertex's left then right child, -1 where empty: the bounded tree's input.
    public int[] Positions { get; }

    // The left children at position 0 and the right at position 1: the positional graph's input.
    public (int From, int To, int Position)[] Edges { get; }

    private RightToLeftBinaryTreeWorkload(BinaryTreeForm<int> form, int[] left, int[] right)
    {
        Form = form;
        Left = left;
        Right = right;
        Root = form.Root;
        Values = [.. Enumerable.Range(0, left.Length)];
        Positions = [.. Enumerable.Range(0, left.Length).SelectMany(vertex => new[] { left[vertex], right[vertex] })];
        Edges =
        [
            .. Enumerable.Range(0, left.Length)
                .SelectMany(vertex => new[] { (vertex, left[vertex], 0), (vertex, right[vertex], 1) })
                .Where(edge => edge.Item2 >= 0),
        ];
    }

    public static RightToLeftBinaryTreeWorkload Build(BinaryTreeShape shape, int nodeCount)
    {
        var form = BinaryTreeRepresentationForms.Build(shape, nodeCount);
        var left = Enumerable.Range(0, nodeCount).Select(form.LeftSlotOf).ToArray();
        var right = Enumerable.Range(0, nodeCount).Select(form.RightSlotOf).ToArray();

        return new(form, left, right);
    }
}
