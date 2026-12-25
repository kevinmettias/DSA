using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// A proof of A → B turns a proof of A into one of B, which is what a function does. Read this way, an assumption is a variable,
// introducing an implication is an abstraction over the assumption it discharges, and eliminating one is an application. Types
// are the formulas, and a term has a type exactly when it is a proof of it (Curry and Howard).
/// <summary>The correspondence between typed lambda terms and natural-deduction proofs of implications.</summary>
public static class ProofTerms
{
    /// <summary>The formula a type stands for.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The formula, with an implication for each function type.</returns>
    public static PropositionalFormula FormulaOf(SimpleType type) => type switch
    {
        BaseType basic => new PropositionalAtom(basic.Name),
        FunctionType function => new PropositionalImplies(FormulaOf(function.Domain), FormulaOf(function.Codomain)),
        _ => throw new ArgumentException("Unknown type.", nameof(type)),
    };

    /// <summary>The type a formula stands for.</summary>
    /// <param name="formula">The formula.</param>
    /// <returns>The type, with a function type for each implication.</returns>
    public static SimpleType TypeOf(PropositionalFormula formula) => formula switch
    {
        PropositionalAtom atom => new BaseType(atom.Name),
        PropositionalImplies implication => new FunctionType(TypeOf(implication.Left), TypeOf(implication.Right)),
        _ => throw new ArgumentException("Unknown formula.", nameof(formula)),
    };

    /// <summary>Writes a term as a derivation of its type.</summary>
    /// <param name="context">The types of the free variables, which become assumptions that stay open.</param>
    /// <param name="term">The term.</param>
    /// <returns>The lines, with the conclusion last.</returns>
    /// <exception cref="ArgumentException">The term has no type.</exception>
    public static IReadOnlyList<NaturalDeductionLine> DerivationOf(IReadOnlyDictionary<string, SimpleType> context, LambdaTerm term)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(term);
        var lines = new List<NaturalDeductionLine>();
        var assumptions = new Dictionary<string, int>(StringComparer.Ordinal);
        LineOf(term);
        return lines;

        int Write(string rule, PropositionalFormula formula, int[] premises, int? discharged = null)
        {
            lines.Add(new(rule, formula, premises, discharged));
            return lines.Count - 1;
        }

        int LineOf(LambdaTerm part)
        {
            switch (part)
            {
                case Variable variable:
                    if (!assumptions.TryGetValue(variable.Name, out var line))
                    {
                        assumptions[variable.Name] = line = context.TryGetValue(variable.Name, out var type)
                            ? Write(NaturalDeduction.Assume, FormulaOf(type), [])
                            : throw new ArgumentException($"The variable {variable.Name} has no type.", nameof(term));
                    }

                    return line;
                case Application application:
                    var function = LineOf(application.Function);
                    var argument = LineOf(application.Argument);

                    if (lines[function].Formula is not PropositionalImplies implication || implication.Left != lines[argument].Formula)
                    {
                        throw new ArgumentException("A function is applied to something that is not of its type.", nameof(term));
                    }

                    return Write(NaturalDeduction.Elimination, implication.Right, [function, argument]);
                case Abstraction abstraction:
                    var isHidden = assumptions.TryGetValue(abstraction.Parameter, out var hidden);
                    var parameter = Write(NaturalDeduction.Assume, FormulaOf(abstraction.ParameterType), []);
                    assumptions[abstraction.Parameter] = parameter;
                    var body = LineOf(abstraction.Body);
                    assumptions.Remove(abstraction.Parameter);

                    if (isHidden)
                    {
                        assumptions[abstraction.Parameter] = hidden;
                    }

                    return Write(
                        NaturalDeduction.Introduction, new PropositionalImplies(lines[parameter].Formula, lines[body].Formula), [body], parameter);
                default:
                    throw new ArgumentException("Unknown term.", nameof(term));
            }
        }
    }

    /// <summary>Reads a derivation as a term whose type is its conclusion.</summary>
    /// <param name="lines">The derivation.</param>
    /// <returns>The term, with the variable x3 for the assumption on line 3; the open assumptions are its free variables.</returns>
    /// <exception cref="ArgumentException">A line does not follow by its rule, or there is none.</exception>
    public static LambdaTerm TermOf(IReadOnlyList<NaturalDeductionLine> lines)
    {
        if (NaturalDeduction.OpenAssumptions(lines) is null)
        {
            throw new ArgumentException("The lines are no derivation.", nameof(lines));
        }

        var terms = new List<LambdaTerm>();

        foreach (var line in lines)
        {
            terms.Add(line.Rule switch
            {
                NaturalDeduction.Assume => new Variable(NameOf(terms.Count)),
                NaturalDeduction.Elimination => new Application(terms[line.Premises[0]], terms[line.Premises[1]]),
                _ => new Abstraction(NameOf(line.Discharged!.Value), TypeOf(lines[line.Discharged.Value].Formula), terms[line.Premises[0]]),
            });
        }

        return terms[^1];

        static string NameOf(int assumption) => $"x{assumption}";
    }
}
