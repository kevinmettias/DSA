namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The output sink of the property storage program (owner, 2026-12-06): what a computation writes per
// vertex and never reads back - a search's predecessors when the caller wants the path, nothing when it
// does not. It promises only that Set accepts a value. Whether a later read observes it is retained
// storage's promise, IVertexMap's, which extends this one; DiscardingVertexSink keeps nothing and so is
// a sink and not a map. An algorithm that only writes an output asks for the sink, so a caller may pass
// either.
/// <summary>Accepts a value per vertex that a computation produces, with no promise that it can be read back.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value produced per vertex.</typeparam>
public interface IVertexSink<TVertex, TValue>
    where TVertex : notnull
{
    /// <summary>Accepts a vertex's value, in place of any value given for it before.</summary>
    /// <param name="vertex">The vertex whose value is given.</param>
    /// <param name="value">The value produced for the vertex.</param>
    void Set(TVertex vertex, TValue value);
}
