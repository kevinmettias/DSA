using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Devices.Jugs;

/// <summary>How much each jug holds, in the jugs' order.</summary>
/// <param name="Volumes">The volumes, from none to each jug's capacity.</param>
public readonly record struct JugVolumes(ImmutableArray<int> Volumes)
{
    /// <summary>Finds how much a jug holds.</summary>
    /// <param name="jug">The jug's number.</param>
    /// <returns>Its volume.</returns>
    public int this[int jug] => Volumes[jug];

    /// <inheritdoc/>
    public bool Equals(JugVolumes other) => Volumes.AsSpan().SequenceEqual(other.Volumes.AsSpan());

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var volume in Volumes)
        {
            hash.Add(volume);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc/>
    public override string ToString() => $"({string.Join(", ", Volumes)})";
}
