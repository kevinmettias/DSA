namespace DSAExperimentation.Domain.Mathematics.Topology;

// A Möbius ladder is a ring of 2n points in which each point is also joined to the one across by a rung. Molecules of this
// shape have been made. With three rungs it is the graph K₃,₃, and Simon found a number that belongs to the way it lies in
// space: the sum of the signs of the crossings between edges that share no point, each with a weight of 1 or −1. When an
// edge moves past a point, the crossings with the edges at that point change together, and the weights are such that the
// changes cancel. The number is odd, since it is 1 for one ladder and changes by 2 when two edges pass through each other.
//
// A mirror negates the number, and every way to put the ladder onto itself that takes rungs to rungs keeps it, so a ladder
// with a number other than 0 cannot be moved onto its mirror image. A longer ladder has a ladder with three rungs in it for
// each choice of three. Three neighbouring rungs can be chosen in n ways, which are permuted by the ways to put the ladder
// onto itself, and the sum of their numbers is odd when n is. That is Flapan's theorem: a Möbius ladder with an odd number
// of rungs differs from its mirror image, however it lies in space. With an even number of rungs the sum may be 0.
/// <summary>A Möbius ladder in space.</summary>
public sealed class MobiusLadder
{
    /// <summary>Initializes a new instance of the <see cref="MobiusLadder"/> class.</summary>
    /// <param name="sides">The corners of each of the 2n sides, which go from point i of the ring to point i + 1.</param>
    /// <param name="rungs">The corners of each of the n rungs, which go from point i to point i + n.</param>
    /// <exception cref="ArgumentException">The curves are no Möbius ladder, or they touch.</exception>
    public MobiusLadder(
        IReadOnlyList<IReadOnlyList<(int X, int Y, int Z)>> sides, IReadOnlyList<IReadOnlyList<(int X, int Y, int Z)>> rungs)
    {
        ArgumentNullException.ThrowIfNull(sides);
        ArgumentNullException.ThrowIfNull(rungs);
        var (count, curves) = (rungs.Count, new SpaceCurves([.. sides, .. rungs]));
        if (count < 3 || sides.Count != 2 * count
            || Enumerable.Range(0, 2 * count).Any(side => curves.Ends(side).Last != curves.Ends((side + 1) % (2 * count)).First)
            || Enumerable.Range(0, count).Any(rung => curves.Ends((2 * count) + rung) != (curves.Ends(rung).First, curves.Ends(rung + count).First)))
        {
            throw new ArgumentException("A Möbius ladder has three rungs or more, across a ring of twice as many sides.", nameof(rungs));
        }

        Twist = Enumerable.Range(0, count == 3 ? 1 : count).Sum(first => curves.Crossings.Sum(crossing =>
            crossing.Sign * Weight(Edge(crossing.Over.Curve, first, count), Edge(crossing.Under.Curve, first, count))));
    }

    /// <summary>Simon's number, added up over all choices of three neighbouring rungs.</summary>
    public int Twist { get; }

    /// <summary>Whether <see cref="Twist"/> shows that the ladder cannot be moved in space onto its mirror image, rungs onto rungs.</summary>
    public bool ShowsChirality => Twist != 0;

    // The three rungs from the first on cut the ring at six corners, numbered 0 to 5. A side lies between two of them that
    // follow each other, and a rung leads across from one, unless it is none of the three.
    private static (int From, int To)? Edge(int curve, int first, int count)
    {
        var place = (curve % (2 * count) - first + (2 * count)) % (2 * count);
        var (half, along) = (place / count * 3, place % count);
        if (curve < 2 * count)
        {
            var corner = half + Math.Min(along, 2);
            return (corner, (corner + 1) % 6);
        }

        return along < 3 ? (half + along, (half + along + 3) % 6) : null;
    }

    // Every edge joins an even corner to an odd one. The weight is a product over the two kinds of corners: 1 when the second
    // edge has the next corner of the kind and −1 when it has the one before. Edges count from their even corner on.
    private static int Weight((int From, int To)? over, (int From, int To)? under)
    {
        if (over is not { } first || under is not { } second)
        {
            return 0;
        }

        var ((even, odd), (otherEven, otherOdd)) = (Sorted(first), Sorted(second));
        return even == otherEven || odd == otherOdd
            ? 0
            : Step(even, otherEven) * Step(odd, otherOdd) * Direction(first) * Direction(second);

        static (int Even, int Odd) Sorted((int From, int To) edge) => int.IsEvenInteger(edge.From) ? edge : (edge.To, edge.From);

        static int Step(int from, int to) => (to - from + 6) % 6 == 2 ? 1 : -1;

        static int Direction((int From, int To) edge) => int.IsEvenInteger(edge.From) ? 1 : -1;
    }
}
