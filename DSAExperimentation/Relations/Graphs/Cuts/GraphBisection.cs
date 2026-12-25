namespace DSAExperimentation.Relations.Graphs.Cuts;

/// <summary>Kernighan-Lin two-way balanced graph bisection.</summary>
public static class GraphBisection
{
    /// <summary>Partitions vertices into two equal halves reducing the cut weight.</summary>
    /// <param name="weights">The symmetric nonnegative edge-weight matrix.</param>
    /// <returns>The side label (0 or 1) of each vertex.</returns>
    public static int[] KernighanLin(double[][] weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        var count = weights.Length;
        if (count % 2 != 0)
        {
            throw new ArgumentException("Kernighan-Lin needs an even vertex count for a balanced bipartition.", nameof(weights));
        }

        var partition = new int[count];
        for (var vertex = 0; vertex < count; vertex++)
        {
            partition[vertex] = vertex < count / 2 ? 0 : 1;
        }

        while (true)
        {
            var side = (int[])partition.Clone();
            var locked = new bool[count];
            var cumulative = 0.0;
            var bestGain = 0.0;
            var bestSnapshot = (int[])partition.Clone();

            for (var step = 0; step < count / 2; step++)
            {
                var bestFirst = -1;
                var bestSecond = -1;
                var bestSwapGain = double.NegativeInfinity;

                for (var first = 0; first < count; first++)
                {
                    if (locked[first] || side[first] != 0)
                    {
                        continue;
                    }

                    for (var second = 0; second < count; second++)
                    {
                        if (locked[second] || side[second] != 1)
                        {
                            continue;
                        }

                        var gain = Gain(weights, side, first) + Gain(weights, side, second) - (2.0 * weights[first][second]);
                        if (gain > bestSwapGain)
                        {
                            bestSwapGain = gain;
                            bestFirst = first;
                            bestSecond = second;
                        }
                    }
                }

                if (bestFirst < 0)
                {
                    break;
                }

                locked[bestFirst] = true;
                locked[bestSecond] = true;
                side[bestFirst] = 1;
                side[bestSecond] = 0;
                cumulative += bestSwapGain;

                if (cumulative > bestGain)
                {
                    bestGain = cumulative;
                    bestSnapshot = (int[])side.Clone();
                }
            }

            if (bestGain <= 1e-9)
            {
                break;
            }

            partition = bestSnapshot;
        }

        return partition;
    }

    private static double Gain(double[][] weights, int[] side, int vertex)
    {
        var gain = 0.0;
        for (var other = 0; other < side.Length; other++)
        {
            gain += side[other] == side[vertex] ? -weights[vertex][other] : weights[vertex][other];
        }

        return gain;
    }
}
