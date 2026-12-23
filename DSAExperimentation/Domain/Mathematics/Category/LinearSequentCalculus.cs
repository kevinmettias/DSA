namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite sequent proof search for linear, affine, relevant, Cartesian and ordered logic.</summary>
public static class LinearSequentCalculus
{
    private const int MaximumContext = 8;
    private const int MaximumDepth = 20;

    /// <summary>Decides derivability of a sequent under the given structural rules.</summary>
    /// <param name="rules">The structural rules.</param>
    /// <param name="context">The hypotheses as an ordered resource list.</param>
    /// <param name="conclusion">The goal formula.</param>
    /// <returns>True when a finite derivation exists within the witness bounds.</returns>
    public static bool Derivable(
        StructuralRules rules, IReadOnlyList<LinearFormula> context, LinearFormula conclusion)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(conclusion);
        var failed = new HashSet<string>(StringComparer.Ordinal);
        var active = new HashSet<string>(StringComparer.Ordinal);
        return Search(rules, [.. context], conclusion, failed, active, 0);
    }

    private static bool Search(
        StructuralRules rules,
        List<LinearFormula> context,
        LinearFormula conclusion,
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
        List<LinearFormula> context,
        LinearFormula conclusion,
        HashSet<string> failed,
        HashSet<string> active,
        int depth)
    {
        if (conclusion is LinearAtom && context.Count == 1 && context[0].Equals(conclusion))
        {
            return true;
        }

        if (rules.Weakening)
        {
            for (var index = 0; index < context.Count; index++)
            {
                var dropped = new List<LinearFormula>(context);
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

                var duplicated = new List<LinearFormula>(context) { formula };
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
                var decomposed = new List<LinearFormula>(context);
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

            var remaining = new List<LinearFormula>(context);
            remaining.RemoveAt(index);
            foreach (var (left, right) in Partitions(remaining, rules.Exchange))
            {
                var antecedentContext = new List<LinearFormula>(left) { implication.Antecedent };
                if (!Search(rules, antecedentContext, implication.Antecedent, failed, active, depth + 1))
                {
                    continue;
                }

                var consequentContext = new List<LinearFormula>(right) { implication.Consequent };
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
            var extended = new List<LinearFormula>(context) { implicationGoal.Antecedent };
            if (Search(rules, extended, implicationGoal.Consequent, failed, active, depth + 1))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<(List<LinearFormula> Left, List<LinearFormula> Right)> Partitions(
        List<LinearFormula> context, bool exchange)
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
            var left = new List<LinearFormula>();
            var right = new List<LinearFormula>();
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

    private static string Key(LinearFormula formula) => formula switch
    {
        LinearAtom atom => atom.Name,
        TensorFormula tensor => $"({Key(tensor.Left)}*{Key(tensor.Right)})",
        LollipopFormula implication => $"({Key(implication.Antecedent)}->{Key(implication.Consequent)})",
        _ => throw new NotSupportedException("Unknown substructural formula."),
    };
}
