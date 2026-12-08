using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The output sink of the property storage program (owner, 2026-12-06): what a computation writes per
// vertex and never reads back - a search's predecessors when the caller wants the path, nothing when it
// does not. It promises only that Set accepts a value. Whether a later read observes it is retained
// storage's promise, IVertexMap's, which extends this one; DiscardingVertexSink keeps nothing and so is
// a sink and not a map. An algorithm that only writes an output asks for the sink, so a caller may pass
// either. Its member is the general sink's (IPropertySink, item 3): this is the graph tier's name for it.
/// <summary>Accepts a value per vertex that a computation produces, with no promise that it can be read back.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value produced per vertex.</typeparam>
public interface IVertexSink<TVertex, TValue> : IPropertySink<TVertex, TValue>
    where TVertex : notnull
{
}
