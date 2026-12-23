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
