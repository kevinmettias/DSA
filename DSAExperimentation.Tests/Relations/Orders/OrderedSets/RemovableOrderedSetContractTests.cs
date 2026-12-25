using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Tests.Relations.Orders.OrderedSets;

public abstract class RemovableOrderedSetContractTests : OrderedSetContractTests
{
    [Fact]
    public void InsertsLookupsAndDeletions_AnswerAsASortedSet()
    {
        var set = (IRemovableOrderedSet<int>)Create();
        var model = new SortedSet<int>();
        var random = new Random(Seed + 1);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            switch (random.Next(3))
            {
                case 0:
                    set.Insert(value);
                    model.Add(value);
                    break;
                case 1:
                    Assert.Equal(model.Remove(value), set.TryDelete(value));
                    break;
                default:
                    Assert.Equal(model.Contains(value), set.Has(value));
                    break;
            }

            AssertMatches(set, model);
        }
    }
}
