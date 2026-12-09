namespace DSAExperimentation.DataStructures.Capabilities.Partitions;

// The partition-maintenance question (program S; the owner's direction that every data structure have many
// implementations under one contract): a fixed universe of elements 0 to Count - 1, split into disjoint sets
// that only ever merge. Its implementations run from the most general computation to a hard-coded one - a
// reachability partition over a growing graph, a union-find forest with its linking and compression injected,
// quick-find over a label array, and the rank-and-compression DisjointSet - and differ only in cost.
//
// Laws: Find(x) == Find(y) exactly when x and y are in one set; a set's representative is one of its own
// elements and stays put until a union touches the set; Union(x, y) merges the two sets and changes no other
// membership; IsConnected(x, y) is Find(x) == Find(y); an element outside the universe is refused. Which element
// represents a merged set is not part of the contract - that is what leaves linking free to differ.
/// <summary>A fixed universe of elements partitioned into disjoint sets that only merge.</summary>
public interface IDisjointSets
{
    /// <summary>The number of elements, 0 to Count - 1.</summary>
    int Count { get; }

    /// <summary>The representative of the set holding an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>An element of the same set, the same for every member until a union touches the set.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The element is outside the universe.</exception>
    int Find(int element);

    /// <summary>Merges the sets holding two elements; nothing changes when they already share one.</summary>
    /// <param name="first">An element of one set.</param>
    /// <param name="second">An element of the other.</param>
    /// <exception cref="ArgumentOutOfRangeException">An element is outside the universe.</exception>
    void Union(int first, int second);

    /// <summary>Whether two elements share a set.</summary>
    /// <param name="first">One element.</param>
    /// <param name="second">The other.</param>
    /// <returns>Whether their representatives are the same.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An element is outside the universe.</exception>
    bool IsConnected(int first, int second);
}
