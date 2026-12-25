namespace DSAExperimentation.Relations.Spaces.Incidences;

/// <summary>The Fano plane PG(2,2) as a finite projective plane incidence structure.</summary>
public sealed class FanoProjectivePlane : IProjectiveSpace<int, int>
{
    private static readonly int[][] LineMembers =
    [
        [0, 1, 3],
        [1, 2, 4],
        [2, 3, 5],
        [3, 4, 6],
        [4, 5, 0],
        [5, 6, 1],
        [6, 0, 2],
    ];

    /// <inheritdoc/>
    public IReadOnlyList<int> Points { get; } = [0, 1, 2, 3, 4, 5, 6];

    /// <inheritdoc/>
    public IReadOnlyList<int> Lines { get; } = [0, 1, 2, 3, 4, 5, 6];

    /// <inheritdoc/>
    public bool IsIncident(int point, int line) => Array.IndexOf(LineMembers[line], point) >= 0;
}
