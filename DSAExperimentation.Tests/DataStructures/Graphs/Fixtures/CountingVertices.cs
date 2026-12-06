using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// A dense universe that reports each IndexOf it answers, so a test can hold a guard to asking
// exactly once per vertex it considers and nowhere else. The count lives in an array the test owns,
// so copies of this struct share it and the suite holds no static state.
internal readonly struct CountingVertices<TVertex>(ArrayVertices<TVertex> vertices, int[] indexOfCalls)
    : IDenseVertices<TVertex>
    where TVertex : notnull
{
    public int Count => vertices.Count;

    public TVertex VertexAt(int index) => vertices.VertexAt(index);

    public int IndexOf(TVertex vertex)
    {
        indexOfCalls[0]++;
        return vertices.IndexOf(vertex);
    }
}
