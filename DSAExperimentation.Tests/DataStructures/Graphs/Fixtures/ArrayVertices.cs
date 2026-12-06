using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// A dense universe over an array, for algorithm tests whose graph already arrives as a vertex
// list: the index is the list position, and IndexOf is a linear scan, so nothing here builds a
// map the algorithm under test could be borrowing.
internal readonly struct ArrayVertices<TVertex>(TVertex[] vertices) : IDenseVertices<TVertex>
    where TVertex : notnull
{
    public int Count => vertices.Length;

    public TVertex VertexAt(int index) => vertices[index];

    public int IndexOf(TVertex vertex)
    {
        for (var index = 0; index < vertices.Length; index++)
        {
            if (EqualityComparer<TVertex>.Default.Equals(vertices[index], vertex))
            {
                return index;
            }
        }

        return -1;
    }
}
