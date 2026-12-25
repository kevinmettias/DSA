using DSAExperimentation.Relations.Structures;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>A proof of an <see cref="InfinitaryFormula"/>, which may need one premise per natural number.</summary>
public abstract record InfinitaryDerivation
{
    private InfinitaryDerivation()
    {
    }

    /// <summary>The proof of a true atom.</summary>
    public sealed record Evident : InfinitaryDerivation;

    /// <summary>The omega-rule: a proof for every number together proves the conjunction.</summary>
    /// <param name="Premise">The proof for each number.</param>
    public sealed record Omega(Func<int, InfinitaryDerivation> Premise) : InfinitaryDerivation;

    /// <summary>A proof of one instance proves the disjunction.</summary>
    /// <param name="Number">The number of the instance.</param>
    /// <param name="Premise">The proof of that instance.</param>
    public sealed record Witness(int Number, InfinitaryDerivation Premise) : InfinitaryDerivation;
}
