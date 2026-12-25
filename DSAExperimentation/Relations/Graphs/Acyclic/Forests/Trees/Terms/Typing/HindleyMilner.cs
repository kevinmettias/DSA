namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>Hindley-Milner type inference by unification with let-generalization.</summary>
public static class HindleyMilner
{
    /// <summary>Infers the principal type of a term, throwing when it is ill-typed.</summary>
    /// <param name="term">The term.</param>
    /// <returns>The inferred type.</returns>
    public static HmType Infer(HmTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        var inference = new Inference();
        var type = inference.InferType(new Dictionary<string, Scheme>(), term);
        return inference.Resolve(type);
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

        // Puts in every solved variable. What is put in may have solved variables of its own.
        public HmType Resolve(HmType type) => TermRecursion.Unfold<HmType, HmType>(type, part =>
        {
            while (part is HmVariable variable && _substitution.TryGetValue(variable.Id, out var bound))
            {
                part = bound;
            }

            return TermRecursion.Open(part);
        });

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
                if (second.FreeNames().Contains(variable.Id))
                {
                    throw new InvalidOperationException("Occurs check failed.");
                }

                _substitution[variable.Id] = second;
                return;
            }

            if (second is HmVariable otherVariable)
            {
                if (first.FreeNames().Contains(otherVariable.Id))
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

        private Scheme Generalize(IReadOnlyDictionary<string, Scheme> environment, HmType type)
        {
            type = Resolve(type);
            var freeInEnvironment = environment.Values.SelectMany(scheme => Resolve(scheme.Type).FreeNames().Except(scheme.Quantified));
            return new Scheme([.. type.FreeNames().Except(freeInEnvironment).Order()], type);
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

            return scheme.Type.Substitute(replacements);
        }
    }
}
