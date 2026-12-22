namespace DSAExperimentation.Domain.Mathematics.Categories;

// A nonempty path through a graph: the sequence of vertices from its source to its target. It is the
// morphism type of GraphPathCategory, whose composition concatenates paths when the middle vertices
// agree, and whose identity is the one-vertex path.
/// <summary>A nonempty path of vertices in a graph.</summary>
/// <typeparam name="TVertex">The graph's vertex type.</typeparam>
public readonly struct GraphPath<TVertex>
    where TVertex : notnull
{
    private const string NotComposable = "The after path must begin at the before path's target.";

    private readonly TVertex[] _vertices;

    internal GraphPath(TVertex[] vertices) => _vertices = vertices;

    /// <summary>The path's first vertex.</summary>
    public TVertex Source => _vertices[0];

    /// <summary>The path's last vertex.</summary>
    public TVertex Target => _vertices[^1];

    /// <summary>Gets the vertices of the path in order.</summary>
    public ReadOnlySpan<TVertex> Vertices => _vertices;

    /// <summary>Makes the one-vertex identity path at a vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The path holding only that vertex.</returns>
    public static GraphPath<TVertex> Of(TVertex vertex) => new([vertex]);

    /// <summary>Composes two paths: before runs first, then after.</summary>
    /// <param name="after">The path applied second.</param>
    /// <param name="before">The path applied first.</param>
    /// <returns>The concatenated path.</returns>
    /// <exception cref="ArgumentException">The paths do not meet at a shared vertex.</exception>
    public static GraphPath<TVertex> Compose(GraphPath<TVertex> after, GraphPath<TVertex> before)
    {
        if (!EqualityComparer<TVertex>.Default.Equals(before.Target, after.Source))
        {
            throw new ArgumentException(NotComposable);
        }

        var combined = new TVertex[before._vertices.Length + after._vertices.Length - 1];
        Array.Copy(before._vertices, combined, before._vertices.Length);
        Array.Copy(after._vertices, 1, combined, before._vertices.Length, after._vertices.Length - 1);
        return new(combined);
    }
}
