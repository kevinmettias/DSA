using DigitTrie = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.Trie<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.AlphabetSlots<
        DSAExperimentation.Domain.Mathematics.Algebra.Notation.DecimalDigits,
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.PackedTrieLayout,
        bool>,
    bool>;

namespace DSAExperimentation.LeetCode.Solutions.FindTheLengthOfTheLongestCommonPrefix;

// LeetCode 3043. Find the Length of the Longest Common Prefix: the longest
// common prefix over every pair (x in arr1, y in arr2), taken as digit strings.
//
// Both strategies answer the same question with the same signature, so the test
// harness can assert they agree and the benchmark harness can time them against
// each other without either restating the algorithm.
[LeetCodeQuestion("find-the-length-of-the-longest-common-prefix", LeetCodeAnswerOrder.AsWritten)]
internal static class FindTheLengthOfTheLongestCommonPrefixSolution
{
    // The textbook all-pairs scan: every x compared digit by digit against
    // every y. The arm the trie strategy below has to beat.
    public static int LongestPrefixLengthByBruteForce(int[] arr1, int[] arr2)
    {
        var best = 0;

        foreach (var x in arr1)
        {
            var xDigits = x.ToString();

            foreach (var y in arr2)
            {
                var shared = SharedPrefixLength(xDigits, y.ToString());
                best = Math.Max(best, shared);
            }
        }

        return best;
    }

    // How many leading digits the two digit strings share.
    private static int SharedPrefixLength(string firstDigits, string secondDigits)
    {
        var max = Math.Min(firstDigits.Length, secondDigits.Length);
        var length = 0;

        while (length < max && firstDigits[length] == secondDigits[length])
        {
            length++;
        }

        return length;
    }

    // Every arr1 value, as its digit string, is inserted into this repo's own
    // trie, its children slots over the ten decimal digits, once; each arr2 value
    // then walks only its OWN digit count of HasPrefix checks (at most 10, the
    // widest int) to find how far into the trie it can follow, rather than being
    // re-compared against arr1 one value at a time.
    public static int LongestPrefixLengthByTrie(int[] arr1, int[] arr2)
    {
        var trie = BuildDigitTrie(arr1);
        return LongestPrefixLengthByTrie(trie, arr2);
    }

    public static int LongestPrefixLengthByTrie(DigitTrie trie, int[] arr2)
    {
        var best = 0;

        foreach (var y in arr2)
        {
            var matched = MatchedPrefixLength(trie, y.ToString());
            best = Math.Max(best, matched);
        }

        return best;
    }

    private static int MatchedPrefixLength(DigitTrie trie, string digits)
    {
        var length = 0;

        while (length < digits.Length && trie.HasPrefix(digits[..(length + 1)]))
        {
            length++;
        }

        return length;
    }

    public static DigitTrie BuildDigitTrie(int[] arr1)
    {
        var trie = new DigitTrie();

        foreach (var x in arr1)
        {
            trie.Set(x.ToString(), true);
        }

        return trie;
    }
}
