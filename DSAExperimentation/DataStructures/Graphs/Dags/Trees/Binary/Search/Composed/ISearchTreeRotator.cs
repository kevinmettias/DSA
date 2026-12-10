namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;

// What a balance policy may ask of the composed tree's engine (program S, R6): a rotation, and the refresh of
// one node. The policy decides when to rotate; the rotation itself stays the engine's, which rewires through
// BinaryTreeRotations and refreshes the two nodes it rewired - balance word and summary, the demoted node before
// the promoted one - so P2.43's discipline is kept in one place rather than restated by every policy.
/// <summary>The rotations and the refresh the composed search tree lends its balance policy.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TSummary">The summary the augmentation keeps of each subtree.</typeparam>
public interface ISearchTreeRotator<TValue, TSummary>
{
    /// <summary>Rotates a subtree left and refreshes the two nodes rewired.</summary>
    /// <param name="root">The subtree's root, which must have a right child.</param>
    /// <returns>The node that is now the subtree's root.</returns>
    SearchTreeNode<TValue, TSummary> RotateLeft(SearchTreeNode<TValue, TSummary> root);

    /// <summary>Rotates a subtree right and refreshes the two nodes rewired.</summary>
    /// <param name="root">The subtree's root, which must have a left child.</param>
    /// <returns>The node that is now the subtree's root.</returns>
    SearchTreeNode<TValue, TSummary> RotateRight(SearchTreeNode<TValue, TSummary> root);

    /// <summary>Recomputes a node's balance word and summary from its children, which must be current.</summary>
    /// <param name="node">The node whose children or value just changed.</param>
    void Refresh(SearchTreeNode<TValue, TSummary> node);
}
