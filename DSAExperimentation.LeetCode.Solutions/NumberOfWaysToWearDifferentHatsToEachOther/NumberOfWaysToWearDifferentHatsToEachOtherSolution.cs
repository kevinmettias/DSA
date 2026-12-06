using DSAExperimentation.Algorithms.Search.DynamicProgramming;

namespace DSAExperimentation.LeetCode.Solutions.NumberOfWaysToWearDifferentHatsToEachOther;

// LeetCode 1434. Number of Ways to Wear Different Hats to Each Other: count the
// assignments giving every person a hat they like, with no hat worn twice, modulo
// 1e9+7.
//
// Both strategies are the same recurrence, iterating hats outward rather than people
// outward because there are up to 40 hats but at most 10 people, so the "who already
// has a hat" set fits in a bitmask: f(hat, mask) = the number of ways to hand out
// hats 1..hat so that exactly the people in mask still need one. Hat `hat` is either
// left unworn - f(hat - 1, mask) - or given to one person who likes it and still
// needs one. mask == 0 short-circuits to 1 regardless of how many hats remain, which
// bounds recursion depth by hat count rather than by how sparse the mask is.
//
// The two arms differ only in whether that recurrence remembers anything: many
// different hat orderings reach the identical (hat, mask) state, so the unmemoized
// arm re-explores each one from scratch.
[LeetCodeQuestion("number-of-ways-to-wear-different-hats-to-each-other", LeetCodeAnswerOrder.AsWritten)]
internal static class NumberOfWaysToWearDifferentHatsToEachOtherSolution
{
    // The textbook answer: the same recurrence as plain recursion with no cache
    // behind it - written out as a method that calls itself, rather than handed to
    // this repo's Memoizer through its IRecurrence contract, because a baseline
    // uses no library implementation (ARCHITECTURE 17.5). It is the arm the memoized
    // strategy beneath has to justify itself against, and putting it here is what
    // finally gets it asserted.
    [LeetCodeReach(typeof(NumberOfWaysToWearDifferentHatsToEachOtherReach))]
    public static int NumberWaysByBruteForceRecursion(int[][] hats) =>
        NumberWaysByBruteForceRecursion(HatPreferences.Build(hats));

    public static int NumberWaysByBruteForceRecursion(HatPreferences preferences)
    {
        var start = (preferences.HatCount, preferences.EveryoneMask);

        return (int)BruteForceWays(preferences, start);
    }

    // The recurrence as plain recursion: hat `hat` is either left unworn, or given to
    // one person who likes it and still needs one, each remainder recounted from
    // scratch. mask == 0 short-circuits first, as in WaysByHatAndMask.
    private static long BruteForceWays(HatPreferences preferences, (int Hat, int Mask) state)
    {
        var (hat, mask) = state;

        if (mask == 0)
        {
            return 1L;
        }

        if (hat == 0)
        {
            return 0L;
        }

        var leaveHatUnworn = BruteForceWays(preferences, (hat - 1, mask));

        return BruteForceAssignments(preferences, state, leaveHatUnworn);
    }

    private static long BruteForceAssignments(HatPreferences preferences, (int Hat, int Mask) state, long total)
    {
        var (hat, mask) = state;

        foreach (var person in preferences.PeopleWhoLike(hat))
        {
            var personBit = 1 << person;

            if ((mask & personBit) != 0)
            {
                total = (total + BruteForceWays(preferences, (hat - 1, mask & ~personBit))) % LeetCodeModulus.Value;
            }
        }

        return total;
    }

    // The same recurrence routed through this repo's own Memoizer, keyed on the
    // tuple state (hat, peopleStillNeedingAHat) - exactly the tuple-state shape
    // Memoizer's own doc comment names as its intended use case, and the same
    // "closed set of states, revisited from many different paths" idiom CanIWin
    // already uses with a bare int bitmask.
    [LeetCodeReach(typeof(NumberOfWaysToWearDifferentHatsToEachOtherReach))]
    public static int NumberWaysByMemoizedBitmask(int[][] hats) =>
        NumberWaysByMemoizedBitmask(HatPreferences.Build(hats));

    public static int NumberWaysByMemoizedBitmask(HatPreferences preferences)
    {
        var totalWays = Memoizer.Memoize<(int Hat, int Mask), long>(
            (preferences.HatCount, preferences.EveryoneMask),
            new WaysByHatAndMask(preferences));

        return (int)totalWays;
    }

    // The recurrence itself, named: hat `hat` is either left unworn, or given to one
    // person who likes it and still needs one. mask == 0 is a finished assignment
    // whatever is left of the hats, which is why it short-circuits first.
    private sealed class WaysByHatAndMask(HatPreferences preferences)
        : IRecurrence<(int Hat, int Mask), long>
    {
        public long Replay((int Hat, int Mask) state, IRecurrence<(int Hat, int Mask), long> rest)
        {
            var (hat, mask) = state;

            if (mask == 0)
            {
                return 1L;
            }

            if (hat == 0)
            {
                return 0L;
            }

            var leaveHatUnworn = rest.Replay((hat - 1, mask), rest);

            return AccumulateAssignments(state, rest, preferences, leaveHatUnworn);
        }
    }

    private static long AccumulateAssignments(
        (int Hat, int Mask) state,
        IRecurrence<(int Hat, int Mask), long> rest,
        HatPreferences preferences,
        long total)
    {
        var (hat, mask) = state;

        foreach (var person in preferences.PeopleWhoLike(hat))
        {
            var personBit = 1 << person;

            if ((mask & personBit) != 0)
            {
                total = (total + rest.Replay((hat - 1, mask & ~personBit), rest)) % LeetCodeModulus.Value;
            }
        }

        return total;
    }
}
