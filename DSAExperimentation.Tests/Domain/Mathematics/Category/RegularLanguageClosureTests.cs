using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Regular-language closure under union, intersection and complement.
public sealed class RegularLanguageClosureTests
{
    [Fact]
    public void Closure_UnionIntersectionAndComplement()
    {
        // Language 1: exactly one 'a' or one 'b'; language 2: words ending in 'a'.
        var alphabet = new[] { 'a', 'b' };
        var endsInA = new Dfa(alphabet, [[1, 0], [1, 0]], [false, true], 0);
        var containsB = new Dfa(alphabet, [[0, 1], [1, 1]], [false, true], 0);

        var union = RegularLanguageClosure.Union(endsInA, containsB);
        var intersection = RegularLanguageClosure.Intersection(endsInA, containsB);
        var complement = RegularLanguageClosure.Complement(endsInA);

        Assert.True(union.Contains("ab"));
        Assert.False(intersection.Contains("aa"));
        Assert.True(intersection.Contains("ba"));
        Assert.False(complement.Contains("ba"));
        Assert.True(complement.Contains("ab"));
    }

    // {a} by an automaton whose other transitions are missing.
    [Fact]
    public void Closure_TreatsAMissingTransitionAsRejection()
    {
        char[] alphabet = ['a', 'b'];
        var onlyA = new Dfa(alphabet, [[1, -1], [-1, -1]], [false, true], 0);
        var onlyB = new Dfa(alphabet, [[-1, 1], [-1, -1]], [false, true], 0);

        var union = RegularLanguageClosure.Union(onlyA, onlyB);
        var complement = RegularLanguageClosure.Complement(onlyA);

        Assert.True(union.Contains("a"));
        Assert.True(union.Contains("b"));
        Assert.False(union.Contains("ab"));
        Assert.False(complement.Contains("a"));
        Assert.True(complement.Contains("b"));
        Assert.True(complement.Contains("aa"));
        Assert.True(complement.Contains("ba"));
    }

    // Random automata with missing transitions, on every word of up to five letters.
    [Fact]
    public void Closure_MatchesTheSetOperationsOnEveryShortWord()
    {
        var random = new Random(20261223);
        var words = new List<string> { "" };
        for (var index = 0; words[index].Length < 5; index++)
        {
            words.Add(words[index] + 'a');
            words.Add(words[index] + 'b');
        }

        for (var sample = 0; sample < 200; sample++)
        {
            var (left, right) = (RandomDfa(random), RandomDfa(random));
            var union = RegularLanguageClosure.Union(left, right);
            var intersection = RegularLanguageClosure.Intersection(left, right);
            var complement = RegularLanguageClosure.Complement(left);

            foreach (var word in words)
            {
                Assert.Equal(left.Contains(word) || right.Contains(word), union.Contains(word));
                Assert.Equal(left.Contains(word) && right.Contains(word), intersection.Contains(word));
                Assert.Equal(!left.Contains(word), complement.Contains(word));
            }
        }
    }

    private static Dfa RandomDfa(Random random)
    {
        var stateCount = random.Next(1, 5);
        return new Dfa(
            ['a', 'b'],
            [.. Enumerable.Range(0, stateCount).Select(_ => new[] { random.Next(-1, stateCount), random.Next(-1, stateCount) })],
            [.. Enumerable.Range(0, stateCount).Select(_ => random.Next(2) == 0)],
            random.Next(stateCount));
    }
}
