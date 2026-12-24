namespace DSAExperimentation.Domain.Science.Chemistry;

// The isotope system: one fact table of nuclides plus derived indices, composed over the element
// facts. This file demonstrates the five data-model rules N127-N131 and is the structural template
// for the full table.
//
// Architecture:
// - An isotope COMPOSES its element, referenced by the element's identity (AtomicNumber), never by a
//   copy of the element's data. Notation ("C-14") is DERIVED from the element's symbol and the mass
//   number through ChemicalElements, never stored (storing it would be a second source of truth —
//   N131's parallel-collection hazard at the field level).
// - Identity is (AtomicNumber, MassNumber): a MEMBERSHIP key, not a range. Not every mass number in
//   a bounds is a real nuclide, so ByElementAndMass and ByNotation are PARTIAL (nullable), while
//   ByElement(AtomicNumber) is TOTAL (every element is a valid key). This is the N129/N130 split.
// - Stability is a CLOSED set (Stable / Radioactive): "stable" is an explicit discriminator, never a
//   sentinel like an infinite half-life. DecayMode and HalfLife are the radioactive-only payload
//   (null when stable), so "a stable isotope has a half-life" is unrepresentable.
// - ByElement, Radioactive and ByHalfLifeAbove are DERIVED INDICES — projections over the one store,
//   never hand-maintained parallel collections (N131).
//
// Full-table plan (for the DSA worker — this file is a curated demonstration subset, NOT the
// authority): the complete nuclide table mirrors NUBASE / NuDat / AME (~3,300 known nuclides) and is
// written only by a sync tool that records the source and revision (N128's provenance clause), never
// hand-typed. The full property set each nuclide carries — natural abundance, spin/parity, magnetic
// moment, decay branches with branching ratios, Q-values — is a single per-nuclide record on the same
// Isotope type, so the derived indices stay projections and no property becomes a second table. The
// current subset is 16 well-known nuclides (hydrogen, carbon, potassium, uranium and the radon decay
// chain), chosen to exercise every filter. DecayMode is simplified to the PRIMARY decay mode here;
// the full table records the set of decay branches.

// Kept as the distance from the smallest, so that the default value of the type is a mass number too.
/// <summary>A mass number: the count of protons plus neutrons (a positive integer); 1 by default.</summary>
public readonly struct MassNumber : IEquatable<MassNumber>, IComparable<MassNumber>
{
    /// <summary>The smallest mass number.</summary>
    public const int Min = 1;

    private readonly int _aboveMin;

    /// <summary>Creates a mass number, refusing anything below one.</summary>
    /// <param name="value">The mass number A.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is below one.</exception>
    public MassNumber(int value)
    {
        if (value < Min)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"A mass number is at least {Min}.");
        }

        _aboveMin = value - Min;
    }

    /// <summary>The mass number A.</summary>
    public int Value => _aboveMin + Min;

    /// <inheritdoc />
    public bool Equals(MassNumber other) => _aboveMin == other._aboveMin;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is MassNumber other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Value;

    /// <inheritdoc />
    public int CompareTo(MassNumber other) => _aboveMin.CompareTo(other._aboveMin);

    /// <inheritdoc />
    public override string ToString() => Value.ToString();

    public static bool operator ==(MassNumber left, MassNumber right) => left.Equals(right);

    public static bool operator !=(MassNumber left, MassNumber right) => !left.Equals(right);
}

/// <summary>A half-life: a positive duration, stored canonically in seconds.</summary>
/// <remarks>
/// A quantity with units, not a closed-range type (N129): any positive duration is a valid half-life,
/// and "stable" is <see cref="Stability.Stable"/>, never an infinite value here. The unit factories
/// keep the data readable ("1.25 billion years") without a unit enum. No duration stands out as the usual one, so the
/// default value of the type is none, and says so when it is read or compared.
/// </remarks>
public readonly struct HalfLife : IEquatable<HalfLife>, IComparable<HalfLife>
{
    /// <summary>The Julian year in seconds (365.25 days) — the standard half-life year.</summary>
    public const double SecondsPerYear = 31_557_600.0;

    private const double SecondsPerDay = 86_400.0;

    private readonly double _seconds;

    private HalfLife(double seconds)
    {
        if (seconds <= 0 || double.IsNaN(seconds) || double.IsInfinity(seconds))
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "A half-life is a positive, finite duration.");
        }

        _seconds = seconds;
    }

    /// <summary>The half-life in seconds.</summary>
    /// <exception cref="InvalidOperationException">This is the type's default value, which has no duration.</exception>
    public double TotalSeconds => _seconds > 0
        ? _seconds
        : throw new InvalidOperationException("This half-life has no duration: make one with FromSeconds, FromDays or FromYears.");

    /// <summary>The half-life in Julian years.</summary>
    public double TotalYears => TotalSeconds / SecondsPerYear;

    /// <summary>A half-life given in seconds.</summary>
    public static HalfLife FromSeconds(double seconds) => new(seconds);

    /// <summary>A half-life given in days.</summary>
    public static HalfLife FromDays(double days) => new(days * SecondsPerDay);

    /// <summary>A half-life given in Julian years.</summary>
    public static HalfLife FromYears(double years) => new(years * SecondsPerYear);

    /// <inheritdoc />
    public bool Equals(HalfLife other) => _seconds.Equals(other._seconds);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is HalfLife other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => _seconds.GetHashCode();

    /// <inheritdoc />
    public int CompareTo(HalfLife other) => TotalSeconds.CompareTo(other.TotalSeconds);

    /// <inheritdoc />
    public override string ToString() => _seconds > 0 ? $"{_seconds:g}s" : "none";

    public static bool operator ==(HalfLife left, HalfLife right) => left.Equals(right);

    public static bool operator !=(HalfLife left, HalfLife right) => !left.Equals(right);
}

/// <summary>Whether a nuclide is stable or radioactive.</summary>
/// <remarks>The closed discriminator: "stable" is explicit, never an infinite half-life.</remarks>
public enum Stability
{
    /// <summary>The nuclide does not decay.</summary>
    Stable,

    /// <summary>The nuclide decays.</summary>
    Radioactive,
}

/// <summary>The primary decay mode of a radioactive nuclide.</summary>
/// <remarks>
/// Closed for exhaustive dispatch (the sa-mod-manager lesson): an enum, not a string. The full table
/// records the set of decay branches with ratios; this type names the primary mode.
/// </remarks>
public enum DecayMode
{
    /// <summary>Alpha emission (a helium-4 nucleus).</summary>
    Alpha,

    /// <summary>Beta-minus emission (a neutron becomes a proton, emitting an electron).</summary>
    BetaMinus,

    /// <summary>Beta-plus emission (a proton becomes a neutron, emitting a positron).</summary>
    BetaPlus,

    /// <summary>Electron capture (a proton captures an inner electron, becoming a neutron).</summary>
    ElectronCapture,

    /// <summary>Spontaneous fission into two lighter nuclei.</summary>
    SpontaneousFission,
}

/// <summary>One nuclide: the isotope of an element, with its nuclear identity and decay facts.</summary>
/// <param name="Element">The element (Z), the composition parent.</param>
/// <param name="MassNumber">The mass number A (protons plus neutrons).</param>
/// <param name="Stability">Whether the nuclide is stable or radioactive.</param>
/// <param name="DecayMode">The primary decay mode; null when stable.</param>
/// <param name="HalfLife">The half-life; null when stable.</param>
public sealed record Isotope(
    AtomicNumber Element,
    MassNumber MassNumber,
    Stability Stability,
    DecayMode? DecayMode,
    HalfLife? HalfLife)
{
    /// <summary>The isotope notation, derived from the element's symbol and the mass number ("C-14").</summary>
    public string Notation => $"{ChemicalElements.ByAtomicNumber(Element).Symbol}-{MassNumber.Value}";
}

/// <summary>The nuclide identity and decay facts for a curated demonstration subset.</summary>
public static class Isotopes
{
    private static readonly Isotope[] Table =
    [
        // Hydrogen.
        Isotope(1, 1, Stability.Stable, null, null),
        Isotope(1, 2, Stability.Stable, null, null),
        Isotope(1, 3, Stability.Radioactive, DecayMode.BetaMinus, HalfLife.FromYears(12.32)),
        // Carbon.
        Isotope(6, 12, Stability.Stable, null, null),
        Isotope(6, 13, Stability.Stable, null, null),
        Isotope(6, 14, Stability.Radioactive, DecayMode.BetaMinus, HalfLife.FromYears(5_730)),
        // Potassium.
        Isotope(19, 39, Stability.Stable, null, null),
        Isotope(19, 40, Stability.Radioactive, DecayMode.BetaMinus, HalfLife.FromYears(1_250_000_000)),
        Isotope(19, 41, Stability.Stable, null, null),
        // Uranium.
        Isotope(92, 234, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromYears(245_500)),
        Isotope(92, 235, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromYears(703_800_000)),
        Isotope(92, 238, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromYears(4_468_000_000)),
        // The thorium and radon decay chain.
        Isotope(90, 232, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromYears(14_050_000_000)),
        Isotope(88, 226, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromYears(1_600)),
        Isotope(86, 222, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromDays(3.8235)),
        Isotope(84, 210, Stability.Radioactive, DecayMode.Alpha, HalfLife.FromDays(138.376)),
    ];

    /// <summary>All nuclides in the curated subset, ordered by element then mass number.</summary>
    public static IReadOnlyList<Isotope> All => Array.AsReadOnly(Table);

    /// <summary>The isotopes of one element, in mass-number order (possibly empty).</summary>
    /// <param name="element">The element.</param>
    /// <returns>The element's isotopes.</returns>
    /// <remarks>Total: every element is a valid key. A derived index, not a parallel collection.</remarks>
    public static IReadOnlyList<Isotope> ByElement(AtomicNumber element) =>
        Table.Where(isotope => isotope.Element == element).ToArray();

    /// <summary>The radioactive nuclides in the subset.</summary>
    /// <returns>The radioactive nuclides.</returns>
    /// <remarks>A derived index over the stability discriminator.</remarks>
    public static IReadOnlyList<Isotope> Radioactive() =>
        Table.Where(isotope => isotope.Stability == Stability.Radioactive).ToArray();

    /// <summary>The radioactive nuclides whose half-life meets or exceeds a threshold.</summary>
    /// <param name="threshold">The minimum half-life.</param>
    /// <returns>The long-lived radioactive nuclides.</returns>
    public static IReadOnlyList<Isotope> ByHalfLifeAtLeast(HalfLife threshold) =>
        Table.Where(isotope => isotope.HalfLife is { } halfLife && halfLife.CompareTo(threshold) >= 0).ToArray();

    /// <summary>Looks up a nuclide by element and mass number.</summary>
    /// <param name="element">The element (Z).</param>
    /// <param name="massNumber">The mass number (A).</param>
    /// <returns>The nuclide, or null when the (element, mass) pair is not in the subset.</returns>
    /// <remarks>Partial: the (Z, A) pair is a membership key, not a range (N130).</remarks>
    public static Isotope? ByElementAndMass(AtomicNumber element, MassNumber massNumber) =>
        Table.FirstOrDefault(isotope => isotope.Element == element && isotope.MassNumber == massNumber);

    /// <summary>Looks up a nuclide by its notation ("C-14").</summary>
    /// <param name="notation">The isotope notation.</param>
    /// <returns>The nuclide, or null when the notation is unknown.</returns>
    /// <remarks>Partial: notation is an open membership key over a string, like a symbol.</remarks>
    public static Isotope? ByNotation(string notation) =>
        Table.FirstOrDefault(isotope => string.Equals(isotope.Notation, notation, StringComparison.Ordinal));

    /// <summary>Builds one nuclide, validating its identity and decay facts at construction.</summary>
    private static Isotope Isotope(
        int element,
        int massNumber,
        Stability stability,
        DecayMode? decayMode,
        HalfLife? halfLife) =>
        new(new AtomicNumber(element), new MassNumber(massNumber), stability, decayMode, halfLife);
}
