namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A term in a small dependent type system with universes and Π types.</summary>
public abstract record DependentTerm;

/// <summary>A type universe Uₙ.</summary>
/// <param name="Level">The universe level.</param>
public sealed record Universe(int Level) : DependentTerm;

/// <summary>A variable reference.</summary>
/// <param name="Name">The variable name.</param>
public sealed record DependentVariable(string Name) : DependentTerm;

/// <summary>A dependent product Π(x : A). B.</summary>
/// <param name="Parameter">The bound variable.</param>
/// <param name="Domain">The domain type.</param>
/// <param name="Codomain">The codomain type depending on the variable.</param>
public sealed record DependentPi(string Parameter, DependentTerm Domain, DependentTerm Codomain) : DependentTerm;

/// <summary>A lambda abstraction λ(x : A). body.</summary>
/// <param name="Parameter">The bound variable.</param>
/// <param name="Domain">The parameter type.</param>
/// <param name="Body">The body term.</param>
public sealed record DependentLambda(string Parameter, DependentTerm Domain, DependentTerm Body) : DependentTerm;

/// <summary>An application f a.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record DependentApply(DependentTerm Function, DependentTerm Argument) : DependentTerm;

// A compact Martin-Löf-style dependent type checker: universes, dependent products, lambda and
// application, with beta-normalized conversion. It is the dependent rung between System F and the
// modeled homotopy type theory; inductive/coinductive eliminators stay modeled.
/// <summary>Type checking and beta normalization for a small dependent type system.</summary>
public static class DependentTypeChecker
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
            DependentPi pi => PiUniverse(
                TypeOf(context, pi.Domain),
                TypeOf(Extended(context, pi.Parameter, pi.Domain), pi.Codomain)),
            DependentLambda lambda => TypeLambda(context, lambda),
            DependentApply apply => TypeApply(context, apply),
            _ => throw new InvalidOperationException("Unknown dependent term."),
        };
    }

    /// <summary>Beta-normalizes a term.</summary>
    /// <param name="term">The term.</param>
    /// <returns>The beta-normal form.</returns>
    public static DependentTerm Normalize(DependentTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return term switch
        {
            DependentApply(DependentLambda lambda, var argument) =>
                Normalize(Substitute(lambda.Body, lambda.Parameter, Normalize(argument))),
            DependentApply(var function, var argument) =>
                new DependentApply(Normalize(function), Normalize(argument)) is var normalized
                && normalized.Function is DependentLambda
                    ? Normalize(normalized)
                    : normalized,
            DependentPi(var parameter, var domain, var codomain) =>
                new DependentPi(parameter, Normalize(domain), Normalize(codomain)),
            DependentLambda(var parameter, var domain, var body) =>
                new DependentLambda(parameter, Normalize(domain), Normalize(body)),
            _ => term,
        };
    }

    /// <summary>Whether two terms are convertible after beta normalization.</summary>
    /// <param name="left">One term.</param>
    /// <param name="right">The other term.</param>
    /// <returns>True when their normal forms are structurally equal.</returns>
    public static bool Convertible(DependentTerm left, DependentTerm right) =>
        Normalize(left) == Normalize(right);

    private static DependentTerm TypeLambda(
        IReadOnlyDictionary<string, DependentTerm> context, DependentLambda lambda)
    {
        TypeOf(context, lambda.Domain);
        var bodyType = TypeOf(Extended(context, lambda.Parameter, lambda.Domain), lambda.Body);
        return new DependentPi(lambda.Parameter, lambda.Domain, bodyType);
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

        return Substitute(pi.Codomain, pi.Parameter, apply.Argument);
    }

    private static DependentTerm PiUniverse(DependentTerm domainType, DependentTerm codomainType)
    {
        if (domainType is not Universe domainUniverse || codomainType is not Universe codomainUniverse)
        {
            throw new InvalidOperationException("The domain and codomain of a Π type must be universes.");
        }

        return new Universe(Math.Max(domainUniverse.Level, codomainUniverse.Level));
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

    private static DependentTerm Substitute(DependentTerm term, string variable, DependentTerm replacement) =>
        term switch
        {
            DependentVariable name when name.Name == variable => replacement,
            DependentPi pi when pi.Parameter == variable => pi,
            DependentPi pi => new DependentPi(
                pi.Parameter,
                Substitute(pi.Domain, variable, replacement),
                Substitute(pi.Codomain, variable, replacement)),
            DependentLambda lambda when lambda.Parameter == variable => lambda,
            DependentLambda lambda => new DependentLambda(
                lambda.Parameter,
                Substitute(lambda.Domain, variable, replacement),
                Substitute(lambda.Body, variable, replacement)),
            DependentApply apply => new DependentApply(
                Substitute(apply.Function, variable, replacement),
                Substitute(apply.Argument, variable, replacement)),
            _ => term,
        };
}
