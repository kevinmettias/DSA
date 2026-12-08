using DSAExperimentation.Domain.Games.Go;

namespace DSAExperimentation.Tests.Domain.Games.Go;

// The board's groups, liberties, captures and territory are walks of the graph library over each
// color's grid; on random boards of every small side and density they answer what a plain flood fill
// over rows and columns answers: each stone's group (its own point first), its liberties, the board
// with each color's dead groups removed (the same board when none died), and the area score.
public sealed class GoBoardWalkTests
{
    private const int Boards = 300;
    private const int LargestSide = 7;
    private const int Seed = 2026;

    [Fact]
    public void EveryQuery_OnRandomBoards_AnswersAsAPlainFloodFill()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Boards; trial++)
        {
            var side = random.Next(1, LargestSide + 1);
            var points = RandomPoints(random, side);
            var board = BoardOf(side, points);

            for (var point = 0; point < points.Length; point++)
            {
                if (points[point] == GoStone.Empty)
                {
                    continue;
                }

                var group = board.GroupOf(point);
                Assert.Equal(point, group[0]);
                Assert.Equal(Reference.Group(side, points, point).Order(), group.Order());
                Assert.Equal(Reference.Liberties(side, points, point), board.LibertiesOf(point));
            }

            foreach (var color in (GoStone[])[GoStone.Black, GoStone.White])
            {
                var expected = Reference.WithoutDeadGroups(side, points, color);
                var cleared = board.WithoutDeadGroups(color);

                Assert.Equal(BoardOf(side, expected), cleared);
                Assert.Equal(expected.AsSpan().SequenceEqual(points), ReferenceEquals(board, cleared));
            }

            Assert.Equal(Reference.AreaScore(side, points), board.AreaScore());
        }
    }

    // Each point empty, Black or White, the density of stones itself random so sparse and crowded
    // boards (and dead groups) both occur.
    private static GoStone[] RandomPoints(Random random, int side)
    {
        var emptyShare = random.NextDouble();

        return [.. Enumerable.Range(0, side * side)
            .Select(_ => random.NextDouble() < emptyShare ? GoStone.Empty : random.Next(2) == 0 ? GoStone.Black : GoStone.White)];
    }

    private static GoBoard BoardOf(int side, GoStone[] points)
    {
        var board = new GoBoard(side);

        for (var point = 0; point < points.Length; point++)
        {
            if (points[point] != GoStone.Empty)
            {
                board = board.With(point, points[point]);
            }
        }

        return board;
    }

    // The flood fills written out over rows and columns, as the board once had them.
    private static class Reference
    {
        public static IEnumerable<int> Neighbors(int side, int point)
        {
            var (row, col) = (point / side, point % side);

            if (row > 0)
            {
                yield return point - side;
            }

            if (row < side - 1)
            {
                yield return point + side;
            }

            if (col > 0)
            {
                yield return point - 1;
            }

            if (col < side - 1)
            {
                yield return point + 1;
            }
        }

        public static HashSet<int> Region(int side, GoStone[] points, int start)
        {
            var region = new HashSet<int> { start };
            var queue = new Queue<int>([start]);

            while (queue.TryDequeue(out var point))
            {
                foreach (var neighbor in Neighbors(side, point))
                {
                    if (points[neighbor] == points[start] && region.Add(neighbor))
                    {
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return region;
        }

        public static HashSet<int> Group(int side, GoStone[] points, int point) => Region(side, points, point);

        public static int Liberties(int side, GoStone[] points, int point) =>
            Group(side, points, point).SelectMany(stone => Neighbors(side, stone)).Where(n => points[n] == GoStone.Empty).Distinct().Count();

        public static GoStone[] WithoutDeadGroups(int side, GoStone[] points, GoStone color)
        {
            var result = (GoStone[])points.Clone();

            for (var point = 0; point < points.Length; point++)
            {
                if (points[point] == color && Liberties(side, points, point) == 0)
                {
                    result[point] = GoStone.Empty;
                }
            }

            return result;
        }

        public static (int Black, int White) AreaScore(int side, GoStone[] points)
        {
            var black = points.Count(point => point == GoStone.Black);
            var white = points.Count(point => point == GoStone.White);
            var counted = new HashSet<int>();

            for (var point = 0; point < points.Length; point++)
            {
                if (points[point] != GoStone.Empty || counted.Contains(point))
                {
                    continue;
                }

                var region = Region(side, points, point);
                counted.UnionWith(region);
                var borders = region.SelectMany(p => Neighbors(side, p)).Select(n => points[n]).Where(s => s != GoStone.Empty).Distinct().ToList();

                if (borders.Count == 1)
                {
                    black += borders[0] == GoStone.Black ? region.Count : 0;
                    white += borders[0] == GoStone.White ? region.Count : 0;
                }
            }

            return (black, white);
        }
    }
}
