namespace DSAExperimentation.Experiments.Declarations;

// Whether a measured configuration's named run establishes its claimed result under ARCHITECTURE 21.5's two
// passes and A/A comparison, or is an exploratory reading under 21.14.
/// <summary>Whether a measured configuration's run is exploratory or established.</summary>
public enum MeasurementStanding
{
    /// <summary>One exploratory reading, not reproduced under 21.5's two passes and A/A.</summary>
    Exploratory,

    /// <summary>Reproduced under 21.5's two passes and A/A comparison.</summary>
    Established,
}
