namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Climbs to the root and rewrites nothing (program S).
/// <summary>Finds the root and leaves the path as it was.</summary>
public readonly struct NoCompression : ICompressionPolicy
{
    /// <inheritdoc/>
    public static int FindRoot(int[] parent, int element)
    {
        var root = element;

        while (parent[root] != root)
        {
            root = parent[root];
        }

        return root;
    }
}
