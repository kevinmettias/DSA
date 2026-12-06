using DSAExperimentation.DataStructures.Associative.Alphabets;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;

// HammingDistances fixed to the value representation instead of HammingNode: the same breadth-first
// answers through BreadthFirstDistances' universe overloads, so the walk keeps no node per string and
// its visited set is DenseVertexSet's bool array keyed by a string's own rank. From and To are the
// graph-following arm over HammingSuccessors; MutationDistance is the generated-mutation arm over
// HammingMutationSuccessors, with the allowed values plus the start as its universe.
/// <summary>Breadth-first distances over a Hamming graph's values, with no node per string.</summary>
public static class HammingValueDistances
{
    /// <summary>Counts the fewest one-character steps from a root value to every value it can reach.</summary>
    /// <param name="successors">The graph's value-vertex adjacency.</param>
    /// <param name="vertices">The value universe the walk's guard is keyed by.</param>
    /// <param name="root">The value every distance is measured from, which must be a vertex of the universe.</param>
    /// <returns>
    /// Each reachable value, the root itself at 0, mapped to its step count; values in other components
    /// are absent.
    /// </returns>
    public static Dictionary<string, int> From(HammingSuccessors successors, HammingVertices vertices, string root) =>
        BreadthFirstDistances.From<HammingSuccessors, HammingVertices, string, ListChildren<string>>(
            successors, vertices, root);

    /// <summary>Counts the fewest single-letter mutations from a root value to one target.</summary>
    /// <param name="successors">The graph's value-vertex adjacency.</param>
    /// <param name="vertices">The value universe the walk's guard is keyed by.</param>
    /// <param name="root">The value the mutations start from, which must be a vertex of the universe.</param>
    /// <param name="target">The value whose distance is wanted, compared by its own equality.</param>
    /// <returns>The fewest mutations from <paramref name="root"/> to <paramref name="target"/>, or null when no chain joins them.</returns>
    public static int? To(HammingSuccessors successors, HammingVertices vertices, string root, string target) =>
        BreadthFirstDistances.To<HammingSuccessors, HammingVertices, string, ListChildren<string>>(
            successors, vertices, root, target);

    // HammingSearch.MutationDistance's answer through the same engine: the universe ranks every allowed
    // value and the start, because DenseVertexSet indexes by rank and the start need not be allowed.
    /// <summary>
    /// Finds the fewest one-character mutations that turn a start value into a target through allowed values.
    /// </summary>
    /// <typeparam name="TAlphabet">The letters a mutation may write.</typeparam>
    /// <param name="successors">The mutations of a value that stay inside the allowed set.</param>
    /// <param name="vertices">The universe over the allowed values plus the start.</param>
    /// <param name="start">The value the mutations start from, which must be a vertex of the universe.</param>
    /// <param name="target">The value to reach.</param>
    /// <returns>The mutation count of a shortest path, 0 when start is the target, or null when none exists.</returns>
    public static int? MutationDistance<TAlphabet>(
        HammingMutationSuccessors<TAlphabet> successors, HammingVertices vertices, MutationStart start, MutationTarget target)
        where TAlphabet : struct, IAlphabet
        => BreadthFirstDistances.To<HammingMutationSuccessors<TAlphabet>, HammingVertices, string, ListChildren<string>>(
            successors, vertices, start.Text, target.Text);
}
