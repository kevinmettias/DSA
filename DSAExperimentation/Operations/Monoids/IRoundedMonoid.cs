namespace DSAExperimentation.Operations.Monoids;

// The laws of a monoid, up to rounding. Behind Combine stands an exact, associative operation, and Combine gives its
// result with an error of at most CombineRoundoff times the result's size. A structure may therefore group the values
// as it likes: n values, each used once, are combined with an error of at most γ times the size of the whole, where γ is
// RoundingError.Accumulated over n - 1 operations, and two groupings differ by at most twice that.
//
// What the size is depends on the operation, and each witness says it. For a sum it is the sum of the sizes, for a
// product their product. It is not the size of the result: 1e16 + 1 - 1e16 is off by 1, which is little beside 1e16.
//
// The bound is for one chain of operations. It says nothing of a loop that feeds its results back in, and nothing of a
// yes or no drawn from comparing two results (ARCHITECTURE.md §18.6). It does not cover subtracting a part again either,
// so a structure that takes a range as the difference of two prefixes asks for the exact laws.
//
// There is no default for the roundoff, because a rounding witness that forgot to say it would pass for an exact one.
// IMonoid, the exact contract, answers 0 for everything that claims it.
/// <summary>A way to combine values that is associative up to rounding, with an exact identity.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IRoundedMonoid<Element> : IUnitalMagma<Element>
{
    /// <summary>The largest error of one Combine, relative to the size of its result: 0 where it is exact.</summary>
    static abstract double CombineRoundoff { get; }
}
