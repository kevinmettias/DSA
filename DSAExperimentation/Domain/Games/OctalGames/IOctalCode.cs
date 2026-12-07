namespace DSAExperimentation.Domain.Games.OctalGames;

// An octal game's rules, written as its code (Guy and Smith, 1956). The game is played on heaps of
// counters: a move takes some counters from one heap and leaves what remains of that heap as no heap,
// one heap or two heaps. The code's k-th digit says which of those a move taking k counters may do, a
// bit for each (OctalDigit), so every digit is octal, 0 to 7, and the code is written 0.d1d2d3...
// Nim lets any take leave no heap or one, so every digit is 3; Kayles, 0.77, knocks down one pin or two
// adjacent pins and may leave the row in two; the subtraction games are the codes whose digits are 3 or
// 0. Every octal game is impartial and its heaps are independent, so a position's Grundy number is the
// exclusive or of its heaps' numbers (the Sprague-Grundy theorem), and a heap's number depends only on
// its size.
//
// This is the most general form that stays a code of digits. Games that split a heap without taking
// from it (Grundy's game), that split into unequal parts only, or that leave more than two heaps (the
// hexadecimal games) are outside it.
/// <summary>An octal game's code: for each number of counters a move takes, how many heaps it may leave.</summary>
public interface IOctalCode
{
    /// <summary>The most counters one move may take; every digit beyond it is zero.</summary>
    static abstract int LongestTake { get; }

    /// <summary>Finds the code's digit for a take.</summary>
    /// <param name="take">How many counters the move takes, from 1 to <see cref="LongestTake"/>.</param>
    /// <returns>The digit: the heap counts the take may leave, as bits, which read as a number is 0 to 7.</returns>
    static abstract OctalDigit DigitOf(int take);
}
