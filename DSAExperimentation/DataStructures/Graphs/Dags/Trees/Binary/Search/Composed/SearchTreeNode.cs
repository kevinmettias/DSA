namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;

// The composed search tree's one node layout (program S, R6): the value, the two links the shared rotations
// rewire, one balance word and the subtree's summary. The word is the balance policy's to interpret - a height
// for AVL, a priority for the treap, nothing for the unbalanced tree - so every policy the composition admits
// keeps its state in 32 bits; the summary is the augmentation's. Layout is not a dimension here: pooled or
// index-linked nodes would be a later arm, not a parameter of this one.
/// <summary>A node of the composed search tree: a value, two links, a balance word and a subtree summary.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TSummary">The summary the augmentation keeps of each subtree.</typeparam>
/// <param name="value">The value the node holds.</param>
/// <param name="balance">The balance word the policy gave the new leaf.</param>
/// <param name="summary">The leaf's summary, the value's own, which is what a refresh computes for a node with no children.</param>
public sealed class SearchTreeNode<TValue, TSummary>(TValue value, int balance, TSummary summary)
    : IBinaryChildLinks<SearchTreeNode<TValue, TSummary>>
{
    /// <summary>Gets the value the node holds; a removal that splices a successor into the node replaces it.</summary>
    public TValue Value { get; internal set; } = value;

    /// <summary>Gets or sets the balance word, read and written only by the tree's balance policy.</summary>
    public int Balance { get; set; } = balance;

    /// <summary>Gets the summary of the subtree rooted here, kept by the tree's rotator.</summary>
    public TSummary Summary { get; internal set; } = summary;

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary>? Left { get; set; }

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary>? Right { get; set; }
}
