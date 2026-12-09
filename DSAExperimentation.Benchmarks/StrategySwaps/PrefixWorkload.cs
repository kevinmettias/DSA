using DSAExperimentation.Domain.Language.English;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The prefix-map experiment's workload (program S): seeded lowercase words to store, and as many probes, half a
// prefix of a stored word and half a fresh word, which often begins no key. Built while the workload is made,
// outside any timed call.
internal sealed class PrefixWorkload(string[] words, string[] probes)
{
    private const int Seed = 648;
    private const int ShortestWord = 3;
    private const int LongestWord = 10;

    public string[] Words { get; } = words;

    public string[] Probes { get; } = probes;

    public static PrefixWorkload Build(int count)
    {
        var random = new Random(Seed);
        var words = Enumerable.Range(0, count).Select(_ => Word(random)).ToArray();
        var probes = Enumerable.Range(0, count).Select(index => Probe(random, words[index])).ToArray();

        return new(words, probes);
    }

    private static string Word(Random random) =>
        new([.. Enumerable.Range(0, random.Next(ShortestWord, LongestWord + 1)).Select(_ => EnglishLowercase.LetterAt(random.Next(EnglishLetters.Size)))]);

    // A prefix of the word or a fresh word, one in two.
    private static string Probe(Random random, string word)
    {
        if (random.Next(2) == 0)
        {
            return word[..random.Next(word.Length + 1)];
        }

        return Word(random);
    }
}
