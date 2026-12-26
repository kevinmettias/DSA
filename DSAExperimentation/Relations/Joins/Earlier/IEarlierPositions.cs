namespace DSAExperimentation.Relations.Joins.Earlier;

// A position is joined with the earlier ones that lie under the key it asks for. All that is wanted of those is what they are
// worth together, so a keeper may hold the positions themselves, or no more than their sum under each key.
/// <summary>The positions on the way to here, asked for by key.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">What a position is worth.</typeparam>
public interface IEarlierPositions<TKey, TValue>
{
    /// <summary>What the positions under a key are worth together.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The sum, or the semiring's zero when there is no such position.</returns>
    TValue Under(TKey key);

    /// <summary>Adds a position.</summary>
    /// <param name="key">Its key.</param>
    /// <param name="value">What it is worth.</param>
    /// <returns>What the key was worth before, which <see cref="TakeBack"/> asks for.</returns>
    TValue Add(TKey key, TValue value);

    /// <summary>Takes back the last position that is still there.</summary>
    /// <param name="key">Its key.</param>
    /// <param name="before">What <see cref="Add"/> returned for it.</param>
    void TakeBack(TKey key, TValue before);
}
