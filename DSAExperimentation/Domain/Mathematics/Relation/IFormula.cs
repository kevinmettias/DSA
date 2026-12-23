namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A first-order formula over a finite relational signature.</summary>
public interface IFormula
{
    /// <summary>Evaluates the formula in a structure under a variable assignment.</summary>
    /// <param name="structure">The finite structure.</param>
    /// <param name="assignment">The variable assignment on domain elements.</param>
    /// <returns>The truth value.</returns>
    bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment);
}

/// <summary>A relation atom of a first-order formula.</summary>
/// <param name="relation">The relation name.</param>
/// <param name="variables">The variable names in argument order.</param>
public sealed class RelationFormula(string relation, params string[] variables) : IFormula
{
    /// <inheritdoc/>
    public bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(assignment);
        var arguments = new int[variables.Length];

        for (var index = 0; index < variables.Length; index++)
        {
            arguments[index] = assignment[variables[index]];
        }

        return structure.Holds(relation, arguments);
    }
}

/// <summary>A conjunction formula.</summary>
/// <param name="left">The left conjunct.</param>
/// <param name="right">The right conjunct.</param>
public sealed class AndFormula(IFormula left, IFormula right) : IFormula
{
    /// <inheritdoc/>
    public bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment) =>
        left.Evaluate(structure, assignment) && right.Evaluate(structure, assignment);
}

/// <summary>A negation formula.</summary>
/// <param name="inner">The negated formula.</param>
public sealed class NotFormula(IFormula inner) : IFormula
{
    /// <inheritdoc/>
    public bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment) =>
        !inner.Evaluate(structure, assignment);
}

/// <summary>An existential quantification over the finite domain.</summary>
/// <param name="variable">The bound variable.</param>
/// <param name="body">The quantified formula.</param>
public sealed class ExistsFormula(string variable, IFormula body) : IFormula
{
    /// <inheritdoc/>
    public bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment)
    {
        ArgumentNullException.ThrowIfNull(structure);

        foreach (var value in structure.Domain)
        {
            var extended = new Dictionary<string, int>(assignment) { [variable] = value };

            if (body.Evaluate(structure, extended))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>A universal quantification over the finite domain.</summary>
/// <param name="variable">The bound variable.</param>
/// <param name="body">The quantified formula.</param>
public sealed class ForAllFormula(string variable, IFormula body) : IFormula
{
    /// <inheritdoc/>
    public bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment)
    {
        ArgumentNullException.ThrowIfNull(structure);

        foreach (var value in structure.Domain)
        {
            var extended = new Dictionary<string, int>(assignment) { [variable] = value };

            if (!body.Evaluate(structure, extended))
            {
                return false;
            }
        }

        return true;
    }
}
