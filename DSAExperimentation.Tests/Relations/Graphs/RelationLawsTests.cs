using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Tests.Relations.Graphs;

// Every relation on up to four elements is tried, and the counts are the known ones.
public sealed class RelationLawsTests
{
    [Fact]
    public void IsEquivalence_CountsTheWaysToDivideASet() =>
        Assert.Equal([1, 1, 2, 5, 15], Counts(relation => RelationLaws.IsEquivalence(relation)));

    [Fact]
    public void IsPartialOrder_CountsTheOrders() =>
        Assert.Equal([1, 1, 3, 19, 219], Counts(relation => RelationLaws.IsPartialOrder(relation)));

    // A strict order is a partial one without its diagonal, so there are as many.
    [Fact]
    public void IsStrictOrder_CountsTheOrders() =>
        Assert.Equal([1, 1, 3, 19, 219], Counts(relation => RelationLaws.IsStrictOrder(relation)));

    [Fact]
    public void IsTransitive_CountsTheTransitiveRelations() =>
        Assert.Equal([1, 2, 13, 171, 3994], Counts(relation => RelationLaws.IsTransitive(relation)));

    [Fact]
    public void IsReflexiveAndIsIrreflexive_LeaveThePairsBesideTheDiagonalFree()
    {
        Assert.Equal([1, 1, 4, 64, 4096], Counts(relation => RelationLaws.IsReflexive(relation)));
        Assert.Equal([1, 1, 4, 64, 4096], Counts(relation => RelationLaws.IsIrreflexive(relation)));
    }

    [Fact]
    public void IsSymmetricAndIsAntisymmetric_ChooseForEachPairOfElements()
    {
        Assert.Equal([1, 2, 8, 64, 1024], Counts(relation => RelationLaws.IsSymmetric(relation)));
        Assert.Equal([1, 2, 12, 216, 11664], Counts(relation => RelationLaws.IsAntisymmetric(relation)));
    }

    [Fact]
    public void Laws_OfARelationBetweenTwoSets_AreRefused() =>
        Assert.Throws<ArgumentException>(() => RelationLaws.IsReflexive(new ArrayWeights<bool>(new bool[2, 3])));

    // How many relations on 0, 1, 2, 3 and 4 elements keep the law.
    private static int[] Counts(Func<ArrayWeights<bool>, bool> keepsTheLaw) =>
        [.. Enumerable.Range(0, 5).Select(size => Enumerable.Range(0, 1 << (size * size)).Count(chosen => keepsTheLaw(Relation(size, chosen))))];

    private static ArrayWeights<bool> Relation(int size, int chosen)
    {
        var related = new bool[size, size];

        for (var pair = 0; pair < size * size; pair++)
        {
            related[pair / size, pair % size] = (chosen >> pair & 1) != 0;
        }

        return new(related);
    }
}
