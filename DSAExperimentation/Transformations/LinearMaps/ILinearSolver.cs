namespace DSAExperimentation.Transformations.LinearMaps;

// What a factored matrix, a preconditioner and an implicit time step all need of one another: something
// that answers Ax = b for one A and many b. A preconditioner is the same promise kept roughly.
/// <summary>Solves a square system of linear equations for any right-hand side.</summary>
public interface ILinearSolver
{
    /// <summary>The number of equations and of unknowns.</summary>
    int Size { get; }

    /// <summary>Solves the system, exactly but for rounding unless the solver says otherwise.</summary>
    /// <param name="right">The right-hand sides.</param>
    /// <param name="solution">Receives the unknowns; it may be the same memory as <paramref name="right"/>.</param>
    void Solve(ReadOnlySpan<double> right, Span<double> solution);
}
