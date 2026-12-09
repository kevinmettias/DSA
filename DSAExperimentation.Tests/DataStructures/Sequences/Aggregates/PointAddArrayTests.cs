using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// PointAddArray, the plain array under addition: each member once; the range frontier's contract suite holds the laws.
public sealed partial class PointAddArrayTests
{
    private static readonly int[] Values = [3, 1, 4, 1, 5, 9, 2, 6];

    [Fact]
    public void Count_IsTheLength() => Assert.Equal(Values.Length, Build().Count);

    [Fact]
    public void Add_ThenQuery_SeesTheDelta()
    {
        var sums = Build();
        sums.Add(4, 10);

        Assert.Equal(25, sums.Query(3, 5));
    }

    [Fact]
    public void Query_TheWholeSequence_IsItsTotal() => Assert.Equal(31, Build().Query(0, Values.Length - 1));

    private static PointAddArray<int, Addition<int>> Build() => new(Values);
}
