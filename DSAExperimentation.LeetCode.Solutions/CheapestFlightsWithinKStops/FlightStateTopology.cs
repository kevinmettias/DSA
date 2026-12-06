using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.CheapestFlightsWithinKStops;

internal readonly struct FlightStateTopology : IEdgeTopology<FlightState, ListEdges<FlightState, int>, int>
{
    public static ListEdges<FlightState, int> GetEdges(FlightState node) => new(node.Edges);
}
