namespace DSAExperimentation.Domain.Mathematics.ModelTheory;

/// <summary>A signature names the relation symbols interpreted by structures.</summary>
public interface ISignature
{
    /// <summary>The relation symbol names.</summary>
    IReadOnlyList<string> RelationNames { get; }
}

/// <summary>A finite signature listing its relation symbols.</summary>
/// <param name="relationNames">The relation symbol names.</param>
public sealed class FiniteSignature(params string[] relationNames) : ISignature
{
    /// <inheritdoc/>
    public IReadOnlyList<string> RelationNames { get; } = [.. relationNames];
}

/// <summary>A finite relational structure.</summary>
public interface IStructure
{
    /// <summary>The finite domain elements.</summary>
    IReadOnlyList<int> Domain { get; }

    /// <summary>Evaluates a relation symbol on a tuple of domain elements.</summary>
    /// <param name="relation">The relation name.</param>
    /// <param name="arguments">The tuple arguments.</param>
    /// <returns>True when the tuple is in the relation.</returns>
    bool Holds(string relation, IReadOnlyList<int> arguments);
}

/// <summary>A first-order formula over a finite relational signature.</summary>
public interface IFormula
{
    /// <summary>Evaluates the formula in a structure under a variable assignment.</summary>
    /// <param name="structure">The finite structure.</param>
    /// <param name="assignment">The variable assignment on domain elements.</param>
    /// <returns>The truth value.</returns>
    bool Evaluate(IStructure structure, IReadOnlyDictionary<string, int> assignment);
}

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

/// <summary>A finite-signature structure with an explicit relation table.</summary>
public sealed class FiniteStructure : IStructure
{
    private readonly Dictionary<(string Relation, string Tuple), bool> _relations = [];

    /// <summary>Builds a structure over the given finite domain.</summary>
    /// <param name="domain">The domains elements.</param>
    public FiniteStructure(IReadOnlyList<int> domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        Domain = [.. domain];
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> Domain { get; }

    /// <summary>Adds a tuple to a relation.</summary>
    /// <param name="relation">The relation name.</param>
    /// <param name="tuple">The tuple elements.</param>
    public void Add(string relation, params int[] tuple) =>
        _relations[(relation, string.Join(",", tuple))] = true;

    /// <inheritdoc/>
    public bool Holds(string relation, IReadOnlyList<int> arguments) =>
        _relations.TryGetValue((relation, string.Join(",", arguments)), out var present) && present;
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

        return constant % coefficient == 0;
    }
}

/// <summary>Documented model-theory theorems left outside finite computation.</summary>
public static class ModelTheoryTheorems
{
    /// <summary>Compactness is documented, not computed.</summary>
    public const string Compactness = "A theory is finitely satisfiable iff it is satisfiable.";

    /// <summary>Löwenheim-Skolem is documented.</summary>
    public const string LowenheimSkolem = "First-order theories with an infinite model have models of every infinite cardinality.";

    /// <summary>Morley categoricity is documented.</summary>
    public const string Morley = "Morley's categoricity theorem characterizes uncountably categorical theories.";
}
