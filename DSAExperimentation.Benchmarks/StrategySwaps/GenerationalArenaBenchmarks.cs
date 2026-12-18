using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Arenas;
using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Mechanisms.Allocation.Arenas;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The generational arena experiment (program S; ARCHITECTURE 21.10): one seeded entity churn - the population held near a
// target, spawning three times in four below it and despawning three times in four above it, one live entity read and
// rewritten every step - through ArenaReadings over every implementation of IGenerationalArena: the arena over the
// smallest-free allocator (the baseline), over the int heap's general arm and over the scanned flags; the same baseline
// under the retiring generation rule, which differs from it by one compare per removal (the review of 2026-12-09, its
// identity strategies); the arena over the free-list allocator; the dense arena over the smallest-free allocator; and
// the free-list arena, with no allocator at all. The free-list pair hands out the same slots by the same rule, once
// composed and once fused into the slot array, so it measures the composition boundary alone. Each row builds its arena
// inside the timed call.
// Its arms are generated from GenerationalArenaConfigurations (phase 5, P5.3): one per configuration declared
// benchmarked, each Arm over the arena, the declared baseline marked so; this class keeps the workload and what a
// factory takes.
[ArmConfigurations(typeof(GenerationalArenaConfigurations))]
public partial class GenerationalArenaBenchmarks
{
    private const int Seed = 4111;
    private const int Steps = 100_000;
    private const int LikelyOdds = 4;
    private const int UnlikelyRoll = 0;
    private const int ValueRange = 1_000;

    private (int? Value, int Pick)[] _script = [];

    [Params(64, 16_384)]
    public int Population { get; set; }

    [GlobalSetup]
    public void Setup() => _script = ScriptOf(new Random(Seed));

    // Each step a spawn or a despawn, the population tracked so the churn stays near the target.
    private (int? Value, int Pick)[] ScriptOf(Random random)
    {
        var script = new (int? Value, int Pick)[Steps];
        var population = 0;

        for (var step = 0; step < Steps; step++)
        {
            var spawns = ShouldSpawn(population, random);
            var pick = random.Next(int.MaxValue);

            if (spawns)
            {
                script[step] = (random.Next(ValueRange), pick);
                population++;
            }
            else
            {
                script[step] = (null, pick);
                population = Math.Max(population - 1, 0);
            }
        }

        return script;
    }

    // Below the target a step spawns unless it rolls the unlikely face; at or above it a step despawns unless it does.
    private bool ShouldSpawn(int population, Random random)
    {
        var belowTarget = population < Population;

        if (random.Next(LikelyOdds) == UnlikelyRoll)
        {
            return !belowTarget;
        }

        return belowTarget;
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TArena>(TArena configuration)
        where TArena : IGenerationalArena<int> =>
        ArenaReadings.ChecksumOf(configuration, _script);
}
