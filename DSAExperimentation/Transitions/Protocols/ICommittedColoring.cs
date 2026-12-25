namespace DSAExperimentation.Transitions.Protocols;

// Only a prover that has committed can be asked to open, so the order of the round is in the types. It answers for the
// two ends of one edge at once, because that is all a round may show: a third vertex, or a second edge, would tell the
// verifier something about the colouring itself.
/// <summary>A colouring that a prover has committed to, one round of <see cref="ColoringInteractiveProof"/>.</summary>
public interface ICommittedColoring
{
    /// <summary>One commitment per vertex, made with <see cref="ColoringInteractiveProof.Commitment"/>.</summary>
    IReadOnlyList<byte[]> Commitments { get; }

    /// <summary>Opens the commitments of the two ends of the edge that the verifier chose.</summary>
    /// <param name="edge">The edge.</param>
    /// <returns>The colour of each end and the nonce that it was committed with.</returns>
    (ColorOpening First, ColorOpening Second) Open((int First, int Second) edge);
}
