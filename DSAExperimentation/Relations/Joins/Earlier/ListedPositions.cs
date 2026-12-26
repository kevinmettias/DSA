using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Joins.Earlier;

/// <summary>Keeps every position, and looks through all of them when it is asked.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">What a position is worth.</typeparam>
/// <typeparam name="TSemiring">Adds up what positions are worth.</typeparam>
public sealed class ListedPositions<TKey, TValue, TSemiring> : IEarlierPositions<TKey, TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
{
    private readonly List<(TKey Key, TValue Value)> _positions = [];

    /// <inheritdoc/>
    public TValue Under(TKey key)
    {
        var sum = TSemiring.Zero;

        foreach (var position in _positions)
        {
            if (EqualityComparer<TKey>.Default.Equals(position.Key, key))
            {
                sum = TSemiring.Add(sum, position.Value);
            }
        }

        return sum;
    }

    /// <inheritdoc/>
    public TValue Add(TKey key, TValue value)
    {
        var before = Under(key);
        _positions.Add((key, value));

        return before;
    }

    /// <inheritdoc/>
    public void TakeBack(TKey key, TValue before) => _positions.RemoveAt(_positions.Count - 1);
}
