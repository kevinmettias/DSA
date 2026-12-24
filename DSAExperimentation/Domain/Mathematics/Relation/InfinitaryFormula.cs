namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A sentence whose conjunctions and disjunctions may run over all the natural numbers.</summary>
public abstract record InfinitaryFormula
{
    private InfinitaryFormula()
    {
    }

    /// <summary>A sentence that can be checked directly.</summary>
    /// <param name="Holds">Whether it is true.</param>
    public sealed record Atom(bool Holds) : InfinitaryFormula;

    /// <summary>The conjunction of one sentence per natural number.</summary>
    /// <param name="Instance">The sentence for each number.</param>
    public sealed record Every(Func<int, InfinitaryFormula> Instance) : InfinitaryFormula;

    /// <summary>The disjunction of one sentence per natural number.</summary>
    /// <param name="Instance">The sentence for each number.</param>
    public sealed record Some(Func<int, InfinitaryFormula> Instance) : InfinitaryFormula;
}
