using DSAExperimentation.DataStructures.Associative.Alphabets;

namespace DSAExperimentation.Benchmarks.Fixtures;

// Benchmark workload sizing for the one-character-mutation family (LC 126/127/433)
// - everything about the graph itself now lives in DataStructures.Graphs.Hamming, so what stays
// here is only how the input set is generated.
internal static class HammingWorkloads
{
    // A chain of `count` single-character mutations from a fixed first value, so a
    // real shortest transformation sequence to the chain's last value always
    // exists and every strategy does genuine BFS work instead of failing fast.
    // The pairwise scan HammingGraph.Build runs afterward then finds every edge,
    // not just the ones the chain happened to walk - the result is a random
    // cluster in the Hamming graph over alphabet^length, not one bare path.
    public static (string[] Values, string First, string Last) BuildChain<TAlphabet>(int count, int length, int seed)
        where TAlphabet : struct, IAlphabet
    {
        var random = new Random(seed);
        var current = new string(TAlphabet.LetterAt(0), length).ToCharArray();
        var values = new List<string> { new(current) };

        for (var i = 1; i < count; i++)
        {
            var position = random.Next(length);

            // Drawn from the alphabet with the character being replaced taken out: drawing from the
            // whole alphabet redraws the current character one time in four, and a step that changes
            // nothing is not one of the single-character mutations this chain is a chain of.
            current[position] = NextDifferentCharacter<TAlphabet>(current[position], random);
            values.Add(new string(current));
        }

        // The walk can step back onto a word it already visited, and LC 126/127 promise a list of
        // unique words, so each word is kept once, at its first visit. A later step out of a
        // revisited word still connects through that first copy, so no path is lost - the list can
        // just come out a few words shorter than count.
        string[] distinct = [.. values.Distinct()];

        return (distinct, distinct[0], values[^1]);
    }

    // A character of the alphabet other than `current`: an index drawn from the alphabet shortened by
    // one is mapped past the current character's own position, so the result is always a mutation.
    private static char NextDifferentCharacter<TAlphabet>(char current, Random random)
        where TAlphabet : struct, IAlphabet
    {
        var slot = random.Next(TAlphabet.Size - 1);

        if (slot >= TAlphabet.IndexOf(current))
        {
            slot++;
        }

        return TAlphabet.LetterAt(slot);
    }
}
