namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The one thing that rank and selection ask of a node besides its value and its children. A dedicated tree reads a size it
// keeps in the node, and the composed one reads its augmentation's summary.
/// <summary>How many values a subtree holds.</summary>
/// <typeparam name="TNode">The node class.</typeparam>
internal interface ISubtreeCount<TNode>
    where TNode : class
{
    /// <summary>Counts the values of a subtree without walking it.</summary>
    /// <param name="subtree">The subtree's root, or null for an empty one.</param>
    /// <returns>The number of values; 0 for an empty subtree.</returns>
    static abstract int CountOf(TNode? subtree);
}
