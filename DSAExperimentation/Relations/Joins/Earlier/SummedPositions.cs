using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Relations.Joins.Earlier;

// The positions under one key are only ever asked for together, and their sum can be kept up as they come, because addition
// is associative. So the search through them goes, and with it the positions.
/// <summary>Keeps the sum of the positions under each key.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">What a position is worth.</typeparam>
/// <typeparam name="TSemiring">Adds up what positions are worth.</typeparam>
/// <typeparam name="TMap">Holds the sums.</typeparam>
/// <param name="sums">An empty map for the sums.</param>
public sealed class SummedPositions<TKey, TValue, TSemiring, TMap>(TMap sums) : IEarlierPositions<TKey, TValue>
    where TKey : notnull
    where TSemiring : struct, ISemiringOperations<TValue>
    where TMap : IPropertyMap<TKey, TValue>
{
    private TMap _sums = sums;

    /// <inheritdoc/>
    public TValue Under(TKey key) => _sums.TryGetValue(key, out var sum) ? sum : TSemiring.Zero;

    /// <inheritdoc/>
    public TValue Add(TKey key, TValue value)
    {
        var before = Under(key);
        _sums.Set(key, TSemiring.Add(before, value));

        return before;
    }

    /// <inheritdoc/>
    public void TakeBack(TKey key, TValue before) => _sums.Set(key, before);
}
