namespace DSAExperimentation.Transitions.Machines.Reductions;

/// <summary>A decision problem over finite instances.</summary>
/// <typeparam name="TInstance">The instance type.</typeparam>
public interface IDecisionProblem<in TInstance>
{
    /// <summary>Says whether an instance is a yes-instance.</summary>
    /// <param name="instance">The instance.</param>
    /// <returns>True for yes-instances.</returns>
    bool IsYes(TInstance instance);
}

// A many-one reduction maps every source instance to a target instance preserving yes and no
// answers. The checkable law verifies the preservation on a finite sample domain; the general
// correctness of a reduction is a mathematical fact, not a runtime property.
/// <summary>A many-one mapping from source instances to target instances.</summary>
/// <typeparam name="TSource">The source instance type.</typeparam>
/// <typeparam name="TTarget">The target instance type.</typeparam>
public interface IReduction<in TSource, out TTarget>
{
    /// <summary>Maps a source instance to a target instance.</summary>
    /// <param name="instance">The source instance.</param>
    /// <returns>The target instance.</returns>
    TTarget Reduce(TSource instance);
}

// An NP certificate verifier: given an instance and a finite certificate, decides in deterministic
// finite time whether the certificate witnesses membership. The contract is the checkable half of
// NP membership; no claim about the existence of short certificates is made here.
/// <summary>A deterministic certificate verifier for a decision problem.</summary>
/// <typeparam name="TInstance">The instance type.</typeparam>
/// <typeparam name="TCertificate">The certificate type.</typeparam>
public interface ICertificateVerifier<in TInstance, in TCertificate>
{
    /// <summary>Verifies a candidate certificate for an instance.</summary>
    /// <param name="instance">The problem instance.</param>
    /// <param name="certificate">The candidate witness.</param>
    /// <returns>True when the certificate is valid.</returns>
    bool Verify(TInstance instance, TCertificate certificate);
}
