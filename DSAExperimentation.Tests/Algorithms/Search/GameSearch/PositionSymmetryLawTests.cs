using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;
using DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The symmetry witnesses' laws over five boards (program S, R7): free placement on two squares, eight symmetries each,
// and on a rectangle, four; gravity on a square and a rectangle, the mirror alone. Each law is a theory over the boards:
// a group action, one canonical position per orbit reached by the symmetry it names, move equivariance against the game,
// and the game's own invariance. Equivariance is tested apart from any value because the search uses a remembered move
// only to order moves: a wrong move map would change no value.
public sealed partial class PositionSymmetryLawTests
{
    private const int SquareGroup = 8;
    private const int RectangleGroup = 4;
    private const int MirrorGroup = 2;

    private static readonly Dictionary<string, ISymmetryLaws> Boards = new()
    {
        ["tic-tac-toe"] = new SymmetryLaws<BoardSymmetries<TicTacToeBoard>, FreePlacement, TicTacToeBoard>(SquareGroup),
        ["4x4, three in a row"] = new SymmetryLaws<BoardSymmetries<FourByFourBoard>, FreePlacement, FourByFourBoard>(SquareGroup),
        ["5x4, four in a row"] = new SymmetryLaws<BoardSymmetries<FiveByFourBoard>, FreePlacement, FiveByFourBoard>(RectangleGroup),
        ["4x4 under gravity"] = new SymmetryLaws<GravityMirror<FourByFourBoard>, Gravity<FourByFourBoard>, FourByFourBoard>(MirrorGroup),
        ["5x4 under gravity"] = new SymmetryLaws<GravityMirror<FiveByFourBoard>, Gravity<FiveByFourBoard>, FiveByFourBoard>(MirrorGroup),
    };

    public static TheoryData<string> BoardNames { get; } = [.. Boards.Keys];

    [Theory]
    [MemberData(nameof(BoardNames))]
    public void Order_IsTheBoardsGroupSize(string board) => Assert.Empty(Boards[board].Violations(SymmetryLaw.Order));

    [Theory]
    [MemberData(nameof(BoardNames))]
    public void Inverse_UndoesEachSymmetry_AndTheIdentityLeavesEveryPosition(string board) =>
        Assert.Empty(Boards[board].Violations(SymmetryLaw.Group));

    [Theory]
    [MemberData(nameof(BoardNames))]
    public void Canonicalize_GivesOnePositionPerOrbit(string board) => Assert.Empty(Boards[board].Violations(SymmetryLaw.Canonical));

    [Theory]
    [MemberData(nameof(BoardNames))]
    public void MapMove_CommutesWithTheGamesMoves(string board) => Assert.Empty(Boards[board].Violations(SymmetryLaw.Equivariance));

    [Theory]
    [MemberData(nameof(BoardNames))]
    public void Apply_KeepsTheGamesMoveCountAndOutcome(string board) => Assert.Empty(Boards[board].Violations(SymmetryLaw.Invariance));
}
