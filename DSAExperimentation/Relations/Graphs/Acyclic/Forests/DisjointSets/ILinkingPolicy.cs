namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

// How a union-find forest joins two roots (program S): the dimension that bounds tree height without changing a
// single answer. Rank and size both keep a tree's height at most floor(log2 n) without compression; naive linking
// promises nothing, and a chain of unions builds a path. Each policy names the weight it keeps per root.
/// <summary>A union-find forest's rule for joining two roots.</summary>
public interface ILinkingPolicy
{
    /// <summary>The weight each element starts with as its own root.</summary>
    static abstract int InitialWeight { get; }

    /// <summary>Joins two distinct roots, updating the parent array and the surviving root's weight.</summary>
    /// <param name="parent">Each element's parent; a root is its own.</param>
    /// <param name="weight">Each root's weight under this policy.</param>
    /// <param name="first">One root.</param>
    /// <param name="second">The other root.</param>
    static abstract void Link(int[] parent, int[] weight, int first, int second);
}
