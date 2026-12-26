using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Tests.Relations.Graphs;

public sealed class TransposedWeightsTests
{
    private static readonly int[,] Wide = { { 1, 2, 3 }, { 4, 5, 6 } };

    [Fact]
    public void Weight_ExchangesSourcesAndTargets()
    {
        var turned = new TransposedWeights<int, ArrayWeights<int>>(new(Wide));

        Assert.Equal((3, 2), (turned.SourceCount, turned.TargetCount));
        Assert.Equal(new[,] { { 1, 4 }, { 2, 5 }, { 3, 6 } }, WrittenWeights.AsTable<int, TransposedWeights<int, ArrayWeights<int>>>(turned));
    }

    [Fact]
    public void Weight_TurnedTwice_IsTheMatrixItself()
    {
        var turned = new TransposedWeights<int, ArrayWeights<int>>(new(Wide));

        Assert.Equal(
            Wide,
            WrittenWeights.AsTable<int, TransposedWeights<int, TransposedWeights<int, ArrayWeights<int>>>>(new(turned)));
    }

    // A matrix with no rows still says how wide it is, so its transpose has that many empty rows.
    [Fact]
    public void Weight_OfAMatrixWithoutRows_KeepsItsWidth()
    {
        var rows = WrittenWeights.AsRows<int, TransposedWeights<int, JaggedWeights<int>>>(new(new([], 3)));

        Assert.Equal([[], [], []], rows);
    }
}
