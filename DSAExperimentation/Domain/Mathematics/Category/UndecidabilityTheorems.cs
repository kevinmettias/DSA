namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Documented recursion-theoretic laws whose undecidable conclusions have no engine.</summary>
public static class UndecidabilityTheorems
{
    /// <summary>Rice's theorem: every nontrivial semantic property of programs is undecidable.</summary>
    public const string Rice = "Every nontrivial semantic property of programs is undecidable.";

    /// <summary>The halting problem is Σ₁-complete in the arithmetical hierarchy.</summary>
    public const string HaltingComplete = "The halting set is Σ₁-complete.";
}
