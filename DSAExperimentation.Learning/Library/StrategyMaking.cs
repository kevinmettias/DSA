using System.Collections.Concurrent;
using System.Reflection;
using DSAExperimentation.Benchmarks;
using DSAExperimentation.Learning.Specializations;

namespace DSAExperimentation.Learning.Library;

// The ways a strategy of a problem can be made, the most general first.
internal enum StrategyWay
{
    // It gives a general computation of the library its parts.
    GivesParts,

    // It calls the library and has no part to choose there, or hands one over as a function.
    UsesTheLibrary,

    // It calls what a program wrote out from a general computation.
    WrittenOut,

    // Nothing of the library works for it.
    ByHand,
}

// How one strategy of a problem is made, read from its compiled code, so nobody has to label it and no label can be wrong:
// the general computations it comes down to, step by step, and what of the library works for it besides.
internal sealed record StrategyMaking(IReadOnlyList<MakingStep> Steps, IReadOnlyList<Type> Uses, bool ChoosesAPart, Type? WrittenFrom)
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly ConcurrentDictionary<(Type Solution, string Name), StrategyMaking> Known = new();

    public StrategyWay Way => this switch
    {
        { WrittenFrom: not null } => StrategyWay.WrittenOut,
        { ChoosesAPart: true } => StrategyWay.GivesParts,
        { Steps: [], Uses: [] } => StrategyWay.ByHand,
        _ => StrategyWay.UsesTheLibrary,
    };

    // The computations it comes down to and those that its parts are made from, each once with the parts that it has there.
    public IEnumerable<MakingStep> Everything => Steps.SelectMany(step => step.All).Concat(MadeParts(Steps.SelectMany(step => step.All)));

    public static StrategyMaking Of(Type solution, string name) => Known.GetOrAdd((solution, name), static strategy => Read(strategy.Solution, strategy.Name));

    // The strategy with the helpers beside it. What stands in the library is named, and not looked into.
    private static StrategyMaking Read(Type solution, string name)
    {
        var solutions = solution.Module.Assembly;
        var overloads = solution.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Where(method => method.Name == name).ToList();

        // An overload that leaves its types open is read where another one calls it, because the types are known there.
        var found = (overloads.Exists(method => !method.IsGenericMethod) ? overloads.Where(method => !method.IsGenericMethod) : overloads).ToHashSet<MethodBase>();
        var open = new Queue<MethodBase>(found);
        var types = new List<Type?>();
        var calls = new List<MethodBase>();

        while (open.TryDequeue(out var method))
        {
            var body = MethodReferences.Of(method);
            var values = body.Fields.Where(field => field.IsStatic && field.Module.Assembly == solutions).Select(MethodReferences.OfTheValueOf);

            foreach (var names in values.Prepend(body))
            {
                var named = LibraryMap.NamedByBody(names).ToList();
                types.AddRange(named);
                calls.AddRange(names.Methods);

                // A helper type may be run by the library, through a contract that it answers, so all its methods count.
                var helpers = named.SelectMany(Inside).Where(type => type.Module.Assembly == solutions && type != solution)
                    .SelectMany(type => type.GetMethods(Declared).Concat<MethodBase>(type.GetConstructors(Declared)));

                foreach (var next in names.Methods.Where(called => called.Module.Assembly == solutions).Concat(helpers).Where(next => !IsAnInitializer(next) && found.Add(next)))
                {
                    open.Enqueue(next);
                }
            }
        }

        var reached = types.SelectMany(Inside).Where(LibraryTiers.IsLibraryType).Select(LibraryMap.OutermostDefinition).ToHashSet();
        var steps = MakingStep.In(calls);
        var said = steps.SelectMany(step => step.Parts.SelectMany(part => Inside(part.Part)).Append(step.GeneralType)).Select(LibraryMap.OutermostDefinition).ToHashSet();

        return new(
            steps,
            [.. reached.Where(type => !type.IsInterface && LibraryMap.Computes(type) && !said.Contains(type)).OrderBy(type => type.FullName, StringComparer.Ordinal)],
            Substitution.In(solution, types, calls).Any(),
            WrittenOut.Types.Where(pair => reached.Contains(pair.Written)).Select(pair => pair.General).FirstOrDefault());
    }

    // A part that has parts of its own is a special case too: the sum over paths with the longer path as its addition.
    private static IEnumerable<MakingStep> MadeParts(IEnumerable<MakingStep> steps) =>
        steps.SelectMany(step => step.Parts).SelectMany(part => Inside(part.Part))
            .Where(type => type.IsConstructedGenericType && LibraryTiers.IsLibraryType(type) && LibraryMap.Computes(LibraryMap.OutermostDefinition(type)))
            .Select(Substitution.Of).OfType<Substitution>().Distinct()
            .Select(given => new MakingStep(given.GeneralType, given.Name, given.Parts, []));

    // It sets up the fields of every strategy of the class. What this one needs of it is read from the fields that it reads.
    private static bool IsAnInitializer(MethodBase method) => method is ConstructorInfo { IsStatic: true };

    private static IEnumerable<Type> Inside(Type? type) => type switch
    {
        null or { IsGenericParameter: true } => [],
        { HasElementType: true } => Inside(type.GetElementType()),
        { IsConstructedGenericType: true } => type.GetGenericArguments().SelectMany(Inside).Prepend(type),
        _ => [type],
    };
}
