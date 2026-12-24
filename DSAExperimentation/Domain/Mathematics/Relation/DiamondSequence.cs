namespace DSAExperimentation.Domain.Mathematics.Relation;

// A diamond sequence makes one guess A(α) ⊆ α for each ordinal α below κ, and for every X ⊆ κ the guess is right, that is
// X ∩ α = A(α), at stationarily many α. Whether ω₁ has one cannot be settled by the usual axioms. Guesses can only be
// right at limits, though: at a successor the last element alone can always be chosen against the guess, whatever comes
// before it. The natural numbers after 0 are all successors, so every sequence of guesses on ω is missed everywhere.
/// <summary>The set that proves a sequence of guesses at subsets of the natural numbers wrong.</summary>
public static class DiamondSequence
{
    /// <summary>The set that no guess gets right.</summary>
    /// <param name="guess">Whether a number is in the guess at a place. Only numbers below the place are asked for.</param>
    /// <returns>A set of natural numbers that differs from the guess at n among the numbers below n, for every n above 0.</returns>
    public static Func<int, bool> Missed(Func<int, int, bool> guess)
    {
        ArgumentNullException.ThrowIfNull(guess);
        return number => !guess(number + 1, number);
    }
}
