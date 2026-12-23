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
}
