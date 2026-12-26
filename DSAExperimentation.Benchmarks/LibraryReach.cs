using System.Collections.Concurrent;
using System.Reflection;

namespace DSAExperimentation.Benchmarks;

// The library types one method's IL reaches, walked exactly as the benchmark categories are
// discovered: every call, constructor, delegate target, field owner and type token, followed through
// the solution tier and into the library itself, and every method of a constructed repository type,
// because an arm may call a strategy through an interface the IL cannot see past. MethodReferences
// reads the IL; this is the one definition of reach, shared by LibraryCategoryDiscoverer and the
// learning project's derived index (ARCHITECTURE 21.4), so the index and the categories cannot
// disagree about what a strategy reaches.
internal static class LibraryReach
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // One read of a method's IL, shared across every walk in the process: the index walks every
    // enrolled strategy, their closures overlap heavily, and the categoriser walks a class's arms in
    // turn. A MethodBodyReferences' lists are never changed by the walk, so sharing them is safe, and
    // GetOrAdd makes the dictionary write-once per method. Its owner is this class: the walk is the
    // only reader and writer, and the memo is derived entirely from IL that cannot change in a process.
    private static readonly ConcurrentDictionary<MethodBase, MethodBodyReferences> ReferencesByMethod = new();

    // Every library type the method reaches, including the type arguments it was built from. A method
    // with no body - abstract, extern, an interface member - reaches nothing itself.
    internal static IReadOnlySet<Type> LibraryTypesReachedFrom(MethodBase method)
    {
        ArgumentNullException.ThrowIfNull(method);

        var reached = new HashSet<Type>();
        var visited = new HashSet<MethodBase>();
        var pending = new Queue<MethodBase>();
        pending.Enqueue(method);

        while (pending.TryDequeue(out var current))
        {
            if (!visited.Add(current))
            {
                continue;
            }

            var references = ReferencesByMethod.GetOrAdd(current, MethodReferences.Of);

            foreach (var type in references.Types.Concat(references.AskedAbout).Concat(references.Methods.Select(target => target.DeclaringType)).OfType<Type>())
            {
                NoteLibraryTypes(type, reached);
            }

            foreach (var target in references.Methods.Where(IsRepositoryCode))
            {
                pending.Enqueue(target);

                if (target is ConstructorInfo { DeclaringType: { } constructed })
                {
                    EnqueueMethodsOf(constructed, pending);
                }
            }
        }

        return reached;
    }

    private static void EnqueueMethodsOf(Type type, Queue<MethodBase> pending)
    {
        foreach (var method in type.GetMethods(Declared))
        {
            pending.Enqueue(method);
        }
    }

    // Repository code is followed; the BCL and BenchmarkDotNet are not, since nothing they call can
    // reach back into the library.
    private static bool IsRepositoryCode(MethodBase method)
        => method.DeclaringType?.Assembly.GetName().Name?.StartsWith(
            LibraryTiers.RepositoryPrefix.TrimEnd('.'), StringComparison.Ordinal) == true;

    // A type and every type argument it was built from, so ListEdges<WeightedAdjacencyNode<int>, int>
    // notes the edge list's type and a Dijkstra over a library topology notes the topology's.
    private static void NoteLibraryTypes(Type type, HashSet<Type> reached)
    {
        var element = type.HasElementType ? type.GetElementType() : type;

        if (element is null || element.IsGenericParameter)
        {
            return;
        }

        if (LibraryTiers.IsLibraryType(element))
        {
            reached.Add(element);
        }

        if (element.IsConstructedGenericType)
        {
            foreach (var argument in element.GetGenericArguments())
            {
                NoteLibraryTypes(argument, reached);
            }
        }
    }
}
