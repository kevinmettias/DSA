namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A vertex of the lambda cube: the three axes of type dependency.</summary>
/// <param name="TermsDependOnTypes">Whether terms may depend on types (System F axis).</param>
/// <param name="TypesDependOnTerms">Whether types may depend on terms (LF axis).</param>
/// <param name="TypesDependOnTypes">Whether types may depend on types (Fω axis).</param>
public readonly record struct LambdaCube(
    bool TermsDependOnTypes,
    bool TypesDependOnTerms,
    bool TypesDependOnTypes)
{
    /// <summary>Simply typed lambda calculus, none of the dependency axes.</summary>
    public static LambdaCube SimplyTyped => default;

    /// <summary>System F: terms depend on types.</summary>
    public static LambdaCube SystemF => new(true, false, false);

    /// <summary>The calculus of constructions: all three axes.</summary>
    public static LambdaCube CalculusOfConstructions => new(true, true, true);

    /// <summary>All eight vertices of the cube.</summary>
    public static IReadOnlyList<LambdaCube> All { get; } =
    [
        .. Enumerable.Range(0, 8).Select(bits => new LambdaCube(
            (bits & 1) != 0,
            (bits & 2) != 0,
            (bits & 4) != 0)),
    ];
}

/// <summary>A type in the Hindley-Milner system.</summary>
public abstract record HmType;

/// <summary>A unification type variable.</summary>
/// <param name="Id">The variable identity.</param>
public sealed record HmVariable(int Id) : HmType;

/// <summary>A ground type constant.</summary>
/// <param name="Name">The constant name.</param>
public sealed record HmConstant(string Name) : HmType;

/// <summary>A function type.</summary>
/// <param name="From">The argument type.</param>
/// <param name="To">The result type.</param>
public sealed record HmFunction(HmType From, HmType To) : HmType;

/// <summary>A Hindley-Milner term.</summary>
public abstract record HmTerm;

/// <summary>A term variable.</summary>
/// <param name="Name">The variable name.</param>
public sealed record HmVar(string Name) : HmTerm;

/// <summary>A lambda abstraction.</summary>
/// <param name="Parameter">The parameter name.</param>
/// <param name="Body">The body term.</param>
public sealed record HmLambda(string Parameter, HmTerm Body) : HmTerm;

/// <summary>An application.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record HmApply(HmTerm Function, HmTerm Argument) : HmTerm;

/// <summary>A let binding with let-polymorphism.</summary>
/// <param name="Name">The bound name.</param>
/// <param name="Value">The bound expression.</param>
/// <param name="Body">The body term.</param>
public sealed record HmLet(string Name, HmTerm Value, HmTerm Body) : HmTerm;

/// <summary>Hindley-Milner type inference by unification with let-generalization.</summary>
public static class HindleyMilner
{
    /// <summary>Infers the principal type of a term, throwing when it is ill-typed.</summary>
    /// <param name="term">The term.</param>
    /// <returns>The inferred type.</returns>
    public static HmType Infer(HmTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return new Inference().InferType(new Dictionary<string, Scheme>(), term);
    }

    private sealed record Scheme(IReadOnlyList<int> Quantified, HmType Type);

    private sealed class Inference
    {
        private readonly Dictionary<int, HmType> _substitution = [];
        private int _nextVariable;

        public HmType InferType(IReadOnlyDictionary<string, Scheme> environment, HmTerm term)
        {
            switch (term)
            {
                case HmVar variable:
                    return Instantiate(environment[variable.Name]);
                case HmLambda lambda:
                    var parameterType = Fresh();
                    var extended = new Dictionary<string, Scheme>(environment, StringComparer.Ordinal)
                    {
                        [lambda.Parameter] = new Scheme([], parameterType),
                    };
                    var bodyType = InferType(extended, lambda.Body);
                    return new HmFunction(Resolve(parameterType), Resolve(bodyType));
                case HmApply apply:
                    var functionType = InferType(environment, apply.Function);
                    var argumentType = InferType(environment, apply.Argument);
                    var resultType = Fresh();
                    Unify(functionType, new HmFunction(argumentType, resultType));
                    return Resolve(resultType);
                case HmLet let:
                    var valueType = InferType(environment, let.Value);
                    var scheme = Generalize(environment, valueType);
                    var letEnvironment = new Dictionary<string, Scheme>(environment, StringComparer.Ordinal)
                    {
                        [let.Name] = scheme,
                    };
                    return InferType(letEnvironment, let.Body);
                default:
                    throw new InvalidOperationException("Unknown term.");
            }
        }

        private HmType Fresh() => new HmVariable(_nextVariable++);

        private HmType Resolve(HmType type)
        {
            return type switch
            {
                HmVariable variable when _substitution.TryGetValue(variable.Id, out var bound) => Resolve(bound),
                HmFunction function => new HmFunction(Resolve(function.From), Resolve(function.To)),
                _ => type,
            };
        }

        private void Unify(HmType first, HmType second)
        {
            first = Resolve(first);
            second = Resolve(second);

            if (first is HmVariable firstVariable && second is HmVariable secondVariable
                && firstVariable.Id == secondVariable.Id)
            {
                return;
            }

            if (first is HmVariable variable)
            {
                if (Occurs(variable.Id, second))
                {
                    throw new InvalidOperationException("Occurs check failed.");
                }

                _substitution[variable.Id] = second;
                return;
            }

            if (second is HmVariable otherVariable)
            {
                if (Occurs(otherVariable.Id, first))
                {
                    throw new InvalidOperationException("Occurs check failed.");
                }

                _substitution[otherVariable.Id] = first;
                return;
            }

            if (first is HmConstant firstConstant && second is HmConstant secondConstant
                && firstConstant.Name == secondConstant.Name)
            {
                return;
            }

            if (first is HmFunction firstFunction && second is HmFunction secondFunction)
            {
                Unify(firstFunction.From, secondFunction.From);
                Unify(firstFunction.To, secondFunction.To);
                return;
            }

            throw new InvalidOperationException("Type unification failed.");
        }

        private bool Occurs(int variable, HmType type)
        {
            type = Resolve(type);
            return type switch
            {
                HmVariable other => other.Id == variable,
                HmFunction function => Occurs(variable, function.From) || Occurs(variable, function.To),
                _ => false,
            };
        }

        private Scheme Generalize(IReadOnlyDictionary<string, Scheme> environment, HmType type)
        {
            type = Resolve(type);
            var freeInEnvironment = new HashSet<int>();
            foreach (var scheme in environment.Values)
            {
                var free = FreeVariables(scheme.Type);
                free.ExceptWith(scheme.Quantified);
                freeInEnvironment.UnionWith(free);
            }

            var freeInType = FreeVariables(type);
            freeInType.ExceptWith(freeInEnvironment);
            return new Scheme([.. freeInType.Order()], type);
        }

        private HmType Instantiate(Scheme scheme)
        {
            if (scheme.Quantified.Count == 0)
            {
                return scheme.Type;
            }

            var replacements = new Dictionary<int, HmType>();
            foreach (var quantified in scheme.Quantified)
            {
                replacements[quantified] = Fresh();
            }

            return Replace(scheme.Type, replacements);
        }

        private HmType Replace(HmType type, IReadOnlyDictionary<int, HmType> replacements)
        {
            return type switch
            {
                HmVariable variable when replacements.TryGetValue(variable.Id, out var replacement) => replacement,
                HmFunction function => new HmFunction(
                    Replace(function.From, replacements),
                    Replace(function.To, replacements)),
                _ => type,
            };
        }

        private HashSet<int> FreeVariables(HmType type)
        {
            var free = new HashSet<int>();
            Collect(type, free);
            return free;
        }

        private void Collect(HmType type, HashSet<int> free)
        {
            switch (type)
            {
                case HmVariable variable:
                    free.Add(variable.Id);
                    break;
                case HmFunction function:
                    Collect(function.From, free);
                    Collect(function.To, free);
                    break;
            }
        }
    }
}

/// <summary>Reynolds parametricity: a relation-preserving function on a finite type.</summary>
public static class Parametricity
{
    /// <summary>Checks that a unary function preserves every binary relation on the finite type.</summary>
    /// <param name="function">The function table f(x).</param>
    /// <param name="size">The finite type size.</param>
    /// <returns>True when f preserves every relation, which forces identity.</returns>
    public static bool PreservesAllRelations(Func<int, int> function, int size)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        var relationCount = 1 << (size * size);

        for (var mask = 0; mask < relationCount; mask++)
        {
            for (var first = 0; first < size; first++)
            {
                for (var second = 0; second < size; second++)
                {
                    if ((mask & (1 << ((first * size) + second))) == 0)
                    {
                        continue;
                    }

                    var mappedPair = (function(first) * size) + function(second);
                    if ((mask & (1 << mappedPair)) == 0)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}
