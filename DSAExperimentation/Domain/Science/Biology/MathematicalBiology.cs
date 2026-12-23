using System.Numerics;

namespace DSAExperimentation.Domain.Science.Biology;

/// <summary>Finite continuous-time substitution models and exponentials of rate generators.</summary>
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
        var matrix = new double[states, states];
        for (var row = 0; row < states; row++)
        {
            for (var column = 0; column < states; column++)
            {
                matrix[row, column] = row == column ? same : different;
            }
        }

        return matrix;
    }

    /// <summary>The zero-row-sum Jukes-Cantor rate generator Q.</summary>
    /// <param name="states">The alphabet size, at least two.</param>
    /// <returns>The generator matrix.</returns>
    public static double[,] JukesCantorGenerator(int states)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(states, 2);
        var generator = new double[states, states];
        var offDiagonal = 1.0 / (states - 1.0);
        for (var row = 0; row < states; row++)
        {
            for (var column = 0; column < states; column++)
            {
                generator[row, column] = row == column ? -1.0 : offDiagonal;
            }
        }

        return generator;
    }

    /// <summary>Computes exp(M t) by scaling-and-Taylor matrix exponential.</summary>
    /// <param name="matrix">The square matrix M.</param>
    /// <param name="time">The nonnegative time.</param>
    /// <returns>The matrix exponential.</returns>
    public static double[,] MatrixExponential(double[,] matrix, double time)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.GetLength(0);
        if (size == 0 || matrix.GetLength(1) != size || time < 0)
        {
            throw new ArgumentException("A square matrix and nonnegative time are required.");
        }

        var scaled = new double[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                scaled[row, column] = matrix[row, column] * time;
            }
        }

        var result = new double[size, size];
        var term = new double[size, size];
        for (var index = 0; index < size; index++)
        {
            result[index, index] = 1.0;
            term[index, index] = 1.0;
        }

        for (var order = 1; order <= 40; order++)
        {
            term = Multiply(term, scaled);
            var maximum = 0.0;
            for (var row = 0; row < size; row++)
            {
                for (var column = 0; column < size; column++)
                {
                    term[row, column] /= order;
                    result[row, column] += term[row, column];
                    maximum = Math.Max(maximum, Math.Abs(term[row, column]));
                }
            }

            if (maximum < 1e-15)
            {
                break;
            }
        }

        return result;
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
        var matrix = new double[4, 4];
        // States are ordered A, G, C, T; A<->G and C<->T are transitions.
        bool IsTransition(int first, int second) =>
            (first, second) is (0, 1) or (1, 0) or (2, 3) or (3, 2);
        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 4; column++)
            {
                matrix[row, column] = row == column
                    ? same
                    : IsTransition(row, column) ? transition : transversion;
            }
        }

        return matrix;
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
        var size = frequencies.Length;
        var matrix = new double[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                matrix[row, column] = ((row == column ? decay : 0.0)
                    + ((1 - decay) * frequencies[column]));
            }
        }

        return matrix;
    }

    private static double[,] Multiply(double[,] first, double[,] second)
    {
        var size = first.GetLength(0);
        var result = new double[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var sum = 0.0;
                for (var inner = 0; inner < size; inner++)
                {
                    sum += first[row, inner] * second[inner, column];
                }

                result[row, column] = sum;
            }
        }

        return result;
    }
}

/// <summary>Walsh-Hadamard Fourier analysis on the genotype hypercube.</summary>
public static class WalshFourier
{
    /// <summary>Computes unnormalized Walsh-Hadamard coefficients of a power-of-two table.</summary>
    /// <param name="values">The function values indexed by bit mask.</param>
    /// <returns>The Fourier coefficients.</returns>
    public static double[] Transform(double[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (values.Length == 0 || (values.Length & (values.Length - 1)) != 0)
        {
            throw new ArgumentException("The table length must be a positive power of two.", nameof(values));
        }

        var coefficients = (double[])values.Clone();
        for (var length = 1; length < coefficients.Length; length <<= 1)
        {
            for (var start = 0; start < coefficients.Length; start += length << 1)
            {
                for (var offset = 0; offset < length; offset++)
                {
                    var left = coefficients[start + offset];
                    var right = coefficients[start + offset + length];
                    coefficients[start + offset] = left + right;
                    coefficients[start + offset + length] = left - right;
                }
            }
        }

        return coefficients;
    }

    /// <summary>Inverts a Walsh-Hadamard transform.</summary>
    /// <param name="coefficients">The Fourier coefficients.</param>
    /// <returns>The original values.</returns>
    public static double[] Inverse(double[] coefficients)
    {
        var values = Transform(coefficients);
        for (var index = 0; index < values.Length; index++)
        {
            values[index] /= values.Length;
        }

        return values;
    }
}

/// <summary>Noncrossing RNA secondary-structure combinatorics and Nussinov folding.</summary>
public static class RnaSecondaryStructure
{
    /// <summary>The nth Catalan number counting noncrossing matchings.</summary>
    /// <param name="pairs">The number of pairs, nonnegative.</param>
    /// <returns>The Catalan number.</returns>
    public static long Catalan(int pairs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pairs);
        long result = 1;
        for (var index = 0; index < pairs; index++)
        {
            result = result * (4L * index + 2) / (index + 2);
        }

        return result;
    }

    /// <summary>Maximum number of noncrossing Watson-Crick/wobble pairs by Nussinov DP.</summary>
    /// <param name="sequence">The RNA sequence.</param>
    /// <returns>The maximum number of paired bases divided by two.</returns>
    public static int MaxPairs(string sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        var length = sequence.Length;
        if (length == 0)
        {
            return 0;
        }

        var dp = new int[length, length];
        for (var span = 1; span < length; span++)
        {
            for (var left = 0; left + span < length; left++)
            {
                var right = left + span;
                var best = Math.Max(dp[left + 1, right], dp[left, right - 1]);
                if (CanPair(sequence[left], sequence[right]))
                {
                    best = Math.Max(best, (left + 1 <= right - 1 ? dp[left + 1, right - 1] : 0) + 1);
                }

                for (var split = left; split < right; split++)
                {
                    best = Math.Max(best, dp[left, split] + dp[split + 1, right]);
                }

                dp[left, right] = best;
            }
        }

        return dp[0, length - 1];
    }

    private static bool CanPair(char left, char right) =>
        (left, right) is ('A', 'U') or ('U', 'A') or ('G', 'C') or ('C', 'G') or ('G', 'U') or ('U', 'G');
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
        var frequency = initialFrequency;
        for (var step = 0; step < steps; step++)
        {
            var selected = frequency * (1 + selectionCoefficient) / (1 + (selectionCoefficient * frequency));
            frequency = selected + (mutationRate * (1 - (2 * selected)));
        }

        return frequency;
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
        var distribution = new double[populationSize + 1];
        for (var next = 0; next <= populationSize; next++)
        {
            distribution[next] = BinomialProbability(populationSize, next)
                * Math.Pow(probability, next)
                * Math.Pow(1 - probability, populationSize - next);
        }

        return distribution;
    }

    private static double BinomialProbability(int n, int k)
    {
        var result = 1.0;
        for (var index = 1; index <= k; index++)
        {
            result = result * (n - index + 1) / index;
        }

        return result;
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
        var sum = 0;
        foreach (var crossing in crossings)
        {
            if (crossing.Sign is not (1 or -1))
            {
                throw new ArgumentException("Crossing signs must be ±1.", nameof(crossings));
            }

            if (crossing.FirstComponent != crossing.SecondComponent)
            {
                sum += crossing.Sign;
            }
        }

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

        var score = new double[states];
        var back = new int[observations.Count, states];
        for (var state = 0; state < states; state++)
        {
            score[state] = Math.Log(Math.Max(1e-300, initial[state]))
                + Math.Log(Math.Max(1e-300, emission[state, observations[0]]));
        }

        for (var step = 1; step < observations.Count; step++)
        {
            var next = new double[states];
            for (var state = 0; state < states; state++)
            {
                var bestPrevious = 0;
                var best = double.NegativeInfinity;
                for (var previous = 0; previous < states; previous++)
                {
                    var candidate = score[previous] + Math.Log(Math.Max(1e-300, transition[previous, state]));
                    if (candidate > best)
                    {
                        best = candidate;
                        bestPrevious = previous;
                    }
                }

                next[state] = best + Math.Log(Math.Max(1e-300, emission[state, observations[step]]));
                back[step, state] = bestPrevious;
            }

            score = next;
        }

        var finalState = 0;
        for (var state = 1; state < states; state++)
        {
            if (score[state] > score[finalState])
            {
                finalState = state;
            }
        }

        var path = new int[observations.Count];
        path[^1] = finalState;
        for (var step = observations.Count - 1; step > 0; step--)
        {
            path[step - 1] = back[step, path[step]];
        }

        return (score[finalState], path);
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
        var none = new double[4];
        for (var state = 0; state < 4; state++)
        {
            none[state] = transition[state, leafStates[0]] * transition[state, leafStates[1]];
        }

        var right = new double[4];
        for (var state = 0; state < 4; state++)
        {
            var sum = 0.0;
            for (var childState = 0; childState < 4; childState++)
            {
                var product = transition[childState, leafStates[2]] * transition[childState, leafStates[3]];
                sum += transition[state, childState] * product;
            }

            right[state] = sum;
        }

        var likelihood = 0.0;
        for (var rootState = 0; rootState < 4; rootState++)
        {
            var inner = 0.0;
            for (var childState = 0; childState < 4; childState++)
            {
                inner += transition[rootState, childState] * right[childState];
            }

            likelihood += none[rootState] * inner;
        }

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

        var probabilities = new double[16];
        for (var mask = 0; mask < 16; mask++)
        {
            var state0 = (mask >> 0) & 1;
            var state1 = (mask >> 1) & 1;
            var state2 = (mask >> 2) & 1;
            var state3 = (mask >> 3) & 1;
            var total = 0.0;
            for (var left = 0; left < 2; left++)
            {
                for (var right = 0; right < 2; right++)
                {
                    total += 0.5
                        * OverlapProbability(left, state0, leftFirst)
                        * OverlapProbability(left, state1, leftSecond)
                        * OverlapProbability(left, right, central)
                        * OverlapProbability(right, state2, rightFirst)
                        * OverlapProbability(right, state3, rightSecond);
                }
            }

            probabilities[mask] = total;
        }

        return probabilities;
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

        var coordinates = new double[16];
        for (var character = 0; character < 16; character++)
        {
            var sum = 0.0;
            for (var mask = 0; mask < 16; mask++)
            {
                var sign = (BitOperations.PopCount((uint)(character & mask)) & 1) == 0 ? 1 : -1;
                sum += sign * probabilities[mask];
            }

            coordinates[character] = sum;
        }

        return coordinates;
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
