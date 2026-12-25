using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;
using DSAExperimentation.Transitions.Machines.Reductions;

namespace DSAExperimentation.Transitions.Protocols;

// The interactive proof that makes IP equal to PSPACE (Shamir, 1992), in Shen's form. "And" becomes a product and "not" becomes 1 - x,
// over a large prime field, so that the statement becomes an expression whose value is 1 or 0. The verifier peels the expression from
// the outside. Under each quantifier stands a polynomial in one variable; the prover sends it, the verifier checks that it adds up to
// the value claimed so far and asks, at a random place, for the next one. Two different polynomials of low degree agree in few places,
// so a prover that has claimed a wrong value almost surely has to go on defending a wrong value, down to the clauses, which the
// verifier evaluates by itself.
//
// Each quantifier doubles the degree. Before that happens, every variable met so far is made linear again, which changes nothing at
// 0 and 1, by x·p(1) + (1 - x)·p(0). These steps are rounds of their own.
/// <summary>Proves a quantified statement to a verifier that could not decide it alone.</summary>
/// <typeparam name="TModulus">The prime. The larger it is, the less a false proof can hope for.</typeparam>
public sealed class QuantifierProtocol<TModulus>
    where TModulus : struct, IPrimeModulus
{
    private const int DegreeAfterAQuantifier = 2;

    private readonly QuantifiedClauses _statement;
    private readonly ProtocolRound[] _rounds;

    // For each number of outermost variables that have values, whether the rest of the statement holds, by the bits of the values.
    private readonly bool[][] _holds;

    /// <summary>Prepares the protocol for a statement.</summary>
    /// <param name="statement">The statement, whose variables the prover has to go through in every combination.</param>
    public QuantifierProtocol(QuantifiedClauses statement)
    {
        ArgumentNullException.ThrowIfNull(statement);
        _statement = statement;
        var count = statement.IsUniversal.Count;
        _rounds =
        [
            .. Enumerable.Range(0, count).SelectMany(depth => Enumerable.Range(0, depth + 1)
                .Select(variable => new ProtocolRound(depth, variable, IsQuantifier: false, DegreeUnder(depth, variable)))
                .Prepend(new ProtocolRound(depth, depth, IsQuantifier: true, 1))),
        ];
        _holds =
        [
            .. Enumerable.Range(0, count + 1).Select(known => Enumerable.Range(0, 1 << known)
                .Select(bits => statement.Holds([.. Enumerable.Range(0, known).Select(variable => ((bits >> variable) & 1) != 0)]))
                .ToArray()),
        ];
    }

    /// <summary>The rounds, in order.</summary>
    public IReadOnlyList<ProtocolRound> Rounds => _rounds;

    // In each round a wrong polynomial agrees with the right one in at most as many places as its degree.
    /// <summary>The most a prover can hope for who defends a false statement.</summary>
    public double SoundnessError => Math.Min(1, _rounds.Sum(round => (double)round.Degree) / TModulus.Value);

    /// <summary>Lets a prover defend the claim that the statement holds.</summary>
    /// <param name="prover">Gives, for a round, the random places chosen so far and the value to defend, the values of its polynomial at 0, 1, …, degree.</param>
    /// <param name="random">The verifier's coins, which the prover does not know in advance.</param>
    /// <returns>True when the verifier is convinced.</returns>
    public bool Verify(Func<ProtocolRound, IReadOnlyList<long>, long, IReadOnlyList<long>> prover, Random random)
    {
        ArgumentNullException.ThrowIfNull(prover);
        ArgumentNullException.ThrowIfNull(random);
        var places = new List<long>();
        var claimed = PrimeField<TModulus>.One;

        foreach (var round in _rounds)
        {
            var values = prover(round, places, claimed);

            if (values.Count != round.Degree + 1 || ValueOf(round, places, values) != claimed)
            {
                return false;
            }

            var place = random.NextInt64(TModulus.Value);
            claimed = Interpolate(values, place);

            if (round.IsQuantifier)
            {
                places.Add(place);
            }
            else
            {
                places[round.Variable] = place;
            }
        }

        return ClausesAt(places) == claimed;
    }

    /// <summary>What a prover sends who follows the protocol.</summary>
    /// <param name="round">The round.</param>
    /// <param name="places">The random places chosen so far.</param>
    /// <returns>The values of the polynomial at 0, 1, …, degree.</returns>
    public IReadOnlyList<long> Answer(ProtocolRound round, IReadOnlyList<long> places)
    {
        ArgumentNullException.ThrowIfNull(places);
        return
        [
            .. Enumerable.Range(0, round.Degree + 1).Select(at => round.IsQuantifier
                ? Linear(round.Depth + 1, [.. places, at])
                : LinearAfter(round.Depth, round.Variable + 1, [.. places.Select((place, variable) => variable == round.Variable ? at : place)])),
        ];
    }

    /// <summary>What a round's polynomial says the value to defend is.</summary>
    /// <param name="round">The round.</param>
    /// <param name="places">The random places chosen so far.</param>
    /// <param name="values">The polynomial's values, at least at 0 and 1.</param>
    /// <returns>The value.</returns>
    public long ValueOf(ProtocolRound round, IReadOnlyList<long> places, IReadOnlyList<long> values)
    {
        ArgumentNullException.ThrowIfNull(places);
        ArgumentNullException.ThrowIfNull(values);
        return round.IsQuantifier ? Quantified(round.Depth, values[0], values[1]) : Between(places[round.Variable], values[0], values[1]);
    }

    // Under the innermost quantifier stand the clauses, where a variable occurs once for each literal; under the others stands a
    // quantifier over something linear, which is a product of two such things.
    private int DegreeUnder(int depth, int variable) => depth + 1 < _statement.IsUniversal.Count
        ? DegreeAfterAQuantifier
        : Math.Max(1, _statement.Clauses.Sum(clause => clause.Count(literal => Math.Abs(literal) == variable + 1)));

    // The value at any places of the expression that is linear in every variable and agrees with the statement at 0 and 1.
    private long Linear(int known, IReadOnlyList<long> places) => Enumerable.Range(0, 1 << known)
        .Where(bits => _holds[known][bits])
        .Aggregate(PrimeField<TModulus>.Identity, (sum, bits) => PrimeField<TModulus>.Combine(
            sum,
            Enumerable.Range(0, known).Aggregate(PrimeField<TModulus>.One, (product, variable) =>
                PrimeField<TModulus>.Multiply(product, ((bits >> variable) & 1) != 0 ? places[variable] : Opposite(places[variable])))));

    // The expression in the middle of the rounds for one depth, when only the variables from some number on are linear yet.
    private long LinearAfter(int depth, int first, long[] places)
    {
        if (first <= depth)
        {
            return Between(places[first], At(0), At(1));
        }

        return depth + 1 < _statement.IsUniversal.Count
            ? Quantified(depth + 1, Linear(depth + 2, [.. places, 0]), Linear(depth + 2, [.. places, 1]))
            : ClausesAt(places);

        long At(long value) => LinearAfter(depth, first + 1, [.. places.Select((place, variable) => variable == first ? value : place)]);
    }

    // A clause fails when all its literals do.
    private long ClausesAt(IReadOnlyList<long> places) => _statement.Clauses.Aggregate(PrimeField<TModulus>.One, (product, clause) =>
        PrimeField<TModulus>.Multiply(product, Opposite(clause.Aggregate(PrimeField<TModulus>.One, (failing, literal) =>
            PrimeField<TModulus>.Multiply(failing, literal > 0 ? Opposite(places[literal - 1]) : places[-literal - 1])))));

    private long Quantified(int depth, long atZero, long atOne) => _statement.IsUniversal[depth]
        ? PrimeField<TModulus>.Multiply(atZero, atOne)
        : Opposite(PrimeField<TModulus>.Multiply(Opposite(atZero), Opposite(atOne)));

    private static long Between(long place, long atZero, long atOne) =>
        PrimeField<TModulus>.Combine(PrimeField<TModulus>.Multiply(Opposite(place), atZero), PrimeField<TModulus>.Multiply(place, atOne));

    private static long Opposite(long value) => PrimeField<TModulus>.Combine(PrimeField<TModulus>.One, PrimeField<TModulus>.Invert(value));

    // Lagrange's formula for the polynomial with given values at 0, 1, ….
    private static long Interpolate(IReadOnlyList<long> values, long place) => Enumerable.Range(0, values.Count).Aggregate(PrimeField<TModulus>.Identity, (sum, own) =>
        PrimeField<TModulus>.Combine(sum, Enumerable.Range(0, values.Count).Where(other => other != own).Aggregate(
            PrimeField<TModulus>.Combine(values[own], 0),
            (product, other) => PrimeField<TModulus>.Multiply(product, PrimeField<TModulus>.Multiply(
                PrimeField<TModulus>.Combine(place, -other), PrimeField<TModulus>.MultiplicativeInverse(PrimeField<TModulus>.Combine(own, -other)))))));
}

/// <summary>One exchange of the protocol.</summary>
/// <param name="Depth">How many quantifiers stand outside the one this round belongs to.</param>
/// <param name="Variable">The variable, from 0, that the polynomial is in.</param>
/// <param name="IsQuantifier">Whether the round removes the quantifier, and not a power of a variable.</param>
/// <param name="Degree">The most the polynomial's degree can be.</param>
public readonly record struct ProtocolRound(int Depth, int Variable, bool IsQuantifier, int Degree);
