using System.Reflection;
using DSAExperimentation.Benchmarks;

namespace DSAExperimentation.Learning.Library;

// A general computation with the parts that one of its users gives it. A type parameter that must answer one of the
// library's contracts is a place for a part, and a user that fills it with a type of its own choosing makes a special case.
// Where the user passes on a parameter of its own, the choice stays open and belongs to whoever calls it.
internal sealed record Substitution(MemberInfo General, IReadOnlyList<ChosenPart> Parts)
{
    public Type GeneralType => General as Type ?? General.DeclaringType!;

    // The general type, and the method when it is the method that leaves the part open.
    public string Name => TypeText.Written(GeneralType) + (General is Type ? string.Empty : "." + General.Name);

    // The general type or method that a call or a field names, with the parts it is given there. Null when nothing is chosen.
    public static Substitution? Of(MemberInfo named)
    {
        var parts = PlacesOf(named).Where(place => IsAPart(place.Given))
            .SelectMany(place => ContractsOf(place.Parameter), (place, contract) => new ChosenPart(place.Parameter.Name, contract, place.Given))
            .DistinctBy(part => part.Place)
            .ToList();

        return parts.Count > 0 ? new(DefinitionOf(named), parts) : null;
    }

    // What a user gives to the general computations it names, wherever it names them: as a base, in a field, in a call, or
    // inside another part.
    public static IEnumerable<Substitution> In(Type user, IEnumerable<Type?> types, IEnumerable<MethodBase> methods) =>
        types.SelectMany(ClosedParts).Concat<MemberInfo>(methods.Where(method => method.IsGenericMethod))
            .Where(member => IsAComputation(member, user))
            .Select(Of)
            .OfType<Substitution>()
            .Distinct()
            .OrderBy(given => given.Name, StringComparer.Ordinal)
            .ThenBy(given => string.Join('|', given.Parts), StringComparer.Ordinal);

    public bool Equals(Substitution? other) => other is not null && General == other.General && Parts.SequenceEqual(other.Parts);

    public override int GetHashCode() => HashCode.Combine(General, Parts.Count);

    private static IEnumerable<(Type Parameter, Type Given)> PlacesOf(MemberInfo named) => named switch
    {
        Type type => PlacesOf(type.IsConstructedGenericType ? type.GetGenericTypeDefinition().GetGenericArguments() : [], type.GetGenericArguments()),
        MethodInfo { IsGenericMethod: true } method => PlacesOf(method.DeclaringType!)
            .Concat(PlacesOf(method.GetGenericMethodDefinition().GetGenericArguments(), method.GetGenericArguments())),
        _ => PlacesOf(named.DeclaringType!),
    };

    private static IEnumerable<(Type Parameter, Type Given)> PlacesOf(Type[] parameters, Type[] given) => parameters.Zip(given);

    private static IEnumerable<Type> ContractsOf(Type parameter) =>
        parameter.GetGenericParameterConstraints().Where(constraint => constraint.IsInterface && LibraryTiers.IsLibraryType(constraint));

    // The type answers a contract of the library, or the compiler would not take it here. It need not be the library's own.
    private static bool IsAPart(Type given) => !given.IsGenericParameter && !given.IsInterface;

    // Something else of the library that works something out. An operator on two values is a step, and not a computation that
    // leaves a part open.
    private static bool IsAComputation(MemberInfo member, Type user)
    {
        var owner = member as Type ?? member.DeclaringType!;

        return LibraryTiers.IsLibraryType(owner) && !owner.IsInterface && LibraryMap.OutermostDefinition(owner) != user
            && member is not MethodInfo { IsSpecialName: true } && LibraryMap.Computes(LibraryMap.OutermostDefinition(owner));
    }

    // Each generic type that has its arguments, with those inside its arguments.
    private static IEnumerable<Type> ClosedParts(Type? type) => type switch
    {
        null or { IsGenericParameter: true } => [],
        { HasElementType: true } => ClosedParts(type.GetElementType()),
        { IsConstructedGenericType: true } => type.GetGenericArguments().SelectMany(ClosedParts).Prepend(type),
        _ => [],
    };

    // A constructor, and a method without parameters of its own, are the general type's.
    private static MemberInfo DefinitionOf(MemberInfo named) => named switch
    {
        MethodInfo { IsGenericMethod: true } method => method.Module.ResolveMethod(method.MetadataToken)!,
        Type { IsGenericType: true } type => type.GetGenericTypeDefinition(),
        Type type => type,
        _ => DefinitionOf(named.DeclaringType!),
    };
}

// The place, the contract that a part has to answer there, and the part.
internal sealed record ChosenPart(string Place, Type Contract, Type Part)
{
    // Whether another choice is the same part. What one of the two leaves open is no difference, and neither is the kind of
    // number or vertex that the part is about.
    public bool IsTheSamePartAs(ChosenPart other) => AreTheSamePart(Part, other.Part);

    private static bool AreTheSamePart(Type first, Type second)
    {
        if (first.IsGenericParameter || second.IsGenericParameter || first == second)
        {
            return true;
        }

        if (!first.IsGenericType || !second.IsGenericType || first.GetGenericTypeDefinition() != second.GetGenericTypeDefinition())
        {
            return false;
        }

        return first.GetGenericTypeDefinition().GetGenericArguments()
            .Zip(first.GetGenericArguments(), second.GetGenericArguments())
            .All(place => !place.First.GetGenericParameterConstraints().Any(LibraryTiers.IsLibraryType) || AreTheSamePart(place.Second, place.Third));
    }

    public override string ToString() => $"{TypeText.Written(Part)} as {Place}";
}
