namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// Two child positions per vertex: position 0 the left child, position 1 the right, as a binary tree's slots.
/// <summary>The arity of a binary tree: two child positions per vertex.</summary>
public readonly struct BinaryArity : IArity
{
    /// <inheritdoc/>
    public static int Degree => 2;
}
