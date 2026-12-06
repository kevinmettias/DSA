using System.Numerics;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// What the shared relaxation loop is searching for, as its own axis: a candidate's queue priority and
// whether settling a vertex ends the search. Dijkstra searches exhaustively - priority is the distance
// alone and nothing stops it early - and A* searches for one target, adding the heuristic's estimate
// of what is left and stopping once the target is settled. Stated as a goal type rather than a null
// target, so "no target" is the type's choice at compile time and needs no reserved vertex value: a
// value-type vertex (an int index) has no null, and its default value is a real vertex.
public static partial class ShortestPath
{
    private interface ISearchGoal<TVertex, TWeight>
        where TVertex : notnull
        where TWeight : INumber<TWeight>
    {
        TWeight Priority(TVertex vertex, TWeight distance);

        bool IsReached(TVertex vertex);
    }

    // Dijkstra: every reachable vertex is settled, in order of distance.
    private readonly struct ExhaustiveGoal<TVertex, TWeight> : ISearchGoal<TVertex, TWeight>
        where TVertex : notnull
        where TWeight : INumber<TWeight>
    {
        public TWeight Priority(TVertex vertex, TWeight distance) => distance;

        public bool IsReached(TVertex vertex) => false;
    }

    // A*: toward one target under a consistent heuristic (see IPathHeuristic), which is what lets the
    // search stop the moment the target is settled.
    private readonly struct TargetGoal<TVertex, TWeight, THeuristic>(TVertex target) : ISearchGoal<TVertex, TWeight>
        where TVertex : notnull
        where TWeight : INumber<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
    {
        private readonly TVertex _target = target;

        public TWeight Priority(TVertex vertex, TWeight distance) => distance + THeuristic.Estimate(vertex, _target);

        public bool IsReached(TVertex vertex) => EqualityComparer<TVertex>.Default.Equals(vertex, _target);
    }
}
