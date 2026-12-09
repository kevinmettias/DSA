using DSAExperimentation.DataStructures.Capabilities.Frontiers;

namespace DSAExperimentation.DataStructures.Associative;

// The review's candidate-dominance family (the architecture review of 2026-12-04, its candidate
// dominance) names Pareto frontiers beside the monotone deque, and states why they differ: the deque
// keeps one sequence under a total order, where an arriving key can rule a resident out for good;
// the frontier keeps a set under a partial order, where the only thing that rules a candidate out is
// another candidate at least as good in every objective and better in at least one. Insertion
// therefore examines every resident - it costs O(n) comparisons - and a candidate that survives
// removes every resident it dominates, which is the same amortized once-in-once-out argument the
// deque's variations rest on, over set membership rather than a sequence.
//
// What a removal does not do is resurrect: a resident discarded when a better candidate arrived was
// discarded then, and removing the better one later leaves the frontier a subset of the true one.
// The structure is for insertion streams and skyline queries, not for deletion; that law is stated
// here rather than checked.
//
// Candidates are compared for equality by EqualityComparer<TCandidate>.Default, so an arrival equal
// to a resident changes nothing and is refused; the partial order decides dominance, equality
// decides whether a candidate is already represented. Dominance between distinct candidates is the
// witness's alone.
/// <summary>
/// The candidates no other inserted candidate dominates, kept as a set under a partial order.
/// </summary>
/// <typeparam name="TCandidate">The candidate type.</typeparam>
/// <typeparam name="TOrder">The partial order that decides dominance, a struct composed in.</typeparam>
public sealed class ParetoFrontier<TCandidate, TOrder> : IParetoFrontier<TCandidate>
    where TOrder : struct, IParetoOrder<TCandidate>
{
    private readonly List<TCandidate> _frontier = [];

    /// <summary>The number of candidates no other held candidate dominates.</summary>
    public int Count => _frontier.Count;

    /// <summary>The non-dominated candidates, in the order they were admitted.</summary>
    public IReadOnlyList<TCandidate> Candidates => _frontier;

    /// <summary>
    /// Offers a candidate to the frontier: refuses it when a resident dominates it or equals it,
    /// and otherwise drops every resident it dominates and admits it.
    /// </summary>
    /// <param name="candidate">The candidate to offer.</param>
    /// <returns>
    /// true when the candidate entered the frontier; false, changing nothing, when a resident
    /// dominated it or an equal candidate was already held.
    /// </returns>
    public bool TryAdd(TCandidate candidate)
    {
        if (HasCandidate(candidate))
        {
            return false;
        }

        foreach (var resident in _frontier)
        {
            if (TOrder.IsDominantOver(resident, candidate))
            {
                return false;
            }
        }

        DropDominatedBy(candidate);
        _frontier.Add(candidate);
        return true;
    }

    // Compacts the residents the candidate does not dominate to the front in place, so an offer allocates nothing.
    private void DropDominatedBy(TCandidate candidate)
    {
        var kept = 0;

        for (var position = 0; position < _frontier.Count; position++)
        {
            if (!TOrder.IsDominantOver(candidate, _frontier[position]))
            {
                _frontier[kept++] = _frontier[position];
            }
        }

        _frontier.RemoveRange(kept, _frontier.Count - kept);
    }

    /// <summary>Tells whether a candidate equal to the given one is held.</summary>
    /// <param name="candidate">The candidate to look for, compared by its own equality.</param>
    /// <returns>true when an equal candidate is in the frontier; false otherwise.</returns>
    public bool HasCandidate(TCandidate candidate) => _frontier.Contains(candidate);

    /// <summary>Removes a candidate equal to the given one, restoring nothing it had dominated.</summary>
    /// <param name="candidate">The candidate to remove, compared by its own equality.</param>
    /// <returns>true when an equal candidate was removed; false when the frontier held none.</returns>
    public bool TryRemove(TCandidate candidate) => _frontier.Remove(candidate);
}
