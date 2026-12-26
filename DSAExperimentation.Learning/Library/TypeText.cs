using DSAExperimentation.Benchmarks;

namespace DSAExperimentation.Learning.Library;

// How the library's pages write a type and link to where it is.
internal sealed class TypeText
{
    private const string LibraryFolder = "../../../DSAExperimentation/";

    private static readonly Dictionary<Type, string> Keywords = new()
    {
        [typeof(bool)] = "bool",
        [typeof(byte)] = "byte",
        [typeof(char)] = "char",
        [typeof(int)] = "int",
        [typeof(long)] = "long",
        [typeof(ulong)] = "ulong",
        [typeof(double)] = "double",
        [typeof(object)] = "object",
        [typeof(string)] = "string",
    };

    private readonly HashSet<string> _sharedNames;

    public TypeText(LibraryMap map) =>
        _sharedNames = [.. map.Types.GroupBy(type => PlainName(type.Type)).Where(named => named.Count() > 1).Select(named => named.Key)];

    public static string LinkTo(string folder) => $"[{folder}]({LibraryFolder}{folder})";

    // The name of a library type, with its folder when another type has the same name.
    public string NameOf(Type type) =>
        _sharedNames.Contains(PlainName(type)) ? $"`{LibraryMap.FolderOf(type)}/{WithParameters(type)}`" : $"`{PlainName(type)}`";

    public string ListOf(IEnumerable<Type> types) => string.Join(", ", types.Select(NameOf).Distinct().Order(StringComparer.Ordinal));

    // A type as C# writes it. What the caller chooses is written as a dot, because each declaration names it differently.
    public static string Written(Type type)
    {
        if (type.IsGenericParameter)
        {
            return "·";
        }

        if (type.IsArray)
        {
            return $"{Written(type.GetElementType()!)}[{new string(',', type.GetArrayRank() - 1)}]";
        }

        if (type.IsConstructedGenericType && type.Name.StartsWith("ValueTuple`", StringComparison.Ordinal))
        {
            return $"({string.Join(", ", type.GetGenericArguments().Select(Written))})";
        }

        var name = Keywords.GetValueOrDefault(type) ?? (type.DeclaringType is { } container ? $"{PlainName(container)}.{PlainName(type)}" : PlainName(type));
        return type.IsGenericType ? $"{name}<{string.Join(", ", type.GetGenericArguments().Select(Written))}>" : name;
    }

    // A part as a reader compares it with others: its own parts are written out, and what it is about is a dot, so the order of
    // numbers is one part whether the numbers are long or short. A part that a problem brings itself has only its own name.
    public static string AsAPart(Type part)
    {
        if (!part.IsGenericType)
        {
            return LibraryTiers.IsLibraryType(part) ? Written(part) : PlainName(part);
        }

        var given = part.GetGenericTypeDefinition().GetGenericArguments().Zip(part.GetGenericArguments(), (place, argument) =>
            !argument.IsGenericParameter && place.GetGenericParameterConstraints().Any(LibraryTiers.IsLibraryType) ? AsAPart(argument) : "·");
        var name = part.DeclaringType is { } container && LibraryTiers.IsLibraryType(part) ? $"{PlainName(container)}.{PlainName(part)}" : PlainName(part);

        return $"{name}<{string.Join(", ", given)}>";
    }

    private static string WithParameters(Type type) =>
        type.IsGenericTypeDefinition ? $"{PlainName(type)}<{string.Join(", ", type.GetGenericArguments().Select(argument => argument.Name))}>" : PlainName(type);

    private static string PlainName(Type type) => type.Name.Split('`')[0];
}
