using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transitions.Machines.Reductions;
using DSAExperimentation.Transitions.Protocols;

namespace DSAExperimentation.Tests.Transitions.Protocols;

public sealed class QuantifierProtocolTests
{
    [Fact]
    public void Holds_ForAllThenForSome_IsNotTheSameAsForSomeThenForAll()
    {
        // The two variables differ.
        int[][] differ = [[1, 2], [-1, -2]];

        Assert.True(new QuantifiedClauses([true, false], differ).Holds());
        Assert.False(new QuantifiedClauses([false, true], differ).Holds());
    }

    [Fact]
    public void Verify_ProverWhoFollowsTheProtocol_ConvincesExactlyOfTrueStatements()
    {
        var random = new Random(20261224);
        var truths = 0;

        for (var round = 0; round < 150; round++)
        {
            var statement = RandomStatement(random, 4);
            var protocol = new QuantifierProtocol<LargePrime>(statement);
            truths += statement.Holds() ? 1 : 0;

            Assert.Equal(statement.Holds(), protocol.Verify((step, places, _) => protocol.Answer(step, places), random));
            Assert.InRange(protocol.SoundnessError, 0, 1e-7);
        }

        Assert.InRange(truths, 20, 130);
    }

    // This prover sends in every round the polynomial that is nearest to the right one and still passes the check. Over a small
    // field that sometimes succeeds, but no more often than the bound allows.
    [Fact]
    public void Verify_ProverWhoBendsEachPolynomial_SucceedsNoMoreOftenThanTheBound()
    {
        const int Tries = 4000;
        var statement = new QuantifiedClauses([false, true], [[1, 2], [-1, -2]]);
        var small = new QuantifierProtocol<Prime101>(statement);
        var large = new QuantifierProtocol<LargePrime>(statement);
        var random = new Random(20261224);
        var convinced = Enumerable.Range(0, Tries).Count(_ => small.Verify((round, places, claimed) => Bend(small, round, places, claimed, 101), random));

        Assert.InRange(small.SoundnessError, 0.05, 0.2);
        Assert.InRange(convinced / (double)Tries, 0.001, small.SoundnessError);
        Assert.All(Enumerable.Range(0, 200), _ => Assert.False(large.Verify((round, places, claimed) => Bend(large, round, places, claimed, 998244353), random)));
    }

    [Fact]
    public void Verify_PolynomialOfAnotherDegree_IsRefused()
    {
        var protocol = new QuantifierProtocol<LargePrime>(new QuantifiedClauses([false], [[1]]));

        Assert.True(protocol.Verify((round, places, _) => protocol.Answer(round, places), new Random(1)));
        Assert.False(protocol.Verify((round, places, _) => [.. protocol.Answer(round, places), 5], new Random(1)));
        Assert.Throws<ArgumentException>(() => new QuantifiedClauses([false], [[2]]));
    }

    // Changes the value at 1, or the one at 0 where that decides, until the round's check gives the claimed value.
    private static IReadOnlyList<long> Bend<TModulus>(
        QuantifierProtocol<TModulus> protocol, ProtocolRound round, IReadOnlyList<long> places, long claimed, long prime)
        where TModulus : struct, IPrimeModulus
    {
        var honest = protocol.Answer(round, places);

        if (protocol.ValueOf(round, places, honest) == claimed)
        {
            return honest;
        }

        if (!round.IsQuantifier)
        {
            // The check is linear in the values, so moving all of them by the same amount moves its result by that amount.
            var shift = claimed - protocol.ValueOf(round, places, honest);
            return [.. honest.Select(value => (((value + shift) % prime) + prime) % prime)];
        }

        long[] forAll = [1, claimed];
        long[] forSome = [0, claimed];
        return protocol.ValueOf(round, places, forAll) == claimed ? forAll : forSome;
    }

    private static QuantifiedClauses RandomStatement(Random random, int variables) => new(
        [.. Enumerable.Range(0, variables).Select(_ => random.Next(2) == 0)],
        [
            .. Enumerable.Range(0, random.Next(2, 6)).Select(_ => Enumerable.Range(0, random.Next(1, 4))
                .Select(_ => random.Next(1, variables + 1) * (random.Next(2) == 0 ? 1 : -1)).ToArray()),
        ]);

    private readonly struct LargePrime : IPrimeModulus
    {
        public static long Value => 998244353;
    }

    private readonly struct Prime101 : IPrimeModulus
    {
        public static long Value => 101;
    }
}
