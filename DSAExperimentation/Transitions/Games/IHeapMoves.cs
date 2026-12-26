namespace DSAExperimentation.Transitions.Games;

/// <summary>The moves of a game played on heaps, where a move changes one heap and leaves smaller ones.</summary>
public interface IHeapMoves
{
    /// <summary>Lists what the moves from one heap are worth.</summary>
    /// <param name="heap">The heap's size, at least 1.</param>
    /// <param name="numbers">The Grundy numbers of the smaller heaps, by size.</param>
    /// <param name="worth">Where to add, for each move, the nim-sum of the numbers of the heaps it leaves.</param>
    static abstract void AddWorth(int heap, ReadOnlySpan<int> numbers, List<int> worth);
}
