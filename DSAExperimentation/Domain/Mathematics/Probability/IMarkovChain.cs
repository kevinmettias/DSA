using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Probability;

// A finite-state Markov chain whose transition entries live in a semiring witness: StateCount
// states, and Transition(from, to) is the entry of one row of the transition matrix. Over the real
// semiring each row sums to One; the stationary-distribution and absorption engines in
// Algorithms/Probability iterate vectors through this matrix using the semiring's own Add and
// Multiply, so no arithmetic is repeated by the engines.
/// <summary>A finite-state Markov chain with transition entries in a semiring.</summary>
/// <typeparam name="TSemiring">The semiring of transition weights.</typeparam>
/// <typeparam name="TValue">The transition value type.</typeparam>
public interface IMarkovChain<TSemiring, TValue>
    where TSemiring : struct, ISemiring<TValue>
{
    /// <summary>The number of states.</summary>
    int StateCount { get; }

    /// <summary>The transition weight from one state to another.</summary>
    /// <param name="from">The source state index.</param>
    /// <param name="to">The target state index.</param>
    /// <returns>The transition matrix entry from from to to.</returns>
    TValue Transition(int from, int to);
}
