using DSAExperimentation.Algorithms.Search.DynamicProgramming;

namespace DSAExperimentation.LeetCode.Solutions.ChalkboardXorGame;

// LeetCode 810. Chalkboard XOR Game: players alternately erase one number; a player
// loses if the xor of every remaining number is 0 at the START of their turn (and
// wins immediately if it is already 0 when they are handed the board). The state is
// "which subset of indices is still on the board", so the full game is a minimax
// recursion over a bitmask.
//
// Three strategies over the same game: the textbook unmemoized recursion, that same
// recursion keyed on the remaining-elements bitmask through this repo's own
// Memoizer, and the O(n) closed form the recursion provably reduces to - the same
// "recursion reduces to a closed form" pairing NimGameSolution already makes.
//
// The two recursions are subset enumerations, so their remaining-elements mask is an
// unsigned 64-bit one: it covers up to 63 elements and they refuse past that, while
// the question allows 1,000. Within that domain a board's xor stays under 2^16 (each
// nums[i] is) and the mask under 2^63, which fit an int and a ulong. The closed form
// enumerates nothing and carries no such bound.
[LeetCodeQuestion("chalkboard-xor-game", LeetCodeAnswerOrder.AsWritten)]
internal static class ChalkboardXorGameSolution
{
    private const int EvenCountModulus = 2;

    // The most element positions an unsigned 64-bit mask can address: 1UL << 63 is the
    // last positive bound, and the subset space past it cannot be represented at all.
    // ChalkboardXorGameDomain reads this declaration too, so the strategy's domain and
    // its refusal cannot drift apart.
    internal const int LargestMaskableElementCount = 63;

    // The textbook baseline: the same minimax recursion with no cache, so every
    // erase ORDER that reaches a given remaining subset re-explores it (O(n!) worst
    // case). Deliberately written without this repo's primitives - it is the arm the
    // other two strategies have to justify themselves against.
    [LeetCodeDomain(typeof(ChalkboardXorGameDomain))]
    [StrategyRoles(StrategyRole.Restricted)]
    [LeetCodeReach(typeof(ChalkboardXorGameReach))]
    public static bool CanAliceWinByBruteForceRecursion(int[] nums) =>
        CanCurrentPlayerWinUnmemoized(FullMask(nums), nums);

    // The same recursion routed through this repo's own Memoizer, keyed on the
    // remaining-elements bitmask, so each of the O(2^n) subsets is evaluated once no
    // matter how many erase orders reach it - the same bitmask memo state
    // CanIWinSolution uses for its own used-numbers mask.
    [LeetCodeDomain(typeof(ChalkboardXorGameDomain))]
    [StrategyRoles(StrategyRole.Restricted)]
    [LeetCodeReach(typeof(ChalkboardXorGameReach))]
    public static bool CanAliceWinByMemoizedRecursion(int[] nums) =>
        Memoizer.Memoize<ulong, bool>(FullMask(nums), new CurrentPlayerWinsFromSubset(nums));

    // The closed form the recursion reduces to: the player to move wins iff the
    // board's xor is already 0, or an even number of elements is on it.
    public static bool CanAliceWinByXorParityFormula(int[] nums)
    {
        var xor = 0;
        foreach (var num in nums)
        {
            xor ^= num;
        }

        return xor == 0 || nums.Length % EvenCountModulus == 0;
    }

    // The subset space's bound, and the strategy's declared domain: an unsigned 64-bit
    // mask reaches element positions 0..62, so 1UL << 63 is the last bound that counts
    // every subset rather than wrapping back to 1 (1L << 63 is negative and not a bound).
    // Past 63 elements the subsets cannot be represented, and the strategy refuses.
    internal static ulong SubsetMaskBound(int elementCount)
    {
        if (elementCount > LargestMaskableElementCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(elementCount),
                elementCount,
                ChalkboardXorGameDomain.Reason);
        }

        return 1UL << elementCount;
    }

    private static bool CanCurrentPlayerWinUnmemoized(ulong mask, int[] nums)
    {
        if (XorOf(mask, nums) == 0)
        {
            return true;
        }

        for (var i = 0; i < nums.Length; i++)
        {
            var bit = 1UL << i;
            if ((mask & bit) == 0)
            {
                continue;
            }

            var remaining = mask & ~bit;
            if (XorOf(remaining, nums) != 0 && !CanCurrentPlayerWinUnmemoized(remaining, nums))
            {
                return true;
            }
        }

        return false;
    }

    private static ulong FullMask(int[] nums) => SubsetMaskBound(nums.Length) - 1;

    private static int XorOf(ulong mask, int[] nums)
    {
        var result = 0;
        for (var i = 0; i < nums.Length; i++)
        {
            if ((mask & (1UL << i)) != 0)
            {
                result ^= nums[i];
            }
        }

        return result;
    }

    // The recurrence, named: one position of the game, where the player to move loses
    // at a xor of 0 and otherwise wins as soon as some erase leaves the opponent a
    // position this same rule reports as lost. The board's numbers are the whole of
    // what the rule needs from its caller, so they are the constructor's only input.
    private sealed class CurrentPlayerWinsFromSubset(int[] nums) : IRecurrence<ulong, bool>
    {
        public bool Replay(ulong mask, IRecurrence<ulong, bool> rest)
        {
            if (XorOf(mask, nums) == 0)
            {
                return true;
            }

            for (var i = 0; i < nums.Length; i++)
            {
                var bit = 1UL << i;
                if ((mask & bit) == 0)
                {
                    continue;
                }

                var remaining = mask & ~bit;
                if (XorOf(remaining, nums) != 0 && !rest.Replay(remaining, rest))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
