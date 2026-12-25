using DSAExperimentation.Relations.Orders.Ordinals;

namespace DSAExperimentation.Relations.Structures;

/// <summary>Finite-model evaluator for first-order logic with monadic second-order quantifiers.</summary>
public static class FiniteModelChecking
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
            case FiniteEdgeFormula edge:
            {
                var left = Variable(variables, edge.Left);
                var right = Variable(variables, edge.Right);
                return graph[left][right];
            }
            case FiniteMemberFormula member:
            {
                var value = Variable(variables, member.Variable);
                if (!sets.TryGetValue(member.SetName, out var mask))
                {
                    throw new InvalidOperationException($"Unbound set variable {member.SetName}.");
                }

                return ((mask >> value) & 1) == 1;
            }
            case FiniteEqualFormula equal:
                return Variable(variables, equal.Left) == Variable(variables, equal.Right);
            case FiniteNotFormula negation:
                return !Evaluate(graph, negation.Inner, variables, sets);
            case FiniteAndFormula conjunction:
                return Evaluate(graph, conjunction.Left, variables, sets)
                    && Evaluate(graph, conjunction.Right, variables, sets);
            case FiniteOrFormula disjunction:
                return Evaluate(graph, disjunction.Left, variables, sets)
                    || Evaluate(graph, disjunction.Right, variables, sets);
            case FiniteExistsFormula exists:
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
            case FiniteForallFormula forall:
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
            case FiniteExistsSetFormula existsSet:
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
            case FiniteForallSetFormula forallSet:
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
