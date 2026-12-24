using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids.Groups;

public sealed partial class FiniteGroupTests
{
    private static readonly FiniteGroup<int> C4 = new([0, 1, 2, 3], (left, right) => (left + right) % 4);

    private static readonly FiniteGroup<(int, int)> Klein = new(
        [(0, 0), (0, 1), (1, 0), (1, 1)], (left, right) => (left.Item1 ^ right.Item1, left.Item2 ^ right.Item2));

    [Fact]
    public void SatisfiesLaws_TheTwoGroupsOfOrderFour_Do()
    {
        Assert.True(C4.SatisfiesLaws());
        Assert.True(Klein.SatisfiesLaws());
    }

    // Empty; a repeated element; not closed; no inverse for 0; no two-sided identity; no associativity.
    [Fact]
    public void SatisfiesLaws_BrokenOneLawAtATime_DoesNot()
    {
        Assert.False(new FiniteGroup<int>([], (left, _) => left).SatisfiesLaws());
        Assert.False(new FiniteGroup<int>([0, 0], (_, _) => 0).SatisfiesLaws());
        Assert.False(new FiniteGroup<int>([-1, 0, 1], (left, right) => left + right).SatisfiesLaws());
        Assert.False(new FiniteGroup<int>([0, 1, 2, 3], (left, right) => left * right % 4).SatisfiesLaws());
        Assert.False(new FiniteGroup<int>([0, 1], (left, _) => left).SatisfiesLaws());

        // A loop of five elements: a Latin square with an identity and inverses that does not associate.
        int[][] loop = [[0, 1, 2, 3, 4], [1, 0, 3, 4, 2], [2, 4, 0, 1, 3], [3, 2, 4, 0, 1], [4, 3, 1, 2, 0]];
        Assert.False(new FiniteGroup<int>([0, 1, 2, 3, 4], (left, right) => loop[left][right]).SatisfiesLaws());
    }

    [Fact]
    public void IsHomomorphismTo_AsksForTheTargetsElementsAndItsProducts()
    {
        Assert.True(C4.IsHomomorphismTo(C4, value => 3 * value % 4));
        Assert.True(Klein.IsHomomorphismTo(C4, value => 2 * value.Item1));
        Assert.False(C4.IsHomomorphismTo(Klein, value => (value / 2, value % 2)));
        Assert.False(C4.IsHomomorphismTo(C4, value => value + 4));
    }
}
