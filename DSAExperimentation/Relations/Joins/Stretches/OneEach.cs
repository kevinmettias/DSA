using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Joins.Stretches;

/// <summary>Every stretch counts once: in plus and times the number of stretches, and with or and and whether there is one.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TSemiring">The semiring whose one is used.</typeparam>
public readonly struct OneEach<TValue, TSemiring> : IStretchWorth<TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
{
    /// <inheritdoc/>
    public TValue From(int place) => TSemiring.One;

    /// <inheritdoc/>
    public TValue To(int place) => TSemiring.One;
}
