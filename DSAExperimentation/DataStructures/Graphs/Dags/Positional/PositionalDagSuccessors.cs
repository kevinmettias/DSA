using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Positional;

// A positional DAG as DAG successors, its children in the order an injected policy gives (program S). The
// declaration is the specialization: every read is the graph's, through PositionalGraphSuccessors, and what
// changes is the tier stated, which the DAG's construction check earned - so a DAG-tier engine may skip the
// recursion-stack check an engine over the graph witness keeps.
// Realization (ARCHITECTURE.md §21.7): validated through the wrapped PositionalDag's construction check,
// which lasts because the graph exposes no mutation; this adapter adds no check of its own.
/// <summary>A positional DAG's successors, its children ordered by a policy.</summary>
/// <typeparam name="TOrder">The order the children are enumerated in.</typeparam>
/// <typeparam name="TOrdered">The ordered children view.</typeparam>
/// <param name="dag">The DAG.</param>
public readonly struct PositionalDagSuccessors<TOrder, TOrdered>(PositionalDag dag) : IDagSuccessors<int, TOrdered>
    where TOrder : IChildOrder<int, PositionalChildren, TOrdered>
    where TOrdered : struct, IChildren<int>
{
    private readonly PositionalGraphSuccessors<TOrder, TOrdered> _graph = new(dag.Graph);

    /// <inheritdoc/>
    public TOrdered Successors(int vertex) => _graph.Successors(vertex);
}
