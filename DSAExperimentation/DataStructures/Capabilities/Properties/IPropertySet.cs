namespace DSAExperimentation.DataStructures.Capabilities.Properties;

// The boolean identity-indexed property (item 3): a set of keys - visited, settled, live. The graph tier's
// IVertexSet extends this unchanged.
/// <summary>A set of keys, whatever its storage.</summary>
/// <typeparam name="TKey">The key.</typeparam>
public interface IPropertySet<TKey>
    where TKey : notnull
{
    /// <summary>Decides whether a key is in the set.</summary>
    /// <param name="key">The key to look for.</param>
    /// <returns>true when the key is in the set; otherwise false.</returns>
    bool Contains(TKey key);

    /// <summary>Adds a key to the set.</summary>
    /// <param name="key">The key to add.</param>
    /// <returns>true when the key was added; false when it was already in the set.</returns>
    bool Add(TKey key);

    /// <summary>Removes a key from the set.</summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>true when the key was removed; false when it was not in the set.</returns>
    bool Remove(TKey key);

    /// <summary>Empties the set.</summary>
    void Clear();
}
