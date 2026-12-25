namespace DSAExperimentation.Relations.Orders.OrderedSets;

// An ordered set that removes members (S4). Every ordered set of the library does; whoever only reads and adds asks for
// IOrderedSet, and so says that nothing leaves the set.
/// <summary>An ordered set whose members can be removed.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IRemovableOrderedSet<TValue> : IOrderedSet<TValue>
{
    /// <summary>Removes the member equal to a value, if there is one.</summary>
    /// <param name="value">The value.</param>
    /// <returns>True when a member was removed.</returns>
    bool TryDelete(TValue value);
}
