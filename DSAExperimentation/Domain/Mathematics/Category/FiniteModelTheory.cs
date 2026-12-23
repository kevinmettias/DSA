namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A finite first-order or monadic-second-order formula AST.</summary>
public abstract record FiniteFormula;

/// <summary>An atomic edge relation E(left, right).</summary>
/// <param name="Left">The left variable name.</param>
/// <param name="Right">The right variable name.</param>
public sealed record EdgeFormula(string Left, string Right) : FiniteFormula;

/// <summary>Set membership X(variable) for a monadic set variable.</summary>
/// <param name="SetName">The set variable name.</param>
/// <param name="Variable">The element variable name.</param>
public sealed record MemberFormula(string SetName, string Variable) : FiniteFormula;

/// <summary>Variable equality.</summary>
/// <param name="Left">The left variable name.</param>
/// <param name="Right">The right variable name.</param>
public sealed record EqualFormula(string Left, string Right) : FiniteFormula;

/// <summary>Logical negation.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record NotFormula(FiniteFormula Inner) : FiniteFormula;

/// <summary>Logical conjunction.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record AndFormula(FiniteFormula Left, FiniteFormula Right) : FiniteFormula;

/// <summary>Logical disjunction.</summary>
/// <param name="Left">The left disjunct.</param>
/// <param name="Right">The right disjunct.</param>
public sealed record OrFormula(FiniteFormula Left, FiniteFormula Right) : FiniteFormula;

/// <summary>Existential first-order quantification.</summary>
/// <param name="Variable">The bound variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record ExistsFormula(string Variable, FiniteFormula Body) : FiniteFormula;

/// <summary>Universal first-order quantification.</summary>
/// <param name="Variable">The bound variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record ForallFormula(string Variable, FiniteFormula Body) : FiniteFormula;

/// <summary>Existential monadic second-order quantification over subsets.</summary>
/// <param name="SetName">The bound set variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record ExistsSetFormula(string SetName, FiniteFormula Body) : FiniteFormula;

/// <summary>Universal monadic second-order quantification over subsets.</summary>
/// <param name="SetName">The bound set variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record ForallSetFormula(string SetName, FiniteFormula Body) : FiniteFormula;

/// <summary>Finite-model evaluator for first-order logic with monadic second-order quantifiers.</summary>
public static class FiniteModelTheory
{
    /// <summary>Evaluates a formula on a finite graph structure.</summary>
    /// <param name="graph">The graph adjacency matrix.</param>
    /// <param name="formula">The formula.</param>
    /// <param name="variables">Optional initial first-order assignments.</param>
    /// <param name="sets">Optional initial monadic set interpretations (bitmasks).</param>
    /// <returns>True when the structure satisfies the formula.</returns>
    public static bool Satisfies(
        bool[][] graph,
        FiniteFormula formula,
        IReadOnlyDictionary<string, int>? variables = null,
        IReadOnlyDictionary<string, ulong>? sets = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var size = graph.Length;
        if (size == 0 || graph.Any(row => row.Length != size))
        {
            throw new ArgumentException("Graph must be a nonempty square adjacency matrix.", nameof(graph));
        }

        if (size > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(graph), "The finite model checker supports at most 20 vertices.");
        }

        var environment = variables is null
            ? new Dictionary<string, int>(StringComparer.Ordinal)
            : new Dictionary<string, int>(variables, StringComparer.Ordinal);
        var setEnvironment = sets is null
            ? new Dictionary<string, ulong>(StringComparer.Ordinal)
            : new Dictionary<string, ulong>(sets, StringComparer.Ordinal);
        return Evaluate(graph, formula, environment, setEnvironment);
    }

    private static bool Evaluate(
        bool[][] graph,
        FiniteFormula formula,
        Dictionary<string, int> variables,
        Dictionary<string, ulong> sets)
    {
        switch (formula)
        {
            case EdgeFormula edge:
            {
                var left = Variable(variables, edge.Left);
                var right = Variable(variables, edge.Right);
                return graph[left][right];
            }
            case MemberFormula member:
            {
                var value = Variable(variables, member.Variable);
                if (!sets.TryGetValue(member.SetName, out var mask))
                {
                    throw new InvalidOperationException($"Unbound set variable {member.SetName}.");
                }

                return ((mask >> value) & 1) == 1;
            }
            case EqualFormula equal:
                return Variable(variables, equal.Left) == Variable(variables, equal.Right);
            case NotFormula negation:
                return !Evaluate(graph, negation.Inner, variables, sets);
            case AndFormula conjunction:
                return Evaluate(graph, conjunction.Left, variables, sets)
                    && Evaluate(graph, conjunction.Right, variables, sets);
            case OrFormula disjunction:
                return Evaluate(graph, disjunction.Left, variables, sets)
                    || Evaluate(graph, disjunction.Right, variables, sets);
            case ExistsFormula exists:
            {
                var previous = variables.TryGetValue(exists.Variable, out var old) ? old : (int?)null;
                for (var value = 0; value < graph.Length; value++)
                {
                    variables[exists.Variable] = value;
                    if (Evaluate(graph, exists.Body, variables, sets))
                    {
                        Restore(variables, exists.Variable, previous);
                        return true;
                    }
                }

                Restore(variables, exists.Variable, previous);
                return false;
            }
            case ForallFormula forall:
            {
                var previous = variables.TryGetValue(forall.Variable, out var old) ? old : (int?)null;
                for (var value = 0; value < graph.Length; value++)
                {
                    variables[forall.Variable] = value;
                    if (!Evaluate(graph, forall.Body, variables, sets))
                    {
                        Restore(variables, forall.Variable, previous);
                        return false;
                    }
                }

                Restore(variables, forall.Variable, previous);
                return true;
            }
            case ExistsSetFormula existsSet:
            {
                var previous = sets.TryGetValue(existsSet.SetName, out var old) ? old : (ulong?)null;
                var count = 1UL << graph.Length;
                for (ulong mask = 0; mask < count; mask++)
                {
                    sets[existsSet.SetName] = mask;
                    if (Evaluate(graph, existsSet.Body, variables, sets))
                    {
                        RestoreSet(sets, existsSet.SetName, previous);
                        return true;
                    }
                }

                RestoreSet(sets, existsSet.SetName, previous);
                return false;
            }
            case ForallSetFormula forallSet:
            {
                var previous = sets.TryGetValue(forallSet.SetName, out var old) ? old : (ulong?)null;
                var count = 1UL << graph.Length;
                for (ulong mask = 0; mask < count; mask++)
                {
                    sets[forallSet.SetName] = mask;
                    if (!Evaluate(graph, forallSet.Body, variables, sets))
                    {
                        RestoreSet(sets, forallSet.SetName, previous);
                        return false;
                    }
                }

                RestoreSet(sets, forallSet.SetName, previous);
                return true;
            }
            default:
                throw new NotSupportedException("Unknown finite formula node.");
        }
    }

    private static int Variable(Dictionary<string, int> variables, string name) =>
        variables.TryGetValue(name, out var value)
            ? value
            : throw new InvalidOperationException($"Unbound variable {name}.");

    private static void Restore(Dictionary<string, int> variables, string name, int? previous)
    {
        if (previous.HasValue)
        {
            variables[name] = previous.Value;
        }
        else
        {
            variables.Remove(name);
        }
    }

    private static void RestoreSet(Dictionary<string, ulong> sets, string name, ulong? previous)
    {
        if (previous.HasValue)
        {
            sets[name] = previous.Value;
        }
        else
        {
            sets.Remove(name);
        }
    }
}

/// <summary>Finite ESO logic-capture witness for graph 3-colourability.</summary>
public static class FiniteLogicCapture
{
    /// <summary>The existential monadic second-order formula defining proper 3-colouring.</summary>
    /// <returns>The finite formula.</returns>
    public static FiniteFormula ThreeColouringFormula()
    {
        static FiniteFormula Member(string set, string variable) => new MemberFormula(set, variable);
        static FiniteFormula NotBoth(string first, string second) =>
            new NotFormula(new AndFormula(new MemberFormula(first, "x"), new MemberFormula(second, "x")));

        return new ExistsSetFormula("R",
            new ExistsSetFormula("G",
                new ExistsSetFormula("B",
                    new AndFormula(
                        new ForallFormula("x",
                            new AndFormula(
                                new OrFormula(Member("R", "x"), new OrFormula(Member("G", "x"), Member("B", "x"))),
                                new AndFormula(NotBoth("R", "G"),
                                    new AndFormula(NotBoth("R", "B"), NotBoth("G", "B"))))),
                        new ForallFormula("x",
                            new ForallFormula("y",
                                new OrFormula(
                                    new NotFormula(new EdgeFormula("x", "y")),
                                    new NotFormula(new OrFormula(
                                        new AndFormula(new MemberFormula("R", "x"), new MemberFormula("R", "y")),
                                        new OrFormula(
                                            new AndFormula(new MemberFormula("G", "x"), new MemberFormula("G", "y")),
                                            new AndFormula(new MemberFormula("B", "x"), new MemberFormula("B", "y"))))))))))));
    }

    /// <summary>Evaluates the ESO 3-colourability capture formula on a finite graph.</summary>
    /// <param name="graph">The graph adjacency matrix.</param>
    /// <returns>True when the graph is 3-colourable under the capture formula.</returns>
    public static bool IsThreeColourable(bool[][] graph) =>
        FiniteModelTheory.Satisfies(graph, ThreeColouringFormula());
}
