using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Domain.Games.LightsOut;

// Lights that are on or off, as in classic Lights Out and Merlin's magic square: a press toggles them,
// so a light's state is a residue modulo two, a prime, and the presses' system is over a field.
/// <summary>Two states, off and on: a press toggles a light.</summary>
public readonly struct TwoStateLights : IPrimeModulus
{
    private const long States = 2;

    /// <summary>Two.</summary>
    public static long Value => States;
}
