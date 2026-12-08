namespace DSAExperimentation.DataStructures.Capabilities.Properties;

// Identity-indexed property storage, apart from graphs (the review of cc92615f, item 3; the property
// storage program): state kept per key - a vertex, a memoized state, an arena handle - whatever the
// structure the keys come from. This is the write-only half, the output sink: a computation hands it a
// value per key and is promised nothing about reading it back. IPropertyMap is retained storage over it.
// The graph tier's IVertexSink extends this unchanged, so graph code keeps its names and a computation
// that has no graph reads this one.
/// <summary>Accepts a value per key that a computation produces, with no promise that it can be read back.</summary>
/// <typeparam name="TKey">The key, identifying what the value belongs to.</typeparam>
/// <typeparam name="TValue">The value produced per key.</typeparam>
public interface IPropertySink<TKey, TValue>
    where TKey : notnull
{
    /// <summary>Accepts a key's value, in place of any value given for it before.</summary>
    /// <param name="key">The key whose value is given.</param>
    /// <param name="value">The value produced for the key.</param>
    void Set(TKey key, TValue value);
}
