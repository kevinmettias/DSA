using System.Reflection;
using System.Runtime.InteropServices;
using DSAExperimentation.Benchmarks;

namespace DSAExperimentation.Learning.Library;

// Which tests run which types of the library, read from the compiled tests. That a test file mentions two types says
// nothing: a comment does that too, and so does a test that only asks what a type looks like. Here one test has to get to
// both, through the methods it calls, the data it is given and the classes that fill in what an abstract test leaves open.
internal sealed class TestReach
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private const string TestAttribute = "Xunit.FactAttribute";
    private const string MemberDataAttribute = "Xunit.MemberDataAttribute";

    private readonly HashSet<Assembly> _assemblies;
    private readonly Dictionary<MethodBase, HashSet<MethodBase>> _callersOf = [];
    private readonly Dictionary<Type, HashSet<MethodBase>> _namedBy = [];
    private readonly Dictionary<Type, IReadOnlySet<MethodBase>> _testsOf = [];

    private TestReach(IReadOnlyList<Assembly> assemblies)
    {
        _assemblies = [.. assemblies];

        foreach (var type in assemblies.SelectMany(assembly => assembly.GetTypes()))
        {
            Read(type);
        }
    }

    // The assembly with the tests, and those whose methods the tests take their subjects from.
    public static TestReach Read(params IReadOnlyList<Assembly> assemblies) => new(assemblies);

    // The tests that get to the type. A test that an abstract class declares stands for all the classes that fill it in.
    public IReadOnlySet<MethodBase> TestsOf(Type type)
    {
        if (!_testsOf.TryGetValue(type, out var tests))
        {
            _testsOf[type] = tests = Callers(_namedBy.GetValueOrDefault(type) ?? []).Where(IsATest).ToHashSet();
        }

        return tests;
    }

    // The tests that get to both, by name.
    public IReadOnlyList<string> Together(Type first, Type second) =>
        [.. TestsOf(first).Intersect(TestsOf(second)).Select(NameOf).Distinct().Order(StringComparer.Ordinal)];

    private static string NameOf(MethodBase test) => $"{test.DeclaringType!.Name.Split('`')[0]}.{test.Name}";

    private static bool IsATest(MethodBase method) =>
        method.GetCustomAttributesData().Any(attribute => Ancestors(attribute.AttributeType).Any(type => type.FullName == TestAttribute));

    private HashSet<MethodBase> Callers(IEnumerable<MethodBase> methods)
    {
        var found = methods.ToHashSet();
        var open = new Queue<MethodBase>(found);

        while (open.TryDequeue(out var method))
        {
            foreach (var caller in _callersOf.GetValueOrDefault(method) ?? [])
            {
                if (found.Add(caller))
                {
                    open.Enqueue(caller);
                }
            }
        }

        return found;
    }

    private void Read(Type type)
    {
        foreach (var method in type.GetMethods(Declared).Concat<MethodBase>(type.GetConstructors(Declared)))
        {
            var names = MethodReferences.Of(method);

            foreach (var called in names.Methods)
            {
                Call(method, called);
            }

            foreach (var named in names.Types.Concat(names.Methods.SelectMany(TypesOf)))
            {
                Name(method, named);
            }

            foreach (var field in names.Fields)
            {
                ReadField(method, field);
            }

            ReadData(type, method);
            ReadOverride(type, method);
        }

        ReadInherited(type);
    }

    // What makes an object of a test's own class may run any of its methods later, through a contract or a delegate.
    private void Call(MethodBase caller, MethodBase called)
    {
        if (!_assemblies.Contains(called.Module.Assembly))
        {
            return;
        }

        Add(_callersOf, Definition(called), caller);

        if (called is ConstructorInfo { DeclaringType: { } made } && !Ancestors(made).Any(HasTests))
        {
            foreach (var method in DefinitionOf(made).GetMethods(Declared))
            {
                Add(_callersOf, method, caller);
            }
        }
    }

    private void Name(MethodBase method, Type? named)
    {
        foreach (var part in Parts(named).Where(LibraryTiers.IsLibraryType))
        {
            Add(_namedBy, Outermost(part), method);
        }
    }

    // A table of versions to try is a static field. A test that reads it gets to what the table was made of, and one that only
    // stands in the same class does not.
    private void ReadField(MethodBase method, FieldInfo field)
    {
        if (!field.IsStatic || !_assemblies.Contains(field.Module.Assembly))
        {
            return;
        }

        var names = MethodReferences.OfTheValueOf(field);

        foreach (var called in names.Methods)
        {
            Call(method, called);
        }

        foreach (var named in names.Types.Concat(names.Methods.SelectMany(TypesOf)))
        {
            Name(method, named);
        }
    }

    // A theory names where its data comes from, and does not call it.
    private void ReadData(Type type, MethodBase test)
    {
        foreach (var data in test.GetCustomAttributesData().Where(attribute => attribute.AttributeType.FullName == MemberDataAttribute))
        {
            var from = data.NamedArguments.Where(argument => argument.MemberName == "MemberType").Select(argument => argument.TypedValue.Value as Type).FirstOrDefault() ?? type;
            var name = data.ConstructorArguments[0].Value as string;

            foreach (var source in Ancestors(from).Select(DefinitionOf).SelectMany(owner => owner.GetMethods(Declared)).Where(method => method.Name == name || method.Name == $"get_{name}"))
            {
                Add(_callersOf, source, test);
            }
        }
    }

    // A call of an abstract method runs whichever override there is. The override is found by its name and its number of
    // parameters, because one that returns a narrower type does not say which method it overrides.
    private void ReadOverride(Type type, MethodBase method)
    {
        if (!method.IsVirtual)
        {
            return;
        }

        foreach (var open in Ancestors(type).Skip(1).Where(ancestor => _assemblies.Contains(ancestor.Assembly))
            .SelectMany(ancestor => DefinitionOf(ancestor).GetMethods(Declared))
            .Where(open => open.IsVirtual && open.Name == method.Name && open.GetParameters().Length == method.GetParameters().Length))
        {
            Add(_callersOf, method, open);
        }
    }

    // Every test of a class, its inherited ones too, runs after the constructor of that class, and with what the class puts
    // in the place of the type parameters.
    private void ReadInherited(Type type)
    {
        foreach (var owner in Ancestors(type).Where(ancestor => _assemblies.Contains(ancestor.Assembly)))
        {
            foreach (var test in DefinitionOf(owner).GetMethods(Declared).Where(IsATest))
            {
                foreach (var constructor in type.GetConstructors(Declared).Where(constructor => !constructor.IsStatic))
                {
                    Add(_callersOf, constructor, test);
                }

                foreach (var given in owner.GetGenericArguments())
                {
                    Name(test, given);
                }
            }
        }
    }

    private static bool HasTests(Type type) => DefinitionOf(type).GetMethods(Declared).Any(IsATest);

    private static IEnumerable<Type> Ancestors(Type type)
    {
        for (var ancestor = type; ancestor is not null; ancestor = ancestor.BaseType)
        {
            yield return ancestor;
        }
    }

    private static IEnumerable<Type?> TypesOf(MethodBase method) =>
        method.IsGenericMethod ? [method.DeclaringType, .. method.GetGenericArguments()] : [method.DeclaringType];

    private static IEnumerable<Type> Parts(Type? type) => type switch
    {
        null or { IsGenericParameter: true } => [],
        { HasElementType: true } => Parts(type.GetElementType()),
        { IsConstructedGenericType: true } => type.GetGenericArguments().SelectMany(Parts).Prepend(type.GetGenericTypeDefinition()),
        _ => [type],
    };

    private static Type Outermost(Type type) => type.DeclaringType is { } container ? Outermost(container) : DefinitionOf(type);

    private static Type DefinitionOf(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : type;

    // One object for a method, however the type and the method are closed where it is called.
    private static MethodBase Definition(MethodBase method) =>
        method.IsGenericMethod || method.DeclaringType is { IsGenericType: true } ? method.Module.ResolveMethod(method.MetadataToken)! : method;

    private static void Add<TKey>(Dictionary<TKey, HashSet<MethodBase>> table, TKey key, MethodBase method)
        where TKey : notnull
    {
        ref var methods = ref CollectionsMarshal.GetValueRefOrAddDefault(table, key, out _);
        (methods ??= []).Add(method);
    }
}
