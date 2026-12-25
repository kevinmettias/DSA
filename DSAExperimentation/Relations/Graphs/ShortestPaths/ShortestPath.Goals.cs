using System.Numerics;
using DSAExperimentation.Relations.Graphs.Searching;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// What a shortest-path search looks for. Dijkstra looks for every vertex, ordered by distance alone (EveryVertex). A* looks
// for one, orders the open vertices by the distance and the heuristic's estimate of what is left, and ends once that vertex
// is taken. The search is a type and not a target that may be null, so a vertex can be a plain number.
public static partial class ShortestPath
{
    // A*: one target, taken in the order of distance and estimate.
    private readonly struct TargetGoal<TVertex, TWeight, THeuristic>(TVertex target)
        : ISearchKey<TVertex, TWeight, TWeight>, ISearchVisitor<TVertex, TWeight>
        where TVertex : notnull
        where TWeight : INumber<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
    {
        private readonly TVertex _target = target;

        public TWeight KeyOf(TVertex vertex, TWeight value) => value + THeuristic.Estimate(vertex, _target);

        public bool Visit(TVertex vertex, TWeight value) => !EqualityComparer<TVertex>.Default.Equals(vertex, _target);
    }
}
