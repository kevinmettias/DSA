using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

// A word is right when multiplying its letters out gives the element back. Every element of small groups
// is written and nothing outside them; random elements of a large one are; and rounds of shortening
// shorten.
public sealed partial class GeneratorWordsTests
{
    private const int Seed = 1998;

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void TryWrite_EveryPermutationOfFive_IsWrittenFromASwapAndACycle(int rounds)
    {
        Permutation[] generators = [Permutation.FromCycles(5, [0, 1]), Permutation.FromCycles(5, [0, 1, 2, 3, 4])];
        var words = new GeneratorWords(5, generators, rounds);

        Assert.All(EveryPermutation(5), element =>
        {
            Assert.True(words.TryWrite(element, out var word));
            Assert.Equal(element, Product(5, generators, word));
        });
    }

    [Fact]
    public void TryWrite_OutsideTheGroup_IsRefused()
    {
        // The square's symmetries are 8 of the 24 permutations of its corners.
        Permutation[] square = [Permutation.FromCycles(4, [0, 1, 2, 3]), Permutation.FromCycles(4, [0, 2])];
        var words = new GeneratorWords(4, square, 1);
        var chain = new StabilizerChain(4, square);

        Assert.Equal(8, EveryPermutation(4).Count(element => words.TryWrite(element, out _)));
        Assert.All(EveryPermutation(4), element => Assert.Equal(chain.Contains(element), words.TryWrite(element, out _)));
        Assert.False(words.TryWrite(Permutation.Identity(5), out var word));
        Assert.Empty(word);
    }

    [Fact]
    public void TryWrite_TheIdentity_IsTheEmptyWord()
    {
        var words = new GeneratorWords(3, [Permutation.FromCycles(3, [0, 1, 2])], 0);

        Assert.True(words.TryWrite(Permutation.Identity(3), out var word));
        Assert.Empty(word);
    }

    // The Mathieu group M12, of order 95,040, on twelve points.
    [Fact]
    public void TryWrite_RandomElementsOfAMathieuGroup_AreWrittenAndShorterWithMoreRounds()
    {
        Permutation[] generators =
        [
            Permutation.FromCycles(12, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10]),
            Permutation.FromCycles(12, [2, 6, 10, 7], [3, 9, 4, 5]),
            Permutation.FromCycles(12, [0, 11], [1, 10], [2, 5], [3, 7], [4, 8], [6, 9]),
        ];
        Assert.Equal(95040, new StabilizerChain(12, generators).Order);
        var random = new Random(Seed);
        Permutation[] elements = [.. Enumerable.Range(0, 100).Select(_ => RandomElement(12, generators, random))];
        var quick = TotalLength(new(12, generators, 0), generators, elements);
        var slow = TotalLength(new(12, generators, 8), generators, elements);

        Assert.True(slow < quick, $"{slow} against {quick}");
    }

    [Fact]
    public void Constructor_NoGeneratorsOrRoundsBelowNone_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GeneratorWords(3, [], 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GeneratorWords(3, [Permutation.Identity(3)], -1));
        Assert.Throws<ArgumentException>(() => new GeneratorWords(3, [Permutation.Identity(4)], 1));
    }

    private static int TotalLength(GeneratorWords words, Permutation[] generators, Permutation[] elements)
    {
        var total = 0;

        foreach (var element in elements)
        {
            Assert.True(words.TryWrite(element, out var word));
            Assert.Equal(element, Product(element.Degree, generators, word));
            total += word.Length;
        }

        return total;
    }

    private static Permutation RandomElement(int degree, Permutation[] generators, Random random) =>
        Enumerable.Range(0, 60).Aggregate(Permutation.Identity(degree), (element, _) => generators[random.Next(generators.Length)].After(element));

    private static Permutation Product(int degree, Permutation[] generators, GeneratorStep[] word) =>
        word.Aggregate(Permutation.Identity(degree), (product, step) =>
            (step.IsInverse ? generators[step.Generator].Inverse() : generators[step.Generator]).After(product));

    private static IEnumerable<Permutation> EveryPermutation(int degree) => Arrangements([.. Enumerable.Range(0, degree)]).Select(images => Permutation.FromImages(images));

    private static IEnumerable<int[]> Arrangements(int[] items) => items.Length == 0
        ? [[]]
        : items.SelectMany(first => Arrangements([.. items.Where(item => item != first)]).Select(rest => (int[])[first, .. rest]));
}
