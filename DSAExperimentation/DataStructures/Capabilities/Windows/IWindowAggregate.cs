using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Capabilities.Windows;

// The sliding-window question (program S): keys arrive at non-decreasing positions, the window's left edge only
// moves forward, and the window's keys combined - its maximum, its minimum, its sum - are asked at any time. Its
// implementations run from two stacks over any monoid and a heap with lazy deletion to the monotonic deque, which
// keeps only the keys that can still be the extremum, and a scan of every key; they differ only in cost, and in
// how much algebra they need - the deque needs the combination to pick one of its arguments.
//
// Laws: after pushes at non-decreasing positions (a precondition, unchecked) and EvictBefore(p), the window holds
// exactly the keys pushed at positions at or after p; TryPeek combines them under the implementation's operation,
// in arrival order, and is false when the window is empty.
/// <summary>A sliding window of keys at non-decreasing positions, its keys' combination asked at any time.</summary>
/// <typeparam name="Key">The key type.</typeparam>
public interface IWindowAggregate<Key>
{
    /// <summary>Adds a key at a position no earlier than any pushed before.</summary>
    /// <param name="position">The key's position.</param>
    /// <param name="key">The key.</param>
    void Push(int position, Key key);

    /// <summary>Drops every key pushed at a position before the given one.</summary>
    /// <param name="firstPosition">The window's first position.</param>
    void EvictBefore(int firstPosition);

    /// <summary>The window's keys combined.</summary>
    /// <param name="aggregate">The combination, when the window holds a key.</param>
    /// <returns>Whether the window holds a key.</returns>
    bool TryPeek([MaybeNullWhen(false)] out Key aggregate);
}
