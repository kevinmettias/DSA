namespace DSAExperimentation.Transformations.LinearMaps.Krylov;

// Jacobi's preconditioner. It undoes the units the unknowns are written in, and nothing else: on a matrix
// whose diagonal is constant it changes no step.
/// <summary>Solves with the diagonal of a matrix alone.</summary>
/// <param name="diagonal">The diagonal, no entry of it 0.</param>
public sealed class DiagonalSolver(double[] diagonal) : ILinearSolver
{
    private readonly double[] _inverses = [.. diagonal.Select(entry => entry != 0 ? 1 / entry : throw new ArgumentException("No entry may be 0.", nameof(diagonal)))];

    /// <inheritdoc/>
    public int Size => _inverses.Length;

    /// <inheritdoc/>
    public void Solve(ReadOnlySpan<double> right, Span<double> solution)
    {
        Vectors.RequireSize(Size, right.Length, solution.Length);

        for (var index = 0; index < Size; index++)
        {
            solution[index] = right[index] * _inverses[index];
        }
    }
}
