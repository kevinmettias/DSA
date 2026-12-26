using System.Reflection;
using DSAExperimentation.Benchmarks;

namespace DSAExperimentation.Learning.Library;

// One general computation that something comes down to: the parts it is given on the way there, and what it comes down to in
// turn. Overloads that only choose another part and pass the rest on are one step.
internal sealed record MakingStep(Type GeneralType, string Name, IReadOnlyList<ChosenPart> Parts, IReadOnlyList<MakingStep> Below)
{
    private static readonly Dictionary<MethodBase, IReadOnlyList<MakingStep>> BelowMethod = [];
    private static readonly Lock Gate = new();

    // This step and all below it, the special ones first.
    public IEnumerable<MakingStep> All => Below.SelectMany(step => step.All).Prepend(this);

    // The computations that these calls come down to. What the caller chooses only to hand it on is a part and not a step.
    public static IReadOnlyList<MakingStep> In(IReadOnlyList<MethodBase> calls)
    {
        lock (Gate)
        {
            return StepsOf(calls, forwards: static method => method.IsStatic);
        }
    }

    private static IReadOnlyList<MakingStep> StepsBelow(MethodBase definition)
    {
        if (!BelowMethod.TryGetValue(definition, out var below))
        {
            // A computation that calls itself is met again before it is known. That says nothing new about it.
            BelowMethod[definition] = [];
            BelowMethod[definition] = below = StepsOf(
                MethodReferences.Of(definition).Methods,
                forwards: called => LibraryMap.OutermostDefinition(called.DeclaringType!) == LibraryMap.OutermostDefinition(definition.DeclaringType!));
        }

        return below;
    }

    private static List<MakingStep> StepsOf(IReadOnlyList<MethodBase> calls, Func<MethodBase, bool> forwards)
    {
        var computations = calls.Where(IsAComputation).Select(call => (Call: call, Given: Substitution.Of(call))).ToList();
        var handedOn = computations.SelectMany(called => called.Given?.Parts ?? []).Select(part => LibraryMap.OutermostDefinition(part.Part)).ToHashSet();
        var steps = new List<MakingStep>();

        foreach (var (call, given) in computations.Where(called => !handedOn.Contains(LibraryMap.OutermostDefinition(called.Call.DeclaringType!))))
        {
            if (given is null)
            {
                steps.AddRange(forwards(call) ? StepsBelow(DefinitionOf(call)) : []);
                continue;
            }

            var below = given.General is MethodBase general ? StepsBelow(general) : [];
            var same = below.Where(step => step.Name == given.Name).ToList();
            steps.Add(new(
                given.GeneralType,
                given.Name,
                [.. given.Parts.Concat(same.SelectMany(step => step.Parts)).DistinctBy(part => part.Place)],
                [.. below.Except(same).Concat(same.SelectMany(step => step.Below)).DistinctBy(TextOf)]));
        }

        return [.. steps.DistinctBy(TextOf)];
    }

    private static string TextOf(MakingStep step) => $"{step.Name}: {string.Join(", ", step.Parts.Select(part => part.ToString()))}";

    private static bool IsAComputation(MethodBase method) =>
        method.DeclaringType is { IsInterface: false } owner && (method.IsConstructor || !method.IsSpecialName)
            && LibraryTiers.IsLibraryType(owner) && LibraryMap.Computes(LibraryMap.OutermostDefinition(owner));

    private static MethodBase DefinitionOf(MethodBase method) =>
        method.IsGenericMethod || method.DeclaringType is { IsGenericType: true } ? method.Module.ResolveMethod(method.MetadataToken)! : method;
}
