namespace DSAExperimentation.Transitions.Scheduling;

// Leitner's card boxes (Leitner 1972). The cards of a box are reviewed together every so many days. A
// right answer moves a card into the next box, where it waits longer, and a wrong answer puts it back
// into the first. The memory of a card is the index of its box.
/// <summary>The review rule of a row of card boxes, each waiting longer than the one before.</summary>
public sealed class LeitnerBoxes : IReviewRule<int, bool>
{
    private const string NotLongerEachTimeMessage = "There must be at least one box, the first waiting at least a day and each longer than the one before.";

    private readonly int[] _days;

    /// <summary>Sets up the boxes.</summary>
    /// <param name="days">The days each box waits, from the first box to the last.</param>
    /// <exception cref="ArgumentException">There is no box, the first waits less than a day, or one waits no longer than the box before it.</exception>
    public LeitnerBoxes(IReadOnlyList<int> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        _days = [.. days];

        if (_days is [] or [< 1, ..] || _days.Zip(_days.Skip(1)).Any(pair => pair.First >= pair.Second))
        {
            throw new ArgumentException(NotLongerEachTimeMessage, nameof(days));
        }
    }

    /// <inheritdoc/>
    public int Fresh => 0;

    /// <inheritdoc/>
    public int After(int memory, bool grade) => grade ? Math.Min(memory + 1, _days.Length - 1) : Fresh;

    /// <inheritdoc/>
    public int IntervalOf(int memory) => _days[memory];

    /// <inheritdoc/>
    public bool AsksAgain(bool grade) => false;
}
