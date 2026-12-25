using System.Numerics;

namespace DSAExperimentation.Relations.Constraints.Linear;

// Cooper's elimination ("Theorem Proving in Arithmetic without Multiplication", 1972). Let the variable x stand alone in every simple
// statement, which multiplying each by a number and asking for one more divisibility can bring about. Then the truth of the formula
// changes with x in two ways only: at the bounds that x is compared with, and with the remainder of x by D, a common multiple of all
// divisors. So if some x does it, then either arbitrarily small ones do, and one of D remainders shows which, or going down in steps
// of D ends just above a lower bound, and one of the D places after a lower bound does it. That is finitely many cases, none of which
// mentions x.
//
// The cases multiply: a formula with n quantifiers can take time that is doubly exponential in n and more, and no method avoids the
// doubly exponential part (Fischer and Rabin, 1974).
/// <summary>Decides every statement about sums of integers, by removing its quantifiers one after the other.</summary>
public static class PresburgerArithmetic
{
    /// <summary>Decides a formula for given values of its free variables.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="values">The values of the variables 0, 1, …, as many as are free in the formula.</param>
    /// <returns>True when it holds.</returns>
    /// <exception cref="ArgumentException">A free variable has no value.</exception>
    public static bool Holds(PresburgerFormula formula, params IReadOnlyList<BigInteger> values)
    {
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentNullException.ThrowIfNull(values);
        var plain = Eliminate(formula);

        for (var variable = 0; variable < values.Count; variable++)
        {
            plain = Substitute(plain, variable, values[variable]);
        }

        return plain == PresburgerFormula.True
            || (plain == PresburgerFormula.False ? false : throw new ArgumentException("Every free variable needs a value.", nameof(values)));
    }

    /// <summary>Finds a formula without quantifiers that says the same.</summary>
    /// <param name="formula">The formula.</param>
    /// <returns>A formula of comparisons and divisibilities, with the same free variables or fewer.</returns>
    public static PresburgerFormula Eliminate(PresburgerFormula formula)
    {
        ArgumentNullException.ThrowIfNull(formula);
        return Plain(formula, isAsserted: true);
    }

    /// <summary>Decides whether some integer x satisfies every inequality a·x ≤ b of a list.</summary>
    /// <param name="inequalities">The numbers a and b.</param>
    /// <returns>True when an integer solution exists.</returns>
    public static bool Satisfiable(IReadOnlyList<(long A, long B)> inequalities)
    {
        ArgumentNullException.ThrowIfNull(inequalities);
        return Holds(PresburgerFormula.Exists(0, inequalities.Aggregate(
            PresburgerFormula.True,
            (all, inequality) => all & PresburgerFormula.AtMost(new BigInteger(inequality.A) * LinearTerm.Variable(0), inequality.B))));
    }

    // Negations move down to the simple statements on the way, so that only "both" and "either" join them.
    private static PresburgerFormula Plain(PresburgerFormula formula, bool isAsserted) => formula switch
    {
        PresburgerPositive(var term) => Positive(isAsserted ? term : 1 - term),
        PresburgerDivisible(var divisor, var term, var holds) => Divisible(divisor, term, holds == isAsserted),
        PresburgerNot(var body) => Plain(body, !isAsserted),
        PresburgerBoth(var left, var right) => Join(Plain(left, isAsserted), Plain(right, isAsserted), isBoth: isAsserted),
        PresburgerEither(var left, var right) => Join(Plain(left, isAsserted), Plain(right, isAsserted), isBoth: !isAsserted),
        PresburgerExists(var variable, var body) when isAsserted => WithoutVariable(Plain(body, isAsserted: true), variable),
        PresburgerExists(var variable, var body) => Plain(WithoutVariable(Plain(body, isAsserted: true), variable), isAsserted: false),
        _ => throw new ArgumentException($"{formula.GetType().Name} is no part of this language."),
    };

    // Some x satisfies one of two formulas exactly when some x satisfies the first or some x the second, which keeps the cases apart.
    private static PresburgerFormula WithoutVariable(PresburgerFormula formula, int variable)
    {
        if (formula is PresburgerEither(var left, var right))
        {
            return Join(WithoutVariable(left, variable), WithoutVariable(right, variable), isBoth: false);
        }

        var multiple = Atoms(formula)
            .Select(atom => TermOf(atom).CoefficientOf(variable))
            .Where(coefficient => !coefficient.IsZero)
            .Aggregate(BigInteger.One, LeastCommonMultiple);
        var alone = Join(MapAtoms(formula, atom => Alone(atom, variable, multiple)), Divisible(multiple, LinearTerm.Variable(variable), holds: true), isBoth: true);
        var bounds = Atoms(alone).OfType<PresburgerPositive>().Select(atom => atom.Term).Where(term => !term.CoefficientOf(variable).IsZero).ToHashSet();
        var lower = bounds.Where(term => term.CoefficientOf(variable).IsOne).ToList();

        // Counting down from the upper bounds serves as well, and is shorter when there are fewer of them.
        if (2 * lower.Count > bounds.Count)
        {
            alone = Substitute(alone, variable, BigInteger.MinusOne * LinearTerm.Variable(variable));
            lower = [.. bounds.Where(term => !term.CoefficientOf(variable).IsOne).Select(term => term.With(variable, BigInteger.MinusOne * LinearTerm.Variable(variable)))];
        }

        var period = Atoms(alone).OfType<PresburgerDivisible>()
            .Where(atom => !atom.Term.CoefficientOf(variable).IsZero)
            .Aggregate(BigInteger.One, (common, atom) => LeastCommonMultiple(common, atom.Divisor));
        var farDown = MapAtoms(alone, atom => atom is PresburgerPositive(var term) && !term.CoefficientOf(variable).IsZero
            ? term.CoefficientOf(variable).IsOne ? PresburgerFormula.False : PresburgerFormula.True
            : atom);
        var result = PresburgerFormula.False;

        for (var step = BigInteger.One; step <= period; step++)
        {
            result = Join(result, Substitute(farDown, variable, step), isBoth: false);

            // The statement 0 < x + r bounds x from below by -r.
            foreach (var bound in lower)
            {
                result = Join(result, Substitute(alone, variable, step - bound.With(variable, 0)), isBoth: false);
            }
        }

        return result;
    }

    // Writes a statement about a·x as one about m·x, for a multiple m of a, and calls m·x by the name x.
    private static PresburgerFormula Alone(PresburgerFormula atom, int variable, BigInteger multiple)
    {
        var coefficient = TermOf(atom).CoefficientOf(variable);

        if (coefficient.IsZero)
        {
            return atom;
        }

        var factor = multiple / BigInteger.Abs(coefficient);
        var others = factor * TermOf(atom).With(variable, 0);
        var renamed = others + (new BigInteger(coefficient.Sign) * LinearTerm.Variable(variable));
        return atom is PresburgerDivisible(var divisor, _, var holds) ? new PresburgerDivisible(factor * divisor, renamed, holds) : new PresburgerPositive(renamed);
    }

    private static PresburgerFormula Substitute(PresburgerFormula formula, int variable, LinearTerm value) => MapAtoms(formula, atom => atom switch
    {
        PresburgerPositive(var term) => Positive(term.With(variable, value)),
        PresburgerDivisible(var divisor, var term, var holds) => Divisible(divisor, term.With(variable, value), holds),
        _ => atom,
    });

    // 0 < g·s + c says that s > -c/g, and s is a whole number.
    private static PresburgerFormula Positive(LinearTerm term)
    {
        var common = term.CoefficientDivisor;
        return common.IsZero
            ? term.Constant.Sign > 0 ? PresburgerFormula.True : PresburgerFormula.False
            : new PresburgerPositive(term.Map(number => -Floor(-number, common)));
    }

    private static PresburgerFormula Divisible(BigInteger divisor, LinearTerm term, bool holds)
    {
        var reduced = term.Map(number => number - (divisor * Floor(number, divisor)));
        var common = BigInteger.GreatestCommonDivisor(divisor, reduced.CoefficientDivisor);

        if (!(reduced.Constant % common).IsZero)
        {
            return holds ? PresburgerFormula.False : PresburgerFormula.True;
        }

        return common == divisor
            ? holds ? PresburgerFormula.True : PresburgerFormula.False
            : new PresburgerDivisible(divisor / common, reduced.Map(number => number / common), holds);
    }

    private static PresburgerFormula Join(PresburgerFormula left, PresburgerFormula right, bool isBoth)
    {
        var (neutral, final) = isBoth ? (PresburgerFormula.True, PresburgerFormula.False) : (PresburgerFormula.False, PresburgerFormula.True);

        if (left == final || right == final)
        {
            return final;
        }

        return left == neutral || left == right ? right : right == neutral ? left : isBoth ? left & right : left | right;
    }

    private static IEnumerable<PresburgerFormula> Atoms(PresburgerFormula formula) => formula switch
    {
        PresburgerBoth(var left, var right) => Atoms(left).Concat(Atoms(right)),
        PresburgerEither(var left, var right) => Atoms(left).Concat(Atoms(right)),
        _ => [formula],
    };

    private static PresburgerFormula MapAtoms(PresburgerFormula formula, Func<PresburgerFormula, PresburgerFormula> change) => formula switch
    {
        PresburgerBoth(var left, var right) => Join(MapAtoms(left, change), MapAtoms(right, change), isBoth: true),
        PresburgerEither(var left, var right) => Join(MapAtoms(left, change), MapAtoms(right, change), isBoth: false),
        _ => change(formula),
    };

    private static LinearTerm TermOf(PresburgerFormula atom) => atom is PresburgerDivisible divisible ? divisible.Term : ((PresburgerPositive)atom).Term;

    private static BigInteger LeastCommonMultiple(BigInteger left, BigInteger right) =>
        BigInteger.Abs(left * right) / BigInteger.GreatestCommonDivisor(left, right);

    private static BigInteger Floor(BigInteger number, BigInteger divisor)
    {
        var quotient = BigInteger.DivRem(number, divisor, out var remainder);
        return remainder.Sign < 0 ? quotient - 1 : quotient;
    }
}
