using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// Tarjan's algorithm under bounded execution (program C, C2's second consumer): the same discovery
// indexes, low-links and drains as the recursive form, with every resource the caller's and bounded
// apart (the owner's instruction: the execution stack and the component stack are different things):
// - execution frames - a BoundedStack of WalkFrames, each holding a frame cursor (C1), in place of the
//   call stack;
// - per-vertex state - TarjanMaps, the caller's property maps and set;
// - the component stack - a BoundedStack of vertices with its own capacity, in place of the BCL stack;
// - output - a sink given each vertex's component number, components numbered from 0 in the order they
//   are drained (reverse topological order of the condensation), in place of the list of lists.
// A vertex is opened only when both stacks have room, so running out stops the run before the vertex is
// touched, and the outcome names the stack: FramesExhausted or WorkStackExhausted.
//
// Partial result: a component is drained only when its root finishes, after every vertex reachable from
// it has finished, so every component written to the sink before a stack ran out is a complete strongly
// connected component of the whole graph, and the count returned is how many were written. The maps,
// the stacks and the sink's other entries are unspecified until the caller clears them. Run to
// completion, it leaves both stacks and the on-stack set empty and the maps holding every vertex's index
// and low-link, as the workspace overload does. The recursive forms are unchanged beside it.
public static partial class StronglyConnectedComponents
{
    /// <summary>
    /// Finds every strongly connected component by Tarjan's algorithm over caller-supplied, bounded stacks,
    /// writing each vertex's component number to a sink, in the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as the graph's universe.</param>
    /// <param name="maps">The per-vertex state, empty, which the search fills.</param>
    /// <param name="frames">An empty stack of execution frames; its capacity bounds the search's depth.</param>
    /// <param name="componentStack">An empty stack for vertices awaiting their component; its capacity is its own.</param>
    /// <param name="componentOf">Given each vertex's component number, components numbered in drain order from 0.</param>
    /// <returns>Completed with the number of components, or which stack ran out with the number of complete components written.</returns>
    public static BoundedRun<int> TarjanBounded<TSuccessors, TVertices, TVertex, TChildren, TCursor, TIndex, TLow, TOnStack, TFrames, TWork, TSink>(
        TSuccessors successors,
        TVertices vertices,
        TarjanMaps<TVertex, TIndex, TLow, TOnStack> maps,
        BoundedStack<WalkFrame<TVertex, TCursor>, TFrames> frames,
        BoundedStack<TVertex, TWork> componentStack,
        TSink componentOf)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
        where TFrames : struct, IIndexedBuffer<WalkFrame<TVertex, TCursor>>
        where TWork : struct, IIndexedBuffer<TVertex>
        where TSink : struct, IVertexSink<TVertex, int>
    {
        var search = new BoundedTarjan<TSuccessors, TVertex, TChildren, TCursor, TIndex, TLow, TOnStack, TFrames, TWork, TSink>(
            successors, maps, frames, componentStack, componentOf);

        for (var position = 0; position < vertices.Count; position++)
        {
            var root = vertices.VertexAt(position);

            if (maps.DiscoveryIndex.TryGetValue(root, out _))
            {
                continue;
            }

            var outcome = search.SearchFrom(root);

            if (outcome != RunOutcome.Completed)
            {
                return new BoundedRun<int>(outcome, search.Components);
            }
        }

        return new BoundedRun<int>(RunOutcome.Completed, search.Components);
    }

    // The explicit-stack search, a mutable struct held in a local so a run allocates nothing of its own:
    // one root's depth-first pass at a time, the frames standing for the recursion and the component
    // stack for Tarjan's own.
    private struct BoundedTarjan<TSuccessors, TVertex, TChildren, TCursor, TIndex, TLow, TOnStack, TFrames, TWork, TSink>(
        TSuccessors successors,
        TarjanMaps<TVertex, TIndex, TLow, TOnStack> maps,
        BoundedStack<WalkFrame<TVertex, TCursor>, TFrames> frames,
        BoundedStack<TVertex, TWork> componentStack,
        TSink componentOf)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
        where TFrames : struct, IIndexedBuffer<WalkFrame<TVertex, TCursor>>
        where TWork : struct, IIndexedBuffer<TVertex>
        where TSink : struct, IVertexSink<TVertex, int>
    {
        private int _nextIndex;

        public int Components { get; private set; }

        public RunOutcome SearchFrom(TVertex root)
        {
            var opened = Open(root, 0);

            if (opened != RunOutcome.Completed)
            {
                return opened;
            }

            while (frames.TryPeek(out var frame))
            {
                var cursor = frame.Cursor;

                if (cursor.TryNext(successors, frame.Node, out var child))
                {
                    frames.ReplaceTop(frame with { Cursor = cursor });

                    if (!maps.DiscoveryIndex.TryGetValue(child, out var childIndex))
                    {
                        opened = Open(child, frame.Depth + 1);

                        if (opened != RunOutcome.Completed)
                        {
                            return opened;
                        }
                    }
                    else if (maps.OnStack.Contains(child))
                    {
                        LowerTo(frame.Node, childIndex);
                    }

                    continue;
                }

                _ = frames.TryPop(out _);
                Finish(frame.Node);
            }

            return RunOutcome.Completed;
        }

        // Discovers a vertex, if both stacks have room: its index and low-link, a frame, a place on the
        // component stack. Nothing is touched when either is full.
        private RunOutcome Open(TVertex vertex, int depth)
        {
            if (frames.Count == frames.Capacity)
            {
                return RunOutcome.FramesExhausted;
            }

            if (componentStack.Count == componentStack.Capacity)
            {
                return RunOutcome.WorkStackExhausted;
            }

            var index = _nextIndex++;
            maps.DiscoveryIndex.Set(vertex, index);
            maps.LowLink.Set(vertex, index);
            _ = frames.TryPush(new WalkFrame<TVertex, TCursor>(vertex, depth, TCursor.Open(successors, vertex)));
            _ = componentStack.TryPush(vertex);
            _ = maps.OnStack.Add(vertex);
            return RunOutcome.Completed;
        }

        // A vertex whose children are all walked: a component root drains its component, then the parent,
        // now on top, takes the vertex's low-link, as the recursive call's caller does on return.
        private void Finish(TVertex vertex)
        {
            var low = Read(maps.LowLink, vertex);

            if (low == Read(maps.DiscoveryIndex, vertex))
            {
                Drain(vertex);
            }

            if (frames.TryPeek(out var parent))
            {
                LowerTo(parent.Node, low);
            }
        }

        private void Drain(TVertex root)
        {
            TVertex member;

            do
            {
                _ = componentStack.TryPop(out member);
                _ = maps.OnStack.Remove(member);
                componentOf.Set(member, Components);
            } while (!EqualityComparer<TVertex>.Default.Equals(member, root));

            Components++;
        }

        private void LowerTo(TVertex vertex, int value) =>
            maps.LowLink.Set(vertex, Math.Min(Read(maps.LowLink, vertex), value));

        private static int Read<TMap>(TMap map, TVertex vertex)
            where TMap : struct, IVertexMap<TVertex, int>
        {
            _ = map.TryGetValue(vertex, out var value);
            return value;
        }
    }
}
