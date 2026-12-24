namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Quantifier elimination for the small Presburger linear-equation fragment.</summary>
public static class PresburgerElimination
{
    /// <summary>Decides ∃x ∈ Z : coefficient*x = constant by eliminating the quantifier.</summary>
    /// <param name="coefficient">The integer coefficient.</param>
    /// <param name="constant">The integer constant.</param>
    /// <returns>True when an integer solution exists.</returns>
    public static bool ExistsSolution(int coefficient, int constant)
    {
        if (coefficient == 0)
        {
            return constant == 0;
        }

        return (long)constant % coefficient == 0;
    }
}
