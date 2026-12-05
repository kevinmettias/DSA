namespace DSAExperimentation.DataStructures.ParetoFrontier;

// The review's candidate-dominance family (the architecture review of 2026-12-04, its candidate
// dominance): its total-order member is the monotone deque, whose dominance drops a resident for
// good because a later, at-least-as-extreme arrival can never lose to it. Under a partial order
// there is no such single front - a candidate may be better in one objective and worse in another -
// so the frontier is the set of candidates no other dominates. This contract is the partial order
// that membership is decided by, a static witness like IWindowOrder, so the comparison inlines per
// candidate type.
//
// Precondition law, unchecked: IsDominantOver must decide a strict partial order - irreflexive,
// asymmetric and transitive. Transitivity is what makes a discarded candidate safely discarded: the
// candidate that removed it was itself undominated at that moment, and every later removal chain that
// could matter preserves dominance over the discarded one.
/// <summary>Which candidate dominates another under the partial order a frontier is kept by.</summary>
/// <typeparam name="TCandidate">The candidate type, compared by its own order's rules.</typeparam>
public interface IParetoOrder<TCandidate>
{
    /// <summary>Reports whether the first candidate is dominant over the second.</summary>
    /// <param name="first">The candidate that may dominate.</param>
    /// <param name="second">The candidate that may be dominated.</param>
    /// <returns>
    /// true when the first is at least as good in every objective and better in at least one;
    /// false otherwise, including when the two are equal.
    /// </returns>
    static abstract bool IsDominantOver(TCandidate first, TCandidate second);
}
