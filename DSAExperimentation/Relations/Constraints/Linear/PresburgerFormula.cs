using System.Numerics;

namespace DSAExperimentation.Relations.Constraints.Linear;

// What can be said about the integers with addition and order but without multiplication (Presburger, 1929). Divisibility by a fixed
// number has to be among the simple statements: it is what is left of "there is a y with x = 2y" when the y is gone.
/// <summary>A formula about sums of integers.</summary>
public abstract record PresburgerFormula
{
    /// <summary>The formula that always holds.</summary>
    public static PresburgerFormula True { get; } = new PresburgerPositive(1);

    /// <summary>The formula that never holds.</summary>
    public static PresburgerFormula False { get; } = new PresburgerPositive(0);

    /// <summary>Says that one term is less than another.</summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The second term.</param>
    /// <returns>The formula.</returns>
    public static PresburgerFormula Less(LinearTerm left, LinearTerm right) => new PresburgerPositive(right - left);

    /// <summary>Says that one term is not greater than another.</summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The second term.</param>
    /// <returns>The formula.</returns>
    public static PresburgerFormula AtMost(LinearTerm left, LinearTerm right) => Less(left, right + 1);

    /// <summary>Says that two terms are equal.</summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The second term.</param>
    /// <returns>The formula.</returns>
    public static PresburgerFormula Same(LinearTerm left, LinearTerm right) => AtMost(left, right) & AtMost(right, left);

    /// <summary>Says that a number divides a term.</summary>
    /// <param name="divisor">The number, at least 1.</param>
    /// <param name="term">The term.</param>
    /// <returns>The formula.</returns>
    public static PresburgerFormula Divides(BigInteger divisor, LinearTerm term)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(divisor, BigInteger.One);
        return new PresburgerDivisible(divisor, term, Holds: true);
    }

    /// <summary>Says that some integer in the place of a variable makes a formula hold.</summary>
    /// <param name="variable">The variable's number.</param>
    /// <param name="body">The formula.</param>
    /// <returns>The quantified formula.</returns>
    public static PresburgerFormula Exists(int variable, PresburgerFormula body) => new PresburgerExists(variable, body);

    /// <summary>Says that every integer in the place of a variable makes a formula hold.</summary>
    /// <param name="variable">The variable's number.</param>
    /// <param name="body">The formula.</param>
    /// <returns>The quantified formula.</returns>
    public static PresburgerFormula ForAll(int variable, PresburgerFormula body) => !Exists(variable, !body);

    /// <summary>Says that both formulas hold.</summary>
    /// <param name="left">The first formula.</param>
    /// <param name="right">The second formula.</param>
    public static PresburgerFormula operator &(PresburgerFormula left, PresburgerFormula right) => new PresburgerBoth(left, right);

    /// <summary>Says that at least one of the formulas holds.</summary>
    /// <param name="left">The first formula.</param>
    /// <param name="right">The second formula.</param>
    public static PresburgerFormula operator |(PresburgerFormula left, PresburgerFormula right) => new PresburgerEither(left, right);

    /// <summary>Says that a formula does not hold.</summary>
    /// <param name="body">The formula.</param>
    public static PresburgerFormula operator !(PresburgerFormula body) => new PresburgerNot(body);
}

/// <summary>Says that a term is greater than 0.</summary>
/// <param name="Term">The term.</param>
public sealed record PresburgerPositive(LinearTerm Term) : PresburgerFormula;

/// <summary>Says that a number divides a term, or that it does not.</summary>
/// <param name="Divisor">The number, at least 1.</param>
/// <param name="Term">The term.</param>
/// <param name="Holds">Whether it divides.</param>
public sealed record PresburgerDivisible(BigInteger Divisor, LinearTerm Term, bool Holds) : PresburgerFormula;

/// <summary>Says that two formulas hold.</summary>
/// <param name="Left">The first formula.</param>
/// <param name="Right">The second formula.</param>
public sealed record PresburgerBoth(PresburgerFormula Left, PresburgerFormula Right) : PresburgerFormula;

/// <summary>Says that at least one of two formulas holds.</summary>
/// <param name="Left">The first formula.</param>
/// <param name="Right">The second formula.</param>
public sealed record PresburgerEither(PresburgerFormula Left, PresburgerFormula Right) : PresburgerFormula;

/// <summary>Says that a formula does not hold.</summary>
/// <param name="Body">The formula.</param>
public sealed record PresburgerNot(PresburgerFormula Body) : PresburgerFormula;

/// <summary>Says that some integer makes a formula hold.</summary>
/// <param name="Variable">The number of the variable the integer is put for.</param>
/// <param name="Body">The formula.</param>
public sealed record PresburgerExists(int Variable, PresburgerFormula Body) : PresburgerFormula;
