using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;

namespace DSAExperimentation.LeetCode.Harness;

// What one input looked like when a strategy was handed it, written as text so a later reading can be
// compared with it (ARCHITECTURE 17.13). A value AnswerNotation can write is compared by its notation,
// the same text the catalog records answers in. A node-shaped input - a tree, a list, a quad tree, or an
// array or sequence holding them - is instead walked by AnswerGraphText, which writes every reachable
// node's value and the node each link reaches, numbered by the order the walk first met them: a cycle
// ends. A value that is neither - a positional record such as Rectangle, a library struct - is walked by
// its fields. CatalogInputNodes holds the same walk's nodes, whose identity the text alone does not.
internal static class CatalogInputText
{
    public static string Of(object? input) =>
        IsWrittenByNotation(input) ? NotationTextOf(input) : AnswerGraphText.Of(input);

    // Whether the input has a notation reading of its own and reaches no nodes, so its text is the whole
    // comparison.
    private static bool IsWrittenByNotation(object? input) =>
        input is not null && IsNotationReadable(input.GetType()) && !HasNodes(input.GetType());

    // The input's notation, exactly as the catalog records an answer.
    private static string NotationTextOf(object? input) => AnswerNotation.Of(input).ToJsonString();

    // Whether AnswerNotation can write every value of the type: a scalar, an array, a tuple, a sequence or
    // a nullable of one of those, which is what the notation reader reads. A record or any other struct has
    // no notation of its own, so its fields are walked instead.
    private static bool IsNotationReadable(Type type) => type switch
    {
        _ when Nullable.GetUnderlyingType(type) is { } present => IsNotationReadable(present),
        _ when IsScalar(type) => true,
        _ when type.IsArray => IsNotationReadable(type.GetElementType() ?? typeof(object)),
        _ when typeof(ITuple).IsAssignableFrom(type) => type.GetGenericArguments().All(IsNotationReadable),
        _ when type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type) => type.GetGenericArguments().All(IsNotationReadable),
        _ => false,
    };

    private static bool IsScalar(Type type) =>
        type == typeof(string) || type == typeof(bool) || type == typeof(char)
            || type == typeof(int) || type == typeof(uint) || type == typeof(long) || type == typeof(double);

    // Whether the type is one of LeetCode's node types, or an array, sequence, tuple or nullable holding one.
    private static bool HasNodes(Type? type) => type is not null && HasNodesOf(type);

    private static bool HasNodesOf(Type type) => type switch
    {
        _ when Nullable.GetUnderlyingType(type) is { } present => HasNodes(present),
        _ when IsNodeType(type) => true,
        _ when type.IsArray => HasNodes(type.GetElementType()),
        _ when typeof(ITuple).IsAssignableFrom(type) => type.GetGenericArguments().Any(HasNodes),
        _ when type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type) => type.GetGenericArguments().Any(HasNodes),
        _ => false,
    };

    private static bool IsNodeType(Type type) =>
        type == typeof(BinaryTreeNode<int>) || type == typeof(SinglyLinkedListNode<int>) || type == typeof(QuadTreeNode);
}
