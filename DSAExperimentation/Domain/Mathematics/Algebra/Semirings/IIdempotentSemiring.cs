namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// Adding a value to itself changes nothing, so it does not matter how often one way of getting somewhere is counted. A sum over all
// paths can then meet the same path twice. Union is idempotent, and so is every selective choice, but a sum of numbers is not:
// counting paths that way counts some of them again. It adds only the law, as IIdempotentMonoid does.
/// <summary>A semiring whose Add leaves a value as it is when both arguments are it.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IIdempotentSemiring<Element> : ISemiring<Element>;
