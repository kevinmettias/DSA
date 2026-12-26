namespace DSAExperimentation.Learning.Library;

// One type of the library, as its declaration and its code show it. Nothing here is written by hand, so nothing here can
// say what the code does not.
internal sealed record LibraryType(Type Type)
{
    // The contracts it implements, without those that another of them already brings along.
    public required IReadOnlyList<Type> Answers { get; init; }

    // The contracts of the parts that whoever uses it supplies.
    public required IReadOnlyList<Type> Takes { get; init; }

    // The library's own types that its fields hold and its code calls.
    public required IReadOnlyList<Type> BuiltFrom { get; init; }

    // The general computations it uses with parts of its own choosing.
    public required IReadOnlyList<Substitution> Given { get; init; }

    // Whether its own code repeats something, by a loop or by a method that calls itself.
    public required bool Repeats { get; init; }

    public string Folder => LibraryMap.FolderOf(Type);
}
