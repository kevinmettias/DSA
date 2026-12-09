using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The order-statistic experiment's loop (program S): every value inserted in order, and after every fourth a
// Select of the middle rank and a RankOf of the value a quarter of the way along, the answers kept in order -
// through the contract, generic in the set.
internal static class OrderStatisticRun
{
    private const int QueryEvery = 4;

    public static int[] Of<TSet>(TSet set, int[] values)
        where TSet : IOrderStatisticSet<int>
    {
        var answers = new List<int>();

        for (var index = 0; index < values.Length; index++)
        {
            set.Insert(values[index]);

            if (index % QueryEvery == QueryEvery - 1)
            {
                answers.Add(set.Select(set.Count / 2));
                answers.Add(set.RankOf(values[index / QueryEvery]));
            }
        }

        return [.. answers];
    }
}
