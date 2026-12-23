using DSAExperimentation.Algorithms.Sequences.Decoding;
using DSAExperimentation.Algorithms.Sequences.Matching;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Domain.Science.Biology;

/// <summary>Finite continuous-time substitution models: rate generators and the transition matrices they give.</summary>
public static class SubstitutionModels
{
    /// <summary>The Jukes-Cantor symmetric transition matrix at branch distance d.</summary>
    /// <param name="states">The alphabet size, at least two.</param>
    /// <param name="distance">The evolutionary branch distance, nonnegative.</param>
    /// <returns>The states-by-states transition matrix.</returns>
    public static double[,] JukesCantor(int states, double distance)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(states, 2);
        if (distance < 0 || double.IsNaN(distance))
        {
            throw new ArgumentOutOfRangeException(nameof(distance));
        }

        var decay = Math.Exp(-(states * distance) / (states - 1.0));
        var same = (1.0 / states) + ((1.0 - (1.0 / states)) * decay);
        var different = (1.0 - decay) / states;
        return Table(states, (from, to) => from == to ? same : different);
    }

    /// <summary>The zero-row-sum Jukes-Cantor rate generator Q.</summary>
    /// <param name="states">The alphabet size, at least two.</param>
    /// <returns>The generator matrix.</returns>
    public static double[,] JukesCantorGenerator(int states)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(states, 2);
        var offDiagonal = 1.0 / (states - 1.0);
        return Table(states, (from, to) => from == to ? -1.0 : offDiagonal);
    }

    /// <summary>The Kimura two-parameter transition matrix between A, G, C and T.</summary>
    /// <param name="branchLength">The branch length t.</param>
    /// <param name="kappa">The transition/transversion ratio κ.</param>
    /// <returns>The four-by-four transition matrix.</returns>
    public static double[,] KimuraTransition(double branchLength, double kappa)
    {
        if (branchLength < 0 || kappa <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kappa));
        }

        var beta = 1.0 / (kappa + 2.0);
        var alpha = kappa * beta;
        var decayTransversion = Math.Exp(-4 * beta * branchLength);
        var decayAll = Math.Exp(-2 * (alpha + beta) * branchLength);
        var same = 0.25 + (0.25 * decayTransversion) + (0.5 * decayAll);
        var transition = 0.25 + (0.25 * decayTransversion) - (0.5 * decayAll);
        var transversion = 0.25 - (0.25 * decayTransversion);
        // States are ordered A, G, C, T; A<->G and C<->T are transitions.
        static bool IsTransition(int first, int second) =>
            (first, second) is (0, 1) or (1, 0) or (2, 3) or (3, 2);
        return Table(4, (from, to) => from == to ? same : IsTransition(from, to) ? transition : transversion);
    }

    /// <summary>The Felsenstein F81 transition matrix with unequal base frequencies.</summary>
    /// <param name="frequencies">The stationary base frequencies.</param>
    /// <param name="branchLength">The branch length t.</param>
    /// <returns>The transition matrix.</returns>
    public static double[,] FelsensteinTransition(double[] frequencies, double branchLength)
    {
        ArgumentNullException.ThrowIfNull(frequencies);
        if (frequencies.Length == 0 || Math.Abs(frequencies.Sum() - 1.0) > 1e-9 || branchLength < 0)
        {
            throw new ArgumentException("Frequencies must sum to one and branch length be nonnegative.");
        }

        var decay = Math.Exp(-branchLength);
        return Table(frequencies.Length, (from, to) => (from == to ? decay : 0.0) + ((1 - decay) * frequencies[to]));
    }

    // A model is its closed-form entry; this writes the entries out as a matrix, a row per state left.
    private static double[,] Table(int states, Func<int, int, double> entry)
    {
        var table = new double[states, states];
        for (var from = 0; from < states; from++)
        {
            for (var to = 0; to < states; to++)
            {
                table[from, to] = entry(from, to);
            }
        }

        return table;
    }
}

/// <summary>Walsh-Hadamard Fourier analysis on the genotype hypercube.</summary>
public static class WalshFourier
{
    /// <summary>Computes unnormalized Walsh-Hadamard coefficients of a power-of-two table.</summary>
    /// <param name="values">The function values indexed by bit mask.</param>
    /// <returns>The Fourier coefficients.</returns>
    public static double[] Transform(double[] values) => WalshHadamardTransform.Forward(values);

    /// <summary>Inverts a Walsh-Hadamard transform.</summary>
    /// <param name="coefficients">The Fourier coefficients.</param>
    /// <returns>The original values.</returns>
    public static double[] Inverse(double[] coefficients) => WalshHadamardTransform.Inverse(coefficients);
}

/// <summary>Noncrossing RNA secondary-structure combinatorics and Nussinov folding.</summary>
public static class RnaSecondaryStructure
{
    /// <summary>The nth Catalan number counting noncrossing matchings.</summary>
    /// <param name="pairs">The number of pairs, nonnegative.</param>
    /// <returns>The Catalan number.</returns>
    /// <exception cref="OverflowException">The number is past what a long holds, from 36 pairs on.</exception>
    public static long Catalan(int pairs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pairs);
        return (long)(BinomialRow.Exact(2 * pairs)[pairs] / (pairs + 1));
    }

    /// <summary>Maximum number of noncrossing Watson-Crick/wobble pairs by Nussinov DP.</summary>
    /// <param name="sequence">The RNA sequence.</param>
    /// <returns>The maximum number of pairs.</returns>
    public static int MaxPairs(string sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        return NoncrossingMatching.MaximumPairs<char, BasePairing>(sequence);
    }

    // The Watson-Crick pairs and the G-U wobble, either base first.
    private readonly struct BasePairing : IPairing<char>
    {
        public static bool CanPair(char earlier, char later) =>
            (earlier, later) is ('A', 'U') or ('U', 'A') or ('G', 'C') or ('C', 'G') or ('G', 'U') or ('U', 'G');
    }
}

/// <summary>Population-genetics fixed points, Wright-Fisher transition and coalescent rates.</summary>
public static class PopulationGeneticsModels
{
    /// <summary>Iterates selection with symmetric mutation to a single-allele fixed point.</summary>
    /// <param name="initialFrequency">The initial allele frequency in [0, 1].</param>
    /// <param name="selectionCoefficient">The selection coefficient s.</param>
    /// <param name="mutationRate">The symmetric mutation rate u in [0, 1].</param>
    /// <param name="steps">The number of recurrence steps, positive.</param>
    /// <returns>The allele frequency after the recurrence.</returns>
    public static double SelectionMutationBalance(
        double initialFrequency, double selectionCoefficient, double mutationRate, int steps = 10_000)
    {
        if (initialFrequency < 0 || initialFrequency > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(initialFrequency));
        }

        if (mutationRate < 0 || mutationRate > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mutationRate));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        double NextGeneration(double frequency)
        {
            var selected = frequency * (1 + selectionCoefficient) / (1 + (selectionCoefficient * frequency));
            return selected + (mutationRate * (1 - (2 * selected)));
        }

        return ContractionIteration.Iterate(NextGeneration, initialFrequency, steps)[^1];
    }

    /// <summary>The binomial Wright-Fisher distribution for one generation.</summary>
    /// <param name="populationSize">The diploid/allele copy number N, positive.</param>
    /// <param name="alleleCount">The current allele count in 0..N.</param>
    /// <returns>Probabilities for allele counts 0..N in the next generation.</returns>
    public static double[] WrightFisherTransition(int populationSize, int alleleCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(populationSize);
        if (alleleCount < 0 || alleleCount > populationSize)
        {
            throw new ArgumentOutOfRangeException(nameof(alleleCount));
        }

        var probability = alleleCount / (double)populationSize;
        return [.. BinomialRow.Exact(populationSize).Select((ways, next) =>
            (double)ways * Math.Pow(probability, next) * Math.Pow(1 - probability, populationSize - next))];
    }
}

/// <summary>Kingman coalescent pairwise coalescence rates.</summary>
public static class Coalescent
{
    /// <summary>The pairwise coalescence probability 1/(2N) per generation.</summary>
    /// <param name="diploidPopulationSize">The effective population size N, positive.</param>
    /// <returns>The coalescence probability.</returns>
    public static double PairwiseCoalescenceProbability(int diploidPopulationSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(diploidPopulationSize);
        return 1.0 / (2.0 * diploidPopulationSize);
    }

    /// <summary>The expected pairwise time to coalescence 2N generations.</summary>
    /// <param name="diploidPopulationSize">The effective population size N, positive.</param>
    /// <returns>The expected number of generations.</returns>
    public static double PairwiseExpectedGenerations(int diploidPopulationSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(diploidPopulationSize);
        return 2.0 * diploidPopulationSize;
    }
}

/// <summary>Finite topological link and catenane linking-number witnesses.</summary>
public static class TopologicalLinking
{
    /// <summary>The linking number: half the signed crossings between distinct components.</summary>
    /// <param name="crossings">Crossings as (componentA, componentB, sign).</param>
    /// <returns>The integer linking number.</returns>
    public static int LinkingNumber(
        IReadOnlyList<(int FirstComponent, int SecondComponent, int Sign)> crossings)
    {
        ArgumentNullException.ThrowIfNull(crossings);
        if (crossings.Any(crossing => crossing.Sign is not (1 or -1)))
        {
            throw new ArgumentException("Crossing signs must be ±1.", nameof(crossings));
        }

        var sum = crossings.Where(crossing => crossing.FirstComponent != crossing.SecondComponent).Sum(crossing => crossing.Sign);
        if (sum % 2 != 0)
        {
            throw new ArgumentException("Linking crossing sum must be even.", nameof(crossings));
        }

        return sum / 2;
    }
}

/// <summary>Topological DNA linking-number identity Lk = Tw + Wr.</summary>
public static class Supercoiling
{
    /// <summary>The writhing number Wr = Lk − Tw.</summary>
    /// <param name="linkingNumber">The linking number Lk.</param>
    /// <param name="twist">The twist Tw.</param>
    /// <returns>The writhing number.</returns>
    public static int Writhing(int linkingNumber, int twist) => linkingNumber - twist;
}

/// <summary>Finite Price-equation covariance identity.</summary>
public static class PriceEquation
{
    /// <summary>The change in trait mean Cov(w,z)/w̄ + transmission bias.</summary>
    /// <param name="meanFitness">The mean fitness, positive.</param>
    /// <param name="fitnessTraitCovariance">The covariance Cov(w, z).</param>
    /// <param name="transmissionBias">The expected transmission bias.</param>
    /// <returns>The trait-mean change.</returns>
    public static double Change(double meanFitness, double fitnessTraitCovariance, double transmissionBias = 0)
    {
        if (meanFitness <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(meanFitness));
        }

        return (fitnessTraitCovariance / meanFitness) + transmissionBias;
    }
}

/// <summary>Finite hidden Markov Viterbi decoding over discrete observations.</summary>
public static class HiddenMarkov
{
    /// <summary>Finds the maximum-likelihood hidden state path by Viterbi dynamic programming.</summary>
    /// <param name="initial">The initial state distribution.</param>
    /// <param name="transition">The hidden-state transition matrix.</param>
    /// <param name="emission">The state-by-observation emission probabilities.</param>
    /// <param name="observations">The observed symbol sequence.</param>
    /// <returns>The best log-probability and state path.</returns>
    public static (double LogLikelihood, int[] Path) Viterbi(
        double[] initial,
        double[,] transition,
        double[,] emission,
        IReadOnlyList<int> observations)
    {
        ArgumentNullException.ThrowIfNull(initial);
        ArgumentNullException.ThrowIfNull(transition);
        ArgumentNullException.ThrowIfNull(emission);
        ArgumentNullException.ThrowIfNull(observations);
        var states = initial.Length;
        if (states == 0 || transition.GetLength(0) != states || transition.GetLength(1) != states
            || emission.GetLength(0) != states || observations.Count == 0)
        {
            throw new ArgumentException("HMM dimensions and observations are invalid.");
        }

        return TrellisDecoder.BestPath(new HiddenStates(initial, transition, emission, observations));
    }

    // The model as a trellis: a step per observation, scores the logarithms of the probabilities.
    private readonly struct HiddenStates(
        double[] initial, double[,] transition, double[,] emission, IReadOnlyList<int> observations) : ITrellis
    {
        public int StepCount => observations.Count;

        public int StateCount => initial.Length;

        public double Enter(int step, int state)
        {
            var emitted = FlooredLog(emission[state, observations[step]]);
            return step == 0 ? FlooredLog(initial[state]) + emitted : emitted;
        }

        public double Move(int from, int to) => FlooredLog(transition[from, to]);

        // Finite at zero, so an impossible event scores far below every possible path rather than at minus infinity.
        private static double FlooredLog(double probability) => Math.Log(Math.Max(1e-300, probability));
    }
}

/// <summary>Felsenstein pruning sum-product phylogenetic likelihood over a four-taxon tree.</summary>
public static class PhylogeneticLikelihood
{
    /// <summary>Computes log-likelihood for a balanced four-taxon tree with Jukes-Cantor branches.</summary>
    /// <param name="leafStates">Four leaf states in 0..3.</param>
    /// <param name="branchLength">The common branch distance.</param>
    /// <returns>The log-likelihood under a uniform root prior.</returns>
    public static double BalancedFourTaxonLogLikelihood(IReadOnlyList<int> leafStates, double branchLength)
    {
        ArgumentNullException.ThrowIfNull(leafStates);
        if (leafStates.Count != 4 || leafStates.Any(state => state is < 0 or > 3))
        {
            throw new ArgumentException("Exactly four states in 0..3 are required.", nameof(leafStates));
        }

        var transition = SubstitutionModels.JukesCantor(4, branchLength);
        // The likelihood of what lies below a branch, for each state at its top.
        double[] AlongBranch(double[] below) =>
            [.. Enumerable.Range(0, 4).Select(top => below.Select((likelihood, bottom) => transition[top, bottom] * likelihood).Sum())];
        double[] AtLeaf(int taxon) => [.. Enumerable.Range(0, 4).Select(state => state == leafStates[taxon] ? 1.0 : 0.0)];
        double[] AtNode(double[] left, double[] right) => [.. left.Zip(right, (one, other) => one * other)];

        // Rooted where the first two taxa meet, two branches from where the last two do.
        var leftPair = AtNode(AlongBranch(AtLeaf(0)), AlongBranch(AtLeaf(1)));
        var rightPair = AtNode(AlongBranch(AtLeaf(2)), AlongBranch(AtLeaf(3)));
        var likelihood = AtNode(leftPair, AlongBranch(AlongBranch(rightPair))).Sum();
        return Math.Log(Math.Max(1e-300, likelihood / 4.0));
    }
}

/// <summary>Finite Cavender-Farris-Neyman quartet model and toric binomial invariants.</summary>
public static class CavenderFarrisNeyman
{
    /// <summary>The sixteen leaf-pattern probabilities on the quartet ((0,1),(2,3)).</summary>
    /// <param name="leftFirst">First left-branch overlap r in [-1,1].</param>
    /// <param name="leftSecond">Second left-branch overlap r in [-1,1].</param>
    /// <param name="rightFirst">First right-branch overlap r in [-1,1].</param>
    /// <param name="rightSecond">Second right-branch overlap r in [-1,1].</param>
    /// <param name="central">Central-branch overlap r in [-1,1].</param>
    /// <returns>Probabilities indexed by the four-bit pattern mask.</returns>
    public static double[] QuartetPatternProbabilities(
        double leftFirst, double leftSecond, double rightFirst, double rightSecond, double central)
    {
        var parameters = new[] { leftFirst, leftSecond, rightFirst, rightSecond, central };
        if (parameters.Any(value => value < -1 || value > 1 || double.IsNaN(value)))
        {
            throw new ArgumentOutOfRangeException(nameof(leftFirst));
        }

        // Each leaf reads its bit of the pattern; the two inner nodes' states are summed over.
        double PatternProbability(int pattern) => Enumerable.Range(0, 2)
            .SelectMany(_ => Enumerable.Range(0, 2), (left, right) => 0.5
                * OverlapProbability(left, pattern & 1, leftFirst)
                * OverlapProbability(left, (pattern >> 1) & 1, leftSecond)
                * OverlapProbability(left, right, central)
                * OverlapProbability(right, (pattern >> 2) & 1, rightFirst)
                * OverlapProbability(right, (pattern >> 3) & 1, rightSecond))
            .Sum();

        return [.. Enumerable.Range(0, 16).Select(PatternProbability)];
    }

    /// <summary>Walsh-Fourier coordinates q_S of a sixteen-pattern distribution.</summary>
    /// <param name="probabilities">The pattern probabilities indexed by mask.</param>
    /// <returns>The Fourier coordinates.</returns>
    public static double[] FourierCoordinates(IReadOnlyList<double> probabilities)
    {
        ArgumentNullException.ThrowIfNull(probabilities);
        if (probabilities.Count != 16)
        {
            throw new ArgumentException("Sixteen quartet pattern probabilities are required.", nameof(probabilities));
        }

        return WalshHadamardTransform.Forward(probabilities);
    }

    /// <summary>Checks the two toric binomial quartet invariants in Fourier coordinates.</summary>
    /// <param name="leftFirst">First left-branch overlap.</param>
    /// <param name="leftSecond">Second left-branch overlap.</param>
    /// <param name="rightFirst">First right-branch overlap.</param>
    /// <param name="rightSecond">Second right-branch overlap.</param>
    /// <param name="central">Central-branch overlap.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when both binomial relations vanish.</returns>
    public static bool QuartetInvariantsHold(
        double leftFirst, double leftSecond, double rightFirst, double rightSecond, double central,
        double tolerance = 1e-9)
    {
        var coordinates = FourierCoordinates(
            QuartetPatternProbabilities(leftFirst, leftSecond, rightFirst, rightSecond, central));
        var first = (coordinates[3] * coordinates[12]) - coordinates[15];
        var second = (coordinates[5] * coordinates[10]) - (coordinates[9] * coordinates[6]);
        return Math.Abs(first) <= tolerance && Math.Abs(second) <= tolerance;
    }

    private static double OverlapProbability(int source, int target, double overlap) =>
        source == target ? (1 + overlap) / 2 : (1 - overlap) / 2;
}

/// <summary>Four-point condition for finite additive tree metrics.</summary>
public static class TreeMetric
{
    /// <summary>Checks the four-point condition on a four-point distance matrix.</summary>
    /// <param name="distances">The symmetric four-by-four distance matrix.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the two largest quartet sums agree.</returns>
    public static bool SatisfiesFourPointCondition(double[,] distances, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(distances);
        if (distances.GetLength(0) != 4 || distances.GetLength(1) != 4)
        {
            throw new ArgumentException("A four-point distance matrix is required.", nameof(distances));
        }

        var sums = new[]
        {
            distances[0, 1] + distances[2, 3],
            distances[0, 2] + distances[1, 3],
            distances[0, 3] + distances[1, 2],
        };
        Array.Sort(sums);
        return Math.Abs(sums[1] - sums[2]) <= tolerance;
    }
}
