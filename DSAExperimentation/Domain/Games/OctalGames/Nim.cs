namespace DSAExperimentation.Domain.Games.OctalGames;

// Nim, as Bouton solved it (1901): a move takes any positive number of counters from one heap, so
// every digit of its code is 3 (0.333...). A heap's Grundy number is its size, and a position is lost
// for the player to move under normal play exactly when its heaps' sizes exclusive-or to zero.
/// <summary>Nim: a move takes any number of counters from one heap.</summary>
public readonly struct Nim : IOctalCode
{
    /// <summary>Unbounded: a move may take a whole heap of any size.</summary>
    public static int LongestTake => int.MaxValue;

    /// <summary>Finds the digit for a take, which is 3 for every take: leave no heap or one.</summary>
    /// <param name="take">How many counters the move takes.</param>
    /// <returns><see cref="OctalDigit.LeavesNoHeap"/> and <see cref="OctalDigit.LeavesOneHeap"/>.</returns>
    public static OctalDigit DigitOf(int take) => OctalDigit.LeavesNoHeap | OctalDigit.LeavesOneHeap;
}
