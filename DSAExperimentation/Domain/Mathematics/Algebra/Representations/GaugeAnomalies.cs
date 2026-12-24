namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// A symmetry of the classical theory can fail in the quantum one. For a gauge symmetry that is fatal, and it is avoided
// only when certain sums over all left-handed fermions vanish. They are sums of whole numbers here.
/// <summary>The sums that must vanish for SU(3) × SU(2) × U(1) to stay a symmetry of the quantum theory.</summary>
/// <param name="ColourCubed">Triplets less antitriplets.</param>
/// <param name="ColourHypercharge">The hypercharge of all coloured states.</param>
/// <param name="WeakHypercharge">The hypercharge of all weak doublets.</param>
/// <param name="HyperchargeCubed">The cubed hypercharge of all states.</param>
/// <param name="GravityHypercharge">The hypercharge of all states.</param>
/// <param name="WeakDoublets">The number of weak doublets, which must be even (Witten).</param>
public readonly record struct GaugeAnomalies(
    int ColourCubed,
    int ColourHypercharge,
    int WeakHypercharge,
    int HyperchargeCubed,
    int GravityHypercharge,
    int WeakDoublets)
{
    /// <summary>Whether every sum vanishes and the number of doublets is even.</summary>
    public bool Cancel =>
        this is { ColourCubed: 0, ColourHypercharge: 0, WeakHypercharge: 0, HyperchargeCubed: 0, GravityHypercharge: 0 }
        && WeakDoublets % 2 == 0;

    /// <summary>Adds up the anomalies of a list of multiplets, with six times the hypercharge in each sum.</summary>
    /// <param name="multiplets">The left-handed multiplets.</param>
    /// <returns>The sums.</returns>
    public static GaugeAnomalies Of(IReadOnlyList<FermionMultiplet> multiplets)
    {
        ArgumentNullException.ThrowIfNull(multiplets);
        var coloured = multiplets.Where(multiplet => multiplet.Colour != 1).ToArray();
        var doublets = multiplets.Where(multiplet => multiplet.WeakStates == 2).ToArray();
        return new GaugeAnomalies(
            coloured.Sum(multiplet => Math.Sign(multiplet.Colour) * multiplet.WeakStates),
            coloured.Sum(multiplet => multiplet.WeakStates * multiplet.SixfoldHypercharge),
            doublets.Sum(multiplet => Math.Abs(multiplet.Colour) * multiplet.SixfoldHypercharge),
            multiplets.Sum(multiplet => multiplet.StateCount * multiplet.SixfoldHypercharge
                * multiplet.SixfoldHypercharge * multiplet.SixfoldHypercharge),
            multiplets.Sum(multiplet => multiplet.StateCount * multiplet.SixfoldHypercharge),
            doublets.Sum(multiplet => Math.Abs(multiplet.Colour)));
    }
}
