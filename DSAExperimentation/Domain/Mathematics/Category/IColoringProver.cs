namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The prover's side of <see cref="ColoringInteractiveProof"/>, which need not be honest.</summary>
public interface IColoringProver
{
    /// <summary>Starts a round by committing to one colour per vertex.</summary>
    /// <returns>The commitments, made with <see cref="ColoringInteractiveProof.Commitment"/>.</returns>
    IReadOnlyList<byte[]> Commit();

    /// <summary>Opens the commitment of a vertex that the verifier asked about.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The colour and the nonce that it was committed with.</returns>
    (int Color, byte[] Nonce) Open(int vertex);
}
