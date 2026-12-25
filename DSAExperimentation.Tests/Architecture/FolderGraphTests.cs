using static DSAExperimentation.Tests.Architecture.FolderGraph;

namespace DSAExperimentation.Tests.Architecture;

// What FolderGraph reads as a folder's reads, stated as cases. The layering test builds the graph it
// checks for cycles from these.
public sealed partial class FolderGraphTests
{
    // A path resolves to the deepest folder it reaches, not the first: Products holding a file of
    // its own does not make a search's name Products'.
    [Fact]
    public void DeepestFolderOf_FindsTheDeepestFolderThePathReaches()
        => Assert.Equal(
            "Products/Sequences/Searching",
            DeepestFolderOf("Products/Sequences/Searching/BinarySearch/LowerBound", new HashSet<string> { "Products", "Products/Sequences/Searching", "Transformations/Sorting" }));

    [Fact]
    public void DeepestFolderOf_IsNullForAPathThatReachesNoFolder()
        => Assert.Null(DeepestFolderOf("Domain/Games", new HashSet<string> { "Domain/Games/Life" }));

    [Fact]
    public void EnclosingFolders_RunOutwardToTheTierFolder()
        => Assert.Equal(["Domain/Games", "Domain"], EnclosingFolders("Domain/Games/Life"));

    // A folder reads what its names reach and each enclosing folder that holds a file, never
    // itself, and each once.
    [Fact]
    public void ReadsFrom_AddsTheEnclosingFoldersAndDropsTheFolderItself()
        => Assert.Equal(
            [new("Domain/Games/Life", "Relations/Maps"), new("Domain/Games/Life", "Domain")],
            ReadsFrom(
                "Domain/Games/Life",
                ["Relations/Maps/GridGraph", "Relations/Maps/GridGraph/Neighbors", "Domain/Games/Life/ConwayLife"],
                new HashSet<string> { "Relations/Maps", "Domain/Games/Life", "Domain" }));
}
