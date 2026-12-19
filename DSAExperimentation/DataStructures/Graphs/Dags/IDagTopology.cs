namespace DSAExperimentation.DataStructures.Graphs.Dags;

// A refinement of IGraphTopology, weaker than ITreeTopology: promises acyclicity
// but not unique ancestry - shared descendants are expected and fine, cycles are
// not. This is exactly what a fold needs and exactly what bare IGraphTopology
// doesn't promise, which is why CheckedFold has to accept any IGraphTopology and
// defend itself at runtime. DagFold is the payoff: constrained on this tier, it can
// skip that defense entirely. A witness's comment says which realization of the
// promise it has (ARCHITECTURE.md §21.7): construction-preserved, validated, or the
// caller's precondition.
/// <summary>
/// A graph topology that also promises no cycles, though a node may still be reached along several paths.
/// </summary>
public interface IDagTopology<TNode, TChildren> : IGraphTopology<TNode, TChildren>
    where TNode : class
    where TChildren : struct, IChildren<TNode>
{
}
