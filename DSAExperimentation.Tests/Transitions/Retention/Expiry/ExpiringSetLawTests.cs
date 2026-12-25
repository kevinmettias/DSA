using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The expiring set's laws over IExpiringSet (program S), run by every arm: a seeded stream of sets, renewals and counts
// at nondecreasing times answers exactly as a model of the rule - a key is alive while its expiry, its life's start
// plus the lifetime, is later than now; a set starts a life whether or not one was alive; a renewal restarts only a
// living life - with every count checked; a renewal restarts a life past its first end; and a time earlier than one
// already named is refused.
public abstract class ExpiringSetLawTests<TSet>
    where TSet : IExpiringSet<int>
{
    private const int TimeToLive = 4;
    private const int Operations = 2000;
    private const int KeyCount = 8;
    private const int Seed = 7531;
    private const int OperationKinds = 3;
    private const int LongestStep = 3;

    [Fact]
    public void SetsRenewalsAndCounts_AnswerAsTheLifetimeModel()
    {
        var set = Create(TimeToLive);
        var expiries = new Dictionary<int, int>();
        var random = new Random(Seed);
        var now = 0;

        for (var operation = 0; operation < Operations; operation++)
        {
            now += random.Next(LongestStep);
            var key = random.Next(KeyCount);

            switch (random.Next(OperationKinds))
            {
                case 0:
                    set.Set(key, now);
                    expiries[key] = now + TimeToLive;
                    break;
                case 1:
                    var alive = expiries.TryGetValue(key, out var expiry) && expiry > now;
                    Assert.Equal(alive, set.TryRenew(key, now));
                    RenewIfAlive(expiries, key, now, alive);
                    break;
                default:
                    Assert.Equal(expiries.Count(pair => pair.Value > now), set.CountAlive(now));
                    break;
            }
        }
    }

    [Fact]
    public void TryRenew_ALivingKey_RestartsItsLifePastItsFirstEnd()
    {
        var set = Create(TimeToLive);
        set.Set(7, now: 0);

        set.TryRenew(7, 2);

        Assert.Equal((1, 0), (set.CountAlive(5), set.CountAlive(6)));
    }

    [Fact]
    public void Set_AnEarlierTimeThanOneNamed_IsRefused()
    {
        var set = Create(TimeToLive);
        set.Set(1, now: 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => set.Set(2, 2));
    }

    // A life that would end past int.MaxValue ends at int.MaxValue rather than wrapping to a negative time and ending at
    // once (the audit after the 2026-12-09 review).
    [Fact]
    public void Set_NearTheEndOfTheIntRange_LivesUntilItsLastMoment()
    {
        var set = Create(TimeToLive);
        set.Set(7, int.MaxValue - 1);

        Assert.Equal((1, 0), (set.CountAlive(int.MaxValue - 1), set.CountAlive(int.MaxValue)));
    }

    protected abstract TSet Create(int timeToLive);

    private static void RenewIfAlive(Dictionary<int, int> expiries, int key, int now, bool alive)
    {
        if (alive)
        {
            expiries[key] = now + TimeToLive;
        }
    }
}
