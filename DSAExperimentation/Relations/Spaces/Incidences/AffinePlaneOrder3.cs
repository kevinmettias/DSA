namespace DSAExperimentation.Relations.Spaces.Incidences;

/// <summary>The affine plane of order 3 over F_3^2: nine points and four parallel classes of three lines.</summary>
public sealed class AffinePlaneOrder3 : IAffinePlane<int, int>
{
    /// <summary>Builds the affine plane AG(2,3).</summary>
    public AffinePlaneOrder3()
    {
        Points = Enumerable.Range(0, 9).ToArray();
        Lines = Enumerable.Range(0, 12).ToArray();
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> Points { get; }

    /// <inheritdoc/>
    public IReadOnlyList<int> Lines { get; }

    /// <inheritdoc/>
    public bool IsIncident(int point, int line)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(point);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(point, 9);
        ArgumentOutOfRangeException.ThrowIfNegative(line);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(line, 12);
        var x = point % 3;
        var y = point / 3;

        if (line < 3)
        {
            return y == line;
        }

        if (line < 6)
        {
            return x == line - 3;
        }

        if (line < 9)
        {
            return y == (x + (line - 6)) % 3;
        }

        return y == ((2 * x) + (line - 9)) % 3;
    }
}
