namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// Lowest common ancestors as a substitution boundary (program S): a rooted tree's nodes are the dense ids 0 to
// Count - 1, and a query names the deepest node whose subtree, itself included, holds both of two nodes.
// PreOrderLowestCommonAncestor answered it alone, hard-wired to a segment tree over a pre-order tour; under the
// contract the tour's range minimum can be any structure, and jump pointers and the plain climb stand beside it.
//
// Laws: Find is symmetric; Find(a, a) is a; Find(a, b) is an ancestor of both, itself included, and no child of it is.
/// <summary>Lowest-common-ancestor queries over a rooted tree whose nodes are dense ids.</summary>
public interface ILowestCommonAncestors
{
    /// <summary>The number of nodes in the tree.</summary>
    int Count { get; }

    /// <summary>Finds the deepest node whose subtree, itself included, holds both of two nodes.</summary>
    /// <param name="first">The id of one node.</param>
    /// <param name="second">The id of the other node, which may be <paramref name="first"/> itself.</param>
    /// <returns>The id of their lowest common ancestor, the same whichever order the two ids come in.</returns>
    int Find(int first, int second);
}
