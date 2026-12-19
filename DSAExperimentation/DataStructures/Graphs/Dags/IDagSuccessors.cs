namespace DSAExperimentation.DataStructures.Graphs.Dags;

// The instance-member restatement of IDagTopology's promise: acyclicity, with shared
// descendants still allowed. It adds no member over ISuccessors, the way IDagTopology
// adds none over IGraphTopology - only the promise changes, and a fold constrained on
// this tier may skip the recursion-stack check an untrusted topology needs. A witness's
// comment says which realization of the promise it has (ARCHITECTURE.md §21.7):
// construction-preserved, validated, or the caller's precondition.
/// <summary>
/// A successor topology that also promises no cycles, though a vertex may still be reached along several paths.
/// </summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's adjacent vertices.</typeparam>
public interface IDagSuccessors<TVertex, TChildren> : ISuccessors<TVertex, TChildren>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
{
}
