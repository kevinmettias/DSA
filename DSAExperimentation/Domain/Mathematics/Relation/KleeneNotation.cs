namespace DSAExperimentation.Domain.Mathematics.Relation;

// Kleene writes ordinals as numbers: 1 for zero, 2^a for the successor of a, and 3 · 5^e for the limit of the notations
// that program e gives for 0, 1, 2, ..., each of which must be below the next. The ordinals with such a notation are the
// recursive ones. The numbers themselves soon are towers of powers, so here a notation is the tree that the number
// encodes, and a program is a function with an index that names it.
//
// The order a <_O b says that a is met on the way down from b. It is not a comparison of ordinals: ω has a notation for
// every program that climbs to it, and none of these is below another or below the other's successor. That a is below b
// can be found out by searching, and that b is no notation at all may show at some place of a sequence, but nothing ever
// confirms that a notation is right. So both searches take a bound.
/// <summary>A notation for a recursive ordinal in the sense of Kleene.</summary>
public abstract class KleeneNotation
{
    /// <summary>The notation 1, for zero.</summary>
    public static KleeneNotation Zero { get; } = new ZeroNotation();

    /// <summary>The notation 2^a, for the successor.</summary>
    /// <returns>The notation of the next ordinal.</returns>
    public KleeneNotation Successor() => new SuccessorNotation(this);

    /// <summary>The notation 3 · 5^e, for a limit.</summary>
    /// <param name="index">The index e. Two limits are one notation when their indices are equal.</param>
    /// <param name="program">The notations that climb to the limit, each below the next.</param>
    /// <returns>The notation of the least ordinal above all of them.</returns>
    public static KleeneNotation Limit(string index, Func<int, KleeneNotation> program)
    {
        ArgumentNullException.ThrowIfNull(index);
        ArgumentNullException.ThrowIfNull(program);
        return new LimitNotation(index, program);
    }

    // The notations of the smaller ordinals that this gives out all lie on one path up to ε₀.
    /// <summary>The notation of an ordinal below ε₀ whose limits are reached by the fundamental sequences.</summary>
    /// <param name="ordinal">The ordinal.</param>
    /// <returns>Its notation.</returns>
    public static KleeneNotation Of(OrdinalCnF ordinal)
    {
        ArgumentNullException.ThrowIfNull(ordinal);
        if (ordinal.IsLimit)
        {
            return Limit(ordinal.ToString(), place => Of(ordinal.FundamentalSequence(place)));
        }

        // The finite part comes last in the normal form.
        var successors = ordinal.IsZero ? 0 : ordinal.Terms[^1].Coefficient;
        var limit = ordinal.Terms.SkipLast(1).Aggregate(OrdinalCnF.Zero, (sum, term) => OrdinalCnF.Add(
            sum, OrdinalCnF.Multiply(OrdinalCnF.OmegaPower(term.Exponent), OrdinalCnF.Finite(term.Coefficient))));
        return Enumerable.Range(0, successors).Aggregate(limit.IsZero ? Zero : Of(limit), (notation, _) => notation.Successor());
    }

    /// <summary>The sum a + b, by recursion on the second notation.</summary>
    /// <param name="left">The first ordinal.</param>
    /// <param name="right">The second.</param>
    /// <returns>A notation of the sum. The first notation is below it unless the second is zero.</returns>
    public static KleeneNotation Add(KleeneNotation left, KleeneNotation right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return right switch
        {
            SuccessorNotation(var before) => Add(left, before).Successor(),
            LimitNotation(var index, var program) => Limit($"({left}) + ({index})", place => Add(left, program(place))),
            _ => left,
        };
    }

    /// <summary>Whether another notation is found on the way down from this one.</summary>
    /// <param name="lower">The notation to look for.</param>
    /// <param name="places">How many places of each sequence are looked at.</param>
    /// <returns>True when it is below. False says only that the search did not find it.</returns>
    public bool HasBelow(KleeneNotation lower, int places)
    {
        ArgumentNullException.ThrowIfNull(lower);
        ArgumentOutOfRangeException.ThrowIfNegative(places);
        var (seen, waiting) = (new HashSet<string>(StringComparer.Ordinal), new Stack<KleeneNotation>());
        waiting.Push(this);
        while (waiting.TryPop(out var notation))
        {
            foreach (var next in notation.Down(places))
            {
                if (next.ToString() == lower.ToString())
                {
                    return true;
                }

                if (seen.Add(next.ToString()))
                {
                    waiting.Push(next);
                }
            }
        }

        return false;
    }

    /// <summary>A limit on the way down whose sequence was not seen to climb, if there is one.</summary>
    /// <param name="places">How many places of each sequence are looked at.</param>
    /// <returns>
    /// The limit and the first place whose notation was not found below the next one, or null when all of them were.
    /// </returns>
    public (KleeneNotation Limit, int Place)? Fault(int places)
    {
        var (seen, waiting) = (new HashSet<string>(StringComparer.Ordinal), new Stack<KleeneNotation>());
        waiting.Push(this);
        while (waiting.TryPop(out var notation))
        {
            KleeneNotation[] next = [.. notation.Down(places)];
            for (var place = 0; notation is LimitNotation && place + 1 < places; place++)
            {
                if (!next[place + 1].HasBelow(next[place], places))
                {
                    return (notation, place);
                }
            }

            foreach (var one in next.Where(one => seen.Add(one.ToString())))
            {
                waiting.Push(one);
            }
        }

        return null;
    }

    /// <summary>The text of the notation, by which two of them are the same or not.</summary>
    /// <returns>The number that the notation stands for, with the index of a program in its place.</returns>
    public abstract override string ToString();

    // One step down: from a successor to what came before it, and from a limit to the places of its sequence.
    private protected abstract IEnumerable<KleeneNotation> Down(int places);

    private sealed class ZeroNotation : KleeneNotation
    {
        public override string ToString() => "1";

        private protected override IEnumerable<KleeneNotation> Down(int places) => [];
    }

    private sealed class SuccessorNotation(KleeneNotation before) : KleeneNotation
    {
        public void Deconstruct(out KleeneNotation notation) => notation = before;

        public override string ToString() => $"2^({before})";

        private protected override IEnumerable<KleeneNotation> Down(int places) => [before];
    }

    private sealed class LimitNotation(string index, Func<int, KleeneNotation> program) : KleeneNotation
    {
        public void Deconstruct(out string name, out Func<int, KleeneNotation> sequence) => (name, sequence) = (index, program);

        public override string ToString() => $"3·5^[{index}]";

        private protected override IEnumerable<KleeneNotation> Down(int places) => Enumerable.Range(0, places).Select(program);
    }
}
