using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DSAExperimentation.Benchmarks;

// A deterministic structural hash of the object graph a prepared benchmark holds (ARCHITECTURE
// 21.5). It states what it sees, never a name it infers: a primitive by its type and value, a string
// by its characters, an array by its rank, dimensions and elements in row-major order, any other
// collection element by element in enumeration order, a delegate by the method it names, and any
// other object by its instance fields in declaration order. An object met twice is hashed once and
// referred to by the id it was first given, so shared structure and cycles terminate without losing
// the sharing.
//
// The walk is iterative rather than recursive because a workload can hold a chain - a linked list, a
// degenerate tree - deeper than any call stack, and a fingerprint must not turn a benchmark that runs
// into one that overflows.
internal sealed class FingerprintWalk
{
    private const BindingFlags InstanceFields =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    // A workload's elements repeat one type many times - every KeyValuePair of a large dictionary, every
    // node of a tree - and reflecting each one's fields again would make the walk quadratic in spirit.
    private static readonly ConcurrentDictionary<Type, IReadOnlyList<FieldInfo>> FieldsByType = new();

    private readonly WorkloadHash _hash = new();
    private readonly Dictionary<object, int> _visited = new(ReferenceEqualityComparer.Instance);
    private readonly Stack<Step> _pending = new();

    private FingerprintWalk()
    {
    }

    public static string Of(object root)
    {
        var walk = new FingerprintWalk();
        walk._pending.Push(Step.ForValue(root));
        walk.Run();

        return walk._hash.Text;
    }

    private void Run()
    {
        while (_pending.Count > 0)
        {
            var step = _pending.Pop();

            if (step.Token is { } token)
            {
                _hash.Add(token);
            }
            else
            {
                Visit(step.Value);
            }
        }
    }

    private void Visit(object? value)
    {
        if (value is null)
        {
            _hash.Add("null");
            return;
        }

        var type = value.GetType();

        if (type.IsEnum)
        {
            _hash.Add("enum");
            _hash.Add(type.FullName ?? type.Name);
            _hash.Add(value.ToString() ?? string.Empty);
            return;
        }

        if (type.IsPrimitive || type == typeof(decimal))
        {
            _hash.Add("primitive");
            _hash.Add(type.FullName ?? type.Name);
            _hash.Add(PrimitiveText(value));
            return;
        }

        if (value is string text)
        {
            _hash.Add("string");
            _hash.Add(text);
            return;
        }

        if (value is Type represented)
        {
            _hash.Add("type");
            _hash.Add(represented.FullName ?? represented.Name);
            return;
        }

        if (value is Delegate action)
        {
            _hash.Add("delegate");
            _hash.Add(MethodText(action.Method));
            return;
        }

        if (!Enter(value))
        {
            return;
        }

        if (value is Array array)
        {
            PushArray(array);
        }
        else if (value is IEnumerable sequence)
        {
            PushSequence(sequence);
        }
        else
        {
            PushFields(value);
        }
    }

    // True for the first visit of an object, which is what pushes its contents; a later visit hashes
    // the id it was first given instead, so identity is part of the fingerprint.
    private bool Enter(object value)
    {
        if (_visited.TryGetValue(value, out var seen))
        {
            _hash.Add("reference");
            _hash.Add(seen);
            return false;
        }

        _visited.Add(value, _visited.Count);
        _hash.Add("object");
        _hash.Add(_visited.Count - 1);

        return true;
    }

    private void PushArray(Array array)
    {
        _hash.Add("array");
        _hash.Add(array.GetType().FullName ?? string.Empty);
        _hash.Add(array.Rank);

        for (var dimension = 0; dimension < array.Rank; dimension++)
        {
            _hash.Add(array.GetLength(dimension));
        }

        PushReversed(array.Cast<object?>().ToList());
    }

    private void PushSequence(IEnumerable sequence)
    {
        _hash.Add("sequence");
        _hash.Add(sequence.GetType().FullName ?? string.Empty);

        PushReversed(sequence.Cast<object?>().ToList());
    }

    private void PushFields(object value)
    {
        var fields = FieldsOf(value.GetType());

        _hash.Add("fields");
        _hash.Add(fields.Count);

        // Pushed last-first so the stack pops each field's name and then its value, in declaration
        // order, which is the order the hash reads them in.
        for (var index = fields.Count - 1; index >= 0; index--)
        {
            var field = fields[index];
            _pending.Push(Step.ForValue(field.GetValue(value)));
            _pending.Push(Step.ForToken($"field {field.Name}"));
        }
    }

    private void PushReversed(IReadOnlyList<object?> elements)
    {
        for (var index = elements.Count - 1; index >= 0; index--)
        {
            _pending.Push(Step.ForValue(elements[index]));
        }
    }

    // The runtime type's own fields first, then each base type's, each group in metadata (declaration)
    // order; reflection order is otherwise unspecified, and two processes must walk the same order.
    private static IReadOnlyList<FieldInfo> FieldsOf(Type type) =>
        FieldsByType.GetOrAdd(type, static current => FieldsDeclaredBy(current));

    private static List<FieldInfo> FieldsDeclaredBy(Type type)
    {
        var fields = new List<FieldInfo>();

        for (var current = type; current is not null && current != typeof(object); current = current.BaseType)
        {
            fields.AddRange(current.GetFields(InstanceFields).OrderBy(field => field.MetadataToken));
        }

        return fields;
    }

    private static string PrimitiveText(object value) => value switch
    {
        bool flag => flag ? "true" : "false",
        char character => ((int)character).ToString(CultureInfo.InvariantCulture),
        float single => single.ToString("R", CultureInfo.InvariantCulture),
        double number => number.ToString("R", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    private static string MethodText(MethodInfo method) =>
        $"{method.DeclaringType?.FullName ?? string.Empty}::{method.Name}({string.Join(",", method.GetParameters().Select(parameter => parameter.ParameterType.FullName))})";

    // A value to visit or a token to hash. A null Token marks a value; a value step's own Value may
    // itself be null, which the token marker distinguishes.
    private readonly struct Step
    {
        private Step(object? value, string? token)
        {
            Value = value;
            Token = token;
        }

        public object? Value { get; }

        public string? Token { get; }

        public static Step ForValue(object? value) => new(value, token: null);

        public static Step ForToken(string token) => new(value: null, token: token);
    }
}
