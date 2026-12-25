namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Climbs in one pass, pointing each element it passes at its grandparent (program S).
/// <summary>Finds the root in one pass, pointing each visited element at its grandparent.</summary>
public readonly struct PathHalving : ICompressionPolicy
{
    /// <inheritdoc/>
    public static int FindRoot(int[] parent, int element)
    {
        var current = element;

        while (parent[current] != current)
        {
            parent[current] = parent[parent[current]];
            current = parent[current];
        }

        return current;
    }
}
