namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A proof system deciding whether a rule application is valid.</summary>
public interface IProofSystem
{
    /// <summary>Checks one rule application from premise conclusions to a conclusion.</summary>
    /// <param name="rule">The rule name.</param>
    /// <param name="premises">The premise sequents.</param>
    /// <param name="conclusion">The conclusion sequent.</param>
    /// <returns>True when the rule application is valid.</returns>
    bool IsValidRule(string rule, IReadOnlyList<ISequent> premises, ISequent conclusion);
}
