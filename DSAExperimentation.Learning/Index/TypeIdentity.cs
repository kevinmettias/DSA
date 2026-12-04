namespace DSAExperimentation.Learning.Index;

// A type's index identity (ARCHITECTURE 21.4): its full name, which is what a library type, a Domain
// model and a question end name. A type whose full name is absent is a generic parameter or an open
// shape the index never lists, so asking for its identity is a defect rather than a value to skip.
internal static class TypeIdentity
{
    internal static string Of(Type type) =>
        type.FullName ?? throw new InvalidOperationException($"{type} has no full name to name it by.");
}
