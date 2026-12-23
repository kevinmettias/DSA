namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A sequent Γ ⊢ A with a finite set of antecedent formulas and one consequent.</summary>
public interface ISequent
{
    /// <summary>The antecedent formulas, sorted and distinct.</summary>
    IReadOnlyList<string> Antecedents { get; }

    /// <summary>The consequent formula.</summary>
    string Consequent { get; }
}
