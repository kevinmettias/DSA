namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// What a dedicated tree's nodes are, for the code that links them together: how a new one is made, and what each keeps about
// the subtree below it. A tree that keeps nothing refreshes nothing, and a tree that keeps a size states it here once
// instead of in every step that moves a link.
/// <summary>How a dedicated search tree makes a node and what it keeps up to date in one.</summary>
/// <typeparam name="TNode">The node class.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
internal interface ISearchNodeKind<TNode, TValue>
    where TNode : class
{
    /// <summary>Makes a node with no children.</summary>
    /// <param name="value">The value it holds.</param>
    /// <returns>The node.</returns>
    static abstract TNode Leaf(TValue value);

    /// <summary>Recomputes what a node keeps about its subtree from its children, which must be up to date.</summary>
    /// <param name="node">The node whose children just changed.</param>
    static abstract void Refresh(TNode node);
}
