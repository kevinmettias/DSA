using System.Reflection;
using System.Runtime.CompilerServices;
using DSAExperimentation.Benchmarks;

namespace DSAExperimentation.Learning.Library;

// How the library is put together, read from its assembly. A nested type and what the compiler generates count as part of
// the type that contains them, because a reader finds them there.
internal sealed class LibraryMap
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private readonly Dictionary<Type, LibraryType> _byType;
    private readonly ILookup<Type, Type> _usersOf;

    private LibraryMap(IReadOnlyList<LibraryType> types)
    {
        Types = types;
        _byType = types.ToDictionary(type => type.Type);
        _usersOf = types.SelectMany(type => type.BuiltFrom, (user, part) => (user, part))
            .ToLookup(pair => pair.part, pair => pair.user.Type);
    }

    public IReadOnlyList<LibraryType> Types { get; }

    public static LibraryMap Read(Assembly library) =>
        new([.. library.GetTypes()
            .Where(type => !type.IsNested && !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) && LibraryTiers.IsLibraryType(type))
            .OrderBy(FolderOf, StringComparer.Ordinal)
            .ThenBy(type => type.FullName, StringComparer.Ordinal)
            .Select(Read)]);

    // The folder below the library's own, which is its namespace.
    public static string FolderOf(Type type) =>
        LibraryTiers.NamespaceOf(type)?.Replace(LibraryTiers.NamespaceSeparator, '/')
            ?? throw new ArgumentException($"{type} is not a type of the library.", nameof(type));

    public LibraryType Of(Type type) => _byType[type];

    // The library's types that its contracts name. Whoever answers those contracts has to name them too.
    public static IEnumerable<Type> SpokenOfBy(Type type) =>
        type.GetInterfaces().Where(LibraryTiers.IsLibraryType)
            .SelectMany(contract => contract.GetMethods().SelectMany(method => method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType)).Append(contract))
            .SelectMany(Parts)
            .Where(LibraryTiers.IsLibraryType)
            .Select(OutermostDefinition);

    // Whether it does something for whoever uses it. A type that only holds values does not, and neither does a number,
    // which is what a computation is about and not a part of how it is done.
    public static bool Computes(Type type) =>
        !IsANumber(type) && WithEverythingInside(type).SelectMany(part => part.GetMethods(Declared))
            .Any(method => !method.IsSpecialName && !method.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) && method.GetMethodBody() is not null);

    // The types that hold it or call it.
    public IEnumerable<Type> UsersOf(Type part) => _usersOf[part];

    private static LibraryType Read(Type type)
    {
        var answers = MostSpecific(type.GetInterfaces().Where(LibraryTiers.IsLibraryType));
        var everything = WithEverythingInside(type).ToList();
        var bodies = everything.SelectMany(MethodsOf).Select(method => (Method: method, Names: MethodReferences.Of(method))).ToList();
        var named = everything.SelectMany(NamedByDeclaration).Concat(bodies.SelectMany(body => NamedByBody(body.Names)))
            .SelectMany(Parts)
            .Where(LibraryTiers.IsLibraryType)
            .Select(OutermostDefinition)
            .Where(part => part != type)
            .Concat(ConstraintsOf(type))
            .ToHashSet();

        return new(type)
        {
            Answers = answers,
            Takes = MostSpecific(named.Where(part => part.IsInterface).Except(answers.Select(Definition))),
            BuiltFrom = [.. named.Where(part => !part.IsInterface).OrderBy(part => part.FullName, StringComparer.Ordinal)],
            Given = [.. GivenBy(type, everything, bodies.Select(body => body.Names))],
            Repeats = bodies.Exists(body => body.Names.GoesBack || body.Names.Methods.Exists(called => IsSameMethod(called, body.Method))),
        };
    }

    // What the type gives to the general computations it names, wherever it names them: as a base, in a field, in a call, or
    // inside another part.
    private static IEnumerable<Substitution> GivenBy(Type type, List<Type> everything, IEnumerable<MethodBodyReferences> bodies)
    {
        var named = bodies.ToList();
        var types = everything.SelectMany(NamedByDeclaration).Concat(named.SelectMany(NamedByBody)).SelectMany(ClosedParts);

        return types.Concat<MemberInfo>(named.SelectMany(body => body.Methods).Where(method => method.IsGenericMethod))
            .Where(member => IsAComputation(member, type))
            .Select(Substitution.Of)
            .OfType<Substitution>()
            .Distinct()
            .OrderBy(given => given.Name, StringComparer.Ordinal)
            .ThenBy(given => string.Join('|', given.Parts), StringComparer.Ordinal);
    }

    // Something else of the library that works something out. An operator on two values is a step, and not a computation that
    // leaves a part open.
    private static bool IsAComputation(MemberInfo member, Type user)
    {
        var owner = member as Type ?? member.DeclaringType!;

        return LibraryTiers.IsLibraryType(owner) && !owner.IsInterface && OutermostDefinition(owner) != user
            && member is not MethodInfo { IsSpecialName: true } && Computes(OutermostDefinition(owner));
    }

    // Each generic type that has its arguments, with those inside its arguments.
    private static IEnumerable<Type> ClosedParts(Type? type) => type switch
    {
        null or { IsGenericParameter: true } => [],
        { HasElementType: true } => ClosedParts(type.GetElementType()),
        { IsConstructedGenericType: true } => type.GetGenericArguments().SelectMany(ClosedParts).Prepend(type),
        _ => [],
    };

    private static IEnumerable<Type> WithEverythingInside(Type type) =>
        type.GetNestedTypes(Declared).SelectMany(WithEverythingInside).Prepend(type);

    private static IEnumerable<MethodBase> MethodsOf(Type type) =>
        type.GetMethods(Declared).Concat<MethodBase>(type.GetConstructors(Declared));

    // A call inside a generic type names the method of the type closed over its own parameters, which is another object for
    // the same method.
    private static bool IsSameMethod(MethodBase called, MethodBase method) =>
        called.MetadataToken == method.MetadataToken && called.Module == method.Module;

    private static IEnumerable<Type?> NamedByDeclaration(Type type) =>
        [type.BaseType, .. type.GetFields(Declared).Select(field => field.FieldType)];

    private static IEnumerable<Type?> NamedByBody(MethodBodyReferences names) =>
        [.. names.Types, .. names.AskedAbout, .. names.Methods.SelectMany(OwnerAndArguments)];

    // A number answers a contract about itself: a rational is a field of rationals.
    private static bool IsANumber(Type type) =>
        type.GetInterfaces().Where(contract => contract.IsGenericType && LibraryTiers.IsLibraryType(contract))
            .Any(contract => contract.GetGenericArguments().Any(argument => argument.IsGenericType == type.IsGenericType && Definition(argument) == type));

    private static IEnumerable<Type?> OwnerAndArguments(MethodBase method) =>
        method.IsGenericMethod ? [method.DeclaringType, .. method.GetGenericArguments()] : [method.DeclaringType];

    private static IEnumerable<Type> ConstraintsOf(Type type) =>
        type.GetGenericArguments()
            .Concat(type.GetMethods(Declared).Where(method => method.IsGenericMethodDefinition).SelectMany(method => method.GetGenericArguments()))
            .SelectMany(parameter => parameter.GetGenericParameterConstraints())
            .Where(LibraryTiers.IsLibraryType)
            .Select(OutermostDefinition);

    // The type itself and what it is closed over: a list of cells names the list and the cell.
    private static IEnumerable<Type> Parts(Type? type) => type switch
    {
        null or { IsGenericParameter: true } => [],
        { HasElementType: true } => Parts(type.GetElementType()),
        { IsConstructedGenericType: true } => type.GetGenericArguments().SelectMany(Parts).Prepend(Definition(type)),
        _ => [type],
    };

    private static List<Type> MostSpecific(IEnumerable<Type> contracts)
    {
        var all = contracts.ToList();
        var implied = all.SelectMany(contract => contract.GetInterfaces()).Select(Definition).ToHashSet();
        return [.. all.Where(contract => !implied.Contains(Definition(contract))).OrderBy(contract => contract.Name, StringComparer.Ordinal)
            .ThenBy(contract => contract.ToString(), StringComparer.Ordinal)];
    }

    // A nested type belongs to the type that a reader finds it in.
    internal static Type OutermostDefinition(Type type)
    {
        var outermost = type;

        while (outermost.DeclaringType is { } container)
        {
            outermost = container;
        }

        return Definition(outermost);
    }

    private static Type Definition(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : type;
}
