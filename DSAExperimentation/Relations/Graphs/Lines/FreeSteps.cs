using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Lines;

/// <summary>Steps of every length up to a longest, and none of them changes what a walk is worth.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TSemiring">The semiring whose one every step weighs.</typeparam>
/// <param name="longest">The length of the longest step.</param>
public readonly struct FreeSteps<TValue, TSemiring>(int longest) : IStepWeights<TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
{
    /// <inheritdoc/>
    public int Longest => longest;

    /// <inheritdoc/>
    public TValue Of(int place, int length) => TSemiring.One;
}
