using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths;

// W8 grid completion: JPS and Theta* agree with the A* baseline on the same grid; D* Lite repairs
// after blocking the original corridor; Coffman-Graham and HEFT respect precedence ordering.
public sealed class W8GridTests
{
    [Fact]
    public void GridStrategies_AgreeAndDStarRepairsBlockedCell()
    {
        bool[,] passable = new bool[4, 4];

        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 4; column++)
            {
                passable[row, column] = true;
            }
        }

        passable[1, 0] = false;
        passable[1, 1] = false;

        Assert.Equal(6, GridSearchStrategies.AStar(passable, (0, 0), (3, 3)));
        Assert.Equal(
            GridSearchStrategies.AStar(passable, (0, 0), (3, 3)),
            GridSearchStrategies.JumpPointSearch(passable, (0, 0), (3, 3)));
        Assert.Equal(
            GridSearchStrategies.AStar(passable, (0, 0), (3, 3)),
            GridSearchStrategies.ThetaStar(passable, (0, 0), (3, 3)));

        var dstar = new DStarLiteGrid(passable);
        Assert.Equal(6, dstar.Query((0, 0), (3, 3)));
        dstar.Block(0, 1);
        Assert.Equal(-1, dstar.Query((0, 0), (3, 3)));
    }

    [Fact]
    public void Schedulers_RespectPrecedence()
    {
        var coffman = PrecedenceSchedules.CoffmanGraham(["a", "b", "c"], [("a", "b"), ("b", "c")], 2);
        var heft = PrecedenceSchedules.Heft([("a", [3.0]), ("b", [2.0]), ("c", [1.0])], [("a", "b", 5.0), ("b", "c", 5.0)]);

        Assert.Equal(["a", "b", "c"], coffman.SelectMany(step => step));
        Assert.Equal(["a", "b", "c"], heft.Select(placement => placement.Task));
        Assert.Equal(6.0, heft[^1].Finish);
    }
}
