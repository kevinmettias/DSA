namespace DSAExperimentation.DataStructures.Graphs;

// The graph-tier functional-successor capability (ARCHITECTURE.md §2, §13.5): a partial relation
// that answers each vertex with at most one successor. It is arity rather than topology - a cycle is
// allowed, and so is a path that ends - so it sits beside the other graph contracts at the graph tier
// and is refined where a second promise, such as IParentStep's acyclicity, narrows it.
//
// Termination is the caller's precondition, stated here as a law and not enforced: false means the
// vertex has no successor, and a walk over the relation ends only when TryNext answers false. Nothing
// in this interface requires false ever to be reached; a caller that needs termination asks for an
// acyclic refinement such as IParentStep.
/// <summary>Says, for any vertex of a partial functional relation, which vertex is its successor.</summary>
/// <typeparam name="TVertex">A vertex of the relation.</typeparam>
public interface ITrySuccessor<TVertex>
    where TVertex : notnull
{
    /// <summary>Finds a vertex's successor.</summary>
    /// <param name="vertex">A vertex of the relation.</param>
    /// <param name="next">The vertex's successor when it has one; unspecified when it has none.</param>
    /// <returns>True when the vertex has a successor, false at the end of the relation.</returns>
    bool TryNext(TVertex vertex, out TVertex next);
}
