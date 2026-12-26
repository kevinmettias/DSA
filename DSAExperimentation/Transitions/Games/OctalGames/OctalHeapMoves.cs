using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Transitions.Games.OctalGames;

// An octal move leaves two heaps at most, and a heap that is not there has size 0 and number 0, so a move is worth the
// exclusive or of two entries. A code that splits has as many moves as the heap has counters, for each take.
/// <summary>The moves of an octal game.</summary>
/// <typeparam name="TCode">The game's code.</typeparam>
public readonly struct OctalHeapMoves<TCode> : IHeapMoves
    where TCode : struct, IOctalCode
{
    /// <inheritdoc/>
    public static void AddWorth(int heap, ReadOnlySpan<int> numbers, List<int> worth)
    {
        ArgumentNullException.ThrowIfNull(worth);
        var options = new List<OctalOption>();
        OctalGame<TCode>.AddOptions(heap, options);

        foreach (var option in options)
        {
            worth.Add(numbers[option.Smaller] ^ numbers[option.Larger]);
        }
    }
}
