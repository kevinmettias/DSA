using DSAExperimentation.Domain.Mathematics.Categories;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Complexity;

// The complexity-class hierarchy as a U8 partial order: deterministic log space is contained in
// polynomial time, polynomial time in nondeterministic polynomial time, and so on. The inclusions
// are the known ones; strictness is open at P vs NP and recorded as a documented open problem.
/// <summary>Standard deterministic and nondeterministic complexity classes in inclusion order.</summary>
public enum ComplexityClass
{
    /// <summary>Deterministic logarithmic space.</summary>
    LogSpace = 0,

    /// <summary>Deterministic polynomial time.</summary>
    PolynomialTime = 1,

    /// <summary>Nondeterministic polynomial time.</summary>
    NondeterministicPolynomialTime = 2,

    /// <summary>Polynomial space.</summary>
    PolynomialSpace = 3,

    /// <summary>Deterministic exponential time.</summary>
    ExponentialTime = 4,
}

/// <summary>The U8 partial order on complexity classes by known inclusion.</summary>
public readonly struct ComplexityClassOrder : IPartialOrder<ComplexityClass>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(ComplexityClass left, ComplexityClass right) => (int)left <= (int)right;
}

/// <summary>A documented reduction morphism between two complexity problems.</summary>
/// <param name="Source">The source problem family.</param>
/// <param name="Target">The target problem family.</param>
/// <param name="Map">The instance transformation.</param>
public sealed record ProblemReduction(ComplexityClass Source, ComplexityClass Target, Func<int[], int[]> Map);

/// <summary>Reductions as morphisms of a U3 category over complexity problems.</summary>
public readonly struct ReductionCategory : ICategory<ComplexityClass, ProblemReduction>
{
    /// <inheritdoc/>
    public static ComplexityClass Source(ProblemReduction morphism) => morphism.Source;

    /// <inheritdoc/>
    public static ComplexityClass Target(ProblemReduction morphism) => morphism.Target;

    /// <inheritdoc/>
    public static ProblemReduction Identity(ComplexityClass value) =>
        new(value, value, instance => [.. instance]);

    /// <inheritdoc/>
    public static ProblemReduction Compose(ProblemReduction after, ProblemReduction before) =>
        new(before.Source, after.Target, instance => after.Map(before.Map(instance)));
}

// Cook-Levin (SAT is NP-complete), the time and space hierarchy theorems, and the unresolved
// P versus NP question are documented laws/open problems: no engine decides them.
/// <summary>Documented Cook-Levin, hierarchy and P-versus-NP statements.</summary>
public static class ComplexityTheorems
{
    /// <summary>Cook-Levin: Boolean satisfiability is NP-complete.</summary>
    public const string CookLevin = "Boolean satisfiability is NP-complete under polynomial-time many-one reductions.";

    /// <summary>P versus NP remains open.</summary>
    public const string PvsNPOpen = "The strict separation P != NP is open.";

    /// <summary>Time and space hierarchy theorems separate deterministic classes by resource bounds.</summary>
    public const string Hierarchy = "Deterministic time and space hierarchies are strict.";
}
