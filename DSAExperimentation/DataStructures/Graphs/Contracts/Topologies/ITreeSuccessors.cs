using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// The instance-member restatement of ITreeTopology's promise: acyclicity and unique
// ancestry. What lets a tree-only walk skip the visited set, and a tree fold skip the
// memo, once the topology arrives as a value rather than a type.
/// <summary>
/// A successor topology that also promises unique ancestry, so no vertex is reachable along two different paths.
/// </summary>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's adjacent vertices.</typeparam>
public interface ITreeSuccessors<TVertex, TChildren> : IDagSuccessors<TVertex, TChildren>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
{
}
