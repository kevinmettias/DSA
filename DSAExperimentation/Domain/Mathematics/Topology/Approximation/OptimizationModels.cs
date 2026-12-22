namespace DSAExperimentation.Domain.Mathematics.Topology.Approximation;

/// <summary>A 0/1 knapsack instance with integer weights, values and capacity.</summary>
/// <param name="Weights">Item weights.</param>
/// <param name="Values">Item values.</param>
/// <param name="Capacity">The knapsack capacity.</param>
public sealed record KnapsackInstance(int[] Weights, int[] Values, int Capacity)
{
    /// <summary>The number of items.</summary>
    public int Count => Weights.Length;
}

/// <summary>A set-cover instance over a finite universe.</summary>
/// <param name="UniverseSize">The universe size 0..n-1.</param>
/// <param name="Sets">The finite covering sets.</param>
public sealed record SetCoverInstance(int UniverseSize, IReadOnlyList<IReadOnlyList<int>> Sets);

/// <summary>An undirected graph edge with a weight.</summary>
/// <param name="First">One endpoint.</param>
/// <param name="Second">The other endpoint.</param>
/// <param name="Weight">The edge weight.</param>
public readonly record struct UndirectedEdge(int First, int Second, double Weight);

/// <summary>A small finite optimization instance type re-exported for approximation laws.</summary>
/// <param name="VertexCount">The vertex count.</param>
/// <param name="Edges">The finite edges.</param>
public sealed record UndirectedGraphInstance(int VertexCount, IReadOnlyList<UndirectedEdge> Edges);

/// <summary>A planar point for k-center instances.</summary>
/// <param name="X">The x-coordinate.</param>
/// <param name="Y">The y-coordinate.</param>
public readonly record struct PlanarSite(double X, double Y);
