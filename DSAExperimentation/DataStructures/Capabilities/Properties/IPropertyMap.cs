using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Capabilities.Properties;

// Retained identity-indexed storage (item 3): a value per key that later reads observe - after Set(k, x),
// TryGetValue(k) finds x until k is set again or the map is cleared - with a key never set distinct from
// one set to the value type's default. A memo, a distance table, an entity's component. The graph tier's
// IVertexMap extends this unchanged; its witnesses - hashed, dense, stamped - therefore serve any
// computation that asks for a property map, the memoizer first.
/// <summary>A value per key, kept so later reads observe it, whatever the storage.</summary>
/// <typeparam name="TKey">The key, identifying what the value belongs to.</typeparam>
/// <typeparam name="TValue">The value kept per key.</typeparam>
public interface IPropertyMap<TKey, TValue> : IPropertySink<TKey, TValue>
    where TKey : notnull
{
    /// <summary>Reads the value last set for a key since the map was last cleared.</summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The key's value when one was set; otherwise the value type's default.</param>
    /// <returns>true when a value was set for the key; otherwise false.</returns>
    bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value);

    /// <summary>Unsets every key, so the map can be reused without reallocating.</summary>
    void Clear();
}
