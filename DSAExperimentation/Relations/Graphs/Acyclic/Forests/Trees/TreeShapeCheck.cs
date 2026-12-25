namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// The one check every right-to-left binary tree arm makes when it is built (program S): that its edges form a
// rooted tree over vertices 0 to count - 1 - every vertex the child of at most one edge, exactly one vertex the
// child of none, and every vertex reachable from it, which rules out cycles. It is a precondition of the
// contract, shared so that no arm's measured cost includes a validation the others skip - with one deliberate
// difference: the DAG-derived arm calls RootOfAcyclic, which skips the reachability walk because its DAG proved
// acyclicity when it was made. The cost moved upstream to the DAG's construction rather than disappearing, and a
// construction benchmark charges it there.
internal static class TreeShapeCheck
{
    private const string OutOfRangeMessage = "Every edge must join two vertices of the tree.";
    private const string TwoParentsMessage = "A vertex may be the child of one edge only; this one is reached twice.";
    private const string RootCountMessage = "A tree needs exactly one vertex no edge reaches, its root.";
    private const string UnreachableMessage = "Every vertex must be reached from the root; a cycle never is.";

    // The tree's root, or a refusal naming the first law the edges break.
    internal static int RootOf(int count, IReadOnlyList<(int Parent, int Child)> edges)
    {
        var root = SingleRootOf(count, edges);
        RequireReachable(count, edges, root);

        return root;
    }

    private static void RequireReachable(int count, IReadOnlyList<(int Parent, int Child)> edges, int root)
    {
        // Every vertex has at most one parent, so the walk from the root meets none twice; a vertex on a
        // cycle the root does not reach is simply never counted.
        var childrenOf = edges.ToLookup(edge => edge.Parent, edge => edge.Child);
        var pending = new Stack<int>([root]);
        var seen = 0;

        while (pending.TryPop(out var vertex))
        {
            seen++;

            foreach (var child in childrenOf[vertex])
            {
                pending.Push(child);
            }
        }

        if (seen != count)
        {
            throw new ArgumentException(UnreachableMessage, nameof(edges));
        }
    }

    // The root of edges the caller knows to be acyclic, with no reachability walk: following parents from any
    // vertex cannot repeat a vertex, so it ends at a parentless one, the single root, which therefore reaches
    // every vertex. The caller vouches for the acyclicity; a cycle the root does not reach is not refused here.
    internal static int RootOfAcyclic(int count, IReadOnlyList<(int Parent, int Child)> edges) => SingleRootOf(count, edges);

    // The one vertex no edge reaches, after refusing an edge outside the vertices or a vertex reached twice.
    private static int SingleRootOf(int count, IReadOnlyList<(int Parent, int Child)> edges)
        => RootOfParents(count, new ArrayParents(ParentsOf(count, edges, nameof(edges))), nameof(edges));

    // The one vertex a parent step answers for with no parent. Program Y's proof A asks for this step alone, over
    // a structure that already knows each vertex's parent, so that a rooted tree adds the single root and looks
    // for single parentage no second time. It takes the parent step and not any one structure: a forest is what
    // it needs, and a test can hand it a counting one to show it asks each vertex once and reads no edge.
    internal static int RootOfParents<TParents>(int count, TParents parents, string parameterName)
        where TParents : IParentStep<int>
    {
        var root = -1;

        for (var vertex = 0; vertex < count; vertex++)
        {
            if (parents.TryNext(vertex, out _))
            {
                continue;
            }

            if (root >= 0)
            {
                throw new ArgumentException(RootCountMessage, parameterName);
            }

            root = vertex;
        }

        if (root < 0)
        {
            throw new ArgumentException(RootCountMessage, parameterName);
        }

        return root;
    }

    // The parent step of an array of parents, -1 for a root, so that the root finder above reads the array
    // without holding it and cannot write to it.
    private readonly struct ArrayParents(int[] parentOf) : IParentStep<int>
    {
        public bool TryNext(int vertex, out int next)
        {
            next = parentOf[vertex];

            return next >= 0;
        }
    }

    // Each vertex's parent, -1 where no edge reaches it. Finding them is what checks single parentage, which is
    // the one condition PositionalForest adds, so proof A's chain calls this and nothing else for it.
    internal static int[] ParentsOf(int count, IReadOnlyList<(int Parent, int Child)> edges, string parameterName)
    {
        var parentOf = Enumerable.Repeat(-1, count).ToArray();

        foreach (var (parent, child) in edges)
        {
            if ((uint)parent >= (uint)count || (uint)child >= (uint)count)
            {
                throw new ArgumentException(OutOfRangeMessage, parameterName);
            }

            if (parentOf[child] >= 0)
            {
                throw new ArgumentException(TwoParentsMessage, parameterName);
            }

            parentOf[child] = parent;
        }

        return parentOf;
    }
}
