namespace DSAExperimentation.Tests.Domain.Mathematics.Topology.Fixtures;

/// <summary>Closed curves of straight pieces in space, as lists of corners.</summary>
internal static class SpacePolygons
{
    /// <summary>The closure of a braid: strands run upwards and are led back at the left, one around the other.</summary>
    /// <param name="strands">The number of strands.</param>
    /// <param name="word">The crossings from below. The number k lets strands k and k + 1 cross with sign 1, and −k with sign −1.</param>
    /// <returns>The curves.</returns>
    public static (int X, int Y, int Z)[][] ClosedBraid(int strands, params int[] word)
    {
        var (curves, open) = (new List<(int, int, int)[]>(), Enumerable.Range(0, strands).ToHashSet());
        while (open.Count > 0)
        {
            var (curve, start) = (new List<(int, int, int)>(), open.Min());
            for (var at = start; open.Remove(at);)
            {
                curve.Add((4 * at, 0, 0));
                for (var level = 0; level < word.Length; level++)
                {
                    var lower = Math.Abs(word[level]) - 1;
                    if (at == lower || at == lower + 1)
                    {
                        // The strand that goes to the right is the upper one at a crossing of sign 1.
                        var isRising = at == lower;
                        curve.Add(((4 * lower) + 2, (4 * level) + 2, isRising == word[level] > 0 ? 1 : -1));
                        at += isRising ? 1 : -1;
                    }

                    curve.Add((4 * at, 4 * (level + 1), 0));
                }

                var (top, away) = (4 * word.Length, 4 * (at + 1));
                curve.AddRange([(4 * at, top + away, 0), (-away, top + away, 0), (-away, -away, 0), (4 * at, -away, 0)]);
            }

            curves.Add([.. curve, curve[0]]);
        }

        return [.. curves];
    }

    /// <summary>A curve on a ring that goes around its axis and around its body at once, as a right-handed screw.</summary>
    /// <param name="aroundAxis">The number of times around the axis.</param>
    /// <param name="aroundBody">The number of times around the body, without a common divisor with the other number.</param>
    /// <returns>The curve.</returns>
    public static (int X, int Y, int Z)[] TorusKnot(int aroundAxis, int aroundBody)
    {
        var pieces = 12 * Math.Max(aroundAxis, aroundBody);
        return [.. Enumerable.Range(0, pieces + 1).Select(piece =>
        {
            var (axis, body) = (Math.Tau * aroundAxis * (piece % pieces) / pieces, Math.Tau * aroundBody * (piece % pieces) / pieces);
            var radius = 1000 + (400 * Math.Cos(body));
            return ((int)Math.Round(radius * Math.Cos(axis)), (int)Math.Round(radius * Math.Sin(axis)), (int)Math.Round(-400 * Math.Sin(body)));
        })];
    }

    /// <summary>Moves curves by a random linear map that keeps left and right apart, so that they lie in space as before.</summary>
    /// <param name="curves">The curves.</param>
    /// <param name="random">The source of the map.</param>
    /// <returns>The moved curves.</returns>
    public static (int X, int Y, int Z)[][] Moved((int X, int Y, int Z)[][] curves, Random random)
    {
        while (true)
        {
            var m = Enumerable.Range(0, 9).Select(_ => random.Next(-3, 4)).ToArray();
            var determinant = (m[0] * ((m[4] * m[8]) - (m[5] * m[7]))) - (m[1] * ((m[3] * m[8]) - (m[5] * m[6]))) + (m[2] * ((m[3] * m[7]) - (m[4] * m[6])));
            if (determinant > 0)
            {
                return [.. curves.Select(curve => curve.Select(point => (Row(0, point), Row(3, point), Row(6, point))).ToArray())];
            }

            int Row(int row, (int X, int Y, int Z) point) => (m[row] * point.X) + (m[row + 1] * point.Y) + (m[row + 2] * point.Z);
        }
    }
}
