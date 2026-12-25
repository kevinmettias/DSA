namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Whether a system has exactly one solution is decided differently for each kind of number. Exact numbers compare a pivot
// with 0, and rounded ones with the noise that rounding leaves. So a structure whose equations can be over any numbers
// takes the way to solve them as a parameter.
/// <summary>Solves as many linear equations as there are unknowns, over one kind of number.</summary>
/// <typeparam name="TNumber">The numbers.</typeparam>
public interface IElimination<TNumber>
{
    /// <summary>Solves a system of equations.</summary>
    /// <param name="matrix">The coefficients, an equation in each row.</param>
    /// <param name="right">The right side of each equation.</param>
    /// <returns>The solution, or <see langword="null"/> when there is none or more than one.</returns>
    static abstract TNumber[]? Solve(TNumber[,] matrix, IReadOnlyList<TNumber> right);
}
