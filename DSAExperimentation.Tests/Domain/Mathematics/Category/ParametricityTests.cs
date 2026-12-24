using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class ParametricityTests
{
    [Fact]
    public void Parametricity_OnlyIdentityPreservesEveryRelation()
    {
        Assert.True(Parametricity.PreservesAllRelations(x => x, 2));
        Assert.False(Parametricity.PreservesAllRelations(x => 1 - x, 2));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void PreservesAllRelations_OverEveryFunction_MatchesTryingEveryRelation(int size)
    {
        var functions = (int)Math.Pow(size, size);

        for (var code = 0; code < functions; code++)
        {
            var table = Enumerable.Range(0, size).Select(index => code / (int)Math.Pow(size, index) % size).ToArray();

            Assert.Equal(PreservesEachRelation(table), Parametricity.PreservesAllRelations(x => table[x], size));
        }
    }

    [Theory]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(20)]
    public void PreservesAllRelations_OnALargerType_StillHoldsOnlyForTheIdentity(int size)
    {
        Assert.True(Parametricity.PreservesAllRelations(x => x, size));
        Assert.False(Parametricity.PreservesAllRelations(_ => 0, size));
        Assert.False(Parametricity.PreservesAllRelations(x => x == size - 1 ? 0 : x, size));
    }

    private static bool PreservesEachRelation(int[] table)
    {
        var pairs = (from first in Enumerable.Range(0, table.Length) from second in Enumerable.Range(0, table.Length) select (first, second)).ToArray();

        return Enumerable.Range(0, 1 << pairs.Length)
            .Select(mask => pairs.Where((_, index) => ((mask >> index) & 1) != 0).ToHashSet())
            .All(relation => relation.All(pair => relation.Contains((table[pair.first], table[pair.second]))));
    }
}
