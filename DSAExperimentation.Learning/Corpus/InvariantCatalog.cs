namespace DSAExperimentation.Learning.Corpus;

// The math problem corpus: known finite objects with their invariants, as public databases give them. It
// is what the LeetCode catalog (ARCHITECTURE 17.12) is for the solutions. The files are written only by
// the `sync-corpus` command and read only here, never from the network, and InvariantCatalogTests
// computes the values again with the library's engines.
internal static class InvariantCatalog
{
    internal const string IsogenyClassesFile = "IsogenyClasses.json";
    internal const string GroupCharactersFile = "GroupCharacters.json";
    internal const string SurfacesFile = "TriangulatedSurfaces.json";

    // The elliptic curves over the smallest finite fields, a record for each number of points.
    internal static InvariantSnapshot<IsogenyClass> IsogenyClasses => Curves.Value;

    // The character tables of a few cyclic and symmetric groups.
    internal static InvariantSnapshot<GroupCharacter> GroupCharacters => Characters.Value;

    // The surfaces with up to 15 vertices whose symmetries take every vertex to every other.
    internal static InvariantSnapshot<TriangulatedSurface> Surfaces => Triangulations.Value;

    private static readonly Lazy<InvariantSnapshot<IsogenyClass>> Curves = Snapshot<IsogenyClass>(IsogenyClassesFile);
    private static readonly Lazy<InvariantSnapshot<GroupCharacter>> Characters = Snapshot<GroupCharacter>(GroupCharactersFile);
    private static readonly Lazy<InvariantSnapshot<TriangulatedSurface>> Triangulations = Snapshot<TriangulatedSurface>(SurfacesFile);

    private static Lazy<InvariantSnapshot<TRecord>> Snapshot<TRecord>(string fileName) =>
        new(() => SnapshotFile.Read<TRecord>(Repository.Root(), fileName));
}
