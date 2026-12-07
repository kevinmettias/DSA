using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The map for an output nobody asked for: Set keeps nothing and TryGetValue never finds a value. An
// algorithm with an optional per-vertex output - a search's predecessors - takes the map as a type
// argument, and a caller who does not want the output passes this one, so whether to record is decided
// by the type at compile time rather than by a null check at every write.
// by the type at compile time rather than by a null check at every write.
//
// It is safe only where the algorithm writes the map and never reads it back. The contract cannot say
// so - an IVertexMap that retains nothing satisfies the same interface as one that does - so the
// condition is the caller's: ShortestPath, its one consumer, only ever Sets its predecessors, and its
// path reconstruction reads the caller's own Dictionary, never this map. Separating writable output
// from retained storage is a recorded question (the external review of 2026-12-06).
/// <summary>A vertex map that keeps nothing, for an algorithm output the caller does not want.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value type the algorithm would have recorded.</typeparam>
public readonly struct DiscardingVertexMap<TVertex, TValue> : IVertexMap<TVertex, TValue>
    where TVertex : notnull
{
    /// <summary>Finds no value, since none is ever kept.</summary>
    /// <param name="vertex">The vertex to look up.</param>
    /// <param name="value">Always the value type's default.</param>
    /// <returns>Always false.</returns>
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value)
    {
        value = default;
        return false;
    }

    /// <summary>Keeps nothing.</summary>
    /// <param name="vertex">The vertex whose value would be set.</param>
    /// <param name="value">The value that is discarded.</param>
    public void Set(TVertex vertex, TValue value)
    {
    }

    /// <summary>Does nothing: there is nothing kept to clear.</summary>
    public void Clear()
    {
    }
}
