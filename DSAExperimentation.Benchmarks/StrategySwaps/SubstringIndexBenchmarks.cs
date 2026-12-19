using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Science.Dna;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.SubstringIndexes;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The three substring indexes over one random DNA text, compared on the operations all three answer
// (ARCHITECTURE §8): presence and counting for a batch of patterns, the longest repeat, and
// building the index itself. The suffix array searches in O(m log n) per pattern over two int
// arrays and the text; the tree and the automaton walk in O(m), each node through a hash map. Half
// the patterns are drawn from the text and half at random from the same four letters, so most of
// the long random ones are absent and end their walk or search early. Program S adds the hashed text, no suffix
// structure at all: the text's rolling prefix hashes, every query a slide over the text and the longest repeat a
// binary search over its length.
//
// The arms are named for what each structure is: the suffixes sorted, the trie of them compressed,
// and the minimal automaton of the text's substrings. Each strategy calls its concrete type, so each
// batch loop is written once per structure, overloaded by the structure's type. One loop generic
// over the contract read worse in the tier-1 code, even inlined into the arms: the structures are
// classes, so the loop is shared generic code, and each call went through the interface, guarded by
// a profile-guided type check at best.
// Its arms are generated from SubstringIndexBenchmarkConfigurations (phase 5): one per configuration declared
// benchmarked, each prepared once by PrepareDeclaredConfigurations and read from its field by the arm, the declared
// baseline marked so; this class keeps the workload and query dispatch.
[ArmConfigurations(typeof(SubstringIndexBenchmarkConfigurations))]
public partial class SubstringIndexBenchmarks
{
    internal const int TextSeed = 1044;
    private const int PatternSeed = 3213;
    private const int PatternCount = 1_000;
    private const int LongestPattern = 16;

    private string _text = string.Empty;
    private string[] _patterns = [];

    [Params(
        SubstringIndexQuery.HasSubstring,
        SubstringIndexQuery.CountOccurrences,
        SubstringIndexQuery.FindLongestRepeat,
        SubstringIndexQuery.Build)]
    public SubstringIndexQuery Query { get; set; }

    [Params(1_000, 100_000)]
    public int TextLength { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _text = DnaSequenceWorkloads.BuildSequence(TextLength, TextSeed);
        _patterns = DrawPatterns(_text);
        PrepareDeclaredConfigurations();
    }

    private string Text => _text;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, SubstringIndexBenchmarkConfigurations.ISubstringIndexStrategy<TStrategy> =>
        Query switch
        {
            SubstringIndexQuery.HasSubstring => TStrategy.CountPresent(configuration, _patterns),
            SubstringIndexQuery.CountOccurrences => TStrategy.SumOccurrences(configuration, _patterns),
            SubstringIndexQuery.FindLongestRepeat => TStrategy.LongestRepeat(configuration),
            SubstringIndexQuery.Build => TStrategy.Build(_text),
            _ => Unsupported(),
        };

    // Even draws are substrings of the text at a random place, odd draws random letters; both take
    // a random length from 1 to LongestPattern.
    internal static string[] DrawPatterns(string text)
    {
        var random = new Random(PatternSeed);
        var patterns = new string[PatternCount];

        for (var i = 0; i < PatternCount; i++)
        {
            var longest = Math.Min(LongestPattern, text.Length);
            var length = 1 + random.Next(longest);
            patterns[i] = int.IsEvenInteger(i)
                ? Substring(random, text, length)
                : RandomLetters(random, length);
        }

        return patterns;
    }

    private static string Substring(Random random, string text, int length) =>
        text.Substring(random.Next(text.Length - length + 1), length);

    private static string RandomLetters(Random random, int length)
    {
        var letters = new char[length];

        for (var i = 0; i < length; i++)
        {
            letters[i] = DnaBases.Letters[random.Next(DnaBases.Letters.Length)];
        }

        return new string(letters);
    }

    private static long Unsupported() =>
        throw new InvalidOperationException("Every SubstringIndexQuery has an arm.");
}
