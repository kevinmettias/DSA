using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// Bridges and articulation points under bounded execution (program C, C2's third consumer): the same
// discovery indexes, low-links, parent-edge skip and root rule as the recursive form, with every resource
// the caller's - execution frames in a BoundedStack of LowLinkFrames (no algorithm stack of its own is
// needed here, unlike Tarjan's), the per-vertex state in LowLinkMaps, and the output in two sets: the
// articulation points in a vertex set, the bridges in a set keyed by the edge (parent, child), a non-graph
// key the general property contracts serve. A vertex is opened only when a frame is free; running out
// stops the run with FramesExhausted before the vertex is touched.
//
// Partial result: an edge is added as a bridge only when its child has finished, its low-link final, and a
// non-root vertex as an articulation point only on a finished child's evidence, so everything written
// before the frames ran out is a true bridge or articulation point of the whole graph - a subset of the
// full answer. A root's articulation is decided when the root finishes, so a stopped run may lack it. The
// maps are unspecified until the caller clears them. The recursive forms are unchanged beside it.
public static partial class BridgesAndArticulationPoints
{
    /// <summary>
    /// Finds the bridges and articulation points of an undirected graph over a caller-supplied, bounded stack of
    /// frames, writing them to caller-supplied sets, in the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's symmetric adjacency, each undirected edge stored from both ends.</param>
    /// <param name="vertices">Every vertex, as the graph's universe.</param>
    /// <param name="maps">The per-vertex state, empty, which the search fills.</param>
    /// <param name="frames">An empty stack of execution frames; its capacity bounds the search's depth.</param>
    /// <param name="bridges">Given each bridge as (DFS parent, child).</param>
    /// <param name="articulationPoints">Given each articulation point.</param>
    /// <returns>Completed, or FramesExhausted with the bridges and articulation points found so far written.</returns>
    public static RunOutcome FindBounded<TSuccessors, TVertices, TVertex, TChildren, TCursor, TIndex, TLow, TFrames, TBridges, TPoints>(
        TSuccessors successors,
        TVertices vertices,
        LowLinkMaps<TVertex, TIndex, TLow> maps,
        BoundedStack<LowLinkFrame<TVertex, TCursor>, TFrames> frames,
        TBridges bridges,
        TPoints articulationPoints)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TFrames : struct, IIndexedBuffer<LowLinkFrame<TVertex, TCursor>>
        where TBridges : struct, IPropertySet<(TVertex A, TVertex B)>
        where TPoints : struct, IVertexSet<TVertex>
    {
        var search = new BoundedLowLink<TSuccessors, TVertex, TChildren, TCursor, TIndex, TLow, TFrames, TBridges, TPoints>(
            successors, maps, frames, bridges, articulationPoints);

        for (var position = 0; position < vertices.Count; position++)
        {
            var root = vertices.VertexAt(position);

            if (!maps.DiscoveryIndex.TryGetValue(root, out _) && !search.SearchFrom(root))
            {
                return RunOutcome.FramesExhausted;
            }
        }

        return RunOutcome.Completed;
    }

    // The explicit-stack search, a mutable struct held in a local: one root's depth-first pass at a time.
    private struct BoundedLowLink<TSuccessors, TVertex, TChildren, TCursor, TIndex, TLow, TFrames, TBridges, TPoints>(
        TSuccessors successors,
        LowLinkMaps<TVertex, TIndex, TLow> maps,
        BoundedStack<LowLinkFrame<TVertex, TCursor>, TFrames> frames,
        TBridges bridges,
        TPoints articulationPoints)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TFrames : struct, IIndexedBuffer<LowLinkFrame<TVertex, TCursor>>
        where TBridges : struct, IPropertySet<(TVertex A, TVertex B)>
        where TPoints : struct, IVertexSet<TVertex>
    {
        private int _nextIndex;

        // False when a frame was needed past the capacity.
        public bool SearchFrom(TVertex root)
        {
            // presumption: allow -- a root has no parent; HasParent false marks the field as unread.
            if (!Open(root, default!, hasParent: false))
            {
                return false;
            }

            while (frames.TryPeek(out var frame))
            {
                var cursor = frame.Cursor;

                if (!cursor.TryNext(successors, frame.Node, out var child))
                {
                    _ = frames.TryPop(out _);
                    Finish(frame);
                    continue;
                }

                frame = frame with { Cursor = cursor };

                if (frame.HasParent && !frame.SkippedParentEdge && EqualityComparer<TVertex>.Default.Equals(child, frame.Parent))
                {
                    frames.ReplaceTop(frame with { SkippedParentEdge = true });
                    continue;
                }

                frames.ReplaceTop(frame);

                if (maps.DiscoveryIndex.TryGetValue(child, out var childIndex))
                {
                    LowerTo(frame.Node, childIndex);
                }
                else if (!Open(child, frame.Node, hasParent: true))
                {
                    return false;
                }
            }

            return true;
        }

        private bool Open(TVertex vertex, TVertex parent, bool hasParent)
        {
            if (frames.Count == frames.Capacity)
            {
                return false;
            }

            var index = _nextIndex++;
            maps.DiscoveryIndex.Set(vertex, index);
            maps.LowLink.Set(vertex, index);
            _ = frames.TryPush(new LowLinkFrame<TVertex, TCursor>(vertex, parent, hasParent, false, 0, TCursor.Open(successors, vertex)));
            return true;
        }

        // A finished vertex hands its low-link to its parent, now on top, as the recursive call's caller
        // does on return: the edge is a bridge when nothing below the child reaches the parent or above, and
        // a non-root parent is an articulation point when nothing below reaches above it. A root counts
        // its tree children and decides its own articulation when it finishes.
        private void Finish(LowLinkFrame<TVertex, TCursor> finished)
        {
            var low = LowLinkMap.Read(maps.LowLink, finished.Node);

            if (!frames.TryPeek(out var parent))
            {
                if (finished.TreeChildren >= MinimumRootChildrenForArticulation)
                {
                    _ = articulationPoints.Add(finished.Node);
                }

                return;
            }

            var parentIndex = LowLinkMap.Read(maps.DiscoveryIndex, parent.Node);
            LowerTo(parent.Node, low);

            if (low > parentIndex)
            {
                _ = bridges.Add((parent.Node, finished.Node));
            }

            if (!parent.HasParent)
            {
                frames.ReplaceTop(parent with { TreeChildren = parent.TreeChildren + 1 });
            }
            else if (low >= parentIndex)
            {
                _ = articulationPoints.Add(parent.Node);
            }
        }

        private readonly void LowerTo(TVertex vertex, int value) =>
            maps.LowLink.Set(vertex, Math.Min(LowLinkMap.Read(maps.LowLink, vertex), value));
    }
}
