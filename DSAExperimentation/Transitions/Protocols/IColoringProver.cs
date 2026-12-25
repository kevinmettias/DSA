namespace DSAExperimentation.Transitions.Protocols;

/// <summary>The prover's side of <see cref="ColoringInteractiveProof"/>, which need not be honest.</summary>
public interface IColoringProver
{
    /// <summary>Starts a round by committing to one colour per vertex.</summary>
    /// <returns>The colouring it is now bound to.</returns>
    ICommittedColoring Commit();
}
