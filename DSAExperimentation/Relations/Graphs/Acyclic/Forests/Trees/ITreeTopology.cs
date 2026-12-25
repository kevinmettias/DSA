namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// A refinement of IDagTopology, not a restatement: implementing this additionally
// promises unique ancestry (no sharing) on top of the acyclicity IDagTopology
// already promises - exactly what lets the tree-only walkers (DepthFirstWalk,
// RecursiveFoldEvaluation, etc.) skip the visited-tracking/memoization that
// IDagTopology/IGraphTopology-based algorithms need, and stay zero-cost. Any
// ITreeTopology is automatically usable wherever an IDagTopology or IGraphTopology
// is expected; never the reverse. A witness's comment says which realization of the
// promise it has (ARCHITECTURE.md §21.7): construction-preserved, validated, or the
// caller's precondition.
/// <summary>
/// A DAG topology that also promises unique ancestry, so no node is reachable along two different paths.
/// </summary>
public interface ITreeTopology<TNode, TChildren> : IDagTopology<TNode, TChildren>
    where TNode : class
    where TChildren : struct, IChildren<TNode>
{
}
