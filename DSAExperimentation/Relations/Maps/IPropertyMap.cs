namespace DSAExperimentation.Relations.Maps;

// Retained identity-indexed storage (item 3): a value per key that later reads observe - after Set(k, x),
// TryGetValue(k) finds x until k is set again or the map is cleared - with a key never set distinct from
// one set to the value type's default. A memo, a distance table, an entity's component. The graph tier's
// IVertexMap extends this unchanged; its witnesses - hashed, dense, stamped - therefore serve any
// computation that asks for a property map, the memoizer first.
/// <summary>A value per key, kept so later reads observe it, whatever the storage.</summary>
/// <remarks>
/// <see cref="IPropertySource{TKey, TValue}.TryGetValue"/> gives the value last set for the key since the map was last cleared.
/// </remarks>
/// <typeparam name="TKey">The key, identifying what the value belongs to.</typeparam>
/// <typeparam name="TValue">The value kept per key.</typeparam>
public interface IPropertyMap<TKey, TValue> : IPropertySource<TKey, TValue>, IPropertySink<TKey, TValue>
    where TKey : notnull
{
    /// <summary>Unsets every key, so the map can be reused without reallocating.</summary>
    void Clear();
}
