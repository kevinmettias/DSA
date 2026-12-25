using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Tests.Relations.Graphs.Automata;

// The automaton reads words over a and b, and has to guess which a is the third symbol from the end.
public sealed class NfaTests
{
    private const int LongestWord = 7;

    private static readonly Nfa ThirdFromTheEndIsA = new(
        ['a', 'b'],
        [
            [[0, 1], [0]],
            [[2], [2]],
            [[3], [3]],
            [[], []],
        ],
        [false, false, false, true],
        startState: 0);

    private static readonly string[] Words =
    [
        .. Enumerable.Range(0, LongestWord + 1).SelectMany(length => Enumerable.Range(0, 1 << length).Select(bits =>
            string.Concat(Enumerable.Range(0, length).Select(place => ((bits >> place) & 1) == 0 ? 'a' : 'b')))),
    ];

    [Fact]
    public void Contains_AcceptsExactlyTheWordsThatSomeGuessAccepts() =>
        Assert.All(Words, word => Assert.Equal(word.Length >= 3 && word[^3] == 'a', ThirdFromTheEndIsA.Contains(word)));

    [Fact]
    public void Contains_ASymbolOutsideTheAlphabet_IsRejected() => Assert.False(ThirdFromTheEndIsA.Contains("abcab"));

    // A deterministic automaton has to remember the last three symbols, so it needs 2^3 states.
    [Fact]
    public void Determinize_KeepsTheLanguageAndNeedsAStateForEachMemory()
    {
        var deterministic = AutomataAlgorithms.Determinize(ThirdFromTheEndIsA);

        Assert.All(Words, word => Assert.Equal(ThirdFromTheEndIsA.Contains(word), deterministic.Contains(word)));
        Assert.Equal(8, AutomataAlgorithms.Minimize(deterministic).StateCount);
    }
}
