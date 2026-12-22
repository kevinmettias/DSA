namespace DSAExperimentation.Domain.Mathematics.Computability;

// A finite description machine for the computability law suite: a finite table of bitstring programs
// and outputs, with Kolmogorov complexity as the shortest program length. The entropy side is U5's
// finite Shannon entropy; the finite table is the decidable shadow of Kolmogorov's invariance
// theorem, not an engine for unbounded descriptions.
/// <summary>Shortest-description lengths in a finite program/output table.</summary>
public sealed class FiniteDescriptionMachine
{
    private readonly IReadOnlyList<(string Program, string Output)> _entries;

    /// <summary>Builds the finite machine from program/output pairs.</summary>
    /// <param name="entries">The finite entries.</param>
    public FiniteDescriptionMachine(IReadOnlyList<(string Program, string Output)> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        _entries = entries;
    }

    /// <summary>The shortest program length producing the target, or null when none does.</summary>
    /// <param name="output">The target output.</param>
    /// <returns>The minimum program bit length, or null.</returns>
    public int? MinimalDescriptionLength(string output)
    {
        ArgumentNullException.ThrowIfNull(output);
        int? best = null;

        foreach (var (program, target) in _entries)
        {
            if (target == output && (best is null || program.Length < best))
            {
                best = program.Length;
            }
        }

        return best;
    }
}
