namespace DSAExperimentation.DataStructures.Capabilities.Matching;

/// <summary>A bipartite maximum-matching strategy over left and right vertices.</summary>
public interface IMatching
{
    /// <summary>Finds a maximum bipartite matching.</summary>
    /// <param name="leftCount">The number of left vertices.</param>
    /// <param name="rightCount">The number of right vertices.</param>
    /// <param name="edges">The possible bipartite edges (left, right).</param>
    /// <returns>For each left vertex its matched right vertex, or -1.</returns>
    int[] MaximumMatching(int leftCount, int rightCount, IReadOnlyList<(int Left, int Right)> edges);
}
