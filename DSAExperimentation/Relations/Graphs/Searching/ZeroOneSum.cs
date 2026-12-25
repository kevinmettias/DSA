namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>A way worth the sum of its weights, each of which must be 0 or 1.</summary>
public readonly struct ZeroOneSum : IWayExtension<int, int>
{
    private const int FreeStep = 0;
    private const int UnitStep = 1;

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The edge weighs neither 0 nor 1.</exception>
    public bool TryExtend(int way, int edge, out int longer)
    {
        longer = edge is FreeStep or UnitStep
            ? way + edge
            : throw new InvalidOperationException($"0-1 BFS needs every edge weight to be 0 or 1; found {edge}.");
        return true;
    }
}
