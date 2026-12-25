using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A simply-typed lambda-calculus type.</summary>
public abstract record SimpleType;

/// <summary>A base type named by a propositional atom.</summary>
/// <param name="Name">The type name.</param>
public sealed record BaseType(string Name) : SimpleType;

/// <summary>A function type A → B, the propositional reading of implication.</summary>
/// <param name="Domain">The argument type.</param>
/// <param name="Codomain">The result type.</param>
public sealed record FunctionType(SimpleType Domain, SimpleType Codomain) : SimpleType;

/// <summary>A simply-typed lambda term.</summary>
[TermFamily]
public abstract partial record LambdaTerm;

/// <summary>A variable occurrence.</summary>
/// <param name="Name">The variable name.</param>
public sealed record Variable([Occurrence] string Name) : LambdaTerm;

/// <summary>A lambda abstraction λx:A. body, the introduction rule of implication.</summary>
/// <param name="Parameter">The bound variable name.</param>
/// <param name="ParameterType">The parameter type.</param>
/// <param name="Body">The body term.</param>
public sealed record Abstraction([Binds(nameof(Body))] string Parameter, SimpleType ParameterType, LambdaTerm Body) : LambdaTerm;

/// <summary>An application of a function to an argument, the elimination rule of implication.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record Application(LambdaTerm Function, LambdaTerm Argument) : LambdaTerm;

// The simply-typed lambda calculus as the Curry-Howard syntax half of U33/U36/U42: terms are proofs,
// types are propositions, beta reduction is proof normalization, and type checking is proof checking.
/// <summary>Substitution, beta normalization and type inference for the simply-typed lambda calculus.</summary>
public static class SimplyTypedLambda
{
    /// <summary>Checks that a term has a type under a variable context.</summary>
    /// <param name="context">The typing context mapping variables to types.</param>
    /// <param name="term">The term to check.</param>
    /// <returns>The inferred type, or null when the term is ill-typed.</returns>
    public static SimpleType? Infer(
        IReadOnlyDictionary<string, SimpleType> context, LambdaTerm term)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(term);

        switch (term)
        {
            case Variable variable:
                return context.TryGetValue(variable.Name, out var type) ? type : null;
            case Abstraction abstraction:
                var extended = new Dictionary<string, SimpleType>(context)
                {
                    [abstraction.Parameter] = abstraction.ParameterType,
                };
                var bodyType = Infer(extended, abstraction.Body);
                return bodyType is null ? null : new FunctionType(abstraction.ParameterType, bodyType);
            case Application application:
                if (Infer(context, application.Function) is not FunctionType functionType
                    || Infer(context, application.Argument) is not { } argumentType
                    || argumentType != functionType.Domain)
                {
                    return null;
                }

                return functionType.Codomain;
            default:
                return null;
        }
    }

    /// <summary>Normalizes a term by leftmost-outermost beta reduction.</summary>
    /// <param name="term">The term.</param>
    /// <param name="maximumSteps">The reduction step limit.</param>
    /// <returns>The beta-normal form.</returns>
    public static LambdaTerm Normalize(LambdaTerm term, int maximumSteps = 1000)
    {
        ArgumentNullException.ThrowIfNull(term);
        for (var step = 0; step < maximumSteps; step++)
        {
            if (!TryStep(term, out var next))
            {
                return term;
            }

            term = next;
        }

        throw new InvalidOperationException("Beta normalization did not terminate within the step limit.");
    }

    /// <summary>Performs one leftmost-outermost beta step if one exists.</summary>
    /// <param name="term">The term.</param>
    /// <returns>The reduced term, or the same term when normalized.</returns>
    public static LambdaTerm Step(LambdaTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return TryStep(term, out var reduced) ? reduced : term;
    }

    // Whether there was a redex, not whether the term changed: (λx.xx)(λx.xx) reduces to itself.
    private static bool TryStep(LambdaTerm term, out LambdaTerm reduced)
    {
        switch (term)
        {
            case Application(Abstraction abstraction, var argument):
                reduced = abstraction.Body.Substitute(abstraction.Parameter, argument);
                return true;
            case Application(var function, var argument) when TryStep(function, out var reducedFunction):
                reduced = new Application(reducedFunction, argument);
                return true;
            case Application(var function, var argument) when TryStep(argument, out var reducedArgument):
                reduced = new Application(function, reducedArgument);
                return true;
            case Abstraction(var parameter, var type, var body) when TryStep(body, out var reducedBody):
                reduced = new Abstraction(parameter, type, reducedBody);
                return true;
            default:
                reduced = term;
                return false;
        }
    }
}
