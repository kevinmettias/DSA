namespace DSAExperimentation.Experiments.Declarations;

// A configuration's standing, ARCHITECTURE 21.10's seven statuses. A declaration claims no more than its suites and
// benchmarks show: Verified means a law suite of the family runs it; Admitted means a benchmark of the family runs it,
// harness-checked, and no law suite of the family does. Measured means a named run measured it, naming that run, whether
// it is exploratory or established, and the metric it reports (P5.4); it is either law-suite verified (no Reason) or
// benchmark-only (its Reason says why no law suite runs it). The configurations of the reproduced runs 30 to 36 claim
// it.
// Possible, Compatible and Excluded name configurations not built, which have no factory method to carry a
// declaration; how a family declares them is P5.4's, with the export that shows them.
/// <summary>A configuration's standing, ARCHITECTURE 21.10's seven statuses.</summary>
public enum ConfigurationStatus
{
    /// <summary>A meaningful configuration not yet built.</summary>
    Possible,

    /// <summary>Its components fit together, not yet built.</summary>
    Compatible,

    /// <summary>Built, under no suite or benchmark of the family.</summary>
    Implemented,

    /// <summary>Run by a benchmark of the family, harness-checked, under none of its law suites.</summary>
    Admitted,

    /// <summary>Run by a law suite of the family.</summary>
    Verified,

    /// <summary>Measured by a named run whose standing is exploratory or established (P5.4).</summary>
    Measured,

    /// <summary>Not built, for a stated reason.</summary>
    Excluded,
}
