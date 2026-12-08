namespace DSAExperimentation.DataStructures.Graphs.Positional;

// A positional graph as graph successors, its children in the order an injected policy gives (program S). It
// declares the graph tier only: the graph promises no topology, so an engine constrained on this witness keeps
// every check an untrusted topology needs.
/// <summary>A positional graph's successors, its children ordered by a policy.</summary>
/// <typeparam name="TOrder">The order the children are enumerated in.</typeparam>
/// <typeparam name="TOrdered">The ordered children view.</typeparam>
/// <param name="graph">The graph.</param>
public readonly struct PositionalGraphSuccessors<TOrder, TOrdered>(PositionalGraph graph) : ISuccessors<int, TOrdered>
    where TOrder : IChildOrder<int, PositionalChildren, TOrdered>
    where TOrdered : struct, IChildren<int>
{
    /// <inheritdoc/>
    public TOrdered Successors(int vertex) => TOrder.Apply(new PositionalChildren(graph, vertex));
}
