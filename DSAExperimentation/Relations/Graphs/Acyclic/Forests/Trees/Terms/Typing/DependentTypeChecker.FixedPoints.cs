using System.Collections.Immutable;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

// The rules for inductive and coinductive types. They mirror each other. An inductive type has one constructor function
// for each way to make a value, and induction, which consumes a value. It computes when the value is a constructor
// applied to its arguments. A coinductive type has one observation for each argument of its constructor, and unfolding,
// which produces a value. An observation computes when the value is an unfolding applied to a state.
/// <content>Fixed points of signatures.</content>
public static partial class DependentTypeChecker
{
    private static DependentTerm TypeFixedPoint(IReadOnlyDictionary<string, DependentTerm> context, FixedPointTerm term)
    {
        var universe = UniverseOfSignature(context, term);
        var names = new Names([.. context.Keys, .. FreeVariables(term), term.Self]);
        return term switch
        {
            InductiveType or CoinductiveType => universe,
            InductiveConstructor constructor =>
                Substitute(term.Constructors[constructor.Index], term.Self, TypeOfFamily(term)),
            InductionPrinciple induction => TypeInduction(induction, names),
            CoinductiveObservation observation => TypeObservation(observation, names),
            CoinductiveUnfolding unfolding => TypeUnfolding(unfolding, names),
            _ => throw new InvalidOperationException("Unknown fixed point term."),
        };
    }

    // The type that a constructor, an observation or a rule belongs to.
    private static DependentTerm TypeOfFamily(FixedPointTerm term) =>
        term is InductiveType or InductiveConstructor or InductionPrinciple
            ? new InductiveType(term.Self, term.Constructors)
            : new CoinductiveType(term.Self, term.Constructors);

    // The type lives where the data of its constructors live. An argument that the type itself appears in must hand over
    // a value of it; the domains of a function that does so may not mention the type.
    private static Universe UniverseOfSignature(IReadOnlyDictionary<string, DependentTerm> context, FixedPointTerm term)
    {
        if (TypeOfFamily(term) is CoinductiveType && term.Constructors.Length != 1)
        {
            throw new InvalidOperationException("A coinductive type has exactly one constructor.");
        }

        var level = 0;
        var names = new Names([.. context.Keys, .. FreeVariables(term), term.Self]);
        foreach (var constructor in term.Constructors)
        {
            var inner = context;
            foreach (var argument in ArgumentsOf(constructor, term.Self, names))
            {
                var domains = argument.IsRecursive ? argument.Domains : [(argument.Name, argument.Type)];
                var local = inner;
                foreach (var (name, domain) in domains)
                {
                    if (FreeVariables(domain).Contains(term.Self))
                    {
                        throw new InvalidOperationException("A type may only be asked for by its own constructors in strictly positive places.");
                    }

                    level = Math.Max(level, UniverseOf(local, domain).Level);
                    local = Extended(local, name, domain);
                }

                // Nothing can depend on a value of the type that is still being defined.
                inner = argument.IsRecursive ? inner : local;
            }
        }

        return new Universe(level);
    }

    // Π(P : T → U). Π(case : Π arguments. Π results. P (constructor arguments)) .... Π(t : T). P t.
    private static DependentPi TypeInduction(InductionPrinciple induction, Names names)
    {
        var type = TypeOfFamily(induction);
        var (family, value) = (names.Fresh("P"), names.Fresh("t"));
        DependentTerm result = new DependentPi(value, type, Of(family, new DependentVariable(value)));
        for (var index = induction.Constructors.Length - 1; index >= 0; index--)
        {
            var arguments = ArgumentsOf(induction.Constructors[index], induction.Self, names);
            var made = arguments.Aggregate(
                (DependentTerm)new InductiveConstructor(induction.Self, induction.Constructors, index),
                (function, argument) => new DependentApply(function, new DependentVariable(argument.Name)));
            var oneCase = arguments.Where(argument => argument.IsRecursive).Reverse().Aggregate(
                Of(family, made),
                (rest, argument) => new DependentPi(
                    names.Fresh("r"), argument.Under((name, domain, body) => new DependentPi(name, domain, body), child => Of(family, child)), rest));
            oneCase = Enumerable.Reverse(arguments).Aggregate(oneCase, (rest, argument) =>
                new DependentPi(argument.Name, Substitute(argument.Type, induction.Self, type), rest));
            result = new DependentPi(names.Fresh("c"), oneCase, result);
        }

        return new DependentPi(family, new DependentPi(names.Fresh("t"), type, new Universe(induction.Level)), result);

        static DependentTerm Of(string family, DependentTerm value) => new DependentApply(new DependentVariable(family), value);
    }

    // Π(t : T). the argument's type, in which earlier arguments are what t shows of them.
    private static DependentPi TypeObservation(CoinductiveObservation observation, Names names)
    {
        var type = TypeOfFamily(observation);
        var value = names.Fresh("t");
        var arguments = ArgumentsOf(observation.Constructors[0], observation.Self, names);
        return new DependentPi(value, type, Shown(arguments, observation.Index, observation.Self, type, earlier =>
            new DependentApply(observation with { Index = earlier }, new DependentVariable(value))));
    }

    // Π(S : U). Π(step : Π(s : S). the argument's type with S for T) .... Π(s : S). T.
    private static DependentPi TypeUnfolding(CoinductiveUnfolding unfolding, Names names)
    {
        var (states, state) = (names.Fresh("S"), names.Fresh("s"));
        var type = new DependentVariable(states);
        var arguments = ArgumentsOf(unfolding.Constructors[0], unfolding.Self, names);
        string[] steps = [.. arguments.Select(_ => names.Fresh("o"))];
        DependentTerm result = new DependentPi(state, type, TypeOfFamily(unfolding));
        for (var index = arguments.Count - 1; index >= 0; index--)
        {
            var shown = Shown(arguments, index, unfolding.Self, type, earlier =>
                new DependentApply(new DependentVariable(steps[earlier]), new DependentVariable(state)));
            result = new DependentPi(steps[index], new DependentPi(state, type, shown), result);
        }

        return new DependentPi(states, new Universe(unfolding.Level), result);
    }

    // The type of one argument, with a type for the fixed point's own name and a term for each earlier argument.
    private static DependentTerm Shown(
        IReadOnlyList<Argument> arguments, int index, string self, DependentTerm type, Func<int, DependentTerm> earlier) =>
        Enumerable.Range(0, index).Aggregate(
            Substitute(arguments[index].Type, self, type),
            (term, other) => Substitute(term, arguments[other].Name, earlier(other)));

    // One step of a function applied to one more argument, or null when it has to wait: for further arguments, or for a
    // value that is not yet a constructor or an unfolding.
    private static DependentTerm? Compute(DependentTerm function, DependentTerm argument)
    {
        var (head, given) = Spine(function);
        return (head, given.Count) switch
        {
            (InductionPrinciple induction, var count) when count == induction.Constructors.Length + 1 =>
                ComputeInduction(induction, function, given, HeadNormalize(argument)),
            (CoinductiveObservation observation, 0) => ComputeObservation(observation, HeadNormalize(argument)),
            _ => null,
        };
    }

    // induction P cases (constructor arguments) = case arguments (induction P cases argument) ....
    private static DependentTerm? ComputeInduction(
        InductionPrinciple induction, DependentTerm function, List<DependentTerm> given, DependentTerm value)
    {
        var (head, parts) = Spine(value);
        if (head is not InductiveConstructor constructor)
        {
            return null;
        }

        var names = new Names([.. FreeVariables(function), .. FreeVariables(value), induction.Self]);
        var arguments = ArgumentsOf(induction.Constructors[constructor.Index], induction.Self, names);
        if (arguments.Count != parts.Count)
        {
            return null;
        }

        var results = arguments.Where(argument => argument.IsRecursive).Select(argument => Filled(
            argument.Under((name, domain, body) => new DependentLambda(name, domain, body), child => new DependentApply(function, child))));
        return parts.Concat(results).Aggregate(given[constructor.Index + 1], (term, part) => new DependentApply(term, part));

        DependentTerm Filled(DependentTerm term) =>
            arguments.Zip(parts).Aggregate(term, (filled, pair) => Substitute(filled, pair.First.Name, pair.Second));
    }

    // observation (unfolding S steps state) = step state, and where that is a new state, its unfolding.
    private static DependentTerm? ComputeObservation(CoinductiveObservation observation, DependentTerm value)
    {
        var (head, given) = Spine(value);
        if (head is not CoinductiveUnfolding || value is not DependentApply(var unfold, var state))
        {
            return null;
        }

        var names = new Names([.. FreeVariables(value), observation.Self]);
        var arguments = ArgumentsOf(observation.Constructors[0], observation.Self, names);
        if (given.Count != arguments.Count + 2)
        {
            return null;
        }

        var argument = arguments[observation.Index];
        var step = new DependentApply(given[observation.Index + 1], state);
        if (!argument.IsRecursive)
        {
            return step;
        }

        var next = argument.Under((name, domain, body) => new DependentLambda(name, domain, body), child => new DependentApply(unfold, child));
        next = Substitute(next, argument.Name, step);
        return Enumerable.Range(0, observation.Index).Aggregate(next, (term, earlier) =>
            Substitute(term, arguments[earlier].Name, new DependentApply(given[earlier + 1], state)));
    }

    // A function and the arguments that it is applied to, in order.
    private static (DependentTerm Head, List<DependentTerm> Arguments) Spine(DependentTerm term)
    {
        var arguments = new List<DependentTerm>();
        while (term is DependentApply(var function, var argument))
        {
            arguments.Add(argument);
            term = function;
        }

        arguments.Reverse();
        return (term, arguments);
    }

    // The arguments of a constructor, each under a name that is used nowhere else.
    private static List<Argument> ArgumentsOf(DependentTerm constructor, string self, Names names)
    {
        var arguments = new List<Argument>();
        foreach (var (name, type) in Opened(ref constructor, names))
        {
            var result = type;
            var domains = Opened(ref result, names);
            arguments.Add(new Argument(name, type, result is DependentVariable(var made) && made == self, domains));
        }

        return constructor is DependentVariable(var end) && end == self
            ? arguments
            : throw new InvalidOperationException("Every constructor must end in the type that it belongs to.");
    }

    // Takes the binders off a Π chain and renames them.
    private static List<(string Name, DependentTerm Domain)> Opened(ref DependentTerm chain, Names names)
    {
        var binders = new List<(string Name, DependentTerm Domain)>();
        while (chain is DependentPi(var parameter, var domain, var codomain))
        {
            var name = names.Fresh(parameter);
            binders.Add((name, domain));
            chain = Substitute(codomain, parameter, new DependentVariable(name));
        }

        return binders;
    }

    // Changes a signature under its own binder. The other data of the term stay.
    private static FixedPointTerm WithSignature(FixedPointTerm term, string self, IEnumerable<DependentTerm> constructors) =>
        term with { Self = self, Constructors = [.. constructors] };

    // What is left of a term when its signature is taken away: its kind, and its index or level.
    private static FixedPointTerm WithoutSignature(FixedPointTerm term) => WithSignature(term, string.Empty, []);

    // An argument of a constructor. A recursive one is a value of the type, or a function of the domains that gives one.
    private sealed record Argument(
        string Name, DependentTerm Type, bool IsRecursive, List<(string Name, DependentTerm Domain)> Domains)
    {
        // Something made of the value that the argument gives, under one binder for each domain.
        public DependentTerm Under(
            Func<string, DependentTerm, DependentTerm, DependentTerm> bind, Func<DependentTerm, DependentTerm> make)
        {
            var child = Domains.Aggregate(
                (DependentTerm)new DependentVariable(Name),
                (function, domain) => new DependentApply(function, new DependentVariable(domain.Name)));
            return Enumerable.Reverse(Domains).Aggregate(make(child), (body, domain) => bind(domain.Name, domain.Domain, body));
        }
    }

    // Hands out names that are not taken, and takes them.
    private sealed class Names(HashSet<string> taken)
    {
        public string Fresh(string name)
        {
            while (!taken.Add(name))
            {
                name += "'";
            }

            return name;
        }
    }
}
