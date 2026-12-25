using static DSAExperimentation.Tests.Architecture.FolderCycles;

namespace DSAExperimentation.Tests.Architecture;

// What FolderCycles reads as a cycle across families, stated as cases. The layering test passes the
// families only when this finds none in the framework project.
public sealed partial class FolderCyclesTests
{
    [Fact]
    public void AcrossFamilies_IgnoresACycleInsideOneFamily()
        => Assert.Empty(AcrossFamilies(
        [
            new("Relations/Graphs/Walking", "Relations/Graphs/Reducing"),
            new("Relations/Graphs/Reducing", "Relations/Graphs/Walking"),
        ]));

    [Fact]
    public void AcrossFamilies_IgnoresReadsAcrossFamiliesThatNeverComeBack()
        => Assert.Empty(AcrossFamilies(
        [
            new("Domain/Games/Life", "Relations/Maps"),
            new("Products/Sequences/Searching", "Relations/Maps"),
            new("Relations/Maps", "Domain/Mathematics/Geometry"),
        ]));

    [Fact]
    public void AcrossFamilies_FindsTwoFoldersReadingEachOtherAcrossFamilies()
        => Assert.Contains(
            "Domain/Games/Life -> Relations/Maps -> Domain/Games/Life",
            AcrossFamilies(
            [
                new("Domain/Games/Life", "Relations/Maps"),
                new("Relations/Maps", "Domain/Games/Life"),
            ]));

    // The read a structure is free to make since Program Y, closing a cycle: the cycle check is
    // what the withdrawn matrix leaves behind, so this is the case it has to catch.
    [Fact]
    public void AcrossFamilies_FindsACycleThroughTheReadAStructureIsNowFreeToMake()
        => Assert.Contains(
            "Relations/Orders/Intervals -> Products/Sequences/Searching -> Relations/Orders/Intervals",
            AcrossFamilies(
            [
                new("Relations/Orders/Intervals", "Products/Sequences/Searching"),
                new("Products/Sequences/Searching", "Relations/Orders/Intervals"),
            ]));

    // An algorithm may use a mechanism, and the mechanism may then not be built from that algorithm.
    [Fact]
    public void AcrossFamilies_FindsACycleThroughAMechanism()
        => Assert.Contains(
            "Relations/Graphs/Reducing -> Mechanisms/Scheduling -> Relations/Graphs/Reducing",
            AcrossFamilies(
            [
                new("Relations/Graphs/Reducing", "Mechanisms/Scheduling"),
                new("Mechanisms/Scheduling", "Relations/Graphs/Reducing"),
            ]));

    // The way back runs through a second folder of the read family, so no single pair of folders
    // reads each other.
    [Fact]
    public void AcrossFamilies_FindsACycleThatReturnsThroughAnotherFolder()
        => Assert.Equal(
            ["Domain/Games/Life -> Relations/Maps -> Relations/Graphs/Grids -> Domain/Games/Life"],
            AcrossFamilies(
            [
                new("Domain/Games/Life", "Relations/Maps"),
                new("Relations/Maps", "Relations/Graphs/Grids"),
                new("Relations/Graphs/Grids", "Domain/Games/Life"),
            ]).Where(cycle => cycle.StartsWith("Domain/", StringComparison.Ordinal)));
}
