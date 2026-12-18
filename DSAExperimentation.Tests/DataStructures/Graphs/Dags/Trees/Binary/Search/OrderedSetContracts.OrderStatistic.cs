using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The order-statistic treap's own fact beyond the ordered-set contract the generated OrderStatisticTreap configuration
// already runs: Select and RankOf follow the sorted model's order over a seeded script (phase 5).
public static partial class OrderedSetContracts
{
    public sealed partial class OrderStatisticTreap
    {
        [Fact]
        public void SelectAndRankOf_FollowTheModelsOrder()
        {
            IOrderStatisticSet<int> set = new global::DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.OrderStatisticTreap<int>(new Random(Seed));
            var model = new SortedSet<int>();
            var random = new Random(Seed + 2);

            for (var operation = 0; operation < Operations; operation++)
            {
                var value = random.Next(Values);

                if (random.Next(3) == 0)
                {
                    Assert.Equal(model.Remove(value), set.TryDelete(value));
                }
                else
                {
                    set.Insert(value);
                    model.Add(value);
                }
            }

            var ordered = model.ToArray();
            Assert.Equal(ordered, Enumerable.Range(0, set.Count).Select(set.Select));
            Assert.All(Enumerable.Range(0, Values), value => Assert.Equal(ordered.Count(held => held < value), set.RankOf(value)));
        }
    }
}
