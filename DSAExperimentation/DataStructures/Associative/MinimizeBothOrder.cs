using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.DataStructures.Associative;

// The skyline's usual order (program S, moved from the frontier tests when the staircase and the benchmark came to need
// it): both objectives minimized, one point dominating another when it is no worse in either and better in one.
/// <summary>The partial order on two-objective points with both objectives minimized.</summary>
public readonly struct MinimizeBothOrder : IParetoOrder<(int X, int Y)>, IStrictOrder<(int X, int Y)>
{
    /// <inheritdoc/>
    public static bool IsDominantOver((int X, int Y) first, (int X, int Y) second) =>
        first.X <= second.X && first.Y <= second.Y && first != second;

    /// <inheritdoc/>
    public static bool LessThan((int X, int Y) left, (int X, int Y) right) => IsDominantOver(left, right);
}
