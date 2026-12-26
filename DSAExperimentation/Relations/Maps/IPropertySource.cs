using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Relations.Maps;

// The read half of a property map: it has a value for some keys, and says so for the others. Where the value comes from is
// left open. A property map kept it since it was set. A theorem works it out from the key every time it is asked, because
// something that is known about the key makes it follow.
//
// So a computation that only asks takes this one. What was kept, what follows and what was worked out before the run are then
// one part with three ways to supply it.
/// <summary>Gives a value for each key that has one.</summary>
/// <typeparam name="TKey">The key, identifying what the value belongs to.</typeparam>
/// <typeparam name="TValue">The value of a key.</typeparam>
public interface IPropertySource<TKey, TValue>
    where TKey : notnull
{
    /// <summary>Reads the value of a key, where there is one.</summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The key's value when there is one; otherwise the value type's default.</param>
    /// <returns>true when the key has a value; otherwise false.</returns>
    bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value);
}
