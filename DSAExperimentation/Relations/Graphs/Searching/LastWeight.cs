namespace DSAExperimentation.Relations.Graphs.Searching;

// What it costs to join a vertex to a tree is the edge that joins it, however far the tree has grown.
/// <summary>A way worth its last weight alone.</summary>
/// <typeparam name="TWeight">The weight type.</typeparam>
public readonly struct LastWeight<TWeight> : IWayExtension<TWeight, TWeight>
{
    /// <inheritdoc/>
    public bool TryExtend(TWeight way, TWeight edge, out TWeight longer)
    {
        longer = edge;
        return true;
    }
}
