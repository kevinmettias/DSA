using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A term in a small dependent type system with universes and Π types.</summary>
[TermFamily]
public abstract partial record DependentTerm;

/// <summary>A type universe Uₙ.</summary>
/// <param name="Level">The universe level.</param>
public sealed record Universe(int Level) : DependentTerm;

/// <summary>A variable reference.</summary>
/// <param name="Name">The variable name.</param>
public sealed record DependentVariable([Occurrence] string Name) : DependentTerm;

/// <summary>A dependent product Π(x : A). B.</summary>
/// <param name="Parameter">The bound variable.</param>
/// <param name="Domain">The domain type.</param>
/// <param name="Codomain">The codomain type depending on the variable.</param>
public sealed record DependentPi([Binds(nameof(Codomain))] string Parameter, DependentTerm Domain, DependentTerm Codomain) : DependentTerm;

/// <summary>A lambda abstraction λ(x : A). body.</summary>
/// <param name="Parameter">The bound variable.</param>
/// <param name="Domain">The parameter type.</param>
/// <param name="Body">The body term.</param>
public sealed record DependentLambda([Binds(nameof(Body))] string Parameter, DependentTerm Domain, DependentTerm Body) : DependentTerm;

/// <summary>An application f a.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record DependentApply(DependentTerm Function, DependentTerm Argument) : DependentTerm;

// A compact Martin-Löf-style dependent type checker: universes, dependent products, lambda and
// application, with beta-normalized conversion. It is the dependent rung between System F and the
// modeled homotopy type theory. Inductive and coinductive types are in the other part of the class.
// Terms carry names, so a binder is renamed whenever its name would capture a free variable, and terms that differ only
// in the names of bound variables are convertible.
/// <summary>Type checking and beta normalization for a small dependent type system.</summary>
public static partial class DependentTypeChecker
{
    /// <summary>Checks that a term has a type and returns its type in the context.</summary>
    /// <param name="context">The variable context mapping names to types.</param>
    /// <param name="term">The term to check.</param>
    /// <returns>The inferred type.</returns>
    public static DependentTerm TypeOf(IReadOnlyDictionary<string, DependentTerm> context, DependentTerm term)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(term);

        return term switch
        {
            DependentVariable variable => context.TryGetValue(variable.Name, out var type)
                ? type
                : throw new InvalidOperationException($"Unbound variable {variable.Name}."),
            Universe universe => new Universe(universe.Level + 1),
            DependentPi pi => TypePi(context, pi),
            DependentLambda lambda => TypeLambda(context, lambda),
            DependentApply apply => TypeApply(context, apply),
            FixedPointTerm fixedPoint => TypeFixedPoint(context, fixedPoint),
            _ => throw new InvalidOperationException("Unknown dependent term."),
        };
    }

    // The outermost redex goes first. That order finds the normal form whenever there is one.
    /// <summary>Computes a term as far as it goes: beta steps, induction on constructors, and observations of unfoldings.</summary>
    /// <param name="term">The term. Every term that has a type has a normal form.</param>
    /// <returns>The normal form.</returns>
    public static DependentTerm Normalize(DependentTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return TermRecursion.Unfold<DependentTerm, DependentTerm>(term, part => TermRecursion.Open(HeadNormalize(part)));
    }

    /// <summary>Whether two terms are convertible, that is, have the same normal form.</summary>
    /// <param name="left">One term.</param>
    /// <param name="right">The other term.</param>
    /// <returns>True when their normal forms differ at most in the names of bound variables.</returns>
    public static bool Convertible(DependentTerm left, DependentTerm right) =>
        TermNames.AreEqualUpToBoundNames<DependentTerm, string>(Normalize(left), Normalize(right));

    // Reduces until the outermost application is one that cannot be computed.
    private static DependentTerm HeadNormalize(DependentTerm term)
    {
        while (term is DependentApply(var function, var argument))
        {
            function = HeadNormalize(function);
            var next = function is DependentLambda lambda
                ? lambda.Body.Substitute(lambda.Parameter, argument)
                : Compute(function, argument);
            if (next is null)
            {
                return new DependentApply(function, argument);
            }

            term = next;
        }

        return term;
    }

    private static Universe TypePi(IReadOnlyDictionary<string, DependentTerm> context, DependentPi pi)
    {
        var domain = UniverseOf(context, pi.Domain);
        var (name, codomain) = Enter(context, pi.Parameter, pi.Codomain);
        return new Universe(Math.Max(
            domain.Level, UniverseOf(Extended(context, name, pi.Domain), codomain).Level));
    }

    private static DependentPi TypeLambda(IReadOnlyDictionary<string, DependentTerm> context, DependentLambda lambda)
    {
        UniverseOf(context, lambda.Domain);
        var (name, body) = Enter(context, lambda.Parameter, lambda.Body);
        return new DependentPi(name, lambda.Domain, TypeOf(Extended(context, name, lambda.Domain), body));
    }

    private static DependentTerm TypeApply(
        IReadOnlyDictionary<string, DependentTerm> context, DependentApply apply)
    {
        var functionType = Normalize(TypeOf(context, apply.Function));
        if (functionType is not DependentPi pi)
        {
            throw new InvalidOperationException("Application of a non-function term.");
        }

        var argumentType = TypeOf(context, apply.Argument);
        if (!Convertible(argumentType, pi.Domain))
        {
            throw new InvalidOperationException("Argument type does not match the dependent domain.");
        }

        return pi.Codomain.Substitute(pi.Parameter, apply.Argument);
    }

    // The universe a type lives in. A term that lives in none is not a type.
    private static Universe UniverseOf(IReadOnlyDictionary<string, DependentTerm> context, DependentTerm type) =>
        Normalize(TypeOf(context, type)) as Universe
        ?? throw new InvalidOperationException("The domain and the codomain of a binder must be types.");

    // The types in the context may mention the context's names, so a binder may not reuse one of them.
    private static (string Name, DependentTerm Body) Enter(
        IReadOnlyDictionary<string, DependentTerm> context, string parameter, DependentTerm body)
    {
        if (!context.ContainsKey(parameter))
        {
            return (parameter, body);
        }

        var name = new Names([.. context.Keys, .. body.FreeNames()]).Fresh(parameter);
        return (name, body.Substitute(parameter, new DependentVariable(name)));
    }

    private static IReadOnlyDictionary<string, DependentTerm> Extended(
        IReadOnlyDictionary<string, DependentTerm> context, string name, DependentTerm type)
    {
        var extended = new Dictionary<string, DependentTerm>(context, StringComparer.Ordinal)
        {
            [name] = type,
        };
        return extended;
    }
}
