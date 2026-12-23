namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Explicit finite-model-checking satisfaction engine.</summary>
public sealed class FiniteModelSatisfaction : ISatisfaction
{
    /// <inheritdoc/>
    public bool Satisfies(IStructure structure, IFormula formula, IReadOnlyDictionary<string, int> assignment)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentNullException.ThrowIfNull(assignment);
        return formula.Evaluate(structure, assignment);
    }
}
