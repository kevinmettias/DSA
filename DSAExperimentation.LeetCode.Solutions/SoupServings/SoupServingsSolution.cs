using DSAExperimentation.Algorithms.Search.DynamicProgramming;

namespace DSAExperimentation.LeetCode.Solutions.SoupServings;

// LeetCode 808. Soup Servings: a probability recurrence over the remaining
// (soupA, soupB) amounts, quantized to units of 25ml - each of the four equally
// likely serving choices pours a combined 4 units per turn, so the state space is
// the pair of remaining unit counts.
//
// Both strategies answer the same question and differ only in whether the pair is
// remembered: the baseline re-derives every (servingsA, servingsB) once per serving
// order that reaches it (exponential), the memoized strategy computes each pair once
// via this repo's own Memoizer<TState,TResult> - the same (state)->probability shape
// PredictTheWinnerSolution uses over an interval's (left, right) bounds.
[LeetCodeQuestion("soup-servings", LeetCodeAnswerOrder.AsWritten, Tolerance = 1e-5)]
internal static class SoupServingsSolution
{
    private const int ServingSizeMl = 25;
    private const int CeilingRoundingOffset = 24;
    private const double TieProbability = 0.5;
    private const double BranchProbability = 0.25;
    private const int FourUnitPour = 4;
    private const int ThreeUnitPour = 3;
    private const int TwoUnitPour = 2;

    // Past this point the answer is within 1e-5 of 1.0 (LeetCode's own accepted
    // precedent for this problem), so the recursion is short-circuited rather than run
    // out to a state space that keeps growing with the requested amount for no
    // observable change in the reported answer. It belongs to the PROBLEM, not to
    // either strategy, so both arms apply it - which is also what lets the baseline be
    // asserted against the same large-amount example the memoized arm is.
    private const int LargeNThreshold = 4800;

    // The textbook baseline: plain recursion over the remaining (servingsA,
    // servingsB) pair with no caching at all, so a pair reachable by many different
    // serving orders is recomputed once per order. Deliberately written without this
    // repo's primitives - it is the arm the memoized strategy has to justify itself
    // against.
    [LeetCodeReach(typeof(SoupServingsReach))]
    public static double ProbabilityByUnmemoizedRecursion(int milliliters)
    {
        if (milliliters >= LargeNThreshold)
        {
            return 1.0;
        }

        var servings = ServingsFor(milliliters);
        return Probability(servings, servings);
    }

    // The same recurrence routed through this repo's own Memoizer, keyed on the
    // remaining (A, B) pair, so each of the O(servings^2) states is computed once.
    public static double ProbabilityByMemoizedRecursion(int milliliters)
    {
        if (milliliters >= LargeNThreshold)
        {
            return 1.0;
        }

        var servings = ServingsFor(milliliters);
        return Memoizer.Memoize<(int A, int B), double>((servings, servings), new PourSequence());
    }

    // The recurrence, named: the chance that soup A runs out first, that both run out
    // together, or that B runs out first, as the equally likely quarter-weighted sum of
    // the four pours a turn may make. Nothing here is caller-supplied - the rule is the
    // same for every request - so it needs no state at all.
    private sealed class PourSequence : IRecurrence<(int A, int B), double>
    {
        public double Replay((int A, int B) remaining, IRecurrence<(int A, int B), double> rest)
        {
            var (a, b) = remaining;

            if (a <= 0 && b <= 0)
            {
                return TieProbability;
            }

            if (a <= 0)
            {
                return 1.0;
            }

            if (b <= 0)
            {
                return 0.0;
            }

            return BranchProbability * (
                rest.Replay((a - FourUnitPour, b), rest)
                + rest.Replay((a - ThreeUnitPour, b - 1), rest)
                + rest.Replay((a - TwoUnitPour, b - TwoUnitPour), rest)
                + rest.Replay((a - 1, b - ThreeUnitPour), rest));
        }
    }

    private static double Probability(int servingsA, int servingsB)
    {
        if (servingsA <= 0 && servingsB <= 0)
        {
            return TieProbability;
        }

        if (servingsA <= 0)
        {
            return 1.0;
        }

        if (servingsB <= 0)
        {
            return 0.0;
        }

        return BranchProbability * (
            Probability(servingsA - FourUnitPour, servingsB)
            + Probability(servingsA - ThreeUnitPour, servingsB - 1)
            + Probability(servingsA - TwoUnitPour, servingsB - TwoUnitPour)
            + Probability(servingsA - 1, servingsB - ThreeUnitPour));
    }

    // Every pour is a multiple of 25ml, so the requested millilitres is
    // ceil(milliliters / 25) servings.
    private static int ServingsFor(int milliliters) =>
        (milliliters + CeilingRoundingOffset) / ServingSizeMl;
}
