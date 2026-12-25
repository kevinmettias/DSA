namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// The one rule a parent array must keep to be a rooted tree, shared by ParentArrayTree.Build and
// ParentArraySuccessors so the built tree and the tree-tier witness cannot disagree: one negative root,
// every non-root id in range, and every parent chain reaching the root. The reachability pass is linear,
// marking each node once as it reaches the root and memoizing nodes already proved.
internal enum ParentArrayFault
{
    None,
    NoRoot,
    SecondRoot,
    OutOfRange,
    Unreachable,
}

internal static class ParentArrayValidation
{
    private const byte Unvisited = 0;
    private const byte OnPath = 1;
    private const byte ReachesRoot = 2;

    internal static (ParentArrayFault Fault, int Root) Check(IReadOnlyList<int> parent)
    {
        var root = -1;

        for (var index = 0; index < parent.Count; index++)
        {
            var entry = parent[index];

            if (entry < 0)
            {
                if (root >= 0)
                {
                    return (ParentArrayFault.SecondRoot, root);
                }

                root = index;
            }
            else if (entry >= parent.Count)
            {
                return (ParentArrayFault.OutOfRange, root);
            }
        }

        if (root < 0)
        {
            return (ParentArrayFault.NoRoot, root);
        }

        var state = new byte[parent.Count];

        for (var start = 0; start < parent.Count; start++)
        {
            if (state[start] == ReachesRoot)
            {
                continue;
            }

            var path = new List<int>();
            var current = start;

            while (state[current] == Unvisited)
            {
                state[current] = OnPath;
                path.Add(current);

                if (current == root)
                {
                    break;
                }

                current = parent[current];
            }

            if (current != root && state[current] == OnPath)
            {
                return (ParentArrayFault.Unreachable, root);
            }

            foreach (var node in path)
            {
                state[node] = ReachesRoot;
            }
        }

        return (ParentArrayFault.None, root);
    }
}
