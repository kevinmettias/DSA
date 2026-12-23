namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A satisfaction relation between structures and formulas.</summary>
public interface ISatisfaction
{
    /// <summary>Decides whether a structure satisfies a formula.</summary>
    /// <param name="structure">The structure.</param>
    /// <param name="formula">The formula.</param>
    /// <param name="assignment">The variable assignment.</param>
    /// <returns>True when the structure satisfies the formula.</returns>
    bool Satisfies(IStructure structure, IFormula formula, IReadOnlyDictionary<string, int> assignment);
}
