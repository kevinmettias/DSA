using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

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

    private static readonly PolymorphicType X = PolymorphicType.Variable;

    // Each of these types has the programs one can write by hand, and no others.
    [Fact]
    public void Families_OfSimpleTypes_AreAsManyAsThePrograms()
    {
        Assert.Single(Parametricity.Families(PolymorphicType.Arrow(X, X), 3));
        Assert.Equal(2, Parametricity.Families(PolymorphicType.Arrow(X, PolymorphicType.Arrow(X, X)), 3).Count);
        Assert.Equal(2, Parametricity.Families(PolymorphicType.Arrow(PolymorphicType.Pair(X, X), X), 3).Count);
        Assert.Equal(4, Parametricity.Families(PolymorphicType.Arrow(PolymorphicType.Pair(X, X), PolymorphicType.Pair(X, X)), 2).Count);

        // From nothing, or from a way to change elements alone, no element comes.
        Assert.Empty(Parametricity.Families(X, 2));
        Assert.Empty(Parametricity.Families(PolymorphicType.Arrow(PolymorphicType.Arrow(X, X), X), 2));
    }

    // Church's numerals f, x -> f(…f(x)). On two elements f³ is f, so that 0, 1 and 2 are all that can be told apart.
    [Fact]
    public void Families_OfTheNumerals_AreTheIterations()
    {
        var step = new ArrowType(X, X);
        var numerals = new ArrowType(step, step);
        var iterations = Enumerable.Range(0, 3).Select(times => numerals.NumberOf(2, function => step.NumberOf(2, element =>
            Enumerable.Range(0, times).Aggregate(element, (value, _) => step.Apply(2, function, value)))));

        Assert.Equal(iterations.Order(), Parametricity.Families(numerals, 2).Select(family => family[1]).Order());
    }

    // Wadler, "Theorems for free!" (1989): what a program of type X → X → X does over one set, any function carries to another set.
    [Fact]
    public void EveryFamily_CommutesWithEveryFunctionBetweenTheSets()
    {
        var inner = new ArrowType(X, X);
        var choice = new ArrowType(X, inner);

        foreach (var family in Parametricity.Families(choice, 3))
        {
            foreach (var code in Enumerable.Range(0, 9))
            {
                int[] change = [code % 3, code / 3];

                Assert.All(Enumerable.Range(0, 4), pair => Assert.Equal(
                    change[inner.Apply(2, choice.Apply(2, family[1], pair % 2), pair / 2)],
                    inner.Apply(3, choice.Apply(3, family[2], change[pair % 2]), change[pair / 2])));
            }
        }
    }
}
