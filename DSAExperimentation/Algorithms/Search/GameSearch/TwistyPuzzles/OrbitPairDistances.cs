namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// The distance table of two colorings taken together, by breadth-first search over the pairs from the
// solved one: a pattern database (Culberson and Schaeffer, 1998). A solution must bring both colorings
// home at once, so the distance is a bound for the whole puzzle, and a better one than either alone. The
// moves must hold each one's inverse, so that a pair is as far from solved as solved is from it.
/// <summary>How many moves bring a pair of colorings home, for every pair.</summary>
internal sealed class OrbitPairDistances
{
    // More than any distance: no sequence of moves makes the pair.
    public const int Unreached = byte.MaxValue;

    private readonly byte[] _distances;
    private readonly int _secondCount;

    public OrbitPairDistances(ColoringOrbit first, ColoringOrbit second)
    {
        _secondCount = second.Count;
        _distances = new byte[first.Count * second.Count];
        Array.Fill(_distances, (byte)Unreached);
        _distances[0] = 0;
        var ring = new List<int> { 0 };

        for (byte distance = 1; ring.Count > 0; distance++)
        {
            var nextRing = new List<int>();

            foreach (var pair in ring)
            {
                var (one, other) = Math.DivRem(pair, _secondCount);

                for (var move = 0; move < first.MoveCount; move++)
                {
                    var next = (first.Next(one, move) * _secondCount) + second.Next(other, move);

                    if (_distances[next] == Unreached)
                    {
                        _distances[next] = distance;
                        nextRing.Add(next);
                    }
                }
            }

            ring = nextRing;
        }
    }

    public int Of(int first, int second) => _distances[(first * _secondCount) + second];
}
