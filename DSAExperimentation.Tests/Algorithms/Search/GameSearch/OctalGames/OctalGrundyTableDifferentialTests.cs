using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.OctalGames;
using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames;

// The table against the definition: SpragueGrundy's mex over whole positions, built move by move from
// the code's digits, must equal the nim-sum of the table's heap numbers for every small position of
// every code. That checks the single-heap numbers, the splits and the Sprague-Grundy sum at once, for
// each digit shape (OctalCodes).
public sealed partial class OctalGrundyTableDifferentialTests
{
    private const int MostHeaps = 3;
    private const int LargestHeapInSums = 5;
    private const int LargestSingleHeap = 10;

    [Fact]
    public void NumberOf_Nim_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<Nim>();

    [Fact]
    public void NumberOf_Kayles_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<Kayles>();

    [Fact]
    public void NumberOf_DawsonsKayles_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<DawsonsKayles>();

    [Fact]
    public void NumberOf_TakeUpToThree_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<TakeUpToThree>();

    [Fact]
    public void NumberOf_DawsonsChess_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<DawsonsChess>();

    [Fact]
    public void NumberOf_SplitOnly_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<SplitOnly>();

    [Fact]
    public void NumberOf_NeverEmpty_AgreesWithSpragueGrundyOverWholePositions() => AssertAgrees<NeverEmpty>();

    private static void AssertAgrees<TCode>()
        where TCode : struct, IOctalCode
    {
        var table = new OctalGrundyTable<TCode>(LargestSingleHeap);
        var game = new OctalPosition<TCode>(misere: false);
        var singles = Enumerable.Range(0, LargestSingleHeap + 1).Select(heap => new[] { heap });

        foreach (var heaps in singles.Concat(HeapPositions.UpTo(MostHeaps, LargestHeapInSums)))
        {
            var expected = SpragueGrundy.Number(game, OctalPosition<TCode>.Pack(heaps));

            Assert.Equal(expected, table.NumberOf(heaps));
        }
    }
}
