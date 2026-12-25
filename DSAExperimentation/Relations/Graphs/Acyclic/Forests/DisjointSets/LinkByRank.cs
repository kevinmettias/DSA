namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// The shorter tree by rank goes under the taller; a tie raises the survivor's rank (program S).
/// <summary>Links the root of lower rank under the other, raising the rank on a tie.</summary>
public readonly struct LinkByRank : ILinkingPolicy
{
    /// <inheritdoc/>
    public static int InitialWeight => 0;

    /// <inheritdoc/>
    public static void Link(int[] parent, int[] weight, int first, int second)
    {
        if (weight[first] < weight[second])
        {
            parent[first] = second;
            return;
        }

        parent[second] = first;

        if (weight[first] == weight[second])
        {
            weight[first]++;
        }
    }
}
