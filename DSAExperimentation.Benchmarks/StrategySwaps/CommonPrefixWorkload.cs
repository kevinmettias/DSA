namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One text and as many seeded position pairs as it has characters (program S). Built while the workload is made,
// outside any timed call.
internal sealed class CommonPrefixWorkload(string text, (int First, int Second)[] pairs)
{
    private const int Seed = 459;
    private const int Letters = 4;
    private const string Period = "abcdefg";

    public string Text { get; } = text;

    public (int First, int Second)[] Pairs { get; } = pairs;

    public static CommonPrefixWorkload Build(TextShape shape, int length)
    {
        var random = new Random(Seed);
        var text = TextOf(shape, length, random);

        return new(text, [.. Enumerable.Range(0, length).Select(_ => (random.Next(length), random.Next(length)))]);
    }

    private static string TextOf(TextShape shape, int length, Random random)
    {
        if (shape == TextShape.Periodic)
        {
            return new string([.. Enumerable.Range(0, length).Select(index => Period[index % Period.Length])]);
        }

        return new string([.. Enumerable.Range(0, length).Select(_ => (char)('a' + random.Next(Letters)))]);
    }
}
