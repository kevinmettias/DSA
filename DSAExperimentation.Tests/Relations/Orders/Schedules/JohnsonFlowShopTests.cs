using DSAExperimentation.Relations.Orders.Schedules;

namespace DSAExperimentation.Tests.Relations.Orders.Schedules;

public sealed class JohnsonFlowShopTests
{
    [Fact]
    public void JohnsonRule_FindsAnOptimalTwoMachineSchedule()
    {
        var jobs = new FlowShopJob[]
        {
            new(3, 3),
            new(2, 4),
            new(4, 2),
            new(1, 5),
        };
        var order = JohnsonFlowShop.Order(jobs);
        var makespan = JohnsonFlowShop.Makespan(order, jobs);

        var bruteBest = int.MaxValue;
        foreach (var permutation in Permutations([0, 1, 2, 3]))
        {
            bruteBest = Math.Min(bruteBest, JohnsonFlowShop.Makespan(permutation, jobs));
        }

        Assert.Equal(bruteBest, makespan);
        Assert.Equal(4, order.Length);
    }

    private static IEnumerable<int[]> Permutations(int[] values)
    {
        if (values.Length <= 1)
        {
            yield return values;
            yield break;
        }

        for (var index = 0; index < values.Length; index++)
        {
            var head = values[index];
            var rest = values.Where((_, position) => position != index).ToArray();
            foreach (var tail in Permutations(rest))
            {
                yield return [head, .. tail];
            }
        }
    }
}
