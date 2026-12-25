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
            new("Algorithms/Graphs/Walking", "Algorithms/Graphs/Reducing"),
            new("Algorithms/Graphs/Reducing", "Algorithms/Graphs/Walking"),
        ]));

    [Fact]
    public void AcrossFamilies_IgnoresReadsAcrossFamiliesThatNeverComeBack()
        => Assert.Empty(AcrossFamilies(
        [
            new("Domain/Games/Life", "DataStructures/Graph"),
            new("Algorithms/Sequences/Searching", "DataStructures/Graph"),
            new("DataStructures/Graph", "Domain/Mathematics/Geometry"),
        ]));

    [Fact]
    public void AcrossFamilies_FindsTwoFoldersReadingEachOtherAcrossFamilies()
        => Assert.Contains(
            "Domain/Games/Life -> DataStructures/Graph -> Domain/Games/Life",
            AcrossFamilies(
            [
                new("Domain/Games/Life", "DataStructures/Graph"),
                new("DataStructures/Graph", "Domain/Games/Life"),
            ]));

    // The read a structure is free to make since Program Y, closing a cycle: the cycle check is
    // what the withdrawn matrix leaves behind, so this is the case it has to catch.
    [Fact]
    public void AcrossFamilies_FindsACycleThroughTheReadAStructureIsNowFreeToMake()
        => Assert.Contains(
            "DataStructures/Associative/Intervals -> Algorithms/Sequences/Searching -> DataStructures/Associative/Intervals",
            AcrossFamilies(
            [
                new("DataStructures/Associative/Intervals", "Algorithms/Sequences/Searching"),
                new("Algorithms/Sequences/Searching", "DataStructures/Associative/Intervals"),
            ]));

    // An algorithm may use a mechanism, and the mechanism may then not be built from that algorithm.
    [Fact]
    public void AcrossFamilies_FindsACycleThroughAMechanism()
        => Assert.Contains(
            "Algorithms/Graphs/Reducing -> Mechanisms/Scheduling -> Algorithms/Graphs/Reducing",
            AcrossFamilies(
            [
                new("Algorithms/Graphs/Reducing", "Mechanisms/Scheduling"),
                new("Mechanisms/Scheduling", "Algorithms/Graphs/Reducing"),
            ]));

    // The way back runs through a second folder of the read family, so no single pair of folders
    // reads each other.
    [Fact]
    public void AcrossFamilies_FindsACycleThatReturnsThroughAnotherFolder()
        => Assert.Equal(
            ["Domain/Games/Life -> DataStructures/Graph -> DataStructures/Graphs/Grids -> Domain/Games/Life"],
            AcrossFamilies(
            [
                new("Domain/Games/Life", "DataStructures/Graph"),
                new("DataStructures/Graph", "DataStructures/Graphs/Grids"),
                new("DataStructures/Graphs/Grids", "Domain/Games/Life"),
            ]).Where(cycle => cycle.StartsWith("Domain/", StringComparison.Ordinal)));
}
