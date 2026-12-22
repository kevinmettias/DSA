using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Categories;

// The graph-to-category bridge: a graph given by an ISuccessors witness is read as a category whose
// objects are vertices and whose morphisms are nonempty paths, with vertex concatenation as
// composition and the one-vertex path as identity. The witness is filed here, not in
// DataStructures/Graphs, and ICategory is not an ISuccessors; the bridge sits over the graph contract
// and never rewires it.
/// <summary>A graph's path category: vertices are objects and nonempty paths are morphisms.</summary>
/// <typeparam name="TVertex">The graph's vertex type.</typeparam>
/// <typeparam name="TSuccessors">The graph's successor witness.</typeparam>
/// <typeparam name="TChildren">The graph's children view.</typeparam>
public readonly struct GraphPathCategory<TVertex, TSuccessors, TChildren>
    : ICategory<TVertex, GraphPath<TVertex>>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    /// <inheritdoc/>
    public static TVertex Source(GraphPath<TVertex> morphism) => morphism.Source;

    /// <inheritdoc/>
    public static TVertex Target(GraphPath<TVertex> morphism) => morphism.Target;

    /// <inheritdoc/>
    public static GraphPath<TVertex> Identity(TVertex value) => GraphPath<TVertex>.Of(value);

    /// <inheritdoc/>
    public static GraphPath<TVertex> Compose(GraphPath<TVertex> after, GraphPath<TVertex> before) =>
        GraphPath<TVertex>.Compose(after, before);

    /// <summary>Reads one successor edge of a graph as a two-vertex path morphism.</summary>
    /// <param name="source">The vertex whose outgoing edge is read.</param>
    /// <param name="successors">The graph's successor witness.</param>
    /// <param name="index">Which successor to take.</param>
    /// <returns>The path from <paramref name="source"/> to that successor.</returns>
    public static GraphPath<TVertex> Edge(TVertex source, TSuccessors successors, int index) =>
        new([source, successors.Successors(source).Get(index)]);
}
