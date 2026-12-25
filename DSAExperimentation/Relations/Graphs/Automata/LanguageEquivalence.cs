using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Relations.Graphs.Automata;

// Hopcroft and Karp: read the same words with both automata and merge the two states each word leads to. Merged states
// must agree on acceptance, and a pair that is already merged needs no further reading, so there are fewer merges than
// states. The words are read shortest first. Skipping a merged pair loses no shorter word: if a word tells that pair
// apart, it also tells apart one of the pairs that were merged before it, and those were reached by words as short.
/// <summary>Decides whether two finite automata accept the same words.</summary>
public static class LanguageEquivalence
{
    /// <summary>Whether both automata accept the same words.</summary>
    /// <param name="left">One automaton.</param>
    /// <param name="right">The other, over the same alphabet.</param>
    /// <returns>True when no word tells them apart.</returns>
    public static bool AreEquivalent(Dfa left, Dfa right) => ShortestDifference(left, right) is null;

    /// <summary>A shortest word that exactly one of the automata accepts.</summary>
    /// <param name="left">One automaton.</param>
    /// <param name="right">The other, over the same alphabet.</param>
    /// <returns>The word, or null when both accept the same words.</returns>
    public static string? ShortestDifference(Dfa left, Dfa right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (!left.Alphabet.SequenceEqual(right.Alphabet))
        {
            throw new ArgumentException("The automata need the same alphabet.", nameof(right));
        }

        (left, right) = (left.Completed(), right.Completed());
        var merged = new DisjointSet(left.StateCount + right.StateCount);
        var reached = new Queue<(int Left, int Right, string Word)>();
        reached.Enqueue((left.StartState, right.StartState, string.Empty));

        while (reached.TryDequeue(out var pair))
        {
            if (merged.Find(pair.Left) == merged.Find(left.StateCount + pair.Right))
            {
                continue;
            }

            if (left.IsAccepting(pair.Left) != right.IsAccepting(pair.Right))
            {
                return pair.Word;
            }

            merged.Union(pair.Left, left.StateCount + pair.Right);
            foreach (var symbol in left.Alphabet)
            {
                reached.Enqueue((left.Transition(pair.Left, symbol), right.Transition(pair.Right, symbol), pair.Word + symbol));
            }
        }

        return null;
    }
}
