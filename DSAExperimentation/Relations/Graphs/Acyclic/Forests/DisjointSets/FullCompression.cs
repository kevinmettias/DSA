namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Climbs to the root, then points every element on the path straight at it (program S).
/// <summary>Finds the root in two passes, pointing every element on the path at it.</summary>
public readonly struct FullCompression : ICompressionPolicy
{
    /// <inheritdoc/>
    public static int FindRoot(int[] parent, int element)
    {
        var root = element;

        while (parent[root] != root)
        {
            root = parent[root];
        }

        for (var next = element; parent[next] != root;)
        {
            var above = parent[next];
            parent[next] = root;
            next = above;
        }

        return root;
    }
}
