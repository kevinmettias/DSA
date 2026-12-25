namespace DSAExperimentation.Operations.Semirings;

// The laws of a semiring, up to rounding. Behind the two operations stands an exact semiring, and each operation gives
// that semiring's result with an error of at most its own roundoff times the result's size. The two are stated apart
// because they differ: over min-plus choosing is exact and extending rounds, and a complex product rounds more than a
// complex sum. Zero still annihilates exactly.
//
// What the size is depends on the operation, and each witness says it: the sum of the sizes for a sum, their product
// for a product, and for a choice the larger of the two sizes, whichever value is chosen. Choosing adds no error, but it
// passes on what its candidates carry. A choice of the smaller value is the one to be careful with, since the size does
// not follow it: min(-100, 0.1) is -100 and its error belongs to 100, where the smaller size is 0.1.
//
// A sum over ways of products along them is then off by at most γ times its size, where γ is RoundingError.Accumulated
// over the operations on one value's path to the result. As with IRoundedMonoid, that is for one chain and not for a
// loop that feeds its results back in, nor for a yes or no drawn from the results (ARCHITECTURE.md §18.6).
//
// There is no default for either roundoff, because a rounding witness that forgot to say it would pass for an exact
// one. ISemiring, the exact contract, answers 0 for everything that claims it.
/// <summary>An algebra of choosing and extending whose laws hold up to rounding.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IRoundedSemiring<Element> : ISemiringOperations<Element>
{
    /// <summary>The largest error of one Add, relative to the size of its result: 0 where it is exact.</summary>
    static abstract double AddRoundoff { get; }

    /// <summary>The largest error of one Multiply, relative to the size of its result: 0 where it is exact.</summary>
    static abstract double MultiplyRoundoff { get; }
}
