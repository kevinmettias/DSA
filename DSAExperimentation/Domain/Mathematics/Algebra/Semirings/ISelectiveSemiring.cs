namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// A semiring whose Add always returns one of its two arguments: choosing between two ways picks one of
// them rather than blending them. That is what makes "the best path" a single path and lets a search
// rank values by Add alone - a is better than b exactly when Add(a, b) is a and the two differ - with
// no separate order to keep in step. Min-plus, max-min and or-and are selective; a counting semiring,
// whose Add sums, is not. Choosing between a value and itself gives that value, so it is idempotent as well.
// It adds only the law, as ICommutativeMonoid does.
/// <summary>A semiring whose Add selects one of its arguments, so values are ranked by Add itself.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface ISelectiveSemiring<Element> : IIdempotentSemiring<Element>;
