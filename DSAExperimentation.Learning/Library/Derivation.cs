namespace DSAExperimentation.Learning.Library;

// How one computation reaches another through the library's code. A relationship that is only written down says that one
// idea is a case of the other. This says whether the code does it too: whether one is built from the other, whether both are
// built from a part that carries the shared step, or whether each writes that step for itself.
internal static class Derivation
{
    // The shortest way from one type to another, each built from the next. Null when there is none.
    public static IReadOnlyList<Type>? Way(LibraryMap map, Type from, Type to)
    {
        var cameFrom = new Dictionary<Type, Type> { [from] = from };
        var open = new Queue<Type>([from]);

        while (open.TryDequeue(out var type))
        {
            if (type == to)
            {
                return Unwound(cameFrom, from, to);
            }

            foreach (var part in map.Of(type).BuiltFrom.Where(part => cameFrom.TryAdd(part, type)))
            {
                open.Enqueue(part);
            }
        }

        return null;
    }

    // The parts that at least two of the types are built from and that compute something, without the types that the contracts
    // of all of them speak of, because whoever answers a contract has to name those.
    public static IReadOnlyList<Type> SharedParts(LibraryMap map, IReadOnlyCollection<Type> types)
    {
        var spokenOf = types.SelectMany(LibraryMap.SpokenOfBy).ToHashSet();

        return
        [
            .. types.SelectMany(type => map.Of(type).BuiltFrom)
                .GroupBy(part => part)
                .Where(users => users.Count() > 1 && !spokenOf.Contains(users.Key) && LibraryMap.Computes(users.Key))
                .Select(users => users.Key)
                .OrderBy(part => part.FullName, StringComparer.Ordinal),
        ];
    }

    private static List<Type> Unwound(Dictionary<Type, Type> cameFrom, Type from, Type to)
    {
        var way = new List<Type> { to };

        while (way[^1] != from)
        {
            way.Add(cameFrom[way[^1]]);
        }

        way.Reverse();

        return way;
    }
}
