namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// The second root goes under the first, whatever either tree holds (program S): the linking that keeps no weight
// and so bounds nothing - a chain of unions builds a path.
/// <summary>Links the second root under the first, keeping no weight.</summary>
public readonly struct LinkNaively : ILinkingPolicy
{
    /// <inheritdoc/>
    public static int InitialWeight => 0;

    /// <inheritdoc/>
    public static void Link(int[] parent, int[] weight, int first, int second) => parent[second] = first;
}
