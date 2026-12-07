namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The vertex type's own equality as an identity witness: EqualityComparer<TVertex>.Default, so a record's
// structurally equal values are one vertex. It is what the one-argument hashed storage already keeps,
// named so a caller can say so in a type.
/// <summary>Vertices are the same when the vertex type's own equality says so.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
public readonly struct StructuralIdentity<TVertex> : IVertexIdentity<TVertex>
    where TVertex : notnull
{
    /// <inheritdoc/>
    public static bool Same(TVertex left, TVertex right) => EqualityComparer<TVertex>.Default.Equals(left, right);

    /// <inheritdoc/>
    public static int HashOf(TVertex vertex) => EqualityComparer<TVertex>.Default.GetHashCode(vertex);
}
