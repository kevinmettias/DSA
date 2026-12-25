namespace DSAExperimentation.Transformations.LinearMaps.Krylov;

/// <summary>Solves with the matrix that changes nothing: the preconditioner of a method that has none.</summary>
/// <param name="size">The number of unknowns.</param>
public readonly struct IdentitySolver(int size) : ILinearSolver
{
    /// <inheritdoc/>
    public int Size => size;

    /// <inheritdoc/>
    public void Solve(ReadOnlySpan<double> right, Span<double> solution) => right.CopyTo(solution);
}
