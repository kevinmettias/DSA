using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The prefix-map experiment's loop (program S): every word stored, then every probe answered as one code - two
// when it is a key, plus one when it begins a key - through the contract, generic in the map.
internal static class PrefixRuns
{
    private const int KeyCode = 2;

    public static int[] Of<TMap>(TMap map, PrefixWorkload workload)
        where TMap : IPrefixMap<int>
    {
        for (var index = 0; index < workload.Words.Length; index++)
        {
            map.Set(workload.Words[index], index);
        }

        var answers = new int[workload.Probes.Length];

        for (var index = 0; index < answers.Length; index++)
        {
            answers[index] = CodeOf(map.HasKey(workload.Probes[index]), map.HasPrefix(workload.Probes[index]));
        }

        return answers;
    }

    private static int CodeOf(bool isKey, bool isPrefix)
    {
        var code = 0;

        if (isKey)
        {
            code += KeyCode;
        }

        if (isPrefix)
        {
            code++;
        }

        return code;
    }
}
