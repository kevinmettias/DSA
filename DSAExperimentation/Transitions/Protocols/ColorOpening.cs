namespace DSAExperimentation.Transitions.Protocols;

/// <summary>What shows that a commitment was to a colour.</summary>
/// <param name="Color">The colour, 0, 1 or 2 from an honest prover.</param>
/// <param name="Nonce">The random bytes that it was committed with.</param>
public sealed record ColorOpening(int Color, byte[] Nonce);
