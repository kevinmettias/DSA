namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite quantifier evaluation and classification for the arithmetical hierarchy.</summary>
public static class ArithmeticalHierarchy
{
    /// <summary>Evaluates an alternating quantifier prefix over a finite domain.</summary>
    /// <param name="quantifierExists">True for an existential block, false for a universal block.</param>
    /// <param name="matrix">The quantifier-free matrix over assigned variable values.</param>
    /// <param name="domainSize">The finite domain size, positive.</param>
    /// <returns>True when the finite formula holds.</returns>
    public static bool Satisfies(
        IReadOnlyList<bool> quantifierExists,
        Func<IReadOnlyList<int>, bool> matrix,
        int domainSize)
    {
        ArgumentNullException.ThrowIfNull(quantifierExists);
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(domainSize);
        var values = new int[quantifierExists.Count];
        return Evaluate(quantifierExists, matrix, domainSize, 0, values);
    }

    /// <summary>Classifies a quantifier prefix by leading block and number of alternation blocks.</summary>
    /// <param name="quantifierExists">The quantifier block types in order.</param>
    /// <returns>The arithmetical class.</returns>
    public static ArithmeticalClass Classify(IReadOnlyList<bool> quantifierExists)
    {
        ArgumentNullException.ThrowIfNull(quantifierExists);
        if (quantifierExists.Count == 0)
        {
            return ArithmeticalClass.Decidable;
        }

        var blocks = 1;
        for (var index = 1; index < quantifierExists.Count; index++)
        {
            if (quantifierExists[index] != quantifierExists[index - 1])
            {
                blocks++;
            }
        }

        return new ArithmeticalClass(
            quantifierExists[0] ? ArithmeticalKind.Sigma : ArithmeticalKind.Pi,
            blocks);
    }

    private static bool Evaluate(
        IReadOnlyList<bool> quantifiers,
        Func<IReadOnlyList<int>, bool> matrix,
        int domainSize,
        int position,
        int[] values)
    {
        if (position == quantifiers.Count)
        {
            return matrix(values);
        }

        if (quantifiers[position])
        {
            for (var value = 0; value < domainSize; value++)
            {
                values[position] = value;
                if (Evaluate(quantifiers, matrix, domainSize, position + 1, values))
                {
                    return true;
                }
            }

            return false;
        }

        for (var value = 0; value < domainSize; value++)
        {
            values[position] = value;
            if (!Evaluate(quantifiers, matrix, domainSize, position + 1, values))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>Finite halting-to-semantic-property reduction witness behind Rice's theorem.</summary>
public sealed class RiceReduction(bool propertyOnHalting, bool propertyOnDiverging)
{
    /// <summary>Whether the reduced program halts on the tracked input.</summary>
    public bool PropertyOnHalting => propertyOnHalting;

    /// <summary>Whether the reduced program diverges on the tracked input.</summary>
    public bool PropertyOnDiverging => propertyOnDiverging;

    /// <summary>True when the semantic property is nontrivial on the two reduced programs.</summary>
    public bool IsNontrivial => propertyOnHalting != propertyOnDiverging;

    /// <summary>Decides the property of the reduced program from the halting bit.</summary>
    /// <param name="halts">Whether the inner computation halts.</param>
    /// <returns>The semantic property value of the reduced program.</returns>
    public bool DecidesProperty(bool halts) => halts ? propertyOnHalting : propertyOnDiverging;
}
