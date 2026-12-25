using System.Reflection;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Benchmarks;

namespace DSAExperimentation.Learning.Model;

// One end of a relationship (ARCHITECTURE 21.4): a concept, a library type, a strategy - a solution
// type and the nameof its method - a question, or a Domain model. Identity is the stable name the
// index writes: a type's full name, and a strategy's type and method.
internal readonly record struct RelationshipEnd
{
    private const string SolutionsAssemblyName = "DSAExperimentation.LeetCode.Solutions";
    private const string SolutionsNamespace = "DSAExperimentation.LeetCode.Solutions";
    private const string DomainNamespace = "DSAExperimentation.Domain";
    private const string DomainMathematicsNamespace = "DSAExperimentation.Domain.Mathematics";
    private const string UnknownKindMessage = "Unknown relationship end kind.";
    private const string NoMethodMessage = "A strategy end names its method.";

    public RelationshipEndKind Kind { get; }

    public Type Type { get; }

    public string? Member { get; }

    public string Identity => Member is null ? FullNameOf(Type) : $"{FullNameOf(Type)}.{Member}";

    private RelationshipEnd(RelationshipEndKind kind, Type type, string? member)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, UnknownKindMessage);
        }

        Kind = kind;
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Member = member;
    }

    public static RelationshipEnd Concept(Type conceptType)
    {
        ArgumentNullException.ThrowIfNull(conceptType);

        if (!ConceptSet.IsConcept(conceptType))
        {
            throw new ArgumentException($"{FullNameOf(conceptType)} is not a concept type.", nameof(conceptType));
        }

        return new(RelationshipEndKind.Concept, conceptType, null);
    }

    public static RelationshipEnd LibraryType(Type libraryType)
    {
        ArgumentNullException.ThrowIfNull(libraryType);

        if (!LibraryTiers.IsLibraryType(libraryType) || IsAModelOfTheWorld(libraryType))
        {
            throw new ArgumentException(
                $"{FullNameOf(libraryType)} is not a type of the library, or is a Domain model outside Domain Mathematics.",
                nameof(libraryType));
        }

        return new(RelationshipEndKind.LibraryType, libraryType, null);
    }

    public static RelationshipEnd Strategy(Type solutionType, string method)
    {
        ArgumentNullException.ThrowIfNull(solutionType);

        if (string.IsNullOrWhiteSpace(method))
        {
            throw new ArgumentException(NoMethodMessage, nameof(method));
        }

        if (!IsSolutionType(solutionType))
        {
            throw new ArgumentException($"{FullNameOf(solutionType)} is not a solution type.", nameof(solutionType));
        }

        if (!DeclaredMethodsOf(solutionType).Any(declared => declared.Name == method))
        {
            throw new ArgumentException(
                $"{FullNameOf(solutionType)} declares no method named {method}.",
                nameof(method));
        }

        return new(RelationshipEndKind.Strategy, solutionType, method);
    }

    private static IEnumerable<MethodInfo> DeclaredMethodsOf(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);

    public static RelationshipEnd Question(Type solutionType)
    {
        ArgumentNullException.ThrowIfNull(solutionType);

        if (!IsSolutionType(solutionType))
        {
            throw new ArgumentException($"{FullNameOf(solutionType)} is not a solution type.", nameof(solutionType));
        }

        return new(RelationshipEndKind.Question, solutionType, null);
    }

    public static RelationshipEnd DomainModel(Type domainType)
    {
        ArgumentNullException.ThrowIfNull(domainType);

        if (domainType.Assembly != typeof(Reduce).Assembly || !IsIn(domainType, DomainNamespace))
        {
            throw new ArgumentException($"{FullNameOf(domainType)} is not a Domain model.", nameof(domainType));
        }

        return new(RelationshipEndKind.DomainModel, domainType, null);
    }

    // Domain holds the models of a problem's world and, still, the mathematics the library is built on.
    private static bool IsAModelOfTheWorld(Type type) =>
        IsIn(type, DomainNamespace) && !IsIn(type, DomainMathematicsNamespace);

    private static bool IsSolutionType(Type type) =>
        type.Assembly.GetName().Name == SolutionsAssemblyName && IsIn(type, SolutionsNamespace);

    private static bool IsIn(Type type, string container)
    {
        var name = type.Namespace ?? string.Empty;

        return name == container || name.StartsWith($"{container}.", StringComparison.Ordinal);
    }

    private static string FullNameOf(Type type) => type.FullName ?? type.Name;
}
