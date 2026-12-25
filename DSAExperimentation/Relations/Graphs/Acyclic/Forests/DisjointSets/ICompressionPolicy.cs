namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// How a union-find forest's find rewrites the path it climbs (program S): the second dimension that changes
// cost and never an answer. Full compression points every element on the path at the root, halving points each
// at its grandparent in one pass, and none leaves the path as it was.
/// <summary>A union-find forest's rule for finding a root and rewriting the path to it.</summary>
public interface ICompressionPolicy
{
    /// <summary>The root of an element's tree, after rewriting the path to it as the policy says.</summary>
    /// <param name="parent">Each element's parent; a root is its own.</param>
    /// <param name="element">The element.</param>
    /// <returns>The root.</returns>
    static abstract int FindRoot(int[] parent, int element);
}
