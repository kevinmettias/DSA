namespace DSAExperimentation.Domain.Mathematics.Relation;

// A set of the ordinals below some λ is a word of length λ over the letters "in" and "out". The words here are built from
// single letters by writing words one after another and by repeating a word ω times or ω₁ times, so each is a finite text,
// although λ need not even be countable. A letter carries one bit for each of several sets, so a word can hold them all.
//
// A set is unbounded when it has elements beyond every place, closed when it contains each limit of its elements, and a
// club when it is both. A set is stationary when it meets every club. All of this can be read off the parts of a word:
// the end of a repetition is approached through copies of the repeated word, and of an ω₁ repetition the starts of the
// copies are themselves a club. That club decides everything there: the set contains a club when the copies start in it
// and misses one when they do not. So no word of this kind splits ω₁ into two stationary sets, though the axiom of choice
// provides such a split.
/// <summary>Sets of ordinals below a common bound, written as a word with infinite repetitions.</summary>
public sealed class OrdinalWord
{
    private readonly Func<int, Reading> _read;

    private OrdinalWord(Func<int, Reading> read) => _read = read;

    /// <summary>The word of a single place.</summary>
    /// <param name="sets">The sets that the place is in, one bit for each.</param>
    /// <returns>A word of length 1.</returns>
    public static OrdinalWord Letter(int sets) => new(set =>
    {
        var isIn = (sets >> set & 1) != 0;
        return new Reading(HasLast: true, isIn, isIn, !isIn, IsClosed: true, IsUnbounded: false, HasClub: false, MissesClub: false);
    });

    /// <summary>Writes words one after another.</summary>
    /// <param name="words">The words, at least one.</param>
    /// <returns>A word of the added lengths.</returns>
    public static OrdinalWord Concatenate(params IReadOnlyList<OrdinalWord> words)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentOutOfRangeException.ThrowIfZero(words.Count, nameof(words));
        return new OrdinalWord(set => words.Select(word => word._read(set)).Aggregate(After));
    }

    /// <summary>Writes this word once for each natural number.</summary>
    /// <returns>A word of ω times the length.</returns>
    public OrdinalWord Forever() => new(set =>
    {
        // The elements, if they go on, contain a sequence that climbs to the end. It has no limit before, so it is a club.
        var word = _read(set);
        return word with
        {
            HasLast = false,
            IsClosed = After(word, word).IsClosed,
            IsUnbounded = word.HasElement,
            HasClub = word.HasElement,
            MissesClub = word.HasGap,
        };
    });

    /// <summary>Writes this word once for each countable ordinal.</summary>
    /// <returns>A word of ω₁ times the length.</returns>
    public OrdinalWord Uncountably() => new(set =>
    {
        // Copies start at limits of copies, so once there are elements a closed set has the start of a copy among them.
        var word = _read(set);
        return word with
        {
            HasLast = false,
            IsClosed = After(word, word).IsClosed && (!word.HasElement || word.StartsIn),
            IsUnbounded = word.HasElement,
            HasClub = word.StartsIn,
            MissesClub = !word.StartsIn,
        };
    });

    /// <summary>Whether a set contains every limit below the bound that its elements have.</summary>
    /// <param name="set">The bit of the set.</param>
    /// <returns>True for a closed set.</returns>
    public bool IsClosed(int set) => _read(set).IsClosed;

    /// <summary>Whether a set has elements beyond every place below a limit bound.</summary>
    /// <param name="set">The bit of the set.</param>
    /// <returns>True for an unbounded set.</returns>
    public bool IsUnbounded(int set) => AtLimit(set).IsUnbounded;

    /// <summary>Whether a set is closed and unbounded in a limit bound.</summary>
    /// <param name="set">The bit of the set.</param>
    /// <returns>True for a club.</returns>
    public bool IsClub(int set) => AtLimit(set) is { IsUnbounded: true, IsClosed: true };

    /// <summary>Whether a set has a club among its subsets.</summary>
    /// <param name="set">The bit of the set.</param>
    /// <returns>True when there is such a club.</returns>
    public bool ContainsClub(int set) => AtLimit(set).HasClub;

    /// <summary>Whether a set meets every club of a limit bound.</summary>
    /// <param name="set">The bit of the set.</param>
    /// <returns>True for a stationary set.</returns>
    public bool IsStationary(int set) => !AtLimit(set).MissesClub;

    private Reading AtLimit(int set) => _read(set) is { HasLast: false } reading
        ? reading
        : throw new InvalidOperationException("Below a successor there is no going on forever.");

    // Where one word meets the next, a new limit arises if the first had none at its end, and it is the next word's start.
    private static Reading After(Reading first, Reading second) => second with
    {
        StartsIn = first.StartsIn,
        HasElement = first.HasElement || second.HasElement,
        HasGap = first.HasGap || second.HasGap,
        IsClosed = first.IsClosed && second.IsClosed && (!first.IsUnbounded || second.StartsIn),
    };

    // What is known of one set in a word. The last three say something of words without a last letter only.
    private readonly record struct Reading(
        bool HasLast, bool StartsIn, bool HasElement, bool HasGap, bool IsClosed, bool IsUnbounded, bool HasClub, bool MissesClub);
}
