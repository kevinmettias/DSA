namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The Boolean semiring: Add is or, Multiply is and, so a closure over it is reachability - Warshall's
// transitive closure, the special case Floyd's algorithm generalized.
/// <summary>The Boolean semiring: Add is logical or, Multiply is logical and; reachability.</summary>
public readonly struct BooleanSemiring : ISelectiveSemiring<bool>
{
    /// <summary>False: not reachable.</summary>
    public static bool Zero => false;

    /// <summary>True: every vertex reaches itself by the empty path.</summary>
    public static bool One => true;

    /// <summary>0: extending is exact.</summary>
    public static double MultiplyRoundoff => 0;

    /// <summary>Reachable along either way.</summary>
    /// <param name="left">One way.</param>
    /// <param name="right">The other way.</param>
    /// <returns>Whether either reaches.</returns>
    public static bool Add(bool left, bool right) => left | right;

    /// <summary>Reachable along both steps in turn.</summary>
    /// <param name="left">The first step.</param>
    /// <param name="right">The second step.</param>
    /// <returns>Whether both reach.</returns>
    public static bool Multiply(bool left, bool right) => left & right;
}
