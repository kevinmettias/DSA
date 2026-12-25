using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Recursion.Recurrences;

// Memoizer for a recurrence whose states are the ints 0..stateCount-1 - a bitmask over n items,
// an index, a remaining budget - with the memo as two flat arrays indexed by the state instead of
// a Dictionary. The recurrence and the run are Memoizer's own; only the memo differs.
//
// It has a name of its own rather than being an option on Memoizer, because the two make opposite bets.
// Memoizer pays per state it REACHES: a hash, an entry, and a resize now and then, which costs
// nothing for the states it never reaches. This pays for every state in the range up front, a
// result slot and a byte, and then nothing per lookup but an index. So it saves memory when the
// states reached fill much of their range, and wastes it when they are a sparse few in a huge one.
// It saves time only while the range is small. Measured with BenchmarkDotNet on LC 3530, two
// short-job passes:
// - 6 to 15 nodes: 1.1 to 2.6 times faster than Memoizer, allocating a fraction as much.
// - 22 nodes, edgeless DAG, all 2^22 placed sets reached: 38 MB against the Dictionary's 324 MB,
//   in about the same time (716-735 ms against 778-818 ms).
// - 22 nodes, sparse DAG: the same memory as the Dictionary, and about 15% slower (50-52 ms
//   against 43-45 ms).
// At that size the time goes to the recurrence's own branching and to cache misses on 32 MB of
// results indexed by mask. The Dictionary's entries sit in the order they were computed, close to
// the states that read them next.
//
// The caller states the range, and that is the whole of the extra contract. A state outside it
// makes an array access throw IndexOutOfRangeException. Memoizer's own precondition carries over
// unchanged: the states must be well-founded, since a state is stored only after its own call
// returns.
/// <summary>
/// Memoizes a recurrence over the int states 0 to stateCount - 1, keeping the cache in arrays indexed by state.
/// </summary>
public static class DenseMemoizer
{
    /// <summary>Runs a recurrence from a start state, caching each state's result in an array slot.</summary>
    /// <param name="start">The state whose result is wanted.</param>
    /// <param name="stateCount">One more than the largest state the recurrence can reach.</param>
    /// <param name="recurrence">The recurrence to run; a cycle among its states overflows the stack.</param>
    /// <returns>The result <paramref name="recurrence"/> gives for <paramref name="start"/>.</returns>
    public static TResult Memoize<TResult>(int start, int stateCount, IRecurrence<int, TResult> recurrence)
        => Memoizer.Memoize(
            start, recurrence, new DenseVertexMap<int, TResult, DenseRangeVertices>(new DenseRangeVertices(stateCount)));
}
