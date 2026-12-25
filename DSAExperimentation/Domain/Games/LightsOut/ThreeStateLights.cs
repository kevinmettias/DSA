using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Domain.Games.LightsOut;

// Lights with three states, as in Lights Out 2000: off, then red, then green, then off again, so a
// light's state is a residue modulo three, a prime, and the presses' system is over a field.
/// <summary>Three states: a press advances a light from off to red to green and back to off.</summary>
public readonly struct ThreeStateLights : IPrimeModulus
{
    private const long States = 3;

    /// <summary>Three.</summary>
    public static long Value => States;
}
