namespace DSAExperimentation.Domain.Games.OctalGames;

// An octal code's digit for one take: the set of heap counts the take may leave. Bit j allows leaving
// exactly j heaps, so the digit read as a number is the octal digit the code is written with: 1 to
// empty the heap, 2 to leave one smaller heap, 4 to split what remains into two non-empty heaps, and
// their sums up to 7. The hexadecimal games add an eighth for three heaps; IOctalCode stops at two.
/// <summary>An octal code's digit: the numbers of heaps a take may leave, as bits.</summary>
[Flags]
public enum OctalDigit
{
    /// <summary>The take is not allowed: digit 0.</summary>
    None = 0,

    /// <summary>The take may empty the heap, leaving none: bit 1.</summary>
    LeavesNoHeap = 1,

    /// <summary>The take may leave one smaller heap: bit 2.</summary>
    LeavesOneHeap = 2,

    /// <summary>The take may split what remains into two non-empty heaps: bit 4.</summary>
    LeavesTwoHeaps = 4,

    /// <summary>The take may leave no heap, one or two: digit 7.</summary>
    AnyRemainder = LeavesNoHeap | LeavesOneHeap | LeavesTwoHeaps,
}
