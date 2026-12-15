namespace DSAExperimentation.Experiments.Declarations;

// The eight rungs of the specialization frontier (ARCHITECTURE 21.10), from a configuration composed at run time to one
// written for the hardware. A declared configuration names the rung it stands on, so the coverage table phase 5 exports
// (P5.4) can be generated from the declarations instead of kept by hand.
/// <summary>A rung of the specialization frontier, ARCHITECTURE 21.10's numbering.</summary>
public enum Rung
{
    /// <summary>Composed at run time, by object or delegate.</summary>
    RuntimeComposed = 1,

    /// <summary>Composed statically: every dimension a type argument.</summary>
    StaticallyComposed = 2,

    /// <summary>Some dimensions bound, others still type arguments.</summary>
    PartiallyBound = 3,

    /// <summary>A closed configuration of a composed implementation.</summary>
    Closed = 4,

    /// <summary>Some dimensions written in, the rest open.</summary>
    PartiallySpecialized = 5,

    /// <summary>Every dimension written in: the dedicated implementation.</summary>
    FullySpecialized = 6,

    /// <summary>Only what one problem needs.</summary>
    ProblemMinimal = 7,

    /// <summary>Written for particular hardware.</summary>
    HardwareSpecific = 8,
}
