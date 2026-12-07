namespace DSAExperimentation.Domain.Games.TakeAndBreak;

// A take-and-break game's rules (Winning Ways): a move takes some counters from one heap, or none when
// the rules allow taking nothing, and leaves what remains as some number of non-empty heaps; the rules
// say, for each take, which numbers of heaps it may leave, and whether the heaps left must all differ
// in size. They are written as Guy and Smith's octal code widened: the k-th digit after the point says
// by its bits which numbers of heaps a take of k may leave, bit j for j heaps, and the digit before the
// point says the same for taking nothing, which must leave two heaps or more, or the move would change
// nothing. The digits are read in hexadecimal, so a take may leave up to three heaps: the octal games'
// digits stop at 7, two heaps, and the hexadecimal games' at F. Grundy's game takes nothing and splits
// a heap into two of different sizes, code 4.0 with the heaps left differing. Every take-and-break game
// is impartial and its heaps independent, so a position's Grundy number is the nim-sum of its heaps'.
// Leaving four heaps or more needs digits past F, which this notation does not write.
/// <summary>A take-and-break game's rules: a code in hexadecimal digits, and whether the heaps a move leaves must differ.</summary>
public interface ITakeAndBreakRule
{
    /// <summary>Gets the code: a digit for taking nothing, a point, and a digit for each take from one, each digit's bits the numbers of heaps that take may leave.</summary>
    static abstract string Code { get; }

    /// <summary>Gets whether the heaps a move leaves must all be of different sizes.</summary>
    static abstract bool HeapsLeftDiffer { get; }
}
