namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// An ordered set that removes members (S4): the boundary four of the five search trees satisfy - the
// left-leaning red-black tree has no deletion and stays at IOrderedSet.
/// <summary>An ordered set whose members can be removed.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IRemovableOrderedSet<TValue> : IOrderedSet<TValue>
{
    /// <summary>Removes the member equal to a value, if there is one.</summary>
    /// <param name="value">The value.</param>
    /// <returns>True when a member was removed.</returns>
    bool TryDelete(TValue value);
}
