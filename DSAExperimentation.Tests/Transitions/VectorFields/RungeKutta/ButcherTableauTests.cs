using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Transitions.VectorFields.RungeKutta;

// The conditions the numbers of a method have to meet, each to its order.
public sealed class ButcherTableauTests
{
    [Fact]
    public void Shares_MeetTheConditionsOfTheOrder()
    {
        AssertOrder<EulerTableau>(EulerTableau.Weights);
        AssertOrder<MidpointTableau>(MidpointTableau.Weights);
        AssertOrder<ClassicTableau>(ClassicTableau.Weights);
        AssertOrder<BogackiShampineTableau>(BogackiShampineTableau.Weights);
        AssertOrder<DormandPrinceTableau>(DormandPrinceTableau.Weights);
    }

    // The weaker method inside is one of its own: its weights are those of the stronger less the difference.
    [Fact]
    public void ErrorWeights_LeaveAMethodOfOneOrderLess()
    {
        AssertInside<BogackiShampineTableau>();
        AssertInside<DormandPrinceTableau>();

        static void AssertInside<TTableau>()
            where TTableau : struct, IEmbeddedTableau
        {
            var error = TTableau.ErrorWeights.ToArray();
            double[] inside = [.. TTableau.Weights.ToArray().Zip(error, (weight, difference) => weight - difference)];

            Assert.Equal(TTableau.Order - 1, OrderOf<TTableau>(inside));
        }
    }

    // The last row of the shares is the weights, and it is looked at where the step ends.
    [Fact]
    public void EndsWhereTheNextBegins_IsTrueOfTheNumbers()
    {
        AssertSays<EulerTableau>();
        AssertSays<MidpointTableau>();
        AssertSays<ClassicTableau>();
        AssertSays<BogackiShampineTableau>();
        AssertSays<DormandPrinceTableau>();

        static void AssertSays<TTableau>()
            where TTableau : struct, IButcherTableau
        {
            var last = TTableau.Times.Length - 1;
            double[] row = [.. TTableau.Shares[^last..], 0];

            Assert.Equal(TTableau.EndsWhereTheNextBegins, TTableau.Times[^1] == 1 && row.SequenceEqual(TTableau.Weights.ToArray()));
        }
    }

    private static void AssertOrder<TTableau>(ReadOnlySpan<double> weights)
        where TTableau : struct, IButcherTableau =>
        Assert.Equal(TTableau.Order, OrderOf<TTableau>(weights.ToArray()));

    // The conditions up to order 5 as far as this library's methods need them told apart: the sums over the times to
    // each power, and the ones that ask for the shares.
    private static int OrderOf<TTableau>(double[] weights)
        where TTableau : struct, IButcherTableau
    {
        var times = TTableau.Times.ToArray();
        var shares = TTableau.Shares.ToArray();
        double[] Through(Func<int, double> value) =>
            [.. times.Select((_, stage) => Enumerable.Range(0, stage).Sum(earlier => shares[(stage * (stage - 1) / 2) + earlier] * value(earlier)))];
        double Sum(Func<int, double> value) => weights.Select((weight, stage) => weight * value(stage)).Sum();

        Assert.All(times.Zip(Through(_ => 1)), pair => Assert.Equal(pair.First, pair.Second, 13));
        var once = Through(stage => times[stage]);
        var square = Through(stage => times[stage] * times[stage]);
        var twice = Through(stage => once[stage]);
        var cube = Through(stage => Math.Pow(times[stage], 3));
        var mixed = Through(stage => times[stage] * once[stage]);
        var twiceSquare = Through(stage => square[stage]);
        var thrice = Through(stage => twice[stage]);
        (double Found, double Wanted)[][] conditions =
        [
            [(Sum(_ => 1), 1)],
            [(Sum(stage => times[stage]), 1.0 / 2)],
            [(Sum(stage => times[stage] * times[stage]), 1.0 / 3), (Sum(stage => once[stage]), 1.0 / 6)],
            [
                (Sum(stage => Math.Pow(times[stage], 3)), 1.0 / 4), (Sum(stage => times[stage] * once[stage]), 1.0 / 8),
                (Sum(stage => square[stage]), 1.0 / 12), (Sum(stage => twice[stage]), 1.0 / 24),
            ],
            [
                (Sum(stage => Math.Pow(times[stage], 4)), 1.0 / 5), (Sum(stage => times[stage] * times[stage] * once[stage]), 1.0 / 10),
                (Sum(stage => once[stage] * once[stage]), 1.0 / 20), (Sum(stage => times[stage] * square[stage]), 1.0 / 15),
                (Sum(stage => cube[stage]), 1.0 / 20), (Sum(stage => times[stage] * twice[stage]), 1.0 / 30),
                (Sum(stage => mixed[stage]), 1.0 / 40), (Sum(stage => twiceSquare[stage]), 1.0 / 60), (Sum(stage => thrice[stage]), 1.0 / 120),
            ],
        ];

        return conditions.TakeWhile(order => order.All(condition => Math.Abs(condition.Found - condition.Wanted) < 1e-13)).Count();
    }
}
