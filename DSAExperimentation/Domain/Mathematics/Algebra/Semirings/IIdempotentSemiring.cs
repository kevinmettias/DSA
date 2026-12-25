namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// Adding a value to itself changes nothing, so it does not matter how often one way of getting somewhere is counted. A sum over all
// paths can then meet the same path twice. Union is idempotent, and so is every selective choice, but a sum of numbers is not:
// counting paths that way counts some of them again.
//
// Choosing is exact, and extending may round. How much it rounds decides what a search may conclude, so each witness
// says it: AlgebraicPathClosure then asks more of its input, and SemiringRelaxation claims less about a cycle. There
// is no default, because a rounding witness that forgot to say it would pass for an exact one.
/// <summary>A semiring whose Add leaves a value as it is when both arguments are it.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IIdempotentSemiring<Element> : ISemiring<Element>
{
    /// <summary>The largest relative error of one Multiply: 0 where extending is exact.</summary>
    static abstract double MultiplyRoundoff { get; }
}
