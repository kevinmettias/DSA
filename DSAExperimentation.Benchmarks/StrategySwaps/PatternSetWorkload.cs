namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One seeded four-letter text and a set of patterns, half cut from the text so they occur and half drawn fresh
// (program S). Built while the workload is made, outside any timed call.
internal sealed class PatternSetWorkload(string text, string[] patterns)
{
    private const int Seed = 1065;
    private const int TextLength = 100_000;
    private const int ShortestPattern = 4;
    private const int LongestPattern = 10;
    private const string Letters = "acgt";

    public string Text { get; } = text;

    public string[] Patterns { get; } = patterns;

    public static PatternSetWorkload Build(int patternCount)
    {
        var random = new Random(Seed);
        var text = Word(random, TextLength);
        var patterns = Enumerable.Range(0, patternCount).Select(index => PatternOf(random, text, index)).ToArray();

        return new(text, patterns);
    }

    // Even-numbered patterns are cut from the text, odd-numbered ones drawn fresh.
    private static string PatternOf(Random random, string text, int index)
    {
        var length = random.Next(ShortestPattern, LongestPattern + 1);

        if (index % 2 == 0)
        {
            return text.Substring(random.Next(text.Length - length), length);
        }

        return Word(random, length);
    }

    private static string Word(Random random, int length) => new([.. Enumerable.Range(0, length).Select(_ => Letters[random.Next(Letters.Length)])]);
}
