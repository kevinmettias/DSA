using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Joins.Earlier;
using DSAExperimentation.Relations.Joins.Stretches;

namespace DSAExperimentation.Tests.Relations.Joins.Stretches;

// Every line of up to five steps from a few values, and for each every stretch written down one by one. What the sum says of
// them has to be what the list says: how many there are, how long the longest and the shortest is, for totals in two groups
// and for remainders, with the earlier places listed or summed up.
public sealed class StretchSumTests
{
    private const int Longest = 5;
    private const int Modulus = 3;
    private static readonly int[] Steps = [-2, 0, 1, 3];

    [Fact]
    public void Along_StretchesWithATotal_AgreesWithTheListOfAll()
    {
        foreach (var total in (int[])[-1, 0, 1, 3])
        {
            AssertAgrees(new TotalInGroup<int, int, Addition<int>, OwnValue<int>>(total, default), stretch => stretch.Sum() == total);
            AssertAgrees(new TotalInGroup<int, int, BitwiseXor<int>, OwnValue<int>>(total, default), stretch => stretch.Aggregate(0, (sum, step) => sum ^ step) == total);
        }
    }

    [Fact]
    public void Along_StretchesWithARemainder_AgreesWithTheListOfAll()
    {
        foreach (var remainder in Enumerable.Range(0, Modulus))
        {
            AssertAgrees(new RemainderOfTotal<int, OwnValue<int>>(Modulus, remainder, default), stretch => ((stretch.Sum() % Modulus) + Modulus) % Modulus == remainder);
        }
    }

    // There are only as many remainders as the modulus, so their sums can lie in an array.
    [Fact]
    public void Along_WithTheRemaindersInAnArray_CountsTheSame()
    {
        foreach (var line in Lines(Longest))
        {
            var keys = new RemainderOfTotal<int, OwnValue<int>>(Modulus, 1, default);

            Assert.Equal(
                Counting(keys, Listed<PlusTimes<int>>()).Along(line),
                Counting(keys, new SummedPositions<int, int, PlusTimes<int>, DenseVertexMap<int, int, DenseRangeVertices>>(new(new(Modulus)))).Along(line));
        }
    }

    // Steps 1 and 1, one back, and then 2. The place behind the second 1 has total 2 and the last one 3, so the stretch between
    // them would count if the first had been left standing.
    [Fact]
    public void GoBack_LeavesWhatWasFound_AndForgetsThePlace()
    {
        var sum = Counting(new TotalInGroup<int, int, Addition<int>, OwnValue<int>>(1, default), Summed<PlusTimes<int>>());
        sum.Go(1);
        sum.GoBack(sum.Go(1));
        sum.Go(2);

        Assert.Equal(2, sum.Total);
    }

    private static void AssertAgrees<TKeys>(TKeys keys, Func<int[], bool> isLookedFor)
        where TKeys : struct, IStretchKeys<int, int>
    {
        foreach (var line in Enumerable.Range(0, Longest + 1).SelectMany(Lines))
        {
            var found = (from start in Enumerable.Range(0, line.Length)
                         from length in Enumerable.Range(1, line.Length - start)
                         let stretch = line[start..(start + length)]
                         where isLookedFor(stretch)
                         select length).ToArray();

            Assert.Equal(found.Length, Counting(keys, Listed<PlusTimes<int>>()).Along(line));
            Assert.Equal(found.Length, Counting(keys, Summed<PlusTimes<int>>()).Along(line));
            Assert.Equal(found.DefaultIfEmpty(int.MinValue).Max(), Measuring<TKeys, MaxPlus<int>>(keys, Listed<MaxPlus<int>>()).Along(line));
            Assert.Equal(found.DefaultIfEmpty(int.MinValue).Max(), Measuring<TKeys, MaxPlus<int>>(keys, Summed<MaxPlus<int>>()).Along(line));
            Assert.Equal(found.DefaultIfEmpty(int.MaxValue).Min(), Measuring<TKeys, MinPlus<int>>(keys, Summed<MinPlus<int>>()).Along(line));
        }
    }

    private static IEnumerable<int[]> Lines(int length) =>
        length == 0 ? [[]] : from line in Lines(length - 1) from step in Steps select (int[])[.. line, step];

    private static StretchSum<int, int, int, PlusTimes<int>, TKeys, OneEach<int, PlusTimes<int>>, IEarlierPositions<int, int>> Counting<TKeys>(
        TKeys keys, IEarlierPositions<int, int> earlier)
        where TKeys : struct, IStretchKeys<int, int> => new(keys, default, earlier);

    private static StretchSum<int, int, int, TSemiring, TKeys, LengthInSteps, IEarlierPositions<int, int>> Measuring<TKeys, TSemiring>(
        TKeys keys, IEarlierPositions<int, int> earlier)
        where TKeys : struct, IStretchKeys<int, int>
        where TSemiring : struct, ISemiringOperations<int> => new(keys, default, earlier);

    private static ListedPositions<int, int, TSemiring> Listed<TSemiring>()
        where TSemiring : struct, ISemiringOperations<int> => new();

    private static SummedPositions<int, int, TSemiring, HashVertexMap<int, int>> Summed<TSemiring>()
        where TSemiring : struct, ISemiringOperations<int> => new(new());
}
