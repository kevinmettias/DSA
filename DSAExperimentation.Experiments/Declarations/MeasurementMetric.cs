namespace DSAExperimentation.Experiments.Declarations;

// The quantities a measured configuration can state (ARCHITECTURE 21.14, the review of 2026-12-09):
// execution time, allocated bytes per operation, retained bytes after construction and peak working
// set are different measurements, never interchangeable readings of one number. Flags, because one
// run can report time beside allocation.
/// <summary>The quantities a measured configuration reports, each kept distinct.</summary>
[Flags]
public enum MeasurementMetric
{
    /// <summary>No metric named.</summary>
    None = 0,

    /// <summary>Execution time per operation.</summary>
    ExecutionTime = 1 << 0,

    /// <summary>Bytes allocated per operation.</summary>
    AllocatedBytes = 1 << 1,

    /// <summary>Bytes retained by a constructed value.</summary>
    RetainedBytes = 1 << 2,

    /// <summary>Peak working-set increase of a call.</summary>
    PeakWorkingSet = 1 << 3,
}
