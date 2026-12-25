namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>The rules of the classical sequent calculus: two about sequents alone, and two for each connective.</summary>
public enum SequentRule
{
    /// <summary>What is on both sides makes a sequent hold.</summary>
    Identity,

    /// <summary>A formula that one premise has on the right and the other on the left may go.</summary>
    Cut,

    /// <summary>Uses a negation.</summary>
    LeftNot,

    /// <summary>Proves a negation.</summary>
    RightNot,

    /// <summary>Uses a conjunction.</summary>
    LeftAnd,

    /// <summary>Proves a conjunction.</summary>
    RightAnd,

    /// <summary>Uses a disjunction.</summary>
    LeftOr,

    /// <summary>Proves a disjunction.</summary>
    RightOr,

    /// <summary>Uses an implication.</summary>
    LeftImply,

    /// <summary>Proves an implication.</summary>
    RightImply,
}
