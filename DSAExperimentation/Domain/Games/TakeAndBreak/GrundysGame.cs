namespace DSAExperimentation.Domain.Games.TakeAndBreak;

// Grundy's game: a move splits one heap into two heaps of different sizes, taking nothing, so a heap of
// one or two counters is a dead end. No octal code states it, since every octal move takes a counter
// and none asks for the parts to differ; as a take-and-break code it is 4.0, taking nothing to leave
// two heaps, with the heaps left differing.
/// <summary>Grundy's game: split a heap into two heaps of different sizes.</summary>
public readonly struct GrundysGame : ITakeAndBreakRule
{
    /// <summary>Gets 4.0: taking nothing, leave two heaps.</summary>
    public static string Code => "4.0";

    /// <summary>Gets true: the two heaps must differ.</summary>
    public static bool HeapsLeftDiffer => true;
}
