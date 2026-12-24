using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Domain.Mathematics.Measure;

// The entropies of all collections of n variables are one vector of 2^n numbers: the entropy of a collection stands at the
// number whose bits name its members. An inequality between entropies is then a vector of coefficients whose product with
// every such vector is at least 0. Those of Shannon say that every I(X;Y|Z) is at least 0; it is enough to ask this of single
// variables X and Y, and the vectors that pass form a cone. For three variables they are, up to limits, exactly the vectors of
// entropies. For four variables there are inequalities that hold for all entropies and do not follow from Shannon's; Zhang and
// Yeung found the first in 1998.
/// <summary>Linear inequalities between the joint entropies of several variables.</summary>
public static class InformationInequalities
{
    private const double Tolerance = 1e-9;

    /// <summary>
    /// Ingleton's inequality for the variables A, B, C, D at bits 0 to 3: I(A;B) ≤ I(A;B|C) + I(A;B|D) + I(C;D). It holds for the
    /// ranks of subspaces and so for linear functions of independent bits, but not for all entropies.
    /// </summary>
    public static IReadOnlyList<double> Ingleton { get; } = Sum(
        (1, MutualInformation(4, 1, 2, 4)), (1, MutualInformation(4, 1, 2, 8)), (1, MutualInformation(4, 4, 8)), (-1, MutualInformation(4, 1, 2)));

    /// <summary>
    /// The inequality of Zhang and Yeung for the same variables: 2·I(C;D) ≤ I(A;B) + I(A;C,D) + 3·I(C;D|A) + I(C;D|B). It holds for
    /// all entropies.
    /// </summary>
    public static IReadOnlyList<double> ZhangYeung { get; } = Sum(
        (1, MutualInformation(4, 1, 2)), (1, MutualInformation(4, 1, 12)), (3, MutualInformation(4, 4, 8, 1)),
        (1, MutualInformation(4, 4, 8, 2)), (-2, MutualInformation(4, 4, 8)));

    /// <summary>The entropy of every collection of variables.</summary>
    /// <param name="law">The values that the variables take together, with their probabilities.</param>
    /// <returns>The entropies in bits, each at the number whose bits name the collection.</returns>
    public static double[] Entropies(IReadOnlyList<(int[] Values, double Probability)> law)
    {
        ArgumentNullException.ThrowIfNull(law);
        var variables = law[0].Values.Length;
        return [.. Enumerable.Range(0, 1 << variables).Select(set => set == 0 ? 0 : ShannonEntropy.Of(
            [.. law.GroupBy(outcome => string.Join(',', outcome.Values.Where((_, variable) => (set >> variable & 1) != 0)), outcome => outcome.Probability)
                .Select(group => group.Sum())]))];
    }

    /// <summary>I(X;Y|Z) as coefficients on the entropies: H(X,Z) + H(Y,Z) − H(X,Y,Z) − H(Z). With X = Y it is H(X|Z).</summary>
    /// <param name="variables">The number of variables.</param>
    /// <param name="left">The collection X.</param>
    /// <param name="right">The collection Y.</param>
    /// <param name="given">The collection Z.</param>
    /// <returns>The coefficients.</returns>
    public static double[] MutualInformation(int variables, int left, int right, int given = 0)
    {
        var form = new double[1 << variables];
        form[left | given]++;
        form[right | given]++;
        form[left | right | given]--;
        form[given]--;

        // No variables have no entropy.
        form[0] = 0;
        return form;
    }

    /// <summary>Shannon's inequalities, without those that follow from the others.</summary>
    /// <param name="variables">The number of variables.</param>
    /// <returns>The coefficients of H(X|all others) for every variable and of I(X;Y|Z) for every pair and collection of others.</returns>
    public static IEnumerable<double[]> Shannon(int variables)
    {
        var all = (1 << variables) - 1;
        return Enumerable.Range(0, variables).Select(variable => MutualInformation(variables, 1 << variable, 1 << variable, all ^ (1 << variable)))
            .Concat(
                from left in Enumerable.Range(0, variables)
                from right in Enumerable.Range(left + 1, variables - left - 1)
                let pair = (1 << left) | (1 << right)
                from given in Enumerable.Range(0, all + 1)
                where (given & pair) == 0
                select MutualInformation(variables, 1 << left, 1 << right, given));
    }

    /// <summary>The value of a form at given entropies.</summary>
    /// <param name="form">The coefficients.</param>
    /// <param name="entropies">The entropy of every collection.</param>
    /// <returns>Their product, which an inequality says is at least 0.</returns>
    public static double Value(IReadOnlyList<double> form, IReadOnlyList<double> entropies) => form.Zip(entropies, (factor, entropy) => factor * entropy).Sum();

    /// <summary>Whether numbers satisfy an inequality, up to rounding.</summary>
    /// <param name="form">The coefficients.</param>
    /// <param name="entropies">The entropy of every collection.</param>
    /// <returns>True when the value is not below 0.</returns>
    public static bool Holds(IReadOnlyList<double> form, IReadOnlyList<double> entropies) => Value(form, entropies) >= -Tolerance;

    // Among the numbers that satisfy Shannon's inequalities, with a total entropy of at most 1, the form is made as small as
    // possible. It follows from them exactly when it does not get below 0.
    /// <summary>Looks for numbers that satisfy all of Shannon's inequalities but not a given one.</summary>
    /// <param name="variables">The number of variables.</param>
    /// <param name="form">The coefficients of the inequality.</param>
    /// <returns>Such numbers for every collection, or null when the inequality follows from Shannon's.</returns>
    public static double[]? Counterexample(int variables, IReadOnlyList<double> form)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentOutOfRangeException.ThrowIfNotEqual(form.Count, 1 << variables);
        var total = new double[form.Count];
        total[^1] = 1;
        double[][] constraints = [.. Shannon(variables).Select(shannon => shannon.Select(entry => -entry).Skip(1).ToArray()), total[1..]];
        var worst = SimplexSolver.Maximize(
            constraints, [.. new double[constraints.Length - 1], 1], [.. form.Select(entry => -entry).Skip(1)]);
        return worst.Objective > Tolerance ? [0, .. worst.Primal] : null;
    }

    private static double[] Sum(params (double Factor, double[] Form)[] terms) =>
        [.. Enumerable.Range(0, terms[0].Form.Length).Select(place => terms.Sum(term => term.Factor * term.Form[place]))];
}
