using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Grids;
using DSAExperimentation.Algorithms.Scheduling;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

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
        (string Name, int ProcessingTime)[] tasks = [("a", 3), ("b", 2), ("c", 1)];
        (string Before, string After)[] precedence = [("a", "b"), ("b", "c")];
        var coffman = SchedulingAlgorithms.CoffmanGrahamSchedule(tasks, precedence);
        var heft = SchedulingAlgorithms.HeftSchedule(tasks, precedence);

        Assert.True(coffman.ToList().IndexOf("a") < coffman.ToList().IndexOf("b"));
        Assert.True(heft.ToList().IndexOf("b") < heft.ToList().IndexOf("c"));
    }
}
