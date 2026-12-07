namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The sink for an output nobody asked for: Set keeps nothing. An algorithm with an optional per-vertex
// output - a search's predecessors - takes the sink as a type argument, and a caller who does not want
// the output passes this one, so whether to record is decided by the type at compile time rather than
// by a null check at every write.
//
// It is an IVertexSink and not an IVertexMap: it promises no read-back, so the compiler refuses it
// wherever retained storage is required. Until 2026-12-06 it was DiscardingVertexMap, an IVertexMap
// whose safe use rested on its one consumer never reading the map back; separating the sink from
// retained storage (the property storage program) turned that convention into a constraint.
/// <summary>A vertex sink that keeps nothing, for an algorithm output the caller does not want.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value type the algorithm would have recorded.</typeparam>
public readonly struct DiscardingVertexSink<TVertex, TValue> : IVertexSink<TVertex, TValue>
    where TVertex : notnull
{
    /// <summary>Keeps nothing.</summary>
    /// <param name="vertex">The vertex whose value would be kept.</param>
    /// <param name="value">The value that is discarded.</param>
    public void Set(TVertex vertex, TValue value)
    {
    }
}
