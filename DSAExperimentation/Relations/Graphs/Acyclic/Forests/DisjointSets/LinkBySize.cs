namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// The smaller set goes under the larger, and the survivor's size becomes the sum (program S).
/// <summary>Links the root of the smaller set under the other.</summary>
public readonly struct LinkBySize : ILinkingPolicy
{
    /// <inheritdoc/>
    public static int InitialWeight => 1;

    /// <inheritdoc/>
    public static void Link(int[] parent, int[] weight, int first, int second)
    {
        if (weight[first] < weight[second])
        {
            parent[first] = second;
            weight[second] += weight[first];
            return;
        }

        parent[second] = first;
        weight[first] += weight[second];
    }
}
