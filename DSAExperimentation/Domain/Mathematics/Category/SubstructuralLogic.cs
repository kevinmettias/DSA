namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The structural rules a substructural logic admits.</summary>
/// <param name="Weakening">Whether hypotheses may be added unused.</param>
/// <param name="Contraction">Whether hypotheses may be used twice.</param>
/// <param name="Exchange">Whether hypotheses may be reordered.</param>
public readonly record struct StructuralRules(bool Weakening, bool Contraction, bool Exchange)
{
    /// <summary>Classical/intuitionistic Cartesian logic: all three structural rules.</summary>
    public static StructuralRules Cartesian => new(true, true, true);

    /// <summary>Affine logic: weakening without contraction.</summary>
    public static StructuralRules Affine => new(true, false, true);

    /// <summary>Relevant logic: contraction without weakening.</summary>
    public static StructuralRules Relevant => new(false, true, true);

    /// <summary>Linear logic: neither weakening nor contraction.</summary>
    public static StructuralRules Linear => new(false, false, true);

    /// <summary>Ordered logic: no structural rules, including no exchange.</summary>
    public static StructuralRules Ordered => new(false, false, false);
}

/// <summary>The substructural spectrum is one monoidal-logic family parameterized by its rules.</summary>
public static class SubstructuralLogic
{
    /// <summary>The four structural-rule points named by the semantics note.</summary>
    public static IReadOnlyList<StructuralRules> Spectrum { get; } =
    [
        StructuralRules.Linear,
        StructuralRules.Affine,
        StructuralRules.Relevant,
        StructuralRules.Cartesian,
    ];

    /// <summary>Whether a rule set admits both the Cartesian structural rules.</summary>
    /// <param name="rules">The structural rules.</param>
    /// <returns>True for classical Cartesian logic.</returns>
    public static bool IsCartesian(StructuralRules rules) => rules.Weakening && rules.Contraction && rules.Exchange;

    /// <summary>Whether a rule set is linear (no weakening or contraction).</summary>
    /// <param name="rules">The structural rules.</param>
    /// <returns>True when weakening and contraction are both absent.</returns>
    public static bool IsLinear(StructuralRules rules) => !rules.Weakening && !rules.Contraction;
}

/// <summary>A small linear/substructural formula language.</summary>
public abstract record SubstructuralFormula;

/// <summary>An atomic proposition resource.</summary>
/// <param name="Name">The proposition name.</param>
public sealed record SubstructuralAtom(string Name) : SubstructuralFormula;

/// <summary>A tensor conjunction of resources.</summary>
/// <param name="Left">The left factor.</param>
/// <param name="Right">The right factor.</param>
public sealed record TensorFormula(SubstructuralFormula Left, SubstructuralFormula Right) : SubstructuralFormula;

/// <summary>Linear implication.</summary>
/// <param name="Antecedent">The consumed antecedent.</param>
/// <param name="Consequent">The produced consequent.</param>
public sealed record LollipopFormula(SubstructuralFormula Antecedent, SubstructuralFormula Consequent) : SubstructuralFormula;

/// <summary>Finite sequent proof search for linear, affine, relevant, Cartesian and ordered logic.</summary>
public static class SubstructuralSequentCalculus
{
    private const int MaximumContext = 8;
    private const int MaximumDepth = 20;

    /// <summary>Decides derivability of a sequent under the given structural rules.</summary>
    /// <param name="rules">The structural rules.</param>
    /// <param name="context">The hypotheses as an ordered resource list.</param>
    /// <param name="conclusion">The goal formula.</param>
    /// <returns>True when a finite derivation exists within the witness bounds.</returns>
    public static bool Derivable(
        StructuralRules rules, IReadOnlyList<SubstructuralFormula> context, SubstructuralFormula conclusion)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(conclusion);
        var failed = new HashSet<string>(StringComparer.Ordinal);
        var active = new HashSet<string>(StringComparer.Ordinal);
        return Search(rules, [.. context], conclusion, failed, active, 0);
    }

    private static bool Search(
        StructuralRules rules,
        List<SubstructuralFormula> context,
        SubstructuralFormula conclusion,
        HashSet<string> failed,
        HashSet<string> active,
        int depth)
    {
        if (depth > MaximumDepth || context.Count > MaximumContext)
        {
            return false;
        }

        if (rules.Exchange)
        {
            context.Sort((left, right) => string.CompareOrdinal(Key(left), Key(right)));
        }

        var state = string.Join(",", context.Select(Key)) + "|-" + Key(conclusion) + "|" + rules;
        if (failed.Contains(state) || !active.Add(state))
        {
            return false;
        }

        var result = Expand(rules, context, conclusion, failed, active, depth);
        active.Remove(state);
        if (!result)
        {
            failed.Add(state);
        }

        return result;
    }

    private static bool Expand(
        StructuralRules rules,
        List<SubstructuralFormula> context,
        SubstructuralFormula conclusion,
        HashSet<string> failed,
        HashSet<string> active,
        int depth)
    {
        if (conclusion is SubstructuralAtom && context.Count == 1 && context[0].Equals(conclusion))
        {
            return true;
        }

        if (rules.Weakening)
        {
            for (var index = 0; index < context.Count; index++)
            {
                var dropped = new List<SubstructuralFormula>(context);
                dropped.RemoveAt(index);
                if (Search(rules, dropped, conclusion, failed, active, depth + 1))
                {
                    return true;
                }
            }
        }

        if (rules.Contraction)
        {
            foreach (var formula in context.Distinct())
            {
                if (context.Count >= MaximumContext)
                {
                    break;
                }

                var duplicated = new List<SubstructuralFormula>(context) { formula };
                if (Search(rules, duplicated, conclusion, failed, active, depth + 1))
                {
                    return true;
                }
            }
        }

        for (var index = 0; index < context.Count; index++)
        {
            if (context[index] is TensorFormula tensor)
            {
                var decomposed = new List<SubstructuralFormula>(context);
                decomposed.RemoveAt(index);
                decomposed.Insert(index, tensor.Left);
                decomposed.Insert(index + 1, tensor.Right);
                if (Search(rules, decomposed, conclusion, failed, active, depth + 1))
                {
                    return true;
                }
            }
        }

        for (var index = 0; index < context.Count; index++)
        {
            if (context[index] is not LollipopFormula implication)
            {
                continue;
            }

            var remaining = new List<SubstructuralFormula>(context);
            remaining.RemoveAt(index);
            foreach (var (left, right) in Partitions(remaining, rules.Exchange))
            {
                var antecedentContext = new List<SubstructuralFormula>(left) { implication.Antecedent };
                if (!Search(rules, antecedentContext, implication.Antecedent, failed, active, depth + 1))
                {
                    continue;
                }

                var consequentContext = new List<SubstructuralFormula>(right) { implication.Consequent };
                if (Search(rules, consequentContext, conclusion, failed, active, depth + 1))
                {
                    return true;
                }
            }
        }

        if (conclusion is TensorFormula tensorGoal)
        {
            foreach (var (left, right) in Partitions(context, rules.Exchange))
            {
                if (Search(rules, left, tensorGoal.Left, failed, active, depth + 1)
                    && Search(rules, right, tensorGoal.Right, failed, active, depth + 1))
                {
                    return true;
                }
            }
        }

        if (conclusion is LollipopFormula implicationGoal)
        {
            var extended = new List<SubstructuralFormula>(context) { implicationGoal.Antecedent };
            if (Search(rules, extended, implicationGoal.Consequent, failed, active, depth + 1))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<(List<SubstructuralFormula> Left, List<SubstructuralFormula> Right)> Partitions(
        List<SubstructuralFormula> context, bool exchange)
    {
        if (!exchange)
        {
            for (var split = 0; split <= context.Count; split++)
            {
                yield return (context.GetRange(0, split), context.GetRange(split, context.Count - split));
            }

            yield break;
        }

        var count = context.Count;
        var total = 1 << count;
        for (var mask = 0; mask < total; mask++)
        {
            var left = new List<SubstructuralFormula>();
            var right = new List<SubstructuralFormula>();
            for (var index = 0; index < count; index++)
            {
                if ((mask & (1 << index)) != 0)
                {
                    left.Add(context[index]);
                }
                else
                {
                    right.Add(context[index]);
                }
            }

            yield return (left, right);
        }
    }

    private static string Key(SubstructuralFormula formula) => formula switch
    {
        SubstructuralAtom atom => atom.Name,
        TensorFormula tensor => $"({Key(tensor.Left)}*{Key(tensor.Right)})",
        LollipopFormula implication => $"({Key(implication.Antecedent)}->{Key(implication.Consequent)})",
        _ => throw new NotSupportedException("Unknown substructural formula."),
    };
}
