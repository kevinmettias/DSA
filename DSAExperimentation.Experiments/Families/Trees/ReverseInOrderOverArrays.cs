namespace DSAExperimentation.Experiments.Families.Trees;

// The problem-minimal reverse in-order (program S, rung 7): written straight against two child arrays, with no
// contract and no slots - what an interview answer writes. It runs the same explicit stack down each right spine
// as RightToLeftBinaryTreeViews.ReverseInOrder, so what differs from the arms is the machinery around the walk,
// not the walk.
internal static class ReverseInOrderOverArrays
{
    // Right subtree, vertex, left subtree, from an explicit stack.
    public static List<int> Of(int[] left, int[] right, int root)
    {
        var order = new List<int>();
        var pending = new Stack<int>();
        PushRightSpine(right, root, pending);

        while (pending.TryPop(out var vertex))
        {
            order.Add(vertex);

            if (left[vertex] >= 0)
            {
                PushRightSpine(right, left[vertex], pending);
            }
        }

        return order;
    }

    private static void PushRightSpine(int[] right, int vertex, Stack<int> pending)
    {
        for (var next = vertex; next >= 0; next = right[next])
        {
            pending.Push(next);
        }
    }
}
