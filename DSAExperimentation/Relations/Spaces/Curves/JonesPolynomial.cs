using System.Collections.Immutable;
using System.Numerics;

using DSAExperimentation.Operations.Modules.Free;
using Laurent = DSAExperimentation.Operations.Modules.Free.GroupAlgebra<int, System.Numerics.BigInteger,
    DSAExperimentation.Operations.Monoids.Groups.Addition<int>,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<System.Numerics.BigInteger>>;
using LaurentTerms = DSAExperimentation.Operations.Modules.Free.FreeModule<int, System.Numerics.BigInteger,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<System.Numerics.BigInteger>>;

namespace DSAExperimentation.Relations.Spaces.Curves;

// Kauffman's way to the Jones polynomial V(t) of a link. A crossing can be opened in two ways, which join its four strands
// into two pairs. Whoever comes to it on the lower strand, from either side, has a part of the drawing at the left and one
// at the right. One way of opening makes the two left parts one, the other the two right parts. Opening all crossings leaves
// loops. With s = √t, opening to the left counts 1 and to the right s, and each loop beyond the first counts −s − 1/s. The
// sum over all ways to open the crossings, times (−1)^w s^((3w − n)/2) for n crossings whose signs add up to w, does not
// depend on the drawing.
//
// The crossings are opened one after another. What has been opened so far matters only through the pairs of loose ends that
// it joins, so equal pairings are added up, and the work grows with the width of the drawing and not with 2ⁿ.
//
// A mirror turns V(t) into V(1/t). A link whose polynomial is changed by that is not its own mirror image. The converse
// fails: the knot 9₄₂ differs from its mirror image, but its polynomial does not show it.
/// <summary>The Jones polynomial of closed curves in space.</summary>
public static class JonesPolynomial
{
    private static readonly FormalSum<int, BigInteger> Loop = LaurentTerms.Sum((-1, 1), (-1, -1));

    /// <summary>The Jones polynomial.</summary>
    /// <param name="link">The curves, all closed. Their directions matter when there are several.</param>
    /// <returns>The polynomial in the square root of t, so the exponent 2k belongs to the k-th power of t.</returns>
    public static FormalSum<int, BigInteger> Of(SpaceCurves link)
    {
        ArgumentNullException.ThrowIfNull(link);
        if (link.Count == 0 || Enumerable.Range(0, link.Count).Any(curve => !link.IsClosed(curve)))
        {
            throw new ArgumentException("A link has one closed curve or more, and no open ones.", nameof(link));
        }

        var strands = Strands(link);
        var untouched = link.Count - link.Crossings.SelectMany(crossing => new[] { crossing.Over.Curve, crossing.Under.Curve }).Distinct().Count();
        var loops = Enumerable.Repeat(Loop, strands.Count > 0 ? untouched : untouched - 1);
        var writhe = strands.Sum(strand => strand.Sign);
        var shift = LaurentTerms.Sum((int.IsEvenInteger(writhe) ? 1 : -1, ((3 * writhe) - strands.Count) / 2));
        return loops.Append(shift).Aggregate(Opened(strands), Laurent.Multiply);
    }

    /// <summary>Whether the polynomial shows that a link cannot be moved in space onto its mirror image.</summary>
    /// <param name="link">The curves, all closed.</param>
    /// <param name="areDirected">Whether the curves have a direction that the move must keep.</param>
    /// <returns>True when it does; false when the polynomial does not decide it.</returns>
    public static bool ShowsChirality(SpaceCurves link, bool areDirected)
    {
        var mirrored = Laurent.Antipode(Of(link));
        var choices = areDirected ? 1 : 1 << (link.Count - 1);
        return Enumerable.Range(0, choices).All(choice => !Of(link.Reversed(curve => (choice >> curve & 1) != 0)).Equals(mirrored));
    }

    // Numbers the arcs between crossings along each curve, and says for each crossing which arcs come in and go out. One arc
    // is cut open, with −1 as its other end, so that the loop through it is never closed and never counted.
    private static List<Strand> Strands(SpaceCurves link)
    {
        var arcs = new Dictionary<CurvePlace, (int In, int Out)>();
        foreach (var curve in link.Crossings.SelectMany(crossing => new[] { crossing.Over, crossing.Under }).GroupBy(place => place.Curve))
        {
            var (first, places) = (arcs.Count, curve.OrderBy(place => place.Piece).ThenBy(place => place.Along).ToArray());
            for (var i = 0; i < places.Length; i++)
            {
                arcs[places[i]] = (first + i, i + 1 < places.Length ? first + i + 1 : first == 0 ? -1 : first);
            }
        }

        return [.. link.Crossings.Select(crossing => new Strand(arcs[crossing.Under], arcs[crossing.Over], crossing.Sign))];
    }

    private static FormalSum<int, BigInteger> Opened(List<Strand> strands)
    {
        var states = new Dictionary<string, State> { [string.Empty] = new(ImmutableSortedDictionary<int, int>.Empty, Laurent.One) };
        var left = strands.ToList();
        while (left.Count > 0)
        {
            var loose = states.Values.First().Joined;
            var next = left.MaxBy(strand => strand.Arcs.Count(loose.ContainsKey));
            left.Remove(next);
            states = states.Values.SelectMany(state => new[] { state.With(next.Left), state.With(next.Right) with { Shift = 1 } })
                .GroupBy(state => string.Join(' ', state.Joined.Values))
                .ToDictionary(same => same.Key, same => new State(same.First().Joined, same.Select(state => state.Shifted).Aggregate(Laurent.Combine)));
        }

        return states.Values.Select(state => state.Sum).Aggregate(Laurent.Combine);
    }

    // At a crossing of sign 1 the opening to the left is the one that keeps the directions of the strands.
    private readonly record struct Strand((int In, int Out) Under, (int In, int Out) Over, int Sign)
    {
        public int[] Arcs => [Under.In, Under.Out, Over.In, Over.Out];

        public ((int, int) First, (int, int) Second) Left => Sign > 0 ? Along : Against;

        public ((int, int) First, (int, int) Second) Right => Sign > 0 ? Against : Along;

        private ((int, int), (int, int)) Along => ((Under.In, Over.Out), (Over.In, Under.Out));

        private ((int, int), (int, int)) Against => ((Under.In, Over.In), (Under.Out, Over.Out));
    }

    // The loose ends, each with the end that it is joined to, and the sum over all ways that lead to this pairing.
    private readonly record struct State(ImmutableSortedDictionary<int, int> Joined, FormalSum<int, BigInteger> Sum)
    {
        public int Shift { get; init; }

        public FormalSum<int, BigInteger> Shifted => Laurent.Multiply(Sum, LaurentTerms.Sum((BigInteger.One, Shift)));

        public State With(((int, int) First, (int, int) Second) pairs) => Join(pairs.First).Join(pairs.Second);

        private State Join((int First, int Second) pair)
        {
            if (pair.First == pair.Second || (Joined.TryGetValue(pair.First, out var far) && far == pair.Second))
            {
                return new State(Joined.Remove(pair.First).Remove(pair.Second), Laurent.Multiply(Sum, Loop));
            }

            var (from, to) = (Joined.GetValueOrDefault(pair.First, pair.First), Joined.GetValueOrDefault(pair.Second, pair.Second));
            return this with { Joined = Joined.Remove(pair.First).Remove(pair.Second).SetItem(from, to).SetItem(to, from) };
        }
    }
}
