using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Tests.Transitions.Games;

// Any game on heaps gets a table by saying what its moves from one heap are worth. Two that no code in the library
// writes down: taking a square number of counters, and halving, where a heap goes to any smaller heap of at least half.
public sealed class HeapGrundyTableTests
{
    private const int LargestHeap = 60;

    // OEIS A014586: the numbers of the game that takes a square number of counters.
    [Fact]
    public void NumberOf_WhenTakingSquares_IsThePublishedSequence()
    {
        int[] published = [0, 1, 0, 1, 2, 0, 1, 0, 1, 2, 0, 1, 0, 1, 2, 0, 1, 0, 1, 2, 0, 1, 0, 1, 2, 3, 2, 3, 4];

        var table = new HeapGrundyTable<TakingSquares>(published.Length - 1);

        Assert.Equal(published, Enumerable.Range(0, published.Length).Select(table.NumberOf));
    }

    [Fact]
    public void NumberOf_WhenAHeapMayLoseHalfAtMost_IsTheMexOfTheWindow()
    {
        var table = new HeapGrundyTable<LosingHalfAtMost>(LargestHeap);

        for (var heap = 1; heap <= LargestHeap; heap++)
        {
            var smaller = Enumerable.Range((heap + 1) / 2, heap / 2).Select(table.NumberOf).ToHashSet();

            Assert.Equal(Enumerable.Range(0, heap + 1).First(number => !smaller.Contains(number)), table.NumberOf(heap));
        }
    }

    [Fact]
    public void NumberOf_APosition_IsTheExclusiveOrOfItsHeaps()
    {
        var table = new HeapGrundyTable<TakingSquares>(LargestHeap);

        Assert.Equal(LargestHeap, table.LargestHeap);
        Assert.Equal(table.NumberOf(4) ^ table.NumberOf(25) ^ table.NumberOf(28), table.NumberOf([4, 25, 28]));
        Assert.Equal(0, table.NumberOf([]));
    }

    [Fact]
    public void Constructor_WithANegativeHeap_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new HeapGrundyTable<TakingSquares>(-1));

    private readonly struct TakingSquares : IHeapMoves
    {
        public static void AddWorth(int heap, ReadOnlySpan<int> numbers, List<int> worth)
        {
            for (var root = 1; root * root <= heap; root++)
            {
                worth.Add(numbers[heap - (root * root)]);
            }
        }
    }

    private readonly struct LosingHalfAtMost : IHeapMoves
    {
        public static void AddWorth(int heap, ReadOnlySpan<int> numbers, List<int> worth) =>
            worth.AddRange(numbers[((heap + 1) / 2)..heap]);
    }
}
