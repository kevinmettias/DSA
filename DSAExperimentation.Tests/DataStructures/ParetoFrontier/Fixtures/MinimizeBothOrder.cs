using DSAExperimentation.DataStructures.ParetoFrontier;

namespace DSAExperimentation.Tests.DataStructures.ParetoFrontier.Fixtures;

// The skyline's usual order: every objective minimized, dominance strict in at least one. Both the
// hand cases and the brute-force differential insert candidates under this one order.
internal readonly struct MinimizeBothOrder : IParetoOrder<(int X, int Y)>
{
    public static bool IsDominantOver((int X, int Y) first, (int X, int Y) second) =>
        first.X <= second.X && first.Y <= second.Y && (first.X < second.X || first.Y < second.Y);
}
