using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Relations.Graphs.Connectivity;

// Strongly connected components as partition maintenance (Purdom 1970, Munro 1971): walk depth first, and whenever an
// edge goes back to a vertex on the path, contract the cycle it closes by uniting everything on the path from that
// vertex on. Two vertices reach each other exactly when some chain of cycles joins them, so what is united at the end
// is the partition into strongly connected components.
//
// The partition does the bookkeeping that StronglyConnectedComponents keeps apart. There is no low-link: a class on
// the path is known by the vertex that entered it first, and a cycle takes classes off the end of the path until it
// reaches its own. There is no stack of vertices awaiting a component and no on-stack mark: a class is finished all at
// once, through its representative, when the walk leaves the vertex that entered it first. What that costs is a find
// per edge, which Tarjan's pass does not pay.
//
// The walk keeps its own stack of frames, so a long path costs no call stack.
/// <summary>The strongly connected components of a directed graph, by uniting each cycle a walk closes.</summary>
public static class CycleContraction
{
    private const int NotEntered = -1;

    /// <summary>Partitions a graph's vertices by mutual reachability.</summary>
    /// <typeparam name="TSuccessors">How a vertex's successors are found.</typeparam>
    /// <typeparam name="TVertices">The numbered vertices.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The successors of one vertex.</typeparam>
    /// <param name="successors">The edges.</param>
    /// <param name="vertices">The vertices.</param>
    /// <returns>The components, over the vertices' numbers.</returns>
    public static DisjointSet Of<TSuccessors, TVertices, TVertex, TChildren>(TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Of<TSuccessors, TVertices, TVertex, TChildren, DisjointSet>(successors, vertices, new DisjointSet(vertices.Count));

    /// <summary>Partitions a graph's vertices by mutual reachability in the caller's disjoint sets.</summary>
    /// <typeparam name="TSuccessors">How a vertex's successors are found.</typeparam>
    /// <typeparam name="TVertices">The numbered vertices.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The successors of one vertex.</typeparam>
    /// <typeparam name="TSets">The disjoint sets.</typeparam>
    /// <param name="successors">The edges.</param>
    /// <param name="vertices">The vertices.</param>
    /// <param name="sets">One element for each vertex, none united yet.</param>
    /// <returns><paramref name="sets"/>, holding the components over the vertices' numbers.</returns>
    public static TSets Of<TSuccessors, TVertices, TVertex, TChildren, TSets>(
        TSuccessors successors, TVertices vertices, TSets sets)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSets : IDisjointSets
    {
        var walk = new Walk<TSuccessors, TVertices, TVertex, TChildren, TSets>(successors, vertices, sets);

        for (var vertex = 0; vertex < vertices.Count; vertex++)
        {
            walk.From(vertex);
        }

        return sets;
    }

    private sealed class Walk<TSuccessors, TVertices, TVertex, TChildren, TSets>
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSets : IDisjointSets
    {
        private readonly TSuccessors _successors;
        private readonly TVertices _vertices;
        private readonly TSets _sets;

        // When each vertex was entered, counting from zero.
        private readonly int[] _entry;

        // Read through a class's representative: whether the walk has left it for good.
        private readonly bool[] _isFinished;

        // The classes on the path, each by the vertex that entered it first, from the start of the walk to its end.
        private readonly Stack<int> _path = new();

        private readonly Stack<(int Vertex, TChildren Children, int Next)> _frames = new();
        private int _entered;

        internal Walk(TSuccessors successors, TVertices vertices, TSets sets)
        {
            (_successors, _vertices, _sets) = (successors, vertices, sets);
            _entry = new int[vertices.Count];
            _isFinished = new bool[vertices.Count];
            Array.Fill(_entry, NotEntered);
        }

        internal void From(int start)
        {
            if (_entry[start] == NotEntered)
            {
                Enter(start);
            }

            while (_frames.TryPop(out var frame))
            {
                if (frame.Next == frame.Children.Count)
                {
                    Leave(frame.Vertex);
                    continue;
                }

                _frames.Push(frame with { Next = frame.Next + 1 });
                Follow(_vertices.IndexOf(frame.Children.Get(frame.Next)));
            }
        }

        private void Follow(int target)
        {
            if (_entry[target] == NotEntered)
            {
                Enter(target);
            }
            else if (!_isFinished[_sets.Find(target)])
            {
                ContractBackTo(target);
            }
        }

        private void Enter(int vertex)
        {
            _entry[vertex] = _entered++;
            _path.Push(vertex);
            _frames.Push((vertex, _successors.Successors(_vertices.VertexAt(vertex)), 0));
        }

        // The classes entered after the target lie on the cycle, and join the one the target is in.
        private void ContractBackTo(int target)
        {
            while (_entry[_path.Peek()] > _entry[target])
            {
                _sets.Union(_path.Pop(), _path.Peek());
            }
        }

        private void Leave(int vertex)
        {
            if (_path.Peek() == vertex)
            {
                _isFinished[_sets.Find(vertex)] = true;
                _path.Pop();
            }
        }
    }
}
