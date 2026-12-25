using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// Two weighted relations side by side: a source is a source of each, a target a target of each, and the weight of a pair
// is the product of the two weights. Written out it is the Kronecker product of two matrices, whose size is the product
// of their sizes. Here nothing is written out, and each entry is computed from two when it is read, so a step
// (WeightedStep) or a composition (WeightedComposition) over it needs no table.
//
// The pair (i, j) has the number i times the second count plus j, so the second relation's places change fastest.
/// <summary>Two weight matrices side by side, as one matrix over pairs that is computed when it is read.</summary>
/// <typeparam name="TSemiring">Multiplies the two weights.</typeparam>
/// <typeparam name="TValue">The weight each pair carries.</typeparam>
/// <typeparam name="TFirst">The first matrix.</typeparam>
/// <typeparam name="TSecond">The second matrix.</typeparam>
/// <param name="first">The first matrix.</param>
/// <param name="second">The second matrix.</param>
public readonly struct TensorWeights<TSemiring, TValue, TFirst, TSecond>(TFirst first, TSecond second) : IWeightMatrix<TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TFirst : struct, IWeightMatrix<TValue>
    where TSecond : struct, IWeightMatrix<TValue>
{
    /// <inheritdoc/>
    public int SourceCount => first.SourceCount * second.SourceCount;

    /// <inheritdoc/>
    public int TargetCount => first.TargetCount * second.TargetCount;

    /// <inheritdoc/>
    public TValue Weight(int from, int to)
    {
        var (firstFrom, secondFrom) = Math.DivRem(from, second.SourceCount);
        var (firstTo, secondTo) = Math.DivRem(to, second.TargetCount);

        return TSemiring.Multiply(first.Weight(firstFrom, firstTo), second.Weight(secondFrom, secondTo));
    }
}
